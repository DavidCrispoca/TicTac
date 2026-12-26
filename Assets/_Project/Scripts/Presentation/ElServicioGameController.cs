using System.Collections.Generic;
using System.Text;
using ElServicio.Data;
using ElServicio.Domain;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UIElements;

namespace ElServicio.Presentation
{
    public sealed class ElServicioGameController : MonoBehaviour
    {
        private sealed class LootWorldNode
        {
            public SpawnedLootInstance Instance;
            public GameObject GameObject;
            public SpriteRenderer Renderer;
        }

        private sealed class ActiveTaskRuntime
        {
            public WaiterTaskDefinition Definition;
            public float RemainingSeconds;
            public Vector3 TargetPosition;
            public GameObject MarkerObject;
        }

        [SerializeField] private UIDocument uiDocument;
        [SerializeField] private PartyHardCameraController cameraController;
        [SerializeField] private ApartmentIsometricView apartmentView;

        private readonly CareerProgressionService _progression = new CareerProgressionService();
        private readonly OfferGenerationService _offerGenerator = new OfferGenerationService();
        private readonly ShopRotationService _shopRotation = new ShopRotationService();
        private readonly LaptopOverlayUI _laptopUI = new LaptopOverlayUI();
        private readonly List<LootWorldNode> _lootNodes = new List<LootWorldNode>();
        private readonly List<NpcAgentController> _npcAgents = new List<NpcAgentController>();
        private readonly List<ActiveTaskRuntime> _activeTasks = new List<ActiveTaskRuntime>();

        private IGameSaveRepository _saveRepository;
        private CareerState _state;
        private GamePhase _phase = GamePhase.HomeNight;
        private IReadOnlyList<JobOffer> _availableOffers = new List<JobOffer>();
        private IReadOnlyList<ApartmentUpgradeDefinition> _nightlyCharacterStock = new List<ApartmentUpgradeDefinition>();
        private JobOffer _selectedOffer;
        private EventSessionService _activeSession;
        private EventOutcome _lastOutcome;
        private bool _isLaptopOpen;
        private string _homeStatusNotice = string.Empty;

        private GameObject _eventWorldRoot;
        private PlayerWaiterController _playerController;
        private EventFloorplanDefinition _activeFloorplan;
        private EventVenueBuildResult _activeVenue;
        private RoomDefinition _currentPlayerRoom;
        private Vector3 _backpackPosition = new Vector3(-7.4f, -3.5f, 0f);
        private Vector3 _exitPosition = new Vector3(7.4f, -3.5f, 0f);
        private string _eventBanner = string.Empty;

        // Dialogue runtime
        private NpcDialogueDefinition _openDialogue;
        private string _dialogueResponseText = string.Empty;

        // Minigame runtime
        private LootWorldNode _pendingStealNode;
        private bool _minigameActive;
        private float _minigameTimer;
        private readonly List<Key> _requiredKeys = new List<Key>();
        private int _keyProgress;
        private int _precisionHitsRequired;
        private int _precisionHitsDone;
        private Button _precisionButton;

        // UI Toolkit root & containers
        private VisualElement _root;
        private VisualElement _panelContainer;
        private VisualElement _modalOverlayHost;
        private Label _hudTextLabel;
        private Label _promptLabel;

        public void InitializeDependencies(
            UIDocument document,
            PartyHardCameraController camController,
            ApartmentIsometricView isoView)
        {
            uiDocument = document;
            cameraController = camController;
            apartmentView = isoView;
        }

        private void Awake()
        {
            _saveRepository = new JsonFileSaveRepository();
            EnsureSceneReferences();
            LoadOrCreateCareer();
        }

        private void Start()
        {
            BuildRootUI();
            RefreshNightlyOffers();
            EnterHomeNight();
        }

        private void Update()
        {
            if (_phase == GamePhase.HomeNight || _phase == GamePhase.EventPreparation)
            {
                UpdateHomeNightInput();
                return;
            }

            if (_phase != GamePhase.EventActive || _activeSession == null)
            {
                return;
            }

            if (_minigameActive)
            {
                UpdateActiveMinigame();
                return;
            }

            if (_openDialogue != null)
            {
                return;
            }

            UpdateEventClockAndLootSpawns();
            UpdateCurrentRoomFocus();
            UpdateWaiterTasks();
            UpdateEventPromptsAndInput();
        }

        private void UpdateEventClockAndLootSpawns()
        {
            float prevElapsed = _activeSession.ElapsedSeconds;
            _activeSession.AdvanceTime(Time.deltaTime);

            IReadOnlyList<SpawnedLootInstance> newlyAppeared = _activeSession.GetNewlyAppearedLoot(prevElapsed);
            for (int i = 0; i < newlyAppeared.Count; i++)
            {
                SpawnedLootInstance loot = newlyAppeared[i];
                for (int j = 0; j < _lootNodes.Count; j++)
                {
                    if (_lootNodes[j].Instance.InstanceId == loot.InstanceId)
                    {
                        _lootNodes[j].GameObject.SetActive(true);
                        _eventBanner = $"{_activeSession.FormattedClockTime} · Apareció en {loot.ZoneName}: {loot.Definition.DisplayName}";
                        break;
                    }
                }
            }
        }

        private void UpdateCurrentRoomFocus()
        {
            if (_activeFloorplan == null || _playerController == null || _activeVenue == null)
            {
                return;
            }

            Vector3 pos = _playerController.transform.position;
            RoomDefinition room = _activeFloorplan.FindRoomContaining(pos.x, pos.y);
            if (room != null && room != _currentPlayerRoom)
            {
                _currentPlayerRoom = room;
                if (cameraController != null)
                {
                    cameraController.SetActiveRoomFocus(room, _activeFloorplan.TotalWidth * 0.5f, _activeFloorplan.TotalHeight * 0.5f);
                }
            }

            // Smoothly keep only the player's current room illuminated and dim all other rooms.
            foreach (KeyValuePair<string, SpriteRenderer> pair in _activeVenue.RoomDimOverlays)
            {
                float targetAlpha = _currentPlayerRoom != null && pair.Key == _currentPlayerRoom.Id ? 0f : 0.86f;
                Color c = pair.Value.color;
                c.a = Mathf.Lerp(c.a, targetAlpha, Time.deltaTime * 6f);
                pair.Value.color = c;
            }
        }

