using System;
using System.Collections.Generic;
using TicTac.Data;
using TicTac.Domain;
using UnityEngine;
using UnityEngine.UIElements;

namespace TicTac.Presentation
{
    public sealed class DeskVerticalSliceUI
    {
        private readonly VisualElement _root;
        private readonly Font _font;

        private Texture2D _windowSpringTex;
        private Texture2D _windowSummerTex;
        private Texture2D _windowAutumnTex;
        private Texture2D _windowWinterTex;
        private Texture2D _deskTex;
        private Texture2D _ticTacHappyTex;
        private Texture2D _ticTacTiredTex;
        private Texture2D _ticTacStoppedTex;

        private VisualElement _windowBg;
        private VisualElement _windowTintOverlay;
        private VisualElement _deskBg;
        private VisualElement _deskTintOverlay;
        private Image _ticTacImage;

        private Label _calendarLabel;
        private Label _elapsedDaysLabel;
        private Label _healthPhysText;
        private VisualElement _healthPhysFill;
        private Label _healthMentalText;
        private VisualElement _healthMentalFill;
        private Label _moneyText;
        private Label _bondsText;
        private VisualElement _bondsFill;

        private VisualElement _eventToast;
        private Label _eventToastTitle;
        private Label _eventToastBody;

        private VisualElement _dayTimerFill;
        private Label _caseCounterLabel;
        private Button _postponedTrayButton;
        private Button _muteButton;
        private VisualElement _workspace;
        private VisualElement _stampFeedbackOverlay;
        private Label _stampFeedbackBadge;
        private Label _stampFeedbackDetail;
        private Label _ticTacSpeechLabel;

        private Button _approveButton;
        private Button _denyButton;
        private Button _escalateButton;
        private Button _returnButton;

        private VisualElement _manualDrawer;
        private Label _manualTextLabel;

        private VisualElement _modalBackdrop;
        private VisualElement _modalCard;

        private readonly List<DraggableDocumentView> _activeDraggables = new List<DraggableDocumentView>();
        private float _ticTacTargetTilt;
        private float _ticTacCurrentTilt;
        private bool _nextTiltPositive = true;

        public event Action<LoanDecision> OnDecisionSelected;
        public event Action OnDocumentPickedUp;
        public event Action OnManualToggled;
        public event Action OnPostponedTrayClicked;
        public event Action OnPauseClicked;
        public event Action OnMuteToggled;

        public bool IsManualOpen => _manualDrawer != null && _manualDrawer.style.display == DisplayStyle.Flex;
        public bool IsModalOpen => _modalBackdrop != null && _modalBackdrop.style.display == DisplayStyle.Flex;

        public DeskVerticalSliceUI(VisualElement root)
        {
            _root = root;
            _font = Resources.Load<Font>("Fonts/PixelFont");
            if (_font == null)
            {
                _font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            }

            LoadArt();
            BuildLayout();
        }

        private void LoadArt()
        {
            _windowSpringTex = LoadPointTexture("Art/window_spring");
            _windowSummerTex = LoadPointTexture("Art/window_summer");
            _windowAutumnTex = LoadPointTexture("Art/window_autumn");
            _windowWinterTex = LoadPointTexture("Art/window_winter");
            _deskTex = LoadPointTexture("Art/desk_surface");
            _ticTacHappyTex = LoadPointTexture("Art/tictac_clock");
            _ticTacTiredTex = LoadPointTexture("Art/tictac_clock_tired");
            _ticTacStoppedTex = LoadPointTexture("Art/tictac_clock_stopped");
        }

        private static Texture2D LoadPointTexture(string path)
        {
            Texture2D tex = Resources.Load<Texture2D>(path);
            if (tex != null)
            {
                tex.filterMode = FilterMode.Point;
            }

            return tex;
        }

        private void BuildLayout()
        {
            _root.Clear();
            _root.style.width = new Length(100, LengthUnit.Percent);
            _root.style.height = new Length(100, LengthUnit.Percent);
            _root.style.flexDirection = FlexDirection.Column;
            _root.style.backgroundColor = new Color(0.11f, 0.09f, 0.08f, 1f);
            _root.style.overflow = Overflow.Hidden;
            if (_font != null)
            {
                _root.style.unityFont = _font;
            }

            BuildWindowSection();
            BuildDeskSection();
            BuildManualDrawer();
            BuildModalLayer();
        }

        private void BuildWindowSection()
        {
            VisualElement windowSection = new VisualElement();
            windowSection.style.height = new Length(34, LengthUnit.Percent);
            windowSection.style.width = new Length(100, LengthUnit.Percent);
            windowSection.style.position = Position.Relative;
            windowSection.style.overflow = Overflow.Hidden;
            SetBorder(windowSection, 0, 0, 4, 0, new Color(0.18f, 0.12f, 0.08f, 1f));

            _windowBg = new VisualElement();
            _windowBg.style.position = Position.Absolute;
            _windowBg.style.left = 0;
            _windowBg.style.top = 0;
            _windowBg.style.right = 0;
            _windowBg.style.bottom = 0;
            if (_windowSpringTex != null)
            {
                _windowBg.style.backgroundImage = new StyleBackground(_windowSpringTex);
            }

            _windowBg.style.backgroundColor = new Color(0.55f, 0.72f, 0.85f, 1f);
            windowSection.Add(_windowBg);

            _windowTintOverlay = new VisualElement();
            _windowTintOverlay.style.position = Position.Absolute;
            _windowTintOverlay.style.left = 0;
            _windowTintOverlay.style.top = 0;
            _windowTintOverlay.style.right = 0;
            _windowTintOverlay.style.bottom = 0;
            _windowTintOverlay.pickingMode = PickingMode.Ignore;
            windowSection.Add(_windowTintOverlay);

            VisualElement hudRow = new VisualElement();
            hudRow.style.flexDirection = FlexDirection.Row;
            hudRow.style.justifyContent = Justify.SpaceBetween;
            hudRow.style.alignItems = Align.FlexStart;
            hudRow.style.paddingLeft = 18;
            hudRow.style.paddingRight = 18;
            hudRow.style.paddingTop = 12;

            VisualElement calendarCard = CreateCard(new Color(0.16f, 0.11f, 0.08f, 0.88f), new Color(0.84f, 0.68f, 0.42f, 0.9f), 2);
            calendarCard.style.paddingLeft = 12;
            calendarCard.style.paddingRight = 14;
            calendarCard.style.paddingTop = 8;
            calendarCard.style.paddingBottom = 8;
            _calendarLabel = CreateLabel("Acto I · Primavera · Semana 1 · Lunes", 15, new Color(0.98f, 0.92f, 0.78f, 1f), FontStyle.Bold);
            _elapsedDaysLabel = CreateLabel("Días transcurridos: 0", 12, new Color(0.85f, 0.78f, 0.66f, 1f), FontStyle.Normal);
            _elapsedDaysLabel.style.marginTop = 2;
            calendarCard.Add(_calendarLabel);
            calendarCard.Add(_elapsedDaysLabel);
            hudRow.Add(calendarCard);

            VisualElement statsCard = CreateCard(new Color(0.16f, 0.11f, 0.08f, 0.88f), new Color(0.84f, 0.68f, 0.42f, 0.9f), 2);
            statsCard.style.flexDirection = FlexDirection.Row;
            statsCard.style.alignItems = Align.Center;
            statsCard.style.paddingLeft = 12;
            statsCard.style.paddingRight = 12;
            statsCard.style.paddingTop = 8;
            statsCard.style.paddingBottom = 8;

            statsCard.Add(BuildStatBar("SALUD FÍSICA", new Color(0.42f, 0.78f, 0.45f, 1f), out _healthPhysText, out _healthPhysFill));
            statsCard.Add(BuildStatBar("SALUD MENTAL", new Color(0.45f, 0.68f, 0.92f, 1f), out _healthMentalText, out _healthMentalFill));
            statsCard.Add(BuildStatBar("VÍNCULOS", new Color(0.92f, 0.64f, 0.42f, 1f), out _bondsText, out _bondsFill));

            VisualElement moneyBox = new VisualElement();
            moneyBox.style.marginLeft = 10;
            moneyBox.style.minWidth = 86;
            moneyBox.style.alignItems = Align.FlexEnd;
            Label moneyCaption = CreateLabel("DINERO", 10, new Color(0.88f, 0.80f, 0.65f, 1f), FontStyle.Bold);
            _moneyText = CreateLabel("$120", 19, new Color(0.98f, 0.86f, 0.42f, 1f), FontStyle.Bold);
            moneyBox.Add(moneyCaption);
            moneyBox.Add(_moneyText);
            statsCard.Add(moneyBox);

            hudRow.Add(statsCard);
            windowSection.Add(hudRow);

            _eventToast = CreateCard(new Color(0.96f, 0.91f, 0.80f, 0.95f), new Color(0.44f, 0.30f, 0.16f, 1f), 2);
            _eventToast.style.position = Position.Absolute;
            _eventToast.style.bottom = 10;
            _eventToast.style.left = new Length(22, LengthUnit.Percent);
            _eventToast.style.width = new Length(56, LengthUnit.Percent);
            _eventToast.style.paddingLeft = 14;
            _eventToast.style.paddingRight = 14;
            _eventToast.style.paddingTop = 6;
            _eventToast.style.paddingBottom = 6;
            _eventToast.style.display = DisplayStyle.None;
            _eventToastTitle = CreateLabel(string.Empty, 13, new Color(0.28f, 0.17f, 0.09f, 1f), FontStyle.Bold);
            _eventToastBody = CreateLabel(string.Empty, 12, new Color(0.32f, 0.24f, 0.18f, 1f), FontStyle.Normal);
            _eventToastBody.style.whiteSpace = WhiteSpace.Normal;
            _eventToast.Add(_eventToastTitle);
            _eventToast.Add(_eventToastBody);
            windowSection.Add(_eventToast);

            _root.Add(windowSection);
        }

