using System;
using System.Collections.Generic;
using ElServicio.Data;
using ElServicio.Domain;
using UnityEngine;
using UnityEngine.UIElements;

namespace ElServicio.Presentation
{
    public sealed class StartMenuUI
    {
        private static readonly Color IvoryText = new Color(0.97f, 0.95f, 0.91f, 1f);
        private static readonly Color GoldAccent = new Color(0.91f, 0.72f, 0.29f, 1f);
        private static readonly Color SlateBg = new Color(0.08f, 0.10f, 0.15f, 0.88f);
        private static readonly Color SlateHover = new Color(0.13f, 0.17f, 0.24f, 0.95f);
        private static readonly Color PrimaryBg = new Color(0.56f, 0.40f, 0.13f, 0.95f);
        private static readonly Color PrimaryHover = new Color(0.68f, 0.49f, 0.17f, 0.98f);
        private static readonly Color BorderSubtle = new Color(0.45f, 0.50f, 0.62f, 0.35f);
        private static readonly Color MutedText = new Color(0.66f, 0.71f, 0.80f, 1f);

        private Texture2D _backgroundTexture;
        private Texture2D _scrimTexture;
        private Texture2D _clockEmblemTexture;

        private bool _showingSettings;
        private bool _showingNewGameConfirm;
        private GameSettingsData _workingSettings;

        private SavedGameSummary _cachedSummary;
        private Action _onConfirmNewGame;
        private Action _onLoadGame;
        private Action<GameSettingsData> _onSettingsChanged;
        private Action<GameSettingsData> _onSaveSettings;
        private VisualElement _rootHost;

        public bool IsOverlayOpen => _showingSettings || _showingNewGameConfirm;

        public VisualElement Build(
            SavedGameSummary savedSummary,
            GameSettingsData currentSettings,
            Action onConfirmNewGame,
            Action onLoadGame,
            Action<GameSettingsData> onSettingsChanged,
            Action<GameSettingsData> onSaveSettings)
        {
            _cachedSummary = savedSummary;
            _onConfirmNewGame = onConfirmNewGame;
            _onLoadGame = onLoadGame;
            _onSettingsChanged = onSettingsChanged;
            _onSaveSettings = onSaveSettings;
            _workingSettings = (currentSettings ?? GameSettingsData.CreateDefault()).Clone();
            _showingSettings = false;
            _showingNewGameConfirm = false;

            EnsureTextures();

            _rootHost = new VisualElement();
            _rootHost.style.position = Position.Absolute;
            _rootHost.style.left = 0;
            _rootHost.style.right = 0;
            _rootHost.style.top = 0;
            _rootHost.style.bottom = 0;
            _rootHost.style.overflow = Overflow.Hidden;

            RebuildView();
            return _rootHost;
        }

        public bool HandleCancelInput()
        {
            if (_showingNewGameConfirm)
            {
                _showingNewGameConfirm = false;
                RebuildView();
                return true;
            }

            if (_showingSettings)
            {
                _onSaveSettings?.Invoke(_workingSettings.Clone());
                _showingSettings = false;
                RebuildView();
                return true;
            }

            return false;
        }

        public void ReleaseTextures()
        {
            if (_scrimTexture != null)
            {
                UnityEngine.Object.Destroy(_scrimTexture);
                _scrimTexture = null;
            }

            if (_clockEmblemTexture != null)
            {
                UnityEngine.Object.Destroy(_clockEmblemTexture);
                _clockEmblemTexture = null;
            }
        }