        private void UpdateHomeNightInput()
        {
            Keyboard kb = Keyboard.current;
            if (_isLaptopOpen)
            {
                if (kb != null && kb.escapeKey.wasPressedThisFrame)
                {
                    CloseLaptop();
                }

                return;
            }

            if (apartmentView == null)
            {
                return;
            }

            ApartmentInteractableType interactable = apartmentView.GetNearbyInteractable();
            _promptLabel.text = interactable switch
            {
                ApartmentInteractableType.Laptop => "[E] Abrir portátil (Trabajos · Hogar · Personaje · Mensajes)",
                ApartmentInteractableType.BunkBed => "[E] Ir a dormir en el camarote (recarga ofertas y artículos de personaje)",
                ApartmentInteractableType.Kitchen => "[E] Revisar la cocina integrada",
                _ => string.IsNullOrEmpty(_homeStatusNotice)
                    ? "WASD/Flechas: caminar por la habitación  |  Acércate al portátil o al camarote y pulsa [E]"
                    : _homeStatusNotice
            };

            if (kb != null && kb.eKey.wasPressedThisFrame)
            {
                switch (interactable)
                {
                    case ApartmentInteractableType.Laptop:
                        OpenLaptop(LaptopTab.Jobs);
                        break;
                    case ApartmentInteractableType.BunkBed:
                        HandleSleepAction();
                        break;
                    case ApartmentInteractableType.Kitchen:
                        _homeStatusNotice = "Cafetera lista y nevera casi vacía. Hora de revisar el portátil o descansar.";
                        break;
                }
            }
        }

        private void EnsureSceneReferences()
        {
            if (uiDocument == null)
            {
                uiDocument = GetComponent<UIDocument>();
                if (uiDocument == null)
                {
                    uiDocument = gameObject.AddComponent<UIDocument>();
                }
            }

            if (uiDocument.panelSettings == null)
            {
                PanelSettings fallbackSettings = ScriptableObject.CreateInstance<PanelSettings>();
                fallbackSettings.scaleMode = PanelScaleMode.ScaleWithScreenSize;
                fallbackSettings.referenceResolution = new Vector2Int(1280, 720);
                fallbackSettings.screenMatchMode = PanelScreenMatchMode.MatchWidthOrHeight;
                fallbackSettings.match = 0.5f;
                uiDocument.panelSettings = fallbackSettings;
            }

            if (cameraController == null && Camera.main != null)
            {
                cameraController = Camera.main.GetComponent<PartyHardCameraController>();
                if (cameraController == null)
                {
                    cameraController = Camera.main.gameObject.AddComponent<PartyHardCameraController>();
                }
            }

            if (apartmentView == null)
            {
                apartmentView = FindFirstObjectByType<ApartmentIsometricView>();
                if (apartmentView == null)
                {
                    GameObject isoObj = new GameObject("ApartmentIsometricGrid");
                    apartmentView = isoObj.AddComponent<ApartmentIsometricView>();
                }
            }
        }

        private void LoadOrCreateCareer()
        {
            GameSaveSnapshot saved = _saveRepository.Load();
            if (saved != null)
            {
                _state = saved.ToState(BogotaGameCatalog.FindLootById);
            }
            else
            {
                _state = CareerState.CreateNew();
            }
        }

        private void SaveCareer()
        {
            _saveRepository.Save(GameSaveSnapshot.FromState(_state));
        }

        private void RefreshNightlyOffers()
        {
            _availableOffers = _offerGenerator.GenerateNightlyInboundOffers(_state, BogotaGameCatalog.GetAllLevels());
            _nightlyCharacterStock = _shopRotation.GenerateNightlyCharacterStock(_state, BogotaGameCatalog.GetAllUpgrades(), 3);
        }

        private void BuildRootUI()
        {
            if (uiDocument == null || uiDocument.rootVisualElement == null)
            {
                Debug.LogError("[ElServicio] UIDocument or PanelSettings is missing. UI cannot be initialized.");
                return;
            }

            _root = uiDocument.rootVisualElement;
            _root.Clear();
            _root.style.width = Length.Percent(100);
            _root.style.height = Length.Percent(100);
            _root.style.flexGrow = 1f;
            _root.style.paddingLeft = 18f;
            _root.style.paddingRight = 18f;
            _root.style.paddingTop = 14f;
            _root.style.paddingBottom = 14f;

            Font fallbackFont = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            if (fallbackFont != null)
            {
                _root.style.unityFont = fallbackFont;
            }

            _hudTextLabel = new Label();
            _hudTextLabel.style.color = new Color(0.95f, 0.94f, 0.90f);
            _hudTextLabel.style.backgroundColor = new Color(0.08f, 0.09f, 0.12f, 0.86f);
            _hudTextLabel.style.paddingLeft = 12f;
            _hudTextLabel.style.paddingRight = 12f;
            _hudTextLabel.style.paddingTop = 8f;
            _hudTextLabel.style.paddingBottom = 8f;
            _hudTextLabel.style.borderBottomLeftRadius = 6f;
            _hudTextLabel.style.borderBottomRightRadius = 6f;
            _hudTextLabel.style.borderTopLeftRadius = 6f;
            _hudTextLabel.style.borderTopRightRadius = 6f;
            _hudTextLabel.style.fontSize = 13;
            _root.Add(_hudTextLabel);

            _panelContainer = new VisualElement();
            _panelContainer.style.marginTop = 10f;
            _panelContainer.style.flexGrow = 1f;
            _root.Add(_panelContainer);

            _promptLabel = new Label();
            _promptLabel.style.color = new Color(0.98f, 0.86f, 0.45f);
            _promptLabel.style.backgroundColor = new Color(0.06f, 0.07f, 0.10f, 0.88f);
            _promptLabel.style.paddingLeft = 10f;
            _promptLabel.style.paddingRight = 10f;
            _promptLabel.style.paddingTop = 6f;
            _promptLabel.style.paddingBottom = 6f;
            _promptLabel.style.marginTop = 8f;
            _promptLabel.style.fontSize = 13;
            _root.Add(_promptLabel);

            _modalOverlayHost = new VisualElement();
            _modalOverlayHost.style.position = Position.Absolute;
            _modalOverlayHost.style.left = 0;
            _modalOverlayHost.style.right = 0;
            _modalOverlayHost.style.top = 0;
            _modalOverlayHost.style.bottom = 0;
            _modalOverlayHost.pickingMode = PickingMode.Ignore;
            _root.Add(_modalOverlayHost);
        }

