using System.Collections.Generic;
using ElServicio.Data;
using ElServicio.Domain;
using UnityEngine;
using UnityEngine.InputSystem;

namespace ElServicio.Presentation
{
    public sealed class ApartmentIsometricView : MonoBehaviour
    {
        [SerializeField] private Grid isometricGrid;
        [SerializeField] private float waiterMoveSpeed = 2.8f;

        private readonly List<GameObject> _spawnedObjects = new List<GameObject>();
        private readonly List<Rect> _blockedCellRects = new List<Rect>();

        private Transform _waiterTransform;
        private SpriteRenderer _waiterRenderer;
        private Sprite _waiterIdleSprite;
        private Sprite _waiterWalkSprite;
        private Vector2 _waiterCellPos;
        private float _walkAnimTimer;
        private int _walkFrame;

        private Vector2 _laptopCell;
        private Vector2 _bunkBedCell;
        private Vector2 _kitchenCell;

        private float _minCellX;
        private float _maxCellX;
        private float _minCellY;
        private float _maxCellY;
        private bool _movementEnabled;

        public void SetMovementEnabled(bool enabled)
        {
            _movementEnabled = enabled;
            if (!enabled && _waiterRenderer != null && _waiterIdleSprite != null)
            {
                _waiterRenderer.sprite = _waiterIdleSprite;
            }
        }

        public ApartmentInteractableType GetNearbyInteractable(float maxDistance = 1.65f)
        {
            float distLaptop = Vector2.Distance(_waiterCellPos, _laptopCell);
            float distBed = Vector2.Distance(_waiterCellPos, _bunkBedCell);
            float distKitchen = Vector2.Distance(_waiterCellPos, _kitchenCell);

            float best = maxDistance;
            ApartmentInteractableType result = ApartmentInteractableType.None;

            if (distLaptop <= best)
            {
                best = distLaptop;
                result = ApartmentInteractableType.Laptop;
            }

            if (distBed <= best)
            {
                best = distBed;
                result = ApartmentInteractableType.BunkBed;
            }

            if (distKitchen <= best)
            {
                result = ApartmentInteractableType.Kitchen;
            }

            return result;
        }

        private void Update()
        {
            if (!_movementEnabled || _waiterTransform == null || isometricGrid == null)
            {
                return;
            }

            Keyboard keyboard = Keyboard.current;
            if (keyboard == null)
            {
                return;
            }

            float moveX = 0f;
            float moveY = 0f;

            if (keyboard.aKey.isPressed || keyboard.leftArrowKey.isPressed)
            {
                moveX -= 1f;
            }

            if (keyboard.dKey.isPressed || keyboard.rightArrowKey.isPressed)
            {
                moveX += 1f;
            }

            if (keyboard.sKey.isPressed || keyboard.downArrowKey.isPressed)
            {
                moveY -= 1f;
            }

            if (keyboard.wKey.isPressed || keyboard.upArrowKey.isPressed)
            {
                moveY += 1f;
            }

            if (Mathf.Approximately(moveX, 0f) && Mathf.Approximately(moveY, 0f))
            {
                if (_waiterRenderer != null && _waiterIdleSprite != null)
                {
                    _waiterRenderer.sprite = _waiterIdleSprite;
                }

                return;
            }

            if (_waiterRenderer != null && Mathf.Abs(moveX) > 0.01f)
            {
                _waiterRenderer.flipX = moveX < 0f;
            }

            Vector2 cellDelta = new Vector2(moveX + moveY * 1.4f, -moveX + moveY * 1.4f).normalized;
            Vector2 delta = cellDelta * (waiterMoveSpeed * Time.deltaTime);

            Vector2 tryX = new Vector2(
                Mathf.Clamp(_waiterCellPos.x + delta.x, _minCellX, _maxCellX),
                _waiterCellPos.y);
            if (!IsBlocked(tryX))
            {
                _waiterCellPos = tryX;
            }

            Vector2 tryY = new Vector2(
                _waiterCellPos.x,
                Mathf.Clamp(_waiterCellPos.y + delta.y, _minCellY, _maxCellY));
            if (!IsBlocked(tryY))
            {
                _waiterCellPos = tryY;
            }

            _walkAnimTimer += Time.deltaTime;
            if (_walkAnimTimer >= 0.16f)
            {
                _walkAnimTimer = 0f;
                _walkFrame = 1 - _walkFrame;
                if (_waiterRenderer != null)
                {
                    _waiterRenderer.sprite = _walkFrame == 0 ? _waiterIdleSprite : _waiterWalkSprite;
                }
            }

            ApplyWaiterPosition();
        }

        private bool IsBlocked(Vector2 cellPos)
        {
            for (int i = 0; i < _blockedCellRects.Count; i++)
            {
                if (_blockedCellRects[i].Contains(cellPos))
                {
                    return true;
                }
            }

            return false;
        }