        private VisualElement BuildStatBar(string label, Color fillColor, out Label valueLabel, out VisualElement fillBar)
        {
            VisualElement wrapper = new VisualElement();
            wrapper.style.width = 112;
            wrapper.style.marginRight = 10;

            VisualElement top = new VisualElement();
            top.style.flexDirection = FlexDirection.Row;
            top.style.justifyContent = Justify.SpaceBetween;
            Label nameLbl = CreateLabel(label, 9, new Color(0.88f, 0.80f, 0.65f, 1f), FontStyle.Bold);
            valueLabel = CreateLabel("100/100", 10, new Color(0.98f, 0.94f, 0.86f, 1f), FontStyle.Bold);
            top.Add(nameLbl);
            top.Add(valueLabel);

            VisualElement track = new VisualElement();
            track.style.height = 8;
            track.style.marginTop = 3;
            track.style.backgroundColor = new Color(0.08f, 0.06f, 0.05f, 0.9f);
            SetBorder(track, 1, 1, 1, 1, new Color(0.45f, 0.35f, 0.24f, 0.8f));

            fillBar = new VisualElement();
            fillBar.style.height = new Length(100, LengthUnit.Percent);
            fillBar.style.width = new Length(100, LengthUnit.Percent);
            fillBar.style.backgroundColor = fillColor;
            track.Add(fillBar);

            wrapper.Add(top);
            wrapper.Add(track);
            return wrapper;
        }