        private void EnterHomeNight()
        {
            CleanupEventWorld();
            _phase = GamePhase.HomeNight;
            _isLaptopOpen = false;
            _openDialogue = null;
            _minigameActive = false;

            if (apartmentView != null)
            {
                apartmentView.SetVisible(true);
                apartmentView.RenderApartment(_state);
                apartmentView.SetMovementEnabled(true);
            }

            if (cameraController != null)
            {
                cameraController.SetHomeMode(new Vector3(0f, 0.35f, 0f));
            }

            _progression.TryUnlockFakeDocumentsContact(_state);
            SaveCareer();
            RenderHomeUI();
        }

        private void RenderHomeUI()
        {
            ApartmentDefinition currentApt = BogotaGameCatalog.GetApartment(_state.CurrentApartment);
            _hudTextLabel.text =
                $"Noche {_state.NightNumber}  |  {currentApt.DisplayName}  |  Dinero: ${_state.Money:N0} / ${_progression.EscapeMoneyTarget:N0}  |  " +
                $"Reputación: {_state.Reputation}/100  |  Sospecha: {_state.Suspicion}/100  |  " +
                $"Pillado: {_state.TimesCaught}/{_progression.FireCaughtThreshold}";

            _panelContainer.Clear();
            ClearModalOverlay();
            if (_isLaptopOpen)
            {
                IReadOnlyList<ApartmentUpgradeDefinition> homeUpgrades = _shopRotation.GetAvailableHomeUpgrades(_state, BogotaGameCatalog.GetAllUpgrades());
                VisualElement overlay = _laptopUI.Build(
                    _state,
                    _progression,
                    _availableOffers,
                    homeUpgrades,
                    _nightlyCharacterStock,
                    CloseLaptop,
                    tab =>
                    {
                        _laptopUI.Open(tab);
                        RenderHomeUI();
                    },
                    () =>
                    {
                        _availableOffers = _offerGenerator.SearchManualOffers(_state, BogotaGameCatalog.GetAllLevels());
                        RenderHomeUI();
                    },
                    () =>
                    {
                        _progression.SellAllStashedLoot(_state);
                        SaveCareer();
                        RenderHomeUI();
                    },
                    () =>
                    {
                        if (_progression.TryPurchaseFakeDocuments(_state))
                        {
                            SaveCareer();
                            RenderHomeUI();
                        }
                    },
                    () =>
                    {
                        _progression.TryTriggerEscapeEnding(_state);
                        SaveCareer();
                        EnterEndingScreen();
                    },
                    offer =>
                    {
                        _selectedOffer = offer;
                        _phase = GamePhase.EventPreparation;
                        _laptopUI.ShowPreparation(offer);
                        RenderHomeUI();
                    },
                    StartEventSession,
                    upg =>
                    {
                        if (_progression.TryPurchaseUpgrade(_state, upg))
                        {
                            _nightlyCharacterStock = _shopRotation.GenerateNightlyCharacterStock(_state, BogotaGameCatalog.GetAllUpgrades(), 3);
                            SaveCareer();
                            apartmentView?.RenderApartment(_state);
                            RenderHomeUI();
                        }
                    },
                    apt =>
                    {
                        if (_progression.TryMoveToApartment(_state, apt))
                        {
                            SaveCareer();
                            apartmentView?.RenderApartment(_state);
                            RenderHomeUI();
                        }
                    });
                _modalOverlayHost.Add(overlay);
                _modalOverlayHost.pickingMode = PickingMode.Position;
                _promptLabel.text = "Portátil BogotáOS abierto  |  Pulsa [Esc] o 'Cerrar' para volver a caminar por la habitación.";
            }
            else if (string.IsNullOrEmpty(_homeStatusNotice))
            {
                _promptLabel.text = _state.IsFiredFromAgency
                    ? "Despedido de la agencia. Acércate al portátil [E] para buscar turnos manuales."
                    : "WASD/Flechas: caminar por la habitación  |  Acércate al portátil o al camarote y pulsa [E]";
            }
        }

        private void OpenLaptop(LaptopTab tab)
        {
            _isLaptopOpen = true;
            _homeStatusNotice = string.Empty;
            _laptopUI.Open(tab);
            apartmentView?.SetMovementEnabled(false);
            RenderHomeUI();
        }

        private void CloseLaptop()
        {
            _isLaptopOpen = false;
            _phase = GamePhase.HomeNight;
            _laptopUI.ClearPreparation();
            apartmentView?.SetMovementEnabled(true);
            RenderHomeUI();
        }

        private void HandleSleepAction()
        {
            _progression.SleepAndAdvanceNight(_state);
            RefreshNightlyOffers();
            SaveCareer();
            _homeStatusNotice = $"Amaneció — Noche {_state.NightNumber}. Se recargaron las ofertas de trabajo y los artículos de personaje.";
            RenderHomeUI();
        }

        private void ClearModalOverlay()
        {
            if (_modalOverlayHost != null)
            {
                _modalOverlayHost.Clear();
                _modalOverlayHost.pickingMode = PickingMode.Ignore;
            }
        }

        private void StartEventSession(JobOffer offer)
        {
            _selectedOffer = offer;
            _isLaptopOpen = false;
            ClearModalOverlay();
            _homeStatusNotice = string.Empty;
            _activeSession = new EventSessionService(offer, _state.PocketCapacity, _state.BackpackCapacity);
            _phase = GamePhase.EventActive;
            _openDialogue = null;
            _minigameActive = false;
            _eventBanner = $"Evento iniciado: {offer.LevelDefinition.Title}. Cumple tus tareas y vigila la seguridad.";

            if (apartmentView != null)
            {
                apartmentView.SetMovementEnabled(false);
                apartmentView.SetVisible(false);
            }

            BuildEventWorld(offer);
            _panelContainer.Clear();
            RefreshEventHud();
        }