        private void ApplyWaiterPosition()
        {
            if (_waiterTransform == null || isometricGrid == null)
            {
                return;
            }

            _waiterTransform.position = CellToWorldFloat(_waiterCellPos.x, _waiterCellPos.y, 0.05f);
            if (_waiterRenderer != null)
            {
                _waiterRenderer.sortingOrder = DepthOrder(_waiterCellPos.x, _waiterCellPos.y, 12);
            }
        }

        public void EnsureGrid()
        {
            if (isometricGrid == null)
            {
                isometricGrid = GetComponent<Grid>();
            }

            if (isometricGrid == null)
            {
                isometricGrid = gameObject.AddComponent<Grid>();
            }

            isometricGrid.cellSize = new Vector3(1f, 0.5f, 1f);
            isometricGrid.cellLayout = GridLayout.CellLayout.IsometricZAsY;
        }

        public void RenderApartment(CareerState state)
        {
            EnsureGrid();
            ClearSpawned();
            _blockedCellRects.Clear();

            ApartmentDefinition apt = BogotaGameCatalog.GetApartment(state.CurrentApartment);
            int width = apt.GridWidth;
            int height = apt.GridHeight;

            int minX = -width / 2;
            int maxX = minX + width - 1;
            int minY = -height / 2;
            int maxY = minY + height - 1;

            _minCellX = minX + 0.15f;
            _maxCellX = maxX - 0.15f;
            _minCellY = minY + 0.15f;
            _maxCellY = maxY - 0.15f;

            Sprite floorA = HighResPixelArtFactory.CreateDetailedIsoFloorTile(state.CurrentApartment, false);
            Sprite floorB = HighResPixelArtFactory.CreateDetailedIsoFloorTile(state.CurrentApartment, true);
            Sprite wallLeft = HighResPixelArtFactory.CreateIsoWallSegment(state.CurrentApartment, false, false);
            Sprite wallLeftWindow = HighResPixelArtFactory.CreateIsoWallSegment(state.CurrentApartment, false, true);
            Sprite wallRight = HighResPixelArtFactory.CreateIsoWallSegment(state.CurrentApartment, true, false);

            // Floor tiles
            for (int x = minX; x <= maxX; x++)
            {
                for (int y = minY; y <= maxY; y++)
                {
                    GameObject tile = new GameObject($"Floor_{x}_{y}");
                    tile.transform.SetParent(transform, false);
                    tile.transform.position = CellToWorldFloat(x, y, 0f);
                    SpriteRenderer sr = tile.AddComponent<SpriteRenderer>();
                    sr.sprite = ((x + y) & 1) == 0 ? floorA : floorB;
                    sr.sortingOrder = -200 - (x + y);
                    _spawnedObjects.Add(tile);
                }
            }

            // Back-left wall (along maxY, running along x)
            int windowX = minX + width / 2;
            for (int x = minX; x <= maxX; x++)
            {
                bool hasWindow = x == windowX || (apt.Tier >= ApartmentTier.LoftUsaquen && x == windowX + 1);
                Vector3 pos = CellToWorldFloat(x, maxY + 0.55f, 0f);
                SpawnWorldProp(hasWindow ? wallLeftWindow : wallLeft, pos, -120 - x, $"WallNW_{x}");
            }

            // Back-right wall (along maxX, running along y)
            for (int y = minY; y <= maxY; y++)
            {
                Vector3 pos = CellToWorldFloat(maxX + 0.55f, y, 0f);
                SpawnWorldProp(wallRight, pos, -120 - y, $"WallNE_{y}");
            }

            // Optional modern rug on center floor
            if (state.OwnsUpgrade("upg_rug_modern"))
            {
                Sprite rug = HighResPixelArtFactory.CreateModernRugSprite();
                SpawnWorldProp(rug, CellToWorldFloat(0f, -0.25f, 0f), -160, "Prop_ModernRug");
            }

            // Optional Bogota night poster on back-right wall
            if (state.OwnsUpgrade("upg_wall_poster"))
            {
                Sprite poster = HighResPixelArtFactory.CreateBogotaPosterSprite();
                Vector3 posterPos = CellToWorldFloat(maxX + 0.35f, minY + 1.1f, 0.72f);
                SpawnWorldProp(poster, posterPos, -90, "Prop_BogotaPoster");
            }

            // 1. Bunk bed (camarote) in back-left zone
            _bunkBedCell = new Vector2(minX + 0.9f, maxY - 0.65f);
            SpawnWorldProp(
                HighResPixelArtFactory.CreateBunkBedSprite(),
                CellToWorldFloat(_bunkBedCell.x, _bunkBedCell.y, 0f),
                DepthOrder(_bunkBedCell.x, _bunkBedCell.y, 0),
                "Prop_BunkBed");
            _blockedCellRects.Add(new Rect(_bunkBedCell.x - 0.72f, _bunkBedCell.y - 0.62f, 1.44f, 1.24f));

            // 2. Integrated kitchen (cocina en la misma habitación) along back-right wall
            _kitchenCell = new Vector2(maxX - 0.65f, maxY - 1.55f);
            SpawnWorldProp(
                HighResPixelArtFactory.CreateKitchenetteSprite(),
                CellToWorldFloat(_kitchenCell.x, _kitchenCell.y, 0f),
                DepthOrder(_kitchenCell.x, _kitchenCell.y, 0),
                "Prop_Kitchenette");
            _blockedCellRects.Add(new Rect(_kitchenCell.x - 0.68f, _kitchenCell.y - 0.95f, 1.36f, 1.85f));

            // 3. Modern desk with glowing laptop (interactable hub)
            _laptopCell = new Vector2(maxX - 0.85f, minY + 1.25f);
            SpawnWorldProp(
                HighResPixelArtFactory.CreateLaptopDeskSprite(),
                CellToWorldFloat(_laptopCell.x, _laptopCell.y, 0f),
                DepthOrder(_laptopCell.x, _laptopCell.y, 0),
                "Prop_LaptopDesk");
            _blockedCellRects.Add(new Rect(_laptopCell.x - 0.62f, _laptopCell.y - 0.52f, 1.24f, 1.04f));

            // Optional home props
            if (state.OwnsUpgrade("upg_plant_corner"))
            {
                Vector2 plantCell = new Vector2(maxX - 0.5f, maxY - 0.35f);
                SpawnWorldProp(
                    HighResPixelArtFactory.CreateIndoorPlantSprite(),
                    CellToWorldFloat(plantCell.x, plantCell.y, 0f),
                    DepthOrder(plantCell.x, plantCell.y, 2),
                    "Prop_Plant");
            }

            if (state.OwnsUpgrade("upg_desk_lamp"))
            {
                Vector2 lampCell = new Vector2(maxX - 1.8f, minY + 0.55f);
                SpawnWorldProp(
                    HighResPixelArtFactory.CreateWarmLampSprite(),
                    CellToWorldFloat(lampCell.x, lampCell.y, 0f),
                    DepthOrder(lampCell.x, lampCell.y, 2),
                    "Prop_WarmLamp");
            }

            if (state.OwnsUpgrade("upg_safe_box"))
            {
                Vector2 safeCell = new Vector2(minX + 0.75f, minY + 0.8f);
                SpawnWorldProp(
                    HighResPixelArtFactory.CreateSafeBoxSprite(),
                    CellToWorldFloat(safeCell.x, safeCell.y, 0f),
                    DepthOrder(safeCell.x, safeCell.y, 2),
                    "Prop_SafeBox");
                _blockedCellRects.Add(new Rect(safeCell.x - 0.42f, safeCell.y - 0.42f, 0.84f, 0.84f));
            }

            // Protagonist: young man in dark clothing, standing in spacious center
            _waiterIdleSprite = HighResPixelArtFactory.CreateYoungManDarkSprite(0);
            _waiterWalkSprite = HighResPixelArtFactory.CreateYoungManDarkSprite(1);

            GameObject waiterObj = new GameObject("Player_YoungManDark");
            waiterObj.transform.SetParent(transform, false);
            _waiterRenderer = waiterObj.AddComponent<SpriteRenderer>();
            _waiterRenderer.sprite = _waiterIdleSprite;
            _waiterTransform = waiterObj.transform;
            _spawnedObjects.Add(waiterObj);

            if (_waiterCellPos == Vector2.zero || IsBlocked(_waiterCellPos))
            {
                _waiterCellPos = new Vector2(-0.1f, -0.35f);
            }

            ApplyWaiterPosition();
        }