        private void RebuildView()
        {
            if (_rootHost == null)
            {
                return;
            }

            _rootHost.Clear();

            // Layer 1: Full-bleed key art background
            VisualElement bgLayer = new VisualElement();
            bgLayer.style.position = Position.Absolute;
            bgLayer.style.left = 0;
            bgLayer.style.right = 0;
            bgLayer.style.top = 0;
            bgLayer.style.bottom = 0;
            bgLayer.style.backgroundImage = new StyleBackground(_backgroundTexture);
            bgLayer.style.backgroundSize = new BackgroundSize(BackgroundSizeType.Cover);
            bgLayer.style.backgroundPositionX = new BackgroundPosition(BackgroundPositionKeyword.Center);
            bgLayer.style.backgroundPositionY = new BackgroundPosition(BackgroundPositionKeyword.Center);
            _rootHost.Add(bgLayer);

            // Layer 2: Horizontal dark gradient scrim (left opaque -> right transparent)
            VisualElement scrimLayer = new VisualElement();
            scrimLayer.style.position = Position.Absolute;
            scrimLayer.style.left = 0;
            scrimLayer.style.right = 0;
            scrimLayer.style.top = 0;
            scrimLayer.style.bottom = 0;
            scrimLayer.style.backgroundImage = new StyleBackground(_scrimTexture);
            scrimLayer.style.backgroundSize = new BackgroundSize(BackgroundSizeType.Cover);
            _rootHost.Add(scrimLayer);

            // Layer 3: Left-aligned logo and 3 primary actions
            VisualElement contentLayer = new VisualElement();
            contentLayer.style.position = Position.Absolute;
            contentLayer.style.left = 0;
            contentLayer.style.right = 0;
            contentLayer.style.top = 0;
            contentLayer.style.bottom = 0;
            contentLayer.style.justifyContent = Justify.Center;
            contentLayer.style.alignItems = Align.FlexStart;

            VisualElement leftColumn = new VisualElement();
            leftColumn.style.width = 440f;
            leftColumn.style.marginLeft = 64f;
            leftColumn.style.flexDirection = FlexDirection.Column;

            leftColumn.Add(BuildTitleBlock());
            leftColumn.Add(BuildButtonsBlock());
            contentLayer.Add(leftColumn);
            _rootHost.Add(contentLayer);

            if (_showingSettings)
            {
                _rootHost.Add(BuildSettingsOverlay());
            }
            else if (_showingNewGameConfirm)
            {
                _rootHost.Add(BuildNewGameConfirmOverlay());
            }
        }

        private VisualElement BuildTitleBlock()
        {
            VisualElement titleWrapper = new VisualElement();
            titleWrapper.style.marginBottom = 36f;

            VisualElement brandRow = new VisualElement();
            brandRow.style.flexDirection = FlexDirection.Row;
            brandRow.style.alignItems = Align.Center;

            VisualElement emblem = new VisualElement();
            emblem.style.width = 58f;
            emblem.style.height = 58f;
            emblem.style.marginRight = 14f;
            emblem.style.backgroundImage = new StyleBackground(_clockEmblemTexture);
            emblem.style.backgroundSize = new BackgroundSize(BackgroundSizeType.Contain);
            brandRow.Add(emblem);

            VisualElement wordmarkContainer = new VisualElement();
            wordmarkContainer.style.position = Position.Relative;

            // Offset drop shadow for graphic depth
            VisualElement shadowRow = new VisualElement();
            shadowRow.style.position = Position.Absolute;
            shadowRow.style.left = 4f;
            shadowRow.style.top = 4f;
            shadowRow.style.flexDirection = FlexDirection.Row;
            shadowRow.pickingMode = PickingMode.Ignore;
            shadowRow.Add(CreateWordmarkLabel("Tic", new Color(0.02f, 0.03f, 0.05f, 0.88f)));
            shadowRow.Add(CreateWordmarkLabel("Tac", new Color(0.02f, 0.03f, 0.05f, 0.88f)));
            wordmarkContainer.Add(shadowRow);

            VisualElement foregroundRow = new VisualElement();
            foregroundRow.style.flexDirection = FlexDirection.Row;
            foregroundRow.Add(CreateWordmarkLabel("Tic", IvoryText));
            foregroundRow.Add(CreateWordmarkLabel("Tac", GoldAccent));
            wordmarkContainer.Add(foregroundRow);

            brandRow.Add(wordmarkContainer);
            titleWrapper.Add(brandRow);

            // Crisp golden accent bar
            VisualElement accentBar = new VisualElement();
            accentBar.style.width = 210f;
            accentBar.style.height = 3f;
            accentBar.style.marginTop = 10f;
            accentBar.style.backgroundColor = GoldAccent;
            accentBar.style.borderTopLeftRadius = 2f;
            accentBar.style.borderTopRightRadius = 2f;
            accentBar.style.borderBottomLeftRadius = 2f;
            accentBar.style.borderBottomRightRadius = 2f;
            titleWrapper.Add(accentBar);

            return titleWrapper;
        }