        private void BuildDeskSection()
        {
            VisualElement deskSection = new VisualElement();
            deskSection.style.height = new Length(66, LengthUnit.Percent);
            deskSection.style.width = new Length(100, LengthUnit.Percent);
            deskSection.style.position = Position.Relative;
            deskSection.style.flexDirection = FlexDirection.Column;
            deskSection.style.overflow = Overflow.Hidden;

            _deskBg = new VisualElement();
            _deskBg.style.position = Position.Absolute;
            _deskBg.style.left = 0;
            _deskBg.style.top = 0;
            _deskBg.style.right = 0;
            _deskBg.style.bottom = 0;
            if (_deskTex != null)
            {
                _deskBg.style.backgroundImage = new StyleBackground(_deskTex);
            }

            _deskBg.style.backgroundColor = new Color(0.36f, 0.24f, 0.14f, 1f);
            deskSection.Add(_deskBg);

            _deskTintOverlay = new VisualElement();
            _deskTintOverlay.style.position = Position.Absolute;
            _deskTintOverlay.style.left = 0;
            _deskTintOverlay.style.top = 0;
            _deskTintOverlay.style.right = 0;
            _deskTintOverlay.style.bottom = 0;
            _deskTintOverlay.pickingMode = PickingMode.Ignore;
            deskSection.Add(_deskTintOverlay);

            VisualElement toolbar = new VisualElement();
            toolbar.style.flexDirection = FlexDirection.Row;
            toolbar.style.alignItems = Align.Center;
            toolbar.style.justifyContent = Justify.SpaceBetween;
            toolbar.style.paddingLeft = 18;
            toolbar.style.paddingRight = 18;
            toolbar.style.paddingTop = 8;
            toolbar.style.paddingBottom = 8;
            toolbar.style.backgroundColor = new Color(0.14f, 0.09f, 0.06f, 0.78f);
            SetBorder(toolbar, 0, 0, 2, 0, new Color(0.45f, 0.32f, 0.19f, 0.85f));

            VisualElement timerGroup = new VisualElement();
            timerGroup.style.flexDirection = FlexDirection.Row;
            timerGroup.style.alignItems = Align.Center;
            Label timerLabel = CreateLabel("TIEMPO DEL DÍA", 11, new Color(0.92f, 0.82f, 0.65f, 1f), FontStyle.Bold);
            timerLabel.style.marginRight = 8;

            VisualElement timerTrack = new VisualElement();
            timerTrack.style.width = 200;
            timerTrack.style.height = 12;
            timerTrack.style.backgroundColor = new Color(0.08f, 0.05f, 0.04f, 0.95f);
            SetBorder(timerTrack, 1, 1, 1, 1, new Color(0.75f, 0.58f, 0.32f, 0.9f));
            _dayTimerFill = new VisualElement();
            _dayTimerFill.style.height = new Length(100, LengthUnit.Percent);
            _dayTimerFill.style.width = new Length(100, LengthUnit.Percent);
            _dayTimerFill.style.backgroundColor = new Color(0.94f, 0.76f, 0.32f, 1f);
            timerTrack.Add(_dayTimerFill);

            timerGroup.Add(timerLabel);
            timerGroup.Add(timerTrack);
            toolbar.Add(timerGroup);

            _caseCounterLabel = CreateLabel("Sin expedientes activos", 13, new Color(0.96f, 0.90f, 0.78f, 1f), FontStyle.Bold);
            toolbar.Add(_caseCounterLabel);

            VisualElement rightTools = new VisualElement();
            rightTools.style.flexDirection = FlexDirection.Row;
            rightTools.style.alignItems = Align.Center;

            _postponedTrayButton = CreateStyledButton(
                "Bandeja MAÑANA: 0",
                new Color(0.32f, 0.22f, 0.14f, 0.95f),
                new Color(0.76f, 0.56f, 0.34f, 0.95f),
                new Color(0.96f, 0.86f, 0.68f, 1f));
            _postponedTrayButton.style.height = 28;
            _postponedTrayButton.style.fontSize = 11;
            _postponedTrayButton.style.paddingLeft = 10;
            _postponedTrayButton.style.paddingRight = 10;
            _postponedTrayButton.style.marginRight = 8;
            _postponedTrayButton.clicked += () => OnPostponedTrayClicked?.Invoke();

            Button manualButton = CreateStyledButton(
                "Manual de Políticas",
                new Color(0.46f, 0.31f, 0.17f, 1f),
                new Color(0.86f, 0.69f, 0.42f, 1f),
                new Color(0.98f, 0.94f, 0.84f, 1f));
            manualButton.style.height = 28;
            manualButton.style.fontSize = 12;
            manualButton.style.paddingLeft = 12;
            manualButton.style.paddingRight = 12;
            manualButton.clicked += () => OnManualToggled?.Invoke();

            _muteButton = CreateStyledButton(
                "Sonido: ON",
                new Color(0.28f, 0.24f, 0.20f, 0.95f),
                new Color(0.68f, 0.56f, 0.40f, 0.95f),
                new Color(0.96f, 0.90f, 0.78f, 1f));
            _muteButton.style.height = 28;
            _muteButton.style.fontSize = 11;
            _muteButton.style.paddingLeft = 10;
            _muteButton.style.paddingRight = 10;
            _muteButton.style.marginLeft = 8;
            _muteButton.clicked += () => OnMuteToggled?.Invoke();

            Button pauseButton = CreateStyledButton(
                "Menú",
                new Color(0.28f, 0.20f, 0.16f, 0.95f),
                new Color(0.72f, 0.56f, 0.36f, 0.95f),
                new Color(0.96f, 0.90f, 0.78f, 1f));
            pauseButton.style.height = 28;
            pauseButton.style.fontSize = 11;
            pauseButton.style.paddingLeft = 10;
            pauseButton.style.paddingRight = 10;
            pauseButton.style.marginLeft = 8;
            pauseButton.clicked += () => OnPauseClicked?.Invoke();

            rightTools.Add(_postponedTrayButton);
            rightTools.Add(manualButton);
            rightTools.Add(_muteButton);
            rightTools.Add(pauseButton);
            toolbar.Add(rightTools);
            deskSection.Add(toolbar);

            VisualElement bodyRow = new VisualElement();
            bodyRow.style.flexGrow = 1f;
            bodyRow.style.flexDirection = FlexDirection.Row;
            bodyRow.style.paddingLeft = 16;
            bodyRow.style.paddingRight = 16;
            bodyRow.style.paddingTop = 10;
            bodyRow.style.paddingBottom = 10;

            VisualElement leftCol = new VisualElement();
            leftCol.style.flexGrow = 1f;
            leftCol.style.flexDirection = FlexDirection.Column;
            leftCol.style.marginRight = 14;

            VisualElement workspaceHost = new VisualElement();
            workspaceHost.style.flexGrow = 1f;
            workspaceHost.style.position = Position.Relative;

            _workspace = new VisualElement();
            _workspace.style.position = Position.Absolute;
            _workspace.style.left = 0;
            _workspace.style.top = 0;
            _workspace.style.right = 0;
            _workspace.style.bottom = 0;
            _workspace.style.overflow = Overflow.Hidden;
            _workspace.style.backgroundColor = new Color(0.12f, 0.08f, 0.05f, 0.24f);
            SetBorder(_workspace, 2, 2, 2, 2, new Color(0.28f, 0.19f, 0.12f, 0.65f));
            SetRadius(_workspace, 6);
            workspaceHost.Add(_workspace);

            // Tactile inked stamp feedback overlay
            _stampFeedbackOverlay = new VisualElement();
            _stampFeedbackOverlay.style.position = Position.Absolute;
            _stampFeedbackOverlay.style.left = 0;
            _stampFeedbackOverlay.style.top = 0;
            _stampFeedbackOverlay.style.right = 0;
            _stampFeedbackOverlay.style.bottom = 0;
            _stampFeedbackOverlay.style.alignItems = Align.Center;
            _stampFeedbackOverlay.style.justifyContent = Justify.Center;
            _stampFeedbackOverlay.style.backgroundColor = new Color(0.08f, 0.05f, 0.03f, 0.35f);
            _stampFeedbackOverlay.style.display = DisplayStyle.None;
            _stampFeedbackOverlay.pickingMode = PickingMode.Ignore;

            _stampFeedbackBadge = new Label("APROBADO");
            _stampFeedbackBadge.style.fontSize = 32;
            _stampFeedbackBadge.style.unityFontStyleAndWeight = FontStyle.Bold;
            _stampFeedbackBadge.style.paddingLeft = 24;
            _stampFeedbackBadge.style.paddingRight = 24;
            _stampFeedbackBadge.style.paddingTop = 10;
            _stampFeedbackBadge.style.paddingBottom = 10;
            _stampFeedbackBadge.style.backgroundColor = new Color(0.97f, 0.93f, 0.84f, 0.95f);
            _stampFeedbackBadge.style.rotate = new Rotate(new Angle(-7f, AngleUnit.Degree));
            SetBorder(_stampFeedbackBadge, 4, 4, 4, 4, new Color(0.20f, 0.48f, 0.26f, 1f));
            SetRadius(_stampFeedbackBadge, 4);

            _stampFeedbackDetail = CreateLabel(string.Empty, 13, new Color(0.98f, 0.94f, 0.84f, 1f), FontStyle.Bold);
            _stampFeedbackDetail.style.marginTop = 14;
            _stampFeedbackDetail.style.paddingLeft = 14;
            _stampFeedbackDetail.style.paddingRight = 14;
            _stampFeedbackDetail.style.paddingTop = 6;
            _stampFeedbackDetail.style.paddingBottom = 6;
            _stampFeedbackDetail.style.backgroundColor = new Color(0.14f, 0.09f, 0.06f, 0.92f);
            _stampFeedbackDetail.style.whiteSpace = WhiteSpace.Normal;
            _stampFeedbackDetail.style.maxWidth = 520;
            SetRadius(_stampFeedbackDetail, 4);

            _stampFeedbackOverlay.Add(_stampFeedbackBadge);
            _stampFeedbackOverlay.Add(_stampFeedbackDetail);
            workspaceHost.Add(_stampFeedbackOverlay);

            leftCol.Add(workspaceHost);

            VisualElement stampBar = new VisualElement();
            stampBar.style.flexDirection = FlexDirection.Row;
            stampBar.style.justifyContent = Justify.SpaceBetween;
            stampBar.style.marginTop = 10;

            _approveButton = CreateStampButton("APROBAR", new Color(0.20f, 0.48f, 0.26f, 1f), LoanDecision.Approve);
            _denyButton = CreateStampButton("DENEGAR", new Color(0.60f, 0.20f, 0.18f, 1f), LoanDecision.Deny);
            _escalateButton = CreateStampButton("ESCALAR", new Color(0.68f, 0.46f, 0.14f, 1f), LoanDecision.EscalateToSuperior);
            _returnButton = CreateStampButton("DEVOLVER", new Color(0.20f, 0.40f, 0.62f, 1f), LoanDecision.ReturnForCorrection);

            stampBar.Add(_approveButton);
            stampBar.Add(_denyButton);
            stampBar.Add(_escalateButton);
            stampBar.Add(_returnButton);
            leftCol.Add(stampBar);
            bodyRow.Add(leftCol);

            VisualElement ticTacPanel = CreateCard(new Color(0.16f, 0.11f, 0.08f, 0.88f), new Color(0.76f, 0.58f, 0.34f, 0.9f), 2);
            ticTacPanel.style.width = 250;
            ticTacPanel.style.flexDirection = FlexDirection.Column;
            ticTacPanel.style.alignItems = Align.Center;
            ticTacPanel.style.paddingLeft = 12;
            ticTacPanel.style.paddingRight = 12;
            ticTacPanel.style.paddingTop = 12;
            ticTacPanel.style.paddingBottom = 12;

            Label ticTacTitle = CreateLabel("TIC TAC", 13, new Color(0.95f, 0.82f, 0.50f, 1f), FontStyle.Bold);
            ticTacPanel.Add(ticTacTitle);

            VisualElement clockFrame = CreateCard(new Color(0.22f, 0.15f, 0.10f, 1f), new Color(0.65f, 0.48f, 0.28f, 0.9f), 2);
            clockFrame.style.width = 164;
            clockFrame.style.height = 164;
            clockFrame.style.marginTop = 8;
            clockFrame.style.alignItems = Align.Center;
            clockFrame.style.justifyContent = Justify.Center;
            clockFrame.style.overflow = Overflow.Hidden;

            _ticTacImage = new Image();
            _ticTacImage.style.width = 152;
            _ticTacImage.style.height = 152;
            _ticTacImage.scaleMode = ScaleMode.ScaleToFit;
            if (_ticTacHappyTex != null)
            {
                _ticTacImage.image = _ticTacHappyTex;
            }

            clockFrame.Add(_ticTacImage);
            ticTacPanel.Add(clockFrame);

            VisualElement speechBubble = CreateCard(new Color(0.95f, 0.90f, 0.78f, 0.96f), new Color(0.45f, 0.32f, 0.18f, 1f), 2);
            speechBubble.style.width = new Length(100, LengthUnit.Percent);
            speechBubble.style.flexGrow = 1f;
            speechBubble.style.marginTop = 12;
            speechBubble.style.paddingLeft = 10;
            speechBubble.style.paddingRight = 10;
            speechBubble.style.paddingTop = 10;
            speechBubble.style.paddingBottom = 10;

            _ticTacSpeechLabel = CreateLabel(string.Empty, 12, new Color(0.22f, 0.16f, 0.11f, 1f), FontStyle.Normal);
            _ticTacSpeechLabel.style.whiteSpace = WhiteSpace.Normal;
            speechBubble.Add(_ticTacSpeechLabel);
            ticTacPanel.Add(speechBubble);

            bodyRow.Add(ticTacPanel);
            deskSection.Add(bodyRow);
            _root.Add(deskSection);
        }