        private void BuildEventWorld(JobOffer offer)
        {
            CleanupEventWorld();
            _eventWorldRoot = new GameObject("EventWorldRoot");

            _activeFloorplan = EventFloorplanCatalog.GetFloorplan(offer.LevelDefinition.Tier);
            _activeVenue = EventVenueBuilder.Build(_eventWorldRoot.transform, _activeFloorplan);
            _backpackPosition = new Vector3(_activeFloorplan.SuitcaseX, _activeFloorplan.SuitcaseY, 0f);
            _exitPosition = new Vector3(_activeFloorplan.ExitX, _activeFloorplan.ExitY, 0f);

            // Player waiter (young man in dark clothing with wall navigation and walk frames)
            Sprite waiterIdle = HighResPixelArtFactory.CreateYoungManDarkSprite(0);
            Sprite waiterWalk = HighResPixelArtFactory.CreateYoungManDarkSprite(1);
            GameObject playerObj = CreateWorldSprite(
                "PlayerWaiter",
                waiterIdle,
                new Vector3(_activeFloorplan.PlayerSpawnX, _activeFloorplan.PlayerSpawnY, 0f),
                12);
            _playerController = playerObj.AddComponent<PlayerWaiterController>();
            _playerController.ConfigureNavigation(_activeVenue.OuterBounds, _activeVenue.WallColliders);
            _playerController.ConfigureWalkSprites(waiterIdle, waiterWalk);

            _currentPlayerRoom = _activeFloorplan.FindRoomContaining(_activeFloorplan.PlayerSpawnX, _activeFloorplan.PlayerSpawnY);
            if (cameraController != null)
            {
                float halfW = _activeFloorplan.TotalWidth * 0.5f;
                float halfH = _activeFloorplan.TotalHeight * 0.5f;
                cameraController.SetEventMode(_playerController.transform, new Vector2(-halfW, halfW), new Vector2(-halfH, halfH), 4.3f);
                cameraController.SetActiveRoomFocus(_currentPlayerRoom, halfW, halfH);
            }

            // Suitcase placed inside the separate storage room (bodega)
            CreateWorldSprite(
                "SuitcaseHideout",
                HighResPixelArtFactory.CreateBackpackPropSprite(),
                _backpackPosition,
                6);

            // Exit door marker inside entry room
            CreateWorldSprite(
                "ExitDoor",
                PixelSpriteFactory.CreateSolidSquare(16, new Color(0.75f, 0.55f, 0.20f), new Color(0.25f, 0.18f, 0.08f), 18f),
                _exitPosition,
                4);

            // Randomized loot placed inside their assigned rooms and hidden until their scheduled night time
            Sprite lootSprite = HighResPixelArtFactory.CreateEventLootSprite();
            for (int i = 0; i < offer.PlannedLoot.Count; i++)
            {
                SpawnedLootInstance loot = offer.PlannedLoot[i];
                RoomDefinition room = _activeFloorplan.FindRoomByName(loot.ZoneName);
                float offsetAngle = (i * 1.7f);
                Vector3 pos = new Vector3(
                    room.CenterX + Mathf.Cos(offsetAngle) * Mathf.Min(1.8f, room.Width * 0.24f),
                    room.CenterY + Mathf.Sin(offsetAngle) * Mathf.Min(1.4f, room.Height * 0.22f) - 0.3f,
                    0f);
                GameObject lootObj = CreateWorldSprite($"Loot_{loot.Definition.Id}", lootSprite, pos, 7);
                lootObj.SetActive(loot.AppearAtSeconds <= 0.05f);
                _lootNodes.Add(new LootWorldNode
                {
                    Instance = loot,
                    GameObject = lootObj,
                    Renderer = lootObj.GetComponent<SpriteRenderer>()
                });
            }

            // Waiter tasks distributed across non-storage rooms
            IReadOnlyList<RoomDefinition> serviceRooms = _activeFloorplan.GetNonStorageRooms();
            for (int i = 0; i < offer.LevelDefinition.Tasks.Count; i++)
            {
                WaiterTaskDefinition task = offer.LevelDefinition.Tasks[i];
                RoomDefinition room = serviceRooms[i % serviceRooms.Count];
                Vector3 taskPos = new Vector3(
                    room.CenterX + ((i % 2 == 0) ? -1.1f : 1.1f),
                    room.CenterY - 0.65f,
                    0f);
                GameObject marker = CreateWorldSprite(
                    $"Task_{task.Id}",
                    PixelSpriteFactory.CreateSolidSquare(14, new Color(0.30f, 0.65f, 0.90f), new Color(0.08f, 0.20f, 0.32f), 20f),
                    taskPos,
                    5);
                _activeTasks.Add(new ActiveTaskRuntime
                {
                    Definition = task,
                    RemainingSeconds = task.TimeLimitSeconds,
                    TargetPosition = taskPos,
                    MarkerObject = marker
                });
            }

            // Dialogue NPCs distributed inside service rooms
            for (int i = 0; i < offer.LevelDefinition.Dialogues.Count; i++)
            {
                NpcDialogueDefinition dlg = offer.LevelDefinition.Dialogues[i];
                RoomDefinition room = serviceRooms[(i + 1) % serviceRooms.Count];
                Vector3[] path = BuildRoomPatrolPath(room, i);
                GameObject npcObj = CreateWorldSprite(
                    $"Npc_{dlg.NpcId}",
                    HighResPixelArtFactory.CreateEventNpcSprite(new Color(0.58f, 0.28f, 0.38f), new Color(0.22f, 0.15f, 0.12f), false),
                    path[0],
                    9);
                NpcAgentController agent = npcObj.AddComponent<NpcAgentController>();
                agent.Initialize(dlg, path, 1.25f, 1.8f);
                _npcAgents.Add(agent);
            }

            // Ambient crowd NPCs scaling with event tier (more people on bigger heists)
            Color[] guestCoats =
            {
                new Color(0.28f, 0.36f, 0.48f),
                new Color(0.42f, 0.34f, 0.26f),
                new Color(0.34f, 0.28f, 0.44f),
                new Color(0.26f, 0.40f, 0.34f)
            };
            Color[] hairColors = { new Color(0.16f, 0.14f, 0.13f), new Color(0.30f, 0.22f, 0.16f), new Color(0.12f, 0.12f, 0.15f) };
            for (int i = 0; i < _activeFloorplan.AmbientNpcCount; i++)
            {
                RoomDefinition room = serviceRooms[i % serviceRooms.Count];
                Vector3[] path = BuildRoomPatrolPath(room, i + 3);
                Sprite guestSprite = HighResPixelArtFactory.CreateEventNpcSprite(
                    guestCoats[i % guestCoats.Length],
                    hairColors[i % hairColors.Length],
                    false);
                GameObject guestObj = CreateWorldSprite($"Guest_{i}", guestSprite, path[0], 8);
                NpcAgentController agent = guestObj.AddComponent<NpcAgentController>();
                agent.Initialize(null, path, 1.0f + (i % 3) * 0.2f, 1.4f + (i % 4) * 0.5f);
                _npcAgents.Add(agent);
            }

            // Security cameras placed inside key rooms (especially restricted zones and corridors)
            for (int i = 0; i < offer.LevelDefinition.CameraCount; i++)
            {
                RoomDefinition camRoom = serviceRooms[(serviceRooms.Count - 1 - (i % serviceRooms.Count)) % serviceRooms.Count];
                Vector3 camPos = new Vector3(camRoom.CenterX, camRoom.MaxY - 0.6f, 0f);
                GameObject camObj = CreateWorldSprite(
                    $"Camera_{i}",
                    PixelSpriteFactory.CreateSolidSquare(12, new Color(0.85f, 0.25f, 0.25f), Color.black, 22f),
                    camPos,
                    16);
                GameObject coneObj = CreateWorldSprite(
                    $"CamCone_{i}",
                    PixelSpriteFactory.CreateVisionCone(48, new Color(1f, 0.25f, 0.2f, 0.28f), 14f),
                    camPos,
                    3);
                coneObj.transform.SetParent(camObj.transform, false);
                coneObj.transform.localPosition = Vector3.zero;
                StealthVisionSensor sensor = camObj.AddComponent<StealthVisionSensor>();
                sensor.InitializeCamera(
                    -90f,
                    4.2f,
                    42f,
                    45f + i * 10f,
                    _playerController.transform,
                    IsPlayerExposedToSecurity,
                    OnDetectedBySecurity,
                    coneObj.transform);
            }

            // Security guards patrolling key rooms including near the storage room
            RoomDefinition storageRoom = _activeFloorplan.GetStorageRoom();
            for (int i = 0; i < offer.LevelDefinition.GuardCount; i++)
            {
                RoomDefinition guardRoom = (i == 0 && storageRoom != null)
                    ? storageRoom
                    : serviceRooms[(i * 2 + 1) % serviceRooms.Count];
                Vector3[] path = BuildRoomPatrolPath(guardRoom, i);
                GameObject guardObj = CreateWorldSprite(
                    $"Guard_{i}",
                    HighResPixelArtFactory.CreateEventNpcSprite(new Color(0.16f, 0.20f, 0.28f), new Color(0.12f, 0.12f, 0.14f), true),
                    path[0],
                    10);
                NpcAgentController guardAgent = guardObj.AddComponent<NpcAgentController>();
                guardAgent.Initialize(null, path, 1.7f, 1.1f);

                GameObject coneObj = CreateWorldSprite(
                    $"GuardCone_{i}",
                    PixelSpriteFactory.CreateVisionCone(40, new Color(1f, 0.35f, 0.2f, 0.24f), 16f),
                    Vector3.zero,
                    3);
                coneObj.transform.SetParent(guardObj.transform, false);
                coneObj.transform.localPosition = Vector3.zero;

                StealthVisionSensor sensor = guardObj.AddComponent<StealthVisionSensor>();
                sensor.InitializeGuard(3.4f, _playerController.transform, IsPlayerExposedToSecurity, OnDetectedBySecurity, coneObj.transform);
            }
        }