        private VisualElement BuildButtonsBlock()
        {
            VisualElement container = new VisualElement();
            container.style.flexDirection = FlexDirection.Column;
            container.style.width = 360f;

            Button newGameBtn = CreateMenuButton(
                "Nueva Partida",
                null,
                true,
                true,
                () =>
                {
                    if (_cachedSummary != null)
                    {
                        _showingNewGameConfirm = true;
                        RebuildView();
                    }
                    else
                    {
                        _onConfirmNewGame?.Invoke();
                    }
                });
            container.Add(newGameBtn);

            bool hasSave = _cachedSummary != null;
            string loadBadge = hasSave
                ? $"Noche {_cachedSummary.NightNumber} · ${_cachedSummary.Money:N0}"
                : "Sin datos";
            Button loadGameBtn = CreateMenuButton(
                "Cargar Partida",
                loadBadge,
                false,
                hasSave,
                () => _onLoadGame?.Invoke());
            container.Add(loadGameBtn);

            Button settingsBtn = CreateMenuButton(
                "Configuraciones",
                null,
                false,
                true,
                () =>
                {
                    _showingSettings = true;
                    RebuildView();
                });
            container.Add(settingsBtn);

            return container;
        }

        private Button CreateMenuButton(
            string labelText,
            string badgeText,
            bool isPrimary,
            bool enabled,
            Action onClick)
        {
            Button btn = new Button(enabled ? onClick : null);
            btn.text = string.Empty;
            btn.SetEnabled(enabled);
            btn.style.height = 54f;
            btn.style.marginBottom = 14f;
            btn.style.paddingLeft = 20f;
            btn.style.paddingRight = 18f;
            btn.style.flexDirection = FlexDirection.Row;
            btn.style.alignItems = Align.Center;
            btn.style.justifyContent = Justify.SpaceBetween;
            btn.style.borderTopLeftRadius = 6f;
            btn.style.borderTopRightRadius = 6f;
            btn.style.borderBottomLeftRadius = 6f;
            btn.style.borderBottomRightRadius = 6f;

            Color normalBg = !enabled
                ? new Color(0.07f, 0.08f, 0.11f, 0.55f)
                : isPrimary ? PrimaryBg : SlateBg;
            Color hoverBg = isPrimary ? PrimaryHover : SlateHover;
            Color normalLeftBorder = !enabled
                ? new Color(0.30f, 0.34f, 0.42f, 0.25f)
                : isPrimary ? GoldAccent : new Color(0.50f, 0.56f, 0.68f, 0.45f);

            btn.style.backgroundColor = normalBg;
            btn.style.borderTopWidth = 1f;
            btn.style.borderRightWidth = 1f;
            btn.style.borderBottomWidth = 1f;
            btn.style.borderLeftWidth = 4f;
            btn.style.borderTopColor = BorderSubtle;
            btn.style.borderRightColor = BorderSubtle;
            btn.style.borderBottomColor = BorderSubtle;
            btn.style.borderLeftColor = normalLeftBorder;

            Label titleLabel = new Label(labelText);
            titleLabel.style.fontSize = 18;
            titleLabel.style.unityFontStyleAndWeight = FontStyle.Bold;
            titleLabel.style.color = enabled ? IvoryText : new Color(0.58f, 0.62f, 0.70f, 0.65f);
            titleLabel.pickingMode = PickingMode.Ignore;
            btn.Add(titleLabel);

            if (!string.IsNullOrEmpty(badgeText))
            {
                Label badge = new Label(badgeText);
                badge.style.fontSize = 12;
                badge.style.color = enabled ? GoldAccent : new Color(0.52f, 0.56f, 0.64f, 0.65f);
                badge.pickingMode = PickingMode.Ignore;
                btn.Add(badge);
            }

            if (enabled)
            {
                btn.RegisterCallback<PointerEnterEvent>(_ =>
                {
                    btn.style.backgroundColor = hoverBg;
                    btn.style.borderLeftColor = GoldAccent;
                    btn.style.borderTopColor = new Color(0.91f, 0.72f, 0.29f, 0.45f);
                    btn.style.borderRightColor = new Color(0.91f, 0.72f, 0.29f, 0.45f);
                    btn.style.borderBottomColor = new Color(0.91f, 0.72f, 0.29f, 0.45f);
                });
                btn.RegisterCallback<PointerLeaveEvent>(_ =>
                {
                    btn.style.backgroundColor = normalBg;
                    btn.style.borderLeftColor = normalLeftBorder;
                    btn.style.borderTopColor = BorderSubtle;
                    btn.style.borderRightColor = BorderSubtle;
                    btn.style.borderBottomColor = BorderSubtle;
                });
            }

            return btn;
        }