        public void SetVisible(bool visible)
        {
            gameObject.SetActive(visible);
        }

        private Vector3 CellToWorldFloat(float cellX, float cellY, float cellZ)
        {
            return isometricGrid.LocalToWorld(isometricGrid.CellToLocalInterpolated(new Vector3(cellX, cellY, cellZ)));
        }

        private static int DepthOrder(float cellX, float cellY, int bias)
        {
            return Mathf.RoundToInt(40f - (cellX + cellY) * 8f) + bias;
        }

        private GameObject SpawnWorldProp(Sprite sprite, Vector3 worldPos, int sortOrder, string propName)
        {
            GameObject obj = new GameObject(propName);
            obj.transform.SetParent(transform, false);
            obj.transform.position = worldPos;
            SpriteRenderer sr = obj.AddComponent<SpriteRenderer>();
            sr.sprite = sprite;
            sr.sortingOrder = sortOrder;
            _spawnedObjects.Add(obj);
            return obj;
        }

        private void ClearSpawned()
        {
            _waiterTransform = null;
            _waiterRenderer = null;

            for (int i = 0; i < _spawnedObjects.Count; i++)
            {
                if (_spawnedObjects[i] != null)
                {
                    if (Application.isPlaying)
                    {
                        Destroy(_spawnedObjects[i]);
                    }
                    else
                    {
                        DestroyImmediate(_spawnedObjects[i]);
                    }
                }
            }

            _spawnedObjects.Clear();
        }
    }
}