        private static Vector3[] BuildRoomPatrolPath(RoomDefinition room, int seedOffset)
        {
            float padX = Mathf.Min(1.6f, room.Width * 0.26f);
            float padY = Mathf.Min(1.3f, room.Height * 0.26f);
            float xLeft = room.CenterX - padX;
            float xRight = room.CenterX + padX;
            float yBot = room.CenterY - padY;
            float yTop = room.CenterY + padY * 0.55f;

            return (seedOffset % 3) switch
            {
                0 => new[] { new Vector3(xLeft, yBot, 0f), new Vector3(xRight, yBot, 0f), new Vector3(xRight, yTop, 0f), new Vector3(xLeft, yTop, 0f) },
                1 => new[] { new Vector3(xRight, yTop, 0f), new Vector3(xLeft, yBot, 0f), new Vector3(xRight, yBot, 0f) },
                _ => new[] { new Vector3(xLeft, yTop, 0f), new Vector3(xRight, yTop, 0f), new Vector3(xLeft, yBot, 0f) }
            };
        }

        private bool IsPlayerExposedToSecurity()
        {
            return _activeSession != null && (_activeSession.CarriedLoot.Count > 0 || _minigameActive);
        }

        private void OnDetectedBySecurity(DetectionSource source)
        {
            if (_activeSession == null || _activeSession.IsExpelled)
            {
                return;
            }

            _minigameActive = false;
            _activeSession.RegisterDetection(source);
            FinishEventSession();
        }

        private void UpdateWaiterTasks()
        {
            for (int i = _activeTasks.Count - 1; i >= 0; i--)
            {
                ActiveTaskRuntime task = _activeTasks[i];
                task.RemainingSeconds -= Time.deltaTime;
                if (task.RemainingSeconds <= 0f)
                {
                    _activeSession.AbandonWaiterTask(task.Definition);
                    _eventBanner = $"Tarea abandonada: {task.Definition.Description}. Aumentó la sospecha.";
                    Destroy(task.MarkerObject);
                    _activeTasks.RemoveAt(i);

                    if (_activeSession.IsExpelled)
                    {
                        FinishEventSession();
                        return;
                    }
                }
            }

            RefreshEventHud();
        }