        private Button CreateStampButton(string label, Color bg, LoanDecision decision)
        {
            Button btn = CreateStyledButton(
                label,
                bg,
                new Color(0.92f, 0.84f, 0.68f, 0.9f),
                new Color(0.99f, 0.96f, 0.89f, 1f));
            btn.style.flexGrow = 1f;
            btn.style.height = 46;
            btn.style.fontSize = 14;
            btn.style.marginLeft = decision == LoanDecision.Approve ? 0 : 8;
            btn.clicked += () => OnDecisionSelected?.Invoke(decision);
            return btn;
        }

        private void BuildManualDrawer()
        {
            _manualDrawer = CreateCard(new Color(0.94f, 0.88f, 0.74f, 0.98f), new Color(0.35f, 0.22f, 0.12f, 1f), 3);
            _manualDrawer.style.position = Position.Absolute;
            _manualDrawer.style.top = 56;
            _manualDrawer.style.right = 20;
            _manualDrawer.style.width = 430;
            _manualDrawer.style.paddingLeft = 18;
            _manualDrawer.style.paddingRight = 18;
            _manualDrawer.style.paddingTop = 16;
            _manualDrawer.style.paddingBottom = 16;
            _manualDrawer.style.display = DisplayStyle.None;

            _manualTextLabel = CreateLabel(string.Empty, 13, new Color(0.22f, 0.15f, 0.10f, 1f), FontStyle.Normal);
            _manualTextLabel.style.whiteSpace = WhiteSpace.Normal;
            _manualDrawer.Add(_manualTextLabel);

            Button closeBtn = CreateStyledButton(
                "Cerrar manual",
                new Color(0.42f, 0.26f, 0.14f, 1f),
                new Color(0.24f, 0.14f, 0.08f, 1f),
                new Color(0.98f, 0.93f, 0.82f, 1f));
            closeBtn.style.marginTop = 14;
            closeBtn.style.height = 32;
            closeBtn.clicked += () => ToggleManual(false);
            _manualDrawer.Add(closeBtn);

            _root.Add(_manualDrawer);
        }

        private void BuildModalLayer()
        {
            _modalBackdrop = new VisualElement();
            _modalBackdrop.style.position = Position.Absolute;
            _modalBackdrop.style.left = 0;
            _modalBackdrop.style.top = 0;
            _modalBackdrop.style.right = 0;
            _modalBackdrop.style.bottom = 0;
            _modalBackdrop.style.backgroundColor = new Color(0.06f, 0.04f, 0.03f, 0.72f);
            _modalBackdrop.style.alignItems = Align.Center;
            _modalBackdrop.style.justifyContent = Justify.Center;
            _modalBackdrop.style.display = DisplayStyle.None;

            _modalCard = CreateCard(new Color(0.95f, 0.89f, 0.77f, 0.98f), new Color(0.38f, 0.25f, 0.14f, 1f), 3);
            _modalCard.style.width = 580;
            _modalCard.style.maxWidth = new Length(90, LengthUnit.Percent);
            _modalCard.style.paddingLeft = 24;
            _modalCard.style.paddingRight = 24;
            _modalCard.style.paddingTop = 20;
            _modalCard.style.paddingBottom = 20;
            _modalBackdrop.Add(_modalCard);

            _root.Add(_modalBackdrop);
        }

        public void TriggerTickVisual()
        {
            _ticTacTargetTilt = _nextTiltPositive ? 5.5f : -5.5f;
            _nextTiltPositive = !_nextTiltPositive;
        }

        public void UpdateAnimations(float deltaTime, bool isTimeStopped)
        {
            if (_ticTacImage == null)
            {
                return;
            }

            float target = isTimeStopped ? 0f : _ticTacTargetTilt;
            _ticTacCurrentTilt = Mathf.Lerp(_ticTacCurrentTilt, target, deltaTime * 10f);
            _ticTacImage.style.rotate = new Rotate(new Angle(_ticTacCurrentTilt, AngleUnit.Degree));
        }

        public void RefreshHud(GameSessionState state, ActConfiguration actConfig)
        {
            _calendarLabel.text = $"{VerticalSliceCatalog.GetActDisplayName(state.CurrentAct)} · Semana {state.WeekInAct} · {VerticalSliceCatalog.GetDayDisplayName(state.CurrentDay)}";
            _elapsedDaysLabel.text = $"Días transcurridos: {state.ElapsedCalendarDays}";
            _postponedTrayButton.text = $"Bandeja MAÑANA: {state.PostponedPersonalItems}";

            PlayerStats stats = state.Stats;
            _healthPhysText.text = $"{stats.PhysicalHealth}/{stats.MaxHealthCap}";
            _healthPhysFill.style.width = new Length(Mathf.Clamp01(stats.PhysicalHealth / 100f) * 100f, LengthUnit.Percent);

            _healthMentalText.text = $"{stats.MentalHealth}/{stats.MaxHealthCap}";
            _healthMentalFill.style.width = new Length(Mathf.Clamp01(stats.MentalHealth / 100f) * 100f, LengthUnit.Percent);

            _bondsText.text = $"{stats.Bonds}/100";
            _bondsFill.style.width = new Length(Mathf.Clamp01(stats.Bonds / 100f) * 100f, LengthUnit.Percent);

            _moneyText.text = $"${stats.Money}";

            bool escalateEnabled = actConfig.IsDecisionEnabled(LoanDecision.EscalateToSuperior);
            _escalateButton.SetEnabled(escalateEnabled);
            _escalateButton.text = escalateEnabled ? "ESCALAR" : "ESCALAR (Verano)";
            _escalateButton.style.opacity = escalateEnabled ? 1f : 0.48f;

            _manualTextLabel.text = FullStoryCatalog.GetPolicyManualText(state.CurrentAct);
            ApplySeasonalAtmosphere(state.CurrentAct, state.IsTimeStopped);
        }

        private void ApplySeasonalAtmosphere(SeasonAct act, bool isTimeStopped)
        {
            Texture2D targetWindow = _windowSpringTex;
            Texture2D targetClock = _ticTacHappyTex;

            if (isTimeStopped)
            {
                targetWindow = _windowWinterTex;
                targetClock = _ticTacStoppedTex != null ? _ticTacStoppedTex : _ticTacTiredTex;
                _windowTintOverlay.style.backgroundColor = new Color(0.08f, 0.11f, 0.18f, 0.44f);
                _deskTintOverlay.style.backgroundColor = new Color(0.08f, 0.09f, 0.14f, 0.42f);
            }
            else
            {
                switch (act)
                {
                    case SeasonAct.Spring:
                        targetWindow = _windowSpringTex;
                        targetClock = _ticTacHappyTex;
                        _windowTintOverlay.style.backgroundColor = new Color(1f, 0.94f, 0.78f, 0.04f);
                        _deskTintOverlay.style.backgroundColor = new Color(0f, 0f, 0f, 0f);
                        break;
                    case SeasonAct.Summer:
                        targetWindow = _windowSummerTex != null ? _windowSummerTex : _windowSpringTex;
                        targetClock = _ticTacHappyTex;
                        _windowTintOverlay.style.backgroundColor = new Color(1f, 0.80f, 0.46f, 0.08f);
                        _deskTintOverlay.style.backgroundColor = new Color(0.28f, 0.16f, 0.04f, 0.08f);
                        break;
                    case SeasonAct.Autumn:
                        targetWindow = _windowAutumnTex != null ? _windowAutumnTex : _windowWinterTex;
                        targetClock = _ticTacTiredTex != null ? _ticTacTiredTex : _ticTacHappyTex;
                        _windowTintOverlay.style.backgroundColor = new Color(0.48f, 0.30f, 0.16f, 0.16f);
                        _deskTintOverlay.style.backgroundColor = new Color(0.18f, 0.12f, 0.08f, 0.22f);
                        break;
                    case SeasonAct.Winter:
                        targetWindow = _windowWinterTex;
                        targetClock = _ticTacTiredTex != null ? _ticTacTiredTex : _ticTacHappyTex;
                        _windowTintOverlay.style.backgroundColor = new Color(0.12f, 0.18f, 0.28f, 0.28f);
                        _deskTintOverlay.style.backgroundColor = new Color(0.08f, 0.11f, 0.16f, 0.34f);
                        break;
                }
            }

            if (targetWindow != null && _windowBg != null)
            {
                _windowBg.style.backgroundImage = new StyleBackground(targetWindow);
            }

            if (targetClock != null && _ticTacImage != null)
            {
                _ticTacImage.image = targetClock;
            }
        }