        private VisualElement BuildNewGameConfirmOverlay()
        {
            VisualElement backdrop = MakeModalBackdrop();
            VisualElement card = MakeModalCard(420f);

            Label title = MakeLabel("¿Iniciar nueva partida?", 20, IvoryText, true);
            title.style.marginBottom = 10f;
            card.Add(title);

            Label msg = MakeLabel("Se borrará la partida guardada actual.", 14, MutedText, false);
            msg.style.marginBottom = 22f;
            card.Add(msg);

            VisualElement actions = new VisualElement();
            actions.style.flexDirection = FlexDirection.Row;
            actions.style.justifyContent = Justify.FlexEnd;

            Button cancelBtn = MakeSmallActionButton("Cancelar", SlateHover, IvoryText, () =>
            {
                _showingNewGameConfirm = false;
                RebuildView();
            });
            cancelBtn.style.marginRight = 10f;

            Button confirmBtn = MakeSmallActionButton("Borrar y empezar", new Color(0.62f, 0.22f, 0.18f, 1f), IvoryText, () =>
            {
                _showingNewGameConfirm = false;
                _onConfirmNewGame?.Invoke();
            });

            actions.Add(cancelBtn);
            actions.Add(confirmBtn);
            card.Add(actions);

            backdrop.Add(card);
            return backdrop;
        }