        private void UpdateEventPromptsAndInput()
        {
            Vector3 playerPos = _playerController.transform.position;
            string contextPrompt = "WASD/Flechas mover | E: tarea / mochila / hablar / salir | F: robar";

            LootWorldNode nearLoot = FindNearestLoot(playerPos, 1.35f);
            ActiveTaskRuntime nearTask = FindNearestTask(playerPos, 1.5f);
            NpcAgentController nearNpc = FindNearestDialogueNpc(playerPos, 1.6f);
            bool nearBackpack = Vector2.Distance(playerPos, _backpackPosition) <= 1.6f;
            bool nearExit = Vector2.Distance(playerPos, _exitPosition) <= 1.6f;

            if (nearLoot != null)
            {
                bool watched = IsWatchedByAnyNpc(nearLoot.GameObject.transform.position);
                contextPrompt = watched
                    ? $"[F] Robar {nearLoot.Instance.Definition.DisplayName} (NPC mirando: minijuego contrarreloj)"
                    : $"[F] Robar {nearLoot.Instance.Definition.DisplayName} en sigilo";
            }
            else if (nearTask != null)
            {
                contextPrompt = $"[E] Completar tarea: {nearTask.Definition.Description} ({nearTask.RemainingSeconds:0}s)";
            }
            else if (nearBackpack)
            {
                contextPrompt = $"[E] Guardar botín en mochila ({_selectedOffer.LevelDefinition.BackpackHideoutName})";
            }
            else if (nearNpc != null)
            {
                contextPrompt = $"[E] Hablar con {nearNpc.Dialogue.DisplayName} ({nearNpc.Dialogue.Role})";
            }
            else if (nearExit)
            {
                contextPrompt = "[E] Terminar turno y salir del evento";
            }

            _promptLabel.text = contextPrompt;

            Keyboard kb = Keyboard.current;
            if (kb == null)
            {
                return;
            }

            if (kb.fKey.wasPressedThisFrame && nearLoot != null)
            {
                BeginStealAttempt(nearLoot);
                return;
            }

            if (kb.eKey.wasPressedThisFrame)
            {
                if (nearTask != null)
                {
                    _activeSession.CompleteWaiterTask(nearTask.Definition);
                    _eventBanner = $"Tarea completada: {nearTask.Definition.Description}.";
                    Destroy(nearTask.MarkerObject);
                    _activeTasks.Remove(nearTask);
                }
                else if (nearBackpack)
                {
                    _activeSession.StashCarriedLootInBackpack(out string msg);
                    _eventBanner = msg;
                }
                else if (nearNpc != null)
                {
                    OpenNpcDialogue(nearNpc.Dialogue);
                }
                else if (nearExit)
                {
                    FinishEventSession();
                }
            }
        }

        private void BeginStealAttempt(LootWorldNode node)
        {
            if (!_activeSession.CanCarryMore)
            {
                _eventBanner = $"Bolsillos llenos ({_activeSession.CarriedLoot.Count}/{_activeSession.PocketCapacity}). Ve a la mochila.";
                return;
            }

            bool watched = IsWatchedByAnyNpc(node.GameObject.transform.position);
            if (!watched)
            {
                if (_activeSession.TryStealLoot(node.Instance.InstanceId, false, true, out string feedback))
                {
                    node.GameObject.SetActive(false);
                }

                _eventBanner = feedback;
                return;
            }

            // Start timed minigame because an NPC is watching
            _pendingStealNode = node;
            _minigameActive = true;
            _playerController.SetMovementLocked(true);
            int diff = node.Instance.Definition.MinigameDifficulty;
            _minigameTimer = Mathf.Max(2.8f, 6.2f - diff * 0.65f);

            _panelContainer.Clear();
            VisualElement card = CreateCard(new Color(0.14f, 0.08f, 0.10f, 0.94f));
            card.style.maxWidth = 420f;

            if (node.Instance.Definition.MinigameType == StealMinigameType.KeySequence)
            {
                _requiredKeys.Clear();
                _keyProgress = 0;
                Key[] choices = { Key.Q, Key.E, Key.R, Key.T, Key.Z, Key.X };
                int length = Mathf.Clamp(2 + diff, 3, 6);
                for (int i = 0; i < length; i++)
                {
                    _requiredKeys.Add(choices[Random.Range(0, choices.Length)]);
                }

                card.Add(CreateHeading("Robo frente a NPC — Secuencia de teclas"));
                card.Add(CreateBody($"Presiona en orden antes de que se acabe el tiempo: {FormatKeySequence()}"));
            }
            else
            {
                _precisionHitsRequired = Mathf.Clamp(1 + diff, 2, 5);
                _precisionHitsDone = 0;
                card.Add(CreateHeading("Robo frente a NPC — Precisión con el mouse"));
                card.Add(CreateBody($"Haz clic {_precisionHitsRequired} veces en el objetivo antes de que expire el tiempo."));
                _precisionButton = CreateButton($"¡Tomar {node.Instance.Definition.DisplayName}! ({_precisionHitsDone}/{_precisionHitsRequired})", OnPrecisionTargetClicked, new Color(0.75f, 0.50f, 0.18f));
                card.Add(_precisionButton);
            }

            _panelContainer.Add(card);
        }

        private void OnPrecisionTargetClicked()
        {
            if (!_minigameActive)
            {
                return;
            }

            _precisionHitsDone++;
            if (_precisionButton != null && _pendingStealNode != null)
            {
                _precisionButton.text = $"¡Tomar {_pendingStealNode.Instance.Definition.DisplayName}! ({_precisionHitsDone}/{_precisionHitsRequired})";
            }

            if (_precisionHitsDone >= _precisionHitsRequired)
            {
                CompleteMinigame(true);
            }
        }

        private void UpdateActiveMinigame()
        {
            _minigameTimer -= Time.deltaTime;
            string progressInfo = _pendingStealNode != null && _pendingStealNode.Instance.Definition.MinigameType == StealMinigameType.KeySequence
                ? $" | Teclas: {_keyProgress}/{_requiredKeys.Count}"
                : $" | Clics: {_precisionHitsDone}/{_precisionHitsRequired}";
            _promptLabel.text = $"Minijuego activo — Tiempo restante: {Mathf.Max(0f, _minigameTimer):0.0}s{progressInfo}";

            if (_minigameTimer <= 0f)
            {
                CompleteMinigame(false);
                return;
            }

            if (_pendingStealNode.Instance.Definition.MinigameType == StealMinigameType.KeySequence)
            {
                Keyboard kb = Keyboard.current;
                if (kb == null || _keyProgress >= _requiredKeys.Count)
                {
                    return;
                }

                Key expected = _requiredKeys[_keyProgress];
                if (kb[expected].wasPressedThisFrame)
                {
                    _keyProgress++;
                    if (_keyProgress >= _requiredKeys.Count)
                    {
                        CompleteMinigame(true);
                    }
                }
            }
        }