        public void ShowStampFeedback(LoanDecision decision, bool isCorrect, string detailText)
        {
            string stampText;
            Color stampColor;
            switch (decision)
            {
                case LoanDecision.Approve:
                    stampText = "APROBADO";
                    stampColor = new Color(0.18f, 0.50f, 0.26f, 1f);
                    break;
                case LoanDecision.Deny:
                    stampText = "DENEGADO";
                    stampColor = new Color(0.66f, 0.18f, 0.16f, 1f);
                    break;
                case LoanDecision.EscalateToSuperior:
                    stampText = "ESCALADO";
                    stampColor = new Color(0.72f, 0.46f, 0.12f, 1f);
                    break;
                default:
                    stampText = "DEVUELTO";
                    stampColor = new Color(0.18f, 0.40f, 0.66f, 1f);
                    break;
            }

            _stampFeedbackBadge.text = isCorrect ? stampText : $"{stampText} · ERROR";
            _stampFeedbackBadge.style.color = stampColor;
            SetBorder(_stampFeedbackBadge, 4, 4, 4, 4, stampColor);
            _stampFeedbackDetail.text = detailText;
            _stampFeedbackOverlay.style.display = DisplayStyle.Flex;
        }

        public void HideStampFeedback()
        {
            _stampFeedbackOverlay.style.display = DisplayStyle.None;
        }

        public void SetTicTacSpeech(string message)
        {
            _ticTacSpeechLabel.text = message;
        }

        public void SetDayTimerNormalized(float normalized01)
        {
            float clamped = Mathf.Clamp01(normalized01);
            _dayTimerFill.style.width = new Length(clamped * 100f, LengthUnit.Percent);
            _dayTimerFill.style.backgroundColor = clamped < 0.25f
                ? new Color(0.88f, 0.28f, 0.22f, 1f)
                : new Color(0.94f, 0.76f, 0.32f, 1f);
        }

        public void SetStampButtonsInteractable(bool interactable)
        {
            _approveButton.SetEnabled(interactable);
            _denyButton.SetEnabled(interactable);
            _returnButton.SetEnabled(interactable);
            if (!interactable)
            {
                _escalateButton.SetEnabled(false);
            }
        }

        public void ShowLoanCase(LoanCase loanCase, int currentIndex, int totalCases)
        {
            _workspace.Clear();
            _activeDraggables.Clear();
            HideStampFeedback();
            _caseCounterLabel.text = $"Expediente {currentIndex}/{totalCases} · {loanCase.CaseId} · {loanCase.ApplicantName}";

            Label hint = CreateLabel("Arrastra los documentos para revisarlos y luego estampa tu decisión.", 11, new Color(0.95f, 0.89f, 0.76f, 0.82f), FontStyle.Italic);
            hint.style.position = Position.Absolute;
            hint.style.bottom = 6;
            hint.style.left = 10;
            hint.pickingMode = PickingMode.Ignore;
            _workspace.Add(hint);

            for (int i = 0; i < loanCase.Documents.Count; i++)
            {
                LoanDocument doc = loanCase.Documents[i];
                VisualElement card = BuildDocumentCard(doc, loanCase.RequestedAmount, i);
                _workspace.Add(card);
                _activeDraggables.Add(new DraggableDocumentView(card, _workspace, () => OnDocumentPickedUp?.Invoke()));
            }
        }

        public void ClearWorkspace(string statusText)
        {
            _workspace.Clear();
            _activeDraggables.Clear();
            HideStampFeedback();
            _caseCounterLabel.text = statusText;
        }

        private VisualElement BuildDocumentCard(LoanDocument doc, int requestedAmount, int index)
        {
            Color paperColor = GetPaperColor(doc.Type);
            VisualElement card = CreateCard(paperColor, new Color(0.32f, 0.24f, 0.16f, 0.9f), 2);
            card.style.position = Position.Absolute;
            card.style.width = 278;
            card.style.minHeight = 178;
            card.style.left = 20 + index * 205;
            card.style.top = 18 + (index % 2) * 34;
            card.style.paddingLeft = 12;
            card.style.paddingRight = 12;
            card.style.paddingTop = 10;
            card.style.paddingBottom = 10;

            Label typeLbl = CreateLabel(VerticalSliceCatalog.GetDocumentTypeLabel(doc.Type), 11, new Color(0.38f, 0.22f, 0.10f, 1f), FontStyle.Bold);
            SetBorder(typeLbl, 0, 0, 1, 0, new Color(0.45f, 0.32f, 0.20f, 0.5f));
            typeLbl.style.paddingBottom = 4;
            card.Add(typeLbl);

            Label holderLbl = CreateLabel($"Titular: {doc.HolderName}", 12, new Color(0.18f, 0.14f, 0.11f, 1f), FontStyle.Bold);
            holderLbl.style.marginTop = 6;
            card.Add(holderLbl);

            Label numberLbl = CreateLabel($"N.º: {doc.DocumentNumber}", 11, new Color(0.30f, 0.24f, 0.18f, 1f), FontStyle.Normal);
            card.Add(numberLbl);

            if (doc.Type == DocumentType.ApplicationLetter)
            {
                Label amountLbl = CreateLabel($"Monto solicitado: ${requestedAmount:N0}", 11, new Color(0.16f, 0.36f, 0.20f, 1f), FontStyle.Bold);
                amountLbl.style.marginTop = 2;
                card.Add(amountLbl);
            }

            Label summaryLbl = CreateLabel(doc.Summary, 11, new Color(0.24f, 0.19f, 0.14f, 1f), FontStyle.Normal);
            summaryLbl.style.whiteSpace = WhiteSpace.Normal;
            summaryLbl.style.marginTop = 6;
            card.Add(summaryLbl);

            if (doc.HasForgeryFlag)
            {
                card.Add(CreateWarningStamp("ALERTA DE FALSIFICACIÓN", new Color(0.72f, 0.16f, 0.14f, 1f)));
            }
            else if (doc.IsExpired)
            {
                card.Add(CreateWarningStamp("DOCUMENTO VENCIDO", new Color(0.72f, 0.42f, 0.10f, 1f)));
            }
            else if (doc.IsMissing)
            {
                card.Add(CreateWarningStamp("DOCUMENTO FALTANTE", new Color(0.20f, 0.38f, 0.64f, 1f)));
            }

            return card;
        }

        private static Label CreateWarningStamp(string text, Color color)
        {
            Label stamp = new Label(text);
            stamp.style.marginTop = 8;
            stamp.style.paddingLeft = 6;
            stamp.style.paddingRight = 6;
            stamp.style.paddingTop = 2;
            stamp.style.paddingBottom = 2;
            stamp.style.fontSize = 10;
            stamp.style.unityFontStyleAndWeight = FontStyle.Bold;
            stamp.style.color = color;
            SetBorder(stamp, 2, 2, 2, 2, color);
            stamp.style.alignSelf = Align.FlexStart;
            return stamp;
        }

        private static Color GetPaperColor(DocumentType type)
        {
            switch (type)
            {
                case DocumentType.Passport:
                    return new Color(0.84f, 0.89f, 0.94f, 1f);
                case DocumentType.Identification:
                    return new Color(0.92f, 0.91f, 0.83f, 1f);
                case DocumentType.IncomeCertificate:
                case DocumentType.ResidenceCertificate:
                case DocumentType.GuarantorCertificate:
                    return new Color(0.94f, 0.92f, 0.84f, 1f);
                default:
                    return new Color(0.98f, 0.94f, 0.85f, 1f);
            }
        }