        private VisualElement BuildSettingsOverlay()
        {
            VisualElement backdrop = MakeModalBackdrop();
            VisualElement panel = MakeModalCard(620f);
            panel.style.maxHeight = 620f;
            panel.style.height = Length.Percent(86);
            panel.style.flexDirection = FlexDirection.Column;

            // Header
            VisualElement header = new VisualElement();
            header.style.flexDirection = FlexDirection.Row;
            header.style.justifyContent = Justify.SpaceBetween;
            header.style.alignItems = Align.Center;
            header.style.flexShrink = 0f;
            header.style.paddingBottom = 12f;
            header.style.marginBottom = 12f;
            header.style.borderBottomWidth = 1f;
            header.style.borderBottomColor = new Color(0.45f, 0.50f, 0.62f, 0.30f);

            header.Add(MakeLabel("Configuraciones", 22, IvoryText, true));
            VisualElement goldDot = new VisualElement();
            goldDot.style.width = 10f;
            goldDot.style.height = 10f;
            goldDot.style.backgroundColor = GoldAccent;
            goldDot.style.borderTopLeftRadius = 5f;
            goldDot.style.borderTopRightRadius = 5f;
            goldDot.style.borderBottomLeftRadius = 5f;
            goldDot.style.borderBottomRightRadius = 5f;
            header.Add(goldDot);
            panel.Add(header);

            // Scrollable settings body
            ScrollView scroll = new ScrollView(ScrollViewMode.Vertical);
            scroll.style.flexGrow = 1f;
            scroll.style.flexShrink = 1f;
            scroll.style.minHeight = 0f;
            scroll.verticalScrollerVisibility = ScrollerVisibility.Auto;
            scroll.horizontalScrollerVisibility = ScrollerVisibility.Hidden;
            scroll.contentContainer.style.paddingRight = 8f;

            // Audio section
            scroll.Add(MakeSectionHeader("Audio"));
            scroll.Add(MakeSliderRow(
                "Volumen general",
                _workingSettings.masterVolume * 100f,
                0f,
                100f,
                v => $"{Mathf.RoundToInt(v)}%",
                v =>
                {
                    _workingSettings.masterVolume = v / 100f;
                    NotifySettingsChanged();
                }));
            scroll.Add(MakeSliderRow(
                "Música",
                _workingSettings.musicVolume * 100f,
                0f,
                100f,
                v => $"{Mathf.RoundToInt(v)}%",
                v =>
                {
                    _workingSettings.musicVolume = v / 100f;
                    NotifySettingsChanged();
                }));
            scroll.Add(MakeSliderRow(
                "Efectos (SFX)",
                _workingSettings.sfxVolume * 100f,
                0f,
                100f,
                v => $"{Mathf.RoundToInt(v)}%",
                v =>
                {
                    _workingSettings.sfxVolume = v / 100f;
                    NotifySettingsChanged();
                }));

            // Display section
            scroll.Add(MakeSectionHeader("Pantalla"));
            scroll.Add(MakeChoiceRow(
                "Modo",
                new[]
                {
                    ("Completa", _workingSettings.GetDisplayMode() == DisplayWindowMode.Fullscreen, (Action)(() =>
                    {
                        _workingSettings.displayMode = (int)DisplayWindowMode.Fullscreen;
                        NotifyAndRefreshSettings();
                    })),
                    ("Sin bordes", _workingSettings.GetDisplayMode() == DisplayWindowMode.Borderless, (Action)(() =>
                    {
                        _workingSettings.displayMode = (int)DisplayWindowMode.Borderless;
                        NotifyAndRefreshSettings();
                    })),
                    ("Ventana", _workingSettings.GetDisplayMode() == DisplayWindowMode.Windowed, (Action)(() =>
                    {
                        _workingSettings.displayMode = (int)DisplayWindowMode.Windowed;
                        NotifyAndRefreshSettings();
                    }))
                }));

            scroll.Add(MakeResolutionRow());

            scroll.Add(MakeChoiceRow(
                "VSync",
                new[]
                {
                    ("Activado", _workingSettings.vSyncEnabled, (Action)(() =>
                    {
                        _workingSettings.vSyncEnabled = true;
                        NotifyAndRefreshSettings();
                    })),
                    ("Desactivado", !_workingSettings.vSyncEnabled, (Action)(() =>
                    {
                        _workingSettings.vSyncEnabled = false;
                        NotifyAndRefreshSettings();
                    }))
                }));

            scroll.Add(MakeChoiceRow(
                "Límite FPS",
                new[]
                {
                    ("30", _workingSettings.targetFrameRate == 30, (Action)(() =>
                    {
                        _workingSettings.targetFrameRate = 30;
                        NotifyAndRefreshSettings();
                    })),
                    ("60", _workingSettings.targetFrameRate == 60, (Action)(() =>
                    {
                        _workingSettings.targetFrameRate = 60;
                        NotifyAndRefreshSettings();
                    })),
                    ("120", _workingSettings.targetFrameRate == 120, (Action)(() =>
                    {
                        _workingSettings.targetFrameRate = 120;
                        NotifyAndRefreshSettings();
                    })),
                    ("Libre", _workingSettings.targetFrameRate == -1, (Action)(() =>
                    {
                        _workingSettings.targetFrameRate = -1;
                        NotifyAndRefreshSettings();
                    }))
                }));

            // Gameplay section
            scroll.Add(MakeSectionHeader("Jugabilidad"));
            scroll.Add(MakeChoiceRow(
                "Controles en pantalla",
                new[]
                {
                    ("Visible", _workingSettings.showControlHints, (Action)(() =>
                    {
                        _workingSettings.showControlHints = true;
                        NotifyAndRefreshSettings();
                    })),
                    ("Oculto", !_workingSettings.showControlHints, (Action)(() =>
                    {
                        _workingSettings.showControlHints = false;
                        NotifyAndRefreshSettings();
                    }))
                }));

            scroll.Add(MakeSliderRow(
                "Suavizado de cámara",
                _workingSettings.cameraSmoothness,
                4f,
                12f,
                v => $"{v:0.0}",
                v =>
                {
                    _workingSettings.cameraSmoothness = v;
                    NotifySettingsChanged();
                }));

            scroll.Add(MakeChoiceRow(
                "Tiempo en minijuegos",
                new[]
                {
                    ("Normal", !_workingSettings.extendedMinigameTime, (Action)(() =>
                    {
                        _workingSettings.extendedMinigameTime = false;
                        NotifyAndRefreshSettings();
                    })),
                    ("+25%", _workingSettings.extendedMinigameTime, (Action)(() =>
                    {
                        _workingSettings.extendedMinigameTime = true;
                        NotifyAndRefreshSettings();
                    }))
                }));

            panel.Add(scroll);

            // Footer buttons
            VisualElement footer = new VisualElement();
            footer.style.flexDirection = FlexDirection.Row;
            footer.style.justifyContent = Justify.SpaceBetween;
            footer.style.flexShrink = 0f;
            footer.style.paddingTop = 14f;
            footer.style.marginTop = 10f;
            footer.style.borderTopWidth = 1f;
            footer.style.borderTopColor = new Color(0.45f, 0.50f, 0.62f, 0.30f);

            Button resetBtn = MakeSmallActionButton("Restablecer", new Color(0.18f, 0.21f, 0.28f, 1f), MutedText, () =>
            {
                _workingSettings = GameSettingsData.CreateDefault();
                NotifyAndRefreshSettings();
            });

            Button saveBtn = MakeSmallActionButton("Guardar y volver", PrimaryBg, IvoryText, () =>
            {
                _workingSettings.Sanitize();
                _onSaveSettings?.Invoke(_workingSettings.Clone());
                _showingSettings = false;
                RebuildView();
            });

            footer.Add(resetBtn);
            footer.Add(saveBtn);
            panel.Add(footer);

            backdrop.Add(panel);
            return backdrop;
        }