        private void CompleteMinigame(bool success)
        {
            _minigameActive = false;
            _playerController.SetMovementLocked(false);
            _panelContainer.Clear();

            LootWorldNode node = _pendingStealNode;
            _pendingStealNode = null;
            if (node == null)
            {
                return;
            }

            bool stole = _activeSession.TryStealLoot(node.Instance.InstanceId, true, success, out string feedback);
            if (stole)
            {
                node.GameObject.SetActive(false);
            }

            _eventBanner = feedback;
            if (_activeSession.IsExpelled)
            {
                FinishEventSession();
            }
        }

        private void OpenNpcDialogue(NpcDialogueDefinition dialogue)
        {
            _openDialogue = dialogue;
            _dialogueResponseText = dialogue.Greeting;
            _playerController.SetMovementLocked(true);
            RenderDialoguePanel();
        }

        private void RenderDialoguePanel()
        {
            _panelContainer.Clear();
            VisualElement card = CreateCard(new Color(0.08f, 0.10f, 0.15f, 0.94f));
            card.style.maxWidth = 480f;
            card.Add(CreateHeading($"{_openDialogue.DisplayName} — {_openDialogue.Role}"));
            card.Add(CreateBody(_dialogueResponseText));

            for (int i = 0; i < _openDialogue.Options.Count; i++)
            {
                NpcDialogueOption opt = _openDialogue.Options[i];
                string risk = opt.SuspicionDelta > 0 ? $" [Sospecha +{opt.SuspicionDelta}]" : string.Empty;
                card.Add(CreateButton($"{opt.PromptText}{risk}", () =>
                {
                    string reply = _activeSession.ApplyDialogueOption(opt);
                    _dialogueResponseText = reply;
                    if (_activeSession.IsExpelled)
                    {
                        CloseNpcDialogue();
                        FinishEventSession();
                    }
                    else
                    {
                        RenderDialoguePanel();
                    }
                }));
            }

            card.Add(CreateButton("Cerrar conversación", CloseNpcDialogue));
            _panelContainer.Add(card);
        }

        private void CloseNpcDialogue()
        {
            _openDialogue = null;
            _panelContainer.Clear();
            _playerController?.SetMovementLocked(false);
        }

        private void RefreshEventHud()
        {
            int pendingCount = 0;
            int activeCount = 0;
            for (int i = 0; i < _lootNodes.Count; i++)
            {
                SpawnedLootInstance loot = _lootNodes[i].Instance;
                if (!loot.IsAvailableToSteal)
                {
                    continue;
                }

                if (loot.IsAvailableAt(_activeSession.ElapsedSeconds))
                {
                    activeCount++;
                }
                else
                {
                    pendingCount++;
                }
            }

            string roomName = _currentPlayerRoom != null ? _currentPlayerRoom.DisplayName : _selectedOffer.LevelDefinition.Title;
            _hudTextLabel.text =
                $"{_activeSession.FormattedClockTime}  |  {roomName}  |  " +
                $"Tareas: {_activeSession.CompletedTasks}/{_selectedOffer.LevelDefinition.RequiredWaiterTasks}  |  " +
                $"Bolsillos: {_activeSession.CarriedLoot.Count}/{_activeSession.PocketCapacity}  |  " +
                $"Maleta (bodega): {_activeSession.StashedLoot.Count}/{_activeSession.BackpackCapacity}  |  " +
                $"Botines activos: {activeCount} (Próx.: {pendingCount})  |  {_eventBanner}";
        }

        private void FinishEventSession()
        {
            _lastOutcome = _activeSession.BuildOutcome();
            _progression.ApplyEventOutcome(_state, _selectedOffer, _lastOutcome);
            SaveCareer();
            CleanupEventWorld();
            _phase = GamePhase.EventSummary;
            RenderSummaryUI();
        }

        private void RenderSummaryUI()
        {
            _panelContainer.Clear();
            VisualElement card = CreateCard(new Color(0.09f, 0.10f, 0.13f, 0.94f));
            card.style.maxWidth = 520f;

            card.Add(CreateHeading(_lastOutcome.WasCaught ? "Expulsado del evento" : "Resumen del turno"));
            if (_lastOutcome.WasCaught)
            {
                card.Add(CreateBody(_lastOutcome.ExpulsionReason));
                card.Add(CreateBody("Perdiste el pago pendiente y lo que llevabas en los bolsillos."));
            }
            else if (_lastOutcome.WasCleanShift)
            {
                card.Add(CreateBody("Turno cubierto en limpio. Tu sospecha bajó significativamente."));
            }

            card.Add(CreateBody($"Tareas completadas: {_lastOutcome.CompletedTasks} | Abandonadas: {_lastOutcome.AbandonedTasks}"));
            card.Add(CreateBody($"Botín guardado en mochila: {_lastOutcome.StashedLoot.Count} objeto(s)"));
            card.Add(CreateBody($"Pago base: ${_lastOutcome.EarnedPay:N0} | Propinas: ${_lastOutcome.TipsEarned:N0}"));
            card.Add(CreateBody($"Cambio Reputación: {_lastOutcome.ReputationDelta:+0;-0;0} | Cambio Sospecha: {_lastOutcome.SuspicionDelta:+0;-0;0}"));

            card.Add(CreateButton("Regresar al apartamento", () =>
            {
                RefreshNightlyOffers();
                EnterHomeNight();
            }, new Color(0.24f, 0.44f, 0.34f)));

            _panelContainer.Add(card);
        }