        public void ShowWindowEvent(string title, string body)
        {
            _eventToastTitle.text = title;
            _eventToastBody.text = body;
            _eventToast.style.display = DisplayStyle.Flex;
        }

        public void HideWindowEvent()
        {
            _eventToast.style.display = DisplayStyle.None;
        }

        public void ToggleManual(bool? forceState = null)
        {
            bool currentlyOpen = _manualDrawer.style.display == DisplayStyle.Flex;
            bool next = forceState ?? !currentlyOpen;
            _manualDrawer.style.display = next ? DisplayStyle.Flex : DisplayStyle.None;
        }

        public void ShowMorningModal(GameSessionState state, ActConfiguration act, Action<WorkdayChoice> onChoose)
        {
            _modalCard.Clear();
            _modalBackdrop.style.display = DisplayStyle.Flex;

            Label title = CreateLabel(
                $"{VerticalSliceCatalog.GetActDisplayName(state.CurrentAct)} — {VerticalSliceCatalog.GetDayDisplayName(state.CurrentDay)}",
                20,
                new Color(0.24f, 0.14f, 0.08f, 1f),
                FontStyle.Bold);
            _modalCard.Add(title);

            Label body = CreateLabel(
                VerticalSliceCatalog.GetMorningGreeting(state.CurrentAct, state.CurrentDay),
                14,
                new Color(0.30f, 0.22f, 0.15f, 1f),
                FontStyle.Normal);
            body.style.whiteSpace = WhiteSpace.Normal;
            body.style.marginTop = 10;
            _modalCard.Add(body);

            Button fullBtn = CreateStyledButton(
                $"Trabajar día completo  (+${act.BaseFullShiftPay} + bonos | Salud {act.FullShiftDelta.PhysicalHealth}/{act.FullShiftDelta.MentalHealth})",
                new Color(0.22f, 0.48f, 0.28f, 1f),
                new Color(0.14f, 0.30f, 0.16f, 1f),
                new Color(0.99f, 0.96f, 0.89f, 1f));
            fullBtn.style.marginTop = 18;
            fullBtn.style.height = 44;
            fullBtn.clicked += () =>
            {
                HideModal();
                onChoose?.Invoke(WorkdayChoice.FullShift);
            };
            _modalCard.Add(fullBtn);

            Button skipBtn = CreateStyledButton(
                $"Saltar día de trabajo  (+${act.BaseSkipShiftPay} | Salud +{act.SkipShiftDelta.PhysicalHealth}/+{act.SkipShiftDelta.MentalHealth})",
                new Color(0.46f, 0.36f, 0.24f, 1f),
                new Color(0.28f, 0.20f, 0.12f, 1f),
                new Color(0.99f, 0.96f, 0.89f, 1f));
            skipBtn.style.marginTop = 10;
            skipBtn.style.height = 44;
            skipBtn.clicked += () =>
            {
                HideModal();
                onChoose?.Invoke(WorkdayChoice.SkipShift);
            };
            _modalCard.Add(skipBtn);
        }

        public void ShowPersonalLetterModal(PersonalLetterEntry letter, Action onPostpone)
        {
            _modalCard.Clear();
            _modalBackdrop.style.display = DisplayStyle.Flex;

            Label title = CreateLabel($"{letter.Title} — {letter.Sender}", 19, new Color(0.28f, 0.16f, 0.08f, 1f), FontStyle.Bold);
            _modalCard.Add(title);

            Label body = CreateLabel(
                $"{letter.Body}\n\nTic Tac murmura: {letter.TicTacRemark}",
                13,
                new Color(0.28f, 0.20f, 0.14f, 1f),
                FontStyle.Normal);
            body.style.whiteSpace = WhiteSpace.Normal;
            body.style.marginTop = 12;
            _modalCard.Add(body);

            Button postponeBtn = CreateStyledButton(
                "Estampar «MAÑANA» y continuar",
                new Color(0.58f, 0.36f, 0.16f, 1f),
                new Color(0.32f, 0.20f, 0.08f, 1f),
                new Color(0.99f, 0.96f, 0.89f, 1f));
            postponeBtn.style.marginTop = 18;
            postponeBtn.style.height = 42;
            postponeBtn.clicked += () =>
            {
                HideModal();
                onPostpone?.Invoke();
            };
            _modalCard.Add(postponeBtn);
        }

        public void ShowPostponedArchiveModal(IReadOnlyList<PostponedLetterRecord> letters, Action onClose)
        {
            _modalCard.Clear();
            _modalBackdrop.style.display = DisplayStyle.Flex;

            Label title = CreateLabel("Bandeja «MAÑANA»", 20, new Color(0.28f, 0.16f, 0.08f, 1f), FontStyle.Bold);
            _modalCard.Add(title);

            if (letters == null || letters.Count == 0)
            {
                Label emptyLbl = CreateLabel(
                    "Todavía no hay cartas personales pospuestas en esta bandeja.",
                    13,
                    new Color(0.34f, 0.25f, 0.18f, 1f),
                    FontStyle.Italic);
                emptyLbl.style.marginTop = 12;
                _modalCard.Add(emptyLbl);
            }
            else
            {
                for (int i = 0; i < letters.Count; i++)
                {
                    PostponedLetterRecord rec = letters[i];
                    Label row = CreateLabel(
                        $"• {rec.Title} — {VerticalSliceCatalog.GetActDisplayName(rec.Act)} (Día {rec.ElapsedCalendarDays})",
                        13,
                        new Color(0.26f, 0.18f, 0.12f, 1f),
                        FontStyle.Normal);
                    row.style.whiteSpace = WhiteSpace.Normal;
                    row.style.marginTop = 6;
                    _modalCard.Add(row);
                }
            }

            Button closeBtn = CreateStyledButton(
                "Cerrar bandeja",
                new Color(0.42f, 0.26f, 0.14f, 1f),
                new Color(0.24f, 0.14f, 0.08f, 1f),
                new Color(0.98f, 0.93f, 0.82f, 1f));
            closeBtn.style.marginTop = 18;
            closeBtn.style.height = 38;
            closeBtn.clicked += () =>
            {
                HideModal();
                onClose?.Invoke();
            };
            _modalCard.Add(closeBtn);
        }

        public void ShowActInterludeModal(
            ActInterludeNarrative interlude,
            ActTransitionInfo transition,
            Action onContinue)
        {
            _modalCard.Clear();
            _modalBackdrop.style.display = DisplayStyle.Flex;

            Label caption = CreateLabel(interlude.TimeJumpCaption, 12, new Color(0.52f, 0.34f, 0.16f, 1f), FontStyle.Italic);
            _modalCard.Add(caption);

            Label title = CreateLabel(interlude.Headline, 22, new Color(0.22f, 0.14f, 0.08f, 1f), FontStyle.Bold);
            title.style.marginTop = 4;
            _modalCard.Add(title);

            Label body = CreateLabel(interlude.Body, 14, new Color(0.28f, 0.20f, 0.14f, 1f), FontStyle.Normal);
            body.style.whiteSpace = WhiteSpace.Normal;
            body.style.marginTop = 12;
            _modalCard.Add(body);

            Label memo = CreateLabel(
                $"{interlude.CorporateMemo}\n\nTecho máximo de salud: {transition.NewMaxHealthCap}% · Días acumulados: {transition.ElapsedCalendarDays}",
                12,
                new Color(0.40f, 0.22f, 0.14f, 1f),
                FontStyle.Bold);
            memo.style.whiteSpace = WhiteSpace.Normal;
            memo.style.marginTop = 12;
            memo.style.paddingLeft = 10;
            memo.style.paddingRight = 10;
            memo.style.paddingTop = 8;
            memo.style.paddingBottom = 8;
            memo.style.backgroundColor = new Color(0.89f, 0.82f, 0.68f, 0.9f);
            SetBorder(memo, 1, 1, 1, 1, new Color(0.52f, 0.36f, 0.22f, 0.8f));
            _modalCard.Add(memo);

            Button continueBtn = CreateStyledButton(
                "Continuar",
                new Color(0.30f, 0.22f, 0.16f, 1f),
                new Color(0.16f, 0.11f, 0.08f, 1f),
                new Color(0.98f, 0.94f, 0.86f, 1f));
            continueBtn.style.marginTop = 18;
            continueBtn.style.height = 42;
            continueBtn.clicked += () =>
            {
                HideModal();
                onContinue?.Invoke();
            };
            _modalCard.Add(continueBtn);
        }