        private VisualElement MakeResolutionRow()
        {
            VisualElement row = MakeSettingRowBase("Resolución");

            VisualElement selector = new VisualElement();
            selector.style.flexDirection = FlexDirection.Row;
            selector.style.alignItems = Align.Center;

            (int width, int height) = _workingSettings.GetResolutionDimensions();
            Button prevBtn = MakeChipButton("<", false, () =>
            {
                int count = GameSettingsData.ResolutionPresets.Length;
                _workingSettings.resolutionIndex = (_workingSettings.resolutionIndex - 1 + count) % count;
                NotifyAndRefreshSettings();
            });
            prevBtn.style.width = 34f;
            prevBtn.style.marginRight = 8f;

            Label valueLabel = MakeLabel($"{width}×{height}", 13, IvoryText, true);
            valueLabel.style.width = 110f;
            valueLabel.style.unityTextAlign = TextAnchor.MiddleCenter;

            Button nextBtn = MakeChipButton(">", false, () =>
            {
                int count = GameSettingsData.ResolutionPresets.Length;
                _workingSettings.resolutionIndex = (_workingSettings.resolutionIndex + 1) % count;
                NotifyAndRefreshSettings();
            });
            nextBtn.style.width = 34f;
            nextBtn.style.marginLeft = 8f;

            selector.Add(prevBtn);
            selector.Add(valueLabel);
            selector.Add(nextBtn);
            row.Add(selector);
            return row;
        }

        private VisualElement MakeSliderRow(
            string labelText,
            float currentValue,
            float min,
            float max,
            Func<float, string> formatValue,
            Action<float> onChanged)
        {
            VisualElement row = MakeSettingRowBase(labelText);

            VisualElement controlGroup = new VisualElement();
            controlGroup.style.flexDirection = FlexDirection.Row;
            controlGroup.style.alignItems = Align.Center;

            Label valueLabel = MakeLabel(formatValue(currentValue), 13, GoldAccent, true);
            valueLabel.style.width = 52f;
            valueLabel.style.unityTextAlign = TextAnchor.MiddleRight;
            valueLabel.style.marginLeft = 10f;

            Slider slider = new Slider(min, max);
            slider.value = currentValue;
            slider.style.width = 180f;
            slider.RegisterValueChangedCallback(evt =>
            {
                valueLabel.text = formatValue(evt.newValue);
                onChanged?.Invoke(evt.newValue);
            });

            controlGroup.Add(slider);
            controlGroup.Add(valueLabel);
            row.Add(controlGroup);
            return row;
        }

        private VisualElement MakeChoiceRow(string labelText, (string Label, bool Active, Action OnClick)[] options)
        {
            VisualElement row = MakeSettingRowBase(labelText);

            VisualElement group = new VisualElement();
            group.style.flexDirection = FlexDirection.Row;
            group.style.alignItems = Align.Center;

            for (int i = 0; i < options.Length; i++)
            {
                var opt = options[i];
                Button chip = MakeChipButton(opt.Label, opt.Active, opt.OnClick);
                if (i < options.Length - 1)
                {
                    chip.style.marginRight = 6f;
                }

                group.Add(chip);
            }

            row.Add(group);
            return row;
        }

        private static VisualElement MakeSettingRowBase(string labelText)
        {
            VisualElement row = new VisualElement();
            row.style.flexDirection = FlexDirection.Row;
            row.style.justifyContent = Justify.SpaceBetween;
            row.style.alignItems = Align.Center;
            row.style.paddingTop = 9f;
            row.style.paddingBottom = 9f;
            row.style.borderBottomWidth = 1f;
            row.style.borderBottomColor = new Color(0.28f, 0.33f, 0.42f, 0.22f);

            Label label = MakeLabel(labelText, 14, IvoryText, false);
            row.Add(label);
            return row;
        }

        private static Label MakeSectionHeader(string title)
        {
            Label header = MakeLabel(title.ToUpperInvariant(), 12, GoldAccent, true);
            header.style.marginTop = 14f;
            header.style.marginBottom = 4f;
            header.style.letterSpacing = 1.5f;
            return header;
        }