        private void EnterEndingScreen()
        {
            _phase = GamePhase.EndingEscaped;
            _isLaptopOpen = false;
            ClearModalOverlay();
            apartmentView?.SetMovementEnabled(false);
            CleanupEventWorld();
            _panelContainer.Clear();

            VisualElement card = CreateCard(new Color(0.05f, 0.06f, 0.09f, 0.96f));
            card.style.maxWidth = 580f;
            card.Add(CreateHeading("Salida de Bogotá — Final"));
            card.Add(CreateBody("Con el dinero acumulado, los documentos falsos en la maleta y el golpe de la posesión presidencial atrás, logras abordar un vuelo hacia otro país."));
            card.Add(CreateBody("Tienes dinero suficiente para no volver a servir una mesa en tu vida. Al cerrar la puerta del nuevo apartamento, entiendes el precio real: no tienes familia ni amigos, vives escondido bajo otro nombre y no hay nadie con quien construir un futuro."));
            card.Add(CreateButton("Reiniciar partida", () =>
            {
                _saveRepository.DeleteSave();
                _state = CareerState.CreateNew();
                RefreshNightlyOffers();
                EnterHomeNight();
            }));

            _panelContainer.Add(card);
        }

        private LootWorldNode FindNearestLoot(Vector3 position, float maxDistance)
        {
            float best = maxDistance * maxDistance;
            LootWorldNode result = null;
            for (int i = 0; i < _lootNodes.Count; i++)
            {
                LootWorldNode node = _lootNodes[i];
                if (!node.Instance.IsAvailableAt(_activeSession.ElapsedSeconds) || !node.GameObject.activeSelf)
                {
                    continue;
                }

                float sqr = (node.GameObject.transform.position - position).sqrMagnitude;
                if (sqr <= best)
                {
                    best = sqr;
                    result = node;
                }
            }

            return result;
        }

        private ActiveTaskRuntime FindNearestTask(Vector3 position, float maxDistance)
        {
            float best = maxDistance * maxDistance;
            ActiveTaskRuntime result = null;
            for (int i = 0; i < _activeTasks.Count; i++)
            {
                float sqr = (_activeTasks[i].TargetPosition - position).sqrMagnitude;
                if (sqr <= best)
                {
                    best = sqr;
                    result = _activeTasks[i];
                }
            }

            return result;
        }

        private NpcAgentController FindNearestDialogueNpc(Vector3 position, float maxDistance)
        {
            float best = maxDistance * maxDistance;
            NpcAgentController result = null;
            for (int i = 0; i < _npcAgents.Count; i++)
            {
                if (_npcAgents[i] == null || _npcAgents[i].Dialogue == null)
                {
                    continue;
                }

                float sqr = (_npcAgents[i].transform.position - position).sqrMagnitude;
                if (sqr <= best)
                {
                    best = sqr;
                    result = _npcAgents[i];
                }
            }

            return result;
        }

        private bool IsWatchedByAnyNpc(Vector3 targetPos)
        {
            for (int i = 0; i < _npcAgents.Count; i++)
            {
                if (_npcAgents[i] != null && _npcAgents[i].IsWatchingPosition(targetPos))
                {
                    return true;
                }
            }

            return false;
        }

        private string FormatKeySequence()
        {
            StringBuilder sb = new StringBuilder();
            for (int i = 0; i < _requiredKeys.Count; i++)
            {
                if (i > 0)
                {
                    sb.Append(" → ");
                }

                sb.Append(_requiredKeys[i].ToString());
            }

            return sb.ToString();
        }

        private GameObject CreateWorldSprite(string objName, Sprite sprite, Vector3 pos, int sortOrder)
        {
            GameObject go = new GameObject(objName);
            go.transform.SetParent(_eventWorldRoot.transform, false);
            go.transform.position = pos;
            SpriteRenderer sr = go.AddComponent<SpriteRenderer>();
            sr.sprite = sprite;
            sr.sortingOrder = sortOrder;
            return go;
        }

        private void CleanupEventWorld()
        {
            _lootNodes.Clear();
            _npcAgents.Clear();
            _activeTasks.Clear();
            _playerController = null;
            _activeFloorplan = null;
            _activeVenue = null;
            _currentPlayerRoom = null;

            if (_eventWorldRoot != null)
            {
                Destroy(_eventWorldRoot);
                _eventWorldRoot = null;
            }
        }

        private static VisualElement CreateCard(Color bg)
        {
            VisualElement card = new VisualElement();
            card.style.backgroundColor = bg;
            card.style.paddingLeft = 16f;
            card.style.paddingRight = 16f;
            card.style.paddingTop = 14f;
            card.style.paddingBottom = 14f;
            card.style.borderTopLeftRadius = 8f;
            card.style.borderTopRightRadius = 8f;
            card.style.borderBottomLeftRadius = 8f;
            card.style.borderBottomRightRadius = 8f;
            return card;
        }

        private static Label CreateHeading(string text)
        {
            Label label = new Label(text);
            label.style.fontSize = 18;
            label.style.unityFontStyleAndWeight = FontStyle.Bold;
            label.style.color = new Color(0.97f, 0.94f, 0.86f);
            label.style.marginBottom = 6f;
            return label;
        }

        private static Label CreateSubheading(string text)
        {
            Label label = new Label(text);
            label.style.fontSize = 14;
            label.style.unityFontStyleAndWeight = FontStyle.Bold;
            label.style.color = new Color(0.88f, 0.78f, 0.46f);
            label.style.marginTop = 10f;
            label.style.marginBottom = 4f;
            return label;
        }

        private static Label CreateBody(string text)
        {
            Label label = new Label(text);
            label.style.fontSize = 12;
            label.style.whiteSpace = WhiteSpace.Normal;
            label.style.color = new Color(0.86f, 0.88f, 0.90f);
            label.style.marginBottom = 4f;
            return label;
        }

        private static Button CreateButton(string text, System.Action onClick, Color? bgColor = null)
        {
            Button button = new Button(onClick) { text = text };
            button.style.marginTop = 4f;
            button.style.paddingTop = 6f;
            button.style.paddingBottom = 6f;
            button.style.paddingLeft = 10f;
            button.style.paddingRight = 10f;
            button.style.backgroundColor = bgColor ?? new Color(0.20f, 0.24f, 0.30f);
            button.style.color = Color.white;
            button.style.borderTopLeftRadius = 4f;
            button.style.borderTopRightRadius = 4f;
            button.style.borderBottomLeftRadius = 4f;
            button.style.borderBottomRightRadius = 4f;
            return button;
        }
    }
}