        public void ShowWeekendModal(
            GameSessionState state,
            ActConfiguration act,
            IReadOnlyList<WeekendActivity> activities,
            Action<WeekendActivity> onSelect)
        {
            _modalCard.Clear();
            _modalBackdrop.style.display = DisplayStyle.Flex;

            Label title = CreateLabel("Fin de semana", 20, new Color(0.24f, 0.14f, 0.08f, 1f), FontStyle.Bold);
            _modalCard.Add(title);

            Label subtitle = CreateLabel(
                $"Elige una oportunidad antes de cubrir los gastos semanales (${act.WeeklyLivingCost}).",
                13,
                new Color(0.32f, 0.22f, 0.15f, 1f),
                FontStyle.Normal);
            subtitle.style.whiteSpace = WhiteSpace.Normal;
            subtitle.style.marginTop = 6;
            _modalCard.Add(subtitle);

            for (int i = 0; i < activities.Count; i++)
            {
                WeekendActivity activity = activities[i];
                bool affordable = state.Stats.CanAfford(activity.MoneyCost);
                string costText = activity.MoneyCost > 0 ? $"Costo: ${activity.MoneyCost}" : "Gratis";
                string labelText = $"{activity.Title}  —  {costText}\n{activity.Description}";

                Button optBtn = CreateStyledButton(
                    labelText,
                    affordable ? new Color(0.34f, 0.24f, 0.16f, 1f) : new Color(0.45f, 0.42f, 0.39f, 0.7f),
                    new Color(0.22f, 0.15f, 0.10f, 1f),
                    new Color(0.98f, 0.94f, 0.86f, 1f));
                optBtn.style.marginTop = 10;
                optBtn.style.minHeight = 56;
                optBtn.style.unityTextAlign = TextAnchor.MiddleLeft;
                optBtn.style.paddingLeft = 14;
                optBtn.style.whiteSpace = WhiteSpace.Normal;
                optBtn.SetEnabled(affordable);

                WeekendActivity captured = activity;
                optBtn.clicked += () =>
                {
                    HideModal();
                    onSelect?.Invoke(captured);
                };
                _modalCard.Add(optBtn);
            }
        }

        public void ShowSilentDeskClimax(
            GameSessionState state,
            Action onInspectTray,
            Action onLookOutWindow)
        {
            _workspace.Clear();
            _activeDraggables.Clear();
            HideStampFeedback();
            _caseCounterLabel.text = "Bandeja vacía · El tiempo se detuvo";

            VisualElement noteCard = CreateCard(new Color(0.90f, 0.88f, 0.84f, 0.95f), new Color(0.36f, 0.34f, 0.34f, 0.9f), 2);
            noteCard.style.position = Position.Absolute;
            noteCard.style.left = new Length(14, LengthUnit.Percent);
            noteCard.style.top = new Length(16, LengthUnit.Percent);
            noteCard.style.width = new Length(72, LengthUnit.Percent);
            noteCard.style.paddingLeft = 22;
            noteCard.style.paddingRight = 22;
            noteCard.style.paddingTop = 18;
            noteCard.style.paddingBottom = 18;

            Label heading = CreateLabel("No llegan más correos.", 20, new Color(0.18f, 0.18f, 0.22f, 1f), FontStyle.Bold);
            noteCard.Add(heading);

            Label sub = CreateLabel(
                $"Por primera vez en todo el juego, Tic Tac guardó silencio. Has clasificado {state.TotalCasesProcessed} expedientes y dejaste {state.PostponedPersonalItems} recuerdos en la bandeja «MAÑANA».",
                13,
                new Color(0.28f, 0.26f, 0.28f, 1f),
                FontStyle.Normal);
            sub.style.whiteSpace = WhiteSpace.Normal;
            sub.style.marginTop = 10;
            noteCard.Add(sub);

            VisualElement row = new VisualElement();
            row.style.flexDirection = FlexDirection.Row;
            row.style.marginTop = 16;

            Button trayBtn = CreateStyledButton(
                "Revisar bandeja «MAÑANA»",
                new Color(0.38f, 0.34f, 0.32f, 1f),
                new Color(0.20f, 0.18f, 0.18f, 1f),
                new Color(0.96f, 0.94f, 0.90f, 1f));
            trayBtn.style.height = 38;
            trayBtn.style.flexGrow = 1f;
            trayBtn.style.marginRight = 8;
            trayBtn.clicked += () => onInspectTray?.Invoke();

            Button windowBtn = CreateStyledButton(
                "Mirar por la ventana",
                new Color(0.20f, 0.24f, 0.34f, 1f),
                new Color(0.10f, 0.12f, 0.18f, 1f),
                new Color(0.96f, 0.94f, 0.90f, 1f));
            windowBtn.style.height = 38;
            windowBtn.style.flexGrow = 1f;
            windowBtn.clicked += () => onLookOutWindow?.Invoke();

            row.Add(trayBtn);
            row.Add(windowBtn);
            noteCard.Add(row);
            _workspace.Add(noteCard);
        }

        public void ShowEndingModal(GameSessionState state, EndingVariant variant, Action onRestart)
        {
            _modalCard.Clear();
            _modalBackdrop.style.display = DisplayStyle.Flex;

            EndingNarrative narrative = VerticalSliceCatalog.GetEndingNarrative(variant);
            Label title = CreateLabel(narrative.Title, 22, new Color(0.20f, 0.16f, 0.16f, 1f), FontStyle.Bold);
            _modalCard.Add(title);

            Label body = CreateLabel(narrative.Body, 14, new Color(0.28f, 0.22f, 0.19f, 1f), FontStyle.Normal);
            body.style.whiteSpace = WhiteSpace.Normal;
            body.style.marginTop = 12;
            _modalCard.Add(body);

            Label statsSummary = CreateLabel(
                $"Resumen vital:\n" +
                $"• Días transcurridos: {state.ElapsedCalendarDays}\n" +
                $"• Expedientes clasificados: {state.TotalCasesProcessed} ({state.TotalCorrectCases} correctos)\n" +
                $"• Días trabajados / saltados: {state.FullDaysWorked} / {state.DaysSkipped}\n" +
                $"• Recuerdos pospuestos en «MAÑANA»: {state.PostponedPersonalItems}\n" +
                $"• Saldo final: ${state.Stats.Money} | Salud: {state.Stats.PhysicalHealth}/{state.Stats.MentalHealth} | Vínculos: {state.Stats.Bonds}",
                12,
                new Color(0.32f, 0.25f, 0.20f, 1f),
                FontStyle.Normal);
            statsSummary.style.whiteSpace = WhiteSpace.Normal;
            statsSummary.style.marginTop = 14;
            _modalCard.Add(statsSummary);

            Button restartBtn = CreateStyledButton(
                "Volver a empezar",
                new Color(0.30f, 0.24f, 0.20f, 1f),
                new Color(0.16f, 0.12f, 0.10f, 1f),
                new Color(0.98f, 0.94f, 0.86f, 1f));
            restartBtn.style.marginTop = 18;
            restartBtn.style.height = 42;
            restartBtn.clicked += () =>
            {
                HideModal();
                onRestart?.Invoke();
            };
            _modalCard.Add(restartBtn);
        }

        public void UpdateMuteButton(bool isMuted)
        {
            if (_muteButton != null)
            {
                _muteButton.text = isMuted ? "Sonido: OFF" : "Sonido: ON";
            }
        }