        private static Button MakeChipButton(string text, bool active, Action onClick)
        {
            Button btn = new Button(onClick) { text = text };
            btn.style.paddingLeft = 11f;
            btn.style.paddingRight = 11f;
            btn.style.paddingTop = 5f;
            btn.style.paddingBottom = 5f;
            btn.style.fontSize = 12;
            btn.style.borderTopLeftRadius = 4f;
            btn.style.borderTopRightRadius = 4f;
            btn.style.borderBottomLeftRadius = 4f;
            btn.style.borderBottomRightRadius = 4f;
            btn.style.borderTopWidth = 1f;
            btn.style.borderRightWidth = 1f;
            btn.style.borderBottomWidth = 1f;
            btn.style.borderLeftWidth = 1f;

            if (active)
            {
                btn.style.backgroundColor = PrimaryBg;
                btn.style.color = IvoryText;
                btn.style.borderTopColor = GoldAccent;
                btn.style.borderRightColor = GoldAccent;
                btn.style.borderBottomColor = GoldAccent;
                btn.style.borderLeftColor = GoldAccent;
                btn.style.unityFontStyleAndWeight = FontStyle.Bold;
            }
            else
            {
                btn.style.backgroundColor = new Color(0.12f, 0.15f, 0.21f, 1f);
                btn.style.color = MutedText;
                btn.style.borderTopColor = BorderSubtle;
                btn.style.borderRightColor = BorderSubtle;
                btn.style.borderBottomColor = BorderSubtle;
                btn.style.borderLeftColor = BorderSubtle;
            }

            return btn;
        }

        private static Button MakeSmallActionButton(string text, Color bg, Color fg, Action onClick)
        {
            Button btn = new Button(onClick) { text = text };
            btn.style.paddingLeft = 18f;
            btn.style.paddingRight = 18f;
            btn.style.paddingTop = 9f;
            btn.style.paddingBottom = 9f;
            btn.style.fontSize = 13;
            btn.style.unityFontStyleAndWeight = FontStyle.Bold;
            btn.style.backgroundColor = bg;
            btn.style.color = fg;
            btn.style.borderTopLeftRadius = 5f;
            btn.style.borderTopRightRadius = 5f;
            btn.style.borderBottomLeftRadius = 5f;
            btn.style.borderBottomRightRadius = 5f;
            btn.style.borderTopWidth = 1f;
            btn.style.borderRightWidth = 1f;
            btn.style.borderBottomWidth = 1f;
            btn.style.borderLeftWidth = 1f;
            btn.style.borderTopColor = BorderSubtle;
            btn.style.borderRightColor = BorderSubtle;
            btn.style.borderBottomColor = BorderSubtle;
            btn.style.borderLeftColor = BorderSubtle;
            return btn;
        }

        private static VisualElement MakeModalBackdrop()
        {
            VisualElement backdrop = new VisualElement();
            backdrop.style.position = Position.Absolute;
            backdrop.style.left = 0;
            backdrop.style.right = 0;
            backdrop.style.top = 0;
            backdrop.style.bottom = 0;
            backdrop.style.backgroundColor = new Color(0.02f, 0.03f, 0.06f, 0.78f);
            backdrop.style.alignItems = Align.Center;
            backdrop.style.justifyContent = Justify.Center;
            return backdrop;
        }

        private static VisualElement MakeModalCard(float width)
        {
            VisualElement card = new VisualElement();
            card.style.width = Length.Percent(90);
            card.style.maxWidth = width;
            card.style.backgroundColor = new Color(0.08f, 0.10f, 0.15f, 0.97f);
            card.style.paddingLeft = 26f;
            card.style.paddingRight = 26f;
            card.style.paddingTop = 22f;
            card.style.paddingBottom = 22f;
            card.style.borderTopLeftRadius = 10f;
            card.style.borderTopRightRadius = 10f;
            card.style.borderBottomLeftRadius = 10f;
            card.style.borderBottomRightRadius = 10f;
            card.style.borderTopWidth = 1f;
            card.style.borderRightWidth = 1f;
            card.style.borderBottomWidth = 2f;
            card.style.borderLeftWidth = 1f;
            card.style.borderTopColor = new Color(0.91f, 0.72f, 0.29f, 0.35f);
            card.style.borderRightColor = BorderSubtle;
            card.style.borderBottomColor = BorderSubtle;
            card.style.borderLeftColor = BorderSubtle;
            return card;
        }

        private static Label CreateWordmarkLabel(string text, Color color)
        {
            Label lbl = new Label(text);
            lbl.style.fontSize = 76;
            lbl.style.unityFontStyleAndWeight = FontStyle.Bold;
            lbl.style.color = color;
            lbl.style.letterSpacing = 2f;
            lbl.style.marginLeft = 0f;
            lbl.style.marginRight = 0f;
            lbl.style.paddingLeft = 0f;
            lbl.style.paddingRight = 0f;
            return lbl;
        }

        private static Label MakeLabel(string text, int fontSize, Color color, bool bold)
        {
            Label lbl = new Label(text);
            lbl.style.fontSize = fontSize;
            lbl.style.color = color;
            lbl.style.whiteSpace = WhiteSpace.Normal;
            if (bold)
            {
                lbl.style.unityFontStyleAndWeight = FontStyle.Bold;
            }

            return lbl;
        }