        public void ShowMainMenuModal(
            bool hasSave,
            GameSaveSnapshot savePreview,
            int highestUnlockedAct,
            bool isMuted,
            Action onContinue,
            Action onNewGame,
            Action<SeasonAct> onSelectAct,
            Action onToggleMute)
        {
            _modalCard.Clear();
            _modalBackdrop.style.display = DisplayStyle.Flex;

            Label title = CreateLabel("TIC TAC", 32, new Color(0.24f, 0.14f, 0.08f, 1f), FontStyle.Bold);
            title.style.unityTextAlign = TextAnchor.MiddleCenter;
            _modalCard.Add(title);

            Label subtitle = CreateLabel(
                "Una historia sobre el valor del tiempo",
                14,
                new Color(0.36f, 0.24f, 0.15f, 1f),
                FontStyle.Italic);
            subtitle.style.unityTextAlign = TextAnchor.MiddleCenter;
            subtitle.style.marginTop = 4;
            _modalCard.Add(subtitle);

            bool canContinue = hasSave && savePreview != null && !savePreview.isTimeStopped;
            if (canContinue)
            {
                int safeAct = Mathf.Clamp(savePreview.actIndex, 0, 3);
                string actName = VerticalSliceCatalog.GetActDisplayName((SeasonAct)safeAct);
                Button continueBtn = CreateStyledButton(
                    $"Continuar partida  ({actName} · Semana {savePreview.weekInAct} · ${savePreview.money})",
                    new Color(0.22f, 0.48f, 0.28f, 1f),
                    new Color(0.14f, 0.30f, 0.16f, 1f),
                    new Color(0.99f, 0.96f, 0.89f, 1f));
                continueBtn.style.marginTop = 18;
                continueBtn.style.height = 44;
                continueBtn.clicked += () =>
                {
                    HideModal();
                    onContinue?.Invoke();
                };
                _modalCard.Add(continueBtn);
            }

            Button newGameBtn = CreateStyledButton(
                "Nueva partida",
                new Color(0.46f, 0.29f, 0.15f, 1f),
                new Color(0.26f, 0.15f, 0.08f, 1f),
                new Color(0.99f, 0.96f, 0.89f, 1f));
            newGameBtn.style.marginTop = canContinue ? 10 : 18;
            newGameBtn.style.height = 42;
            newGameBtn.clicked += () =>
            {
                HideModal();
                onNewGame?.Invoke();
            };
            _modalCard.Add(newGameBtn);

            Label chapterTitle = CreateLabel("Selección de acto", 12, new Color(0.32f, 0.22f, 0.15f, 1f), FontStyle.Bold);
            chapterTitle.style.marginTop = 16;
            _modalCard.Add(chapterTitle);

            VisualElement chapterRow = new VisualElement();
            chapterRow.style.flexDirection = FlexDirection.Row;
            chapterRow.style.justifyContent = Justify.SpaceBetween;
            chapterRow.style.marginTop = 6;

            string[] shortLabels = { "Acto I", "Acto II", "Acto III", "Acto IV" };
            for (int i = 0; i < 4; i++)
            {
                bool unlocked = i <= highestUnlockedAct;
                SeasonAct actValue = (SeasonAct)i;
                Button actBtn = CreateStyledButton(
                    unlocked ? shortLabels[i] : $"{shortLabels[i]} (Bloq.)",
                    unlocked ? new Color(0.34f, 0.24f, 0.16f, 1f) : new Color(0.48f, 0.44f, 0.40f, 0.65f),
                    new Color(0.22f, 0.15f, 0.10f, 1f),
                    new Color(0.98f, 0.94f, 0.86f, 1f));
                actBtn.style.flexGrow = 1f;
                actBtn.style.height = 36;
                actBtn.style.fontSize = 11;
                actBtn.style.marginLeft = i == 0 ? 0 : 6;
                actBtn.style.opacity = unlocked ? 1f : 0.6f;
                actBtn.SetEnabled(unlocked);
                actBtn.clicked += () =>
                {
                    HideModal();
                    onSelectAct?.Invoke(actValue);
                };
                chapterRow.Add(actBtn);
            }

            _modalCard.Add(chapterRow);

            Button muteBtn = CreateStyledButton(
                isMuted ? "Sonido: Silenciado" : "Sonido: Activado",
                new Color(0.30f, 0.26f, 0.22f, 1f),
                new Color(0.18f, 0.14f, 0.11f, 1f),
                new Color(0.96f, 0.92f, 0.84f, 1f));
            muteBtn.style.marginTop = 14;
            muteBtn.style.height = 34;
            muteBtn.clicked += () => onToggleMute?.Invoke();
            _modalCard.Add(muteBtn);
        }

        public void ShowPauseModal(
            bool isMuted,
            Action onResume,
            Action onToggleMute,
            Action onReturnToMenu)
        {
            _modalCard.Clear();
            _modalBackdrop.style.display = DisplayStyle.Flex;

            Label title = CreateLabel("Pausa", 22, new Color(0.24f, 0.14f, 0.08f, 1f), FontStyle.Bold);
            _modalCard.Add(title);

            Label body = CreateLabel(
                "El tiempo del día está en pausa. Tu progreso se guarda automáticamente al comenzar cada jornada y al cerrar cada semana.",
                13,
                new Color(0.32f, 0.22f, 0.15f, 1f),
                FontStyle.Normal);
            body.style.whiteSpace = WhiteSpace.Normal;
            body.style.marginTop = 8;
            _modalCard.Add(body);

            Button resumeBtn = CreateStyledButton(
                "Reanudar",
                new Color(0.22f, 0.48f, 0.28f, 1f),
                new Color(0.14f, 0.30f, 0.16f, 1f),
                new Color(0.99f, 0.96f, 0.89f, 1f));
            resumeBtn.style.marginTop = 16;
            resumeBtn.style.height = 40;
            resumeBtn.clicked += () =>
            {
                HideModal();
                onResume?.Invoke();
            };
            _modalCard.Add(resumeBtn);

            Button muteBtn = CreateStyledButton(
                isMuted ? "Sonido: Silenciado" : "Sonido: Activado",
                new Color(0.34f, 0.28f, 0.22f, 1f),
                new Color(0.18f, 0.14f, 0.11f, 1f),
                new Color(0.96f, 0.92f, 0.84f, 1f));
            muteBtn.style.marginTop = 10;
            muteBtn.style.height = 38;
            muteBtn.clicked += () => onToggleMute?.Invoke();
            _modalCard.Add(muteBtn);

            Button menuBtn = CreateStyledButton(
                "Guardar y volver al menú",
                new Color(0.46f, 0.28f, 0.18f, 1f),
                new Color(0.24f, 0.14f, 0.08f, 1f),
                new Color(0.99f, 0.96f, 0.89f, 1f));
            menuBtn.style.marginTop = 10;
            menuBtn.style.height = 38;
            menuBtn.clicked += () =>
            {
                HideModal();
                onReturnToMenu?.Invoke();
            };
            _modalCard.Add(menuBtn);
        }

        public void HideModal()
        {
            _modalBackdrop.style.display = DisplayStyle.None;
        }

        private static VisualElement CreateCard(Color bg, Color border, float borderWidth)
        {
            VisualElement el = new VisualElement();
            el.style.backgroundColor = bg;
            SetBorder(el, borderWidth, borderWidth, borderWidth, borderWidth, border);
            SetRadius(el, 6);
            return el;
        }

        private static Label CreateLabel(string text, int fontSize, Color color, FontStyle style)
        {
            Label label = new Label(text);
            label.style.fontSize = fontSize;
            label.style.color = color;
            label.style.unityFontStyleAndWeight = style;
            return label;
        }

        private static Button CreateStyledButton(string text, Color bg, Color border, Color textColor)
        {
            Button btn = new Button();
            btn.text = text;
            btn.style.backgroundColor = bg;
            btn.style.color = textColor;
            btn.style.unityFontStyleAndWeight = FontStyle.Bold;
            SetBorder(btn, 2, 2, 2, 2, border);
            SetRadius(btn, 5);
            return btn;
        }

        private static void SetBorder(VisualElement el, float top, float right, float bottom, float left, Color color)
        {
            el.style.borderTopWidth = top;
            el.style.borderRightWidth = right;
            el.style.borderBottomWidth = bottom;
            el.style.borderLeftWidth = left;
            el.style.borderTopColor = color;
            el.style.borderRightColor = color;
            el.style.borderBottomColor = color;
            el.style.borderLeftColor = color;
        }

        private static void SetRadius(VisualElement el, float radius)
        {
            el.style.borderTopLeftRadius = radius;
            el.style.borderTopRightRadius = radius;
            el.style.borderBottomLeftRadius = radius;
            el.style.borderBottomRightRadius = radius;
        }
    }
}