        private void NotifySettingsChanged()
        {
            _workingSettings.Sanitize();
            _onSettingsChanged?.Invoke(_workingSettings.Clone());
        }

        private void NotifyAndRefreshSettings()
        {
            NotifySettingsChanged();
            RebuildView();
        }

        private void EnsureTextures()
        {
            if (_backgroundTexture == null)
            {
                _backgroundTexture = Resources.Load<Texture2D>("UI/StartMenuBackground");
                if (_backgroundTexture == null)
                {
                    _backgroundTexture = CreateFallbackBackgroundTexture();
                }
            }

            if (_scrimTexture == null)
            {
                _scrimTexture = CreateScrimTexture();
            }

            if (_clockEmblemTexture == null)
            {
                _clockEmblemTexture = CreateClockEmblemTexture();
            }
        }

        private static Texture2D CreateScrimTexture()
        {
            const int width = 64;
            const int height = 4;
            Texture2D tex = new Texture2D(width, height, TextureFormat.RGBA32, false)
            {
                wrapMode = TextureWrapMode.Clamp,
                filterMode = FilterMode.Bilinear
            };

            for (int x = 0; x < width; x++)
            {
                float t = x / (float)(width - 1);
                float alpha = Mathf.Lerp(0.90f, 0.10f, Mathf.SmoothStep(0f, 1f, t));
                Color c = new Color(0.03f, 0.04f, 0.08f, alpha);
                for (int y = 0; y < height; y++)
                {
                    tex.SetPixel(x, y, c);
                }
            }

            tex.Apply();
            return tex;
        }

        private static Texture2D CreateFallbackBackgroundTexture()
        {
            const int width = 64;
            const int height = 36;
            Texture2D tex = new Texture2D(width, height, TextureFormat.RGBA32, false)
            {
                wrapMode = TextureWrapMode.Clamp,
                filterMode = FilterMode.Bilinear
            };

            Color dark = new Color(0.04f, 0.05f, 0.10f, 1f);
            Color warm = new Color(0.24f, 0.17f, 0.09f, 1f);
            for (int y = 0; y < height; y++)
            {
                for (int x = 0; x < width; x++)
                {
                    float dx = (x / (float)(width - 1)) - 0.72f;
                    float dy = (y / (float)(height - 1)) - 0.52f;
                    float glow = Mathf.Clamp01(1f - Mathf.Sqrt(dx * dx + dy * dy) * 2.1f);
                    tex.SetPixel(x, y, Color.Lerp(dark, warm, glow * glow));
                }
            }

            tex.Apply();
            return tex;
        }

        private static Texture2D CreateClockEmblemTexture()
        {
            const int size = 48;
            Texture2D tex = new Texture2D(size, size, TextureFormat.RGBA32, false)
            {
                wrapMode = TextureWrapMode.Clamp,
                filterMode = FilterMode.Bilinear
            };

            Color clear = Color.clear;
            Color fill = new Color(0.06f, 0.08f, 0.13f, 0.90f);
            Vector2 center = new Vector2((size - 1) * 0.5f, (size - 1) * 0.5f);
            float outerR = 20f;
            float innerR = 17.2f;

            for (int y = 0; y < size; y++)
            {
                for (int x = 0; x < size; x++)
                {
                    float d = Vector2.Distance(new Vector2(x, y), center);
                    Color c = clear;
                    if (d <= innerR)
                    {
                        c = fill;
                    }
                    else if (d <= outerR)
                    {
                        c = GoldAccent;
                    }

                    // Hour ticks (12, 3, 6, 9)
                    if (d >= 12.5f && d <= 15.8f)
                    {
                        if (Mathf.Abs(x - center.x) < 1.1f || Mathf.Abs(y - center.y) < 1.1f)
                        {
                            c = GoldAccent;
                        }
                    }

                    // Clock hands (~10:10 aesthetic)
                    float dx = x - center.x;
                    float dy = y - center.y;
                    if (dy >= 0f && d <= 11.5f && Mathf.Abs(dx * 0.85f - dy * 0.55f) < 1.1f)
                    {
                        c = IvoryText;
                    }

                    if (dy >= 0f && d <= 9f && Mathf.Abs(dx * 0.65f + dy * 0.78f) < 1.25f)
                    {
                        c = GoldAccent;
                    }

                    if (d <= 2.3f)
                    {
                        c = GoldAccent;
                    }

                    tex.SetPixel(x, y, c);
                }
            }

            tex.Apply();
            return tex;
        }
    }
}
