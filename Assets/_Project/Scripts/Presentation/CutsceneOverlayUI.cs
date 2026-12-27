using System;
using System.Collections.Generic;
using ElServicio.Domain;
using UnityEngine;
using UnityEngine.UIElements;

namespace ElServicio.Presentation
{
    public sealed class CutsceneOverlayUI
    {
        private enum LineStage
        {
            IntroCard,
            PreSfx,
            Speaking,
            PostSfx,
            PauseAfter,
            Completed
        }

        private sealed class ActiveBubbleRefs
        {
            public CutsceneSpeakerRole Role;
            public bool IsIncomingCall;
            public Label TextLabel;
            public Label DurationLabel;
            public Label CallStatusLabel;
            public VisualElement ProgressFill;
            public readonly List<VisualElement> WaveBars = new List<VisualElement>();
            public readonly List<float> BarBaseHeights = new List<float>();
        }

        private static readonly Color IvoryText = new Color(0.97f, 0.95f, 0.91f, 1f);
        private static readonly Color GoldAccent = new Color(0.91f, 0.72f, 0.29f, 1f);
        private static readonly Color GoldMuted = new Color(0.76f, 0.64f, 0.36f, 1f);
        private static readonly Color MutedText = new Color(0.66f, 0.71f, 0.80f, 1f);
        private static readonly Color ProtagonistGreen = new Color(0.28f, 0.76f, 0.54f, 1f);
        private static readonly Color AgencyCyan = new Color(0.46f, 0.82f, 0.96f, 1f);
        private static readonly Color DoormanAmber = new Color(0.95f, 0.66f, 0.28f, 1f);
        private static readonly Color AlertRed = new Color(0.92f, 0.33f, 0.29f, 1f);
        private static readonly Color LetterboxColor = new Color(0.014f, 0.018f, 0.032f, 1f);
        private static readonly Color BorderGoldSubtle = new Color(0.91f, 0.72f, 0.29f, 0.36f);

        private const float IntroCardDuration = 1.5f;
        private const float DefaultCharsPerSecond = 44f;
        private const int WaveBarCount = 14;

        private CutsceneDefinition _cutscene;
        private CutsceneAudioPlayer _audioPlayer;
        private TicTacAudioController _ticTacAudio;
        private GameSettingsData _settings;
        private Action _onFinished;

        private Texture2D _vignetteTexture;
        private VisualElement _bgLayer;
        private VisualElement _introCard;
        private VisualElement _phoneFrame;
        private VisualElement _chatHeader;
        private VisualElement _avatarCircle;
        private Label _avatarLabel;
        private Label _headerNameLabel;
        private Label _headerStatusLabel;
        private ScrollView _chatScroll;
        private VisualElement _tickPulseDot;
        private readonly List<VisualElement> _progressDots = new List<VisualElement>();

        private ActiveBubbleRefs _activeBubble;
        private int _lineIndex;
        private LineStage _stage;
        private float _stageTimer;
        private float _revealDuration;
        private float _revealElapsed;
        private float _currentClipDuration;
        private float _sceneElapsed;
        private float _estimatedTotalDuration;
        private float _tickPulseAmount;
        private int _scrollToBottomFrames;
        private bool _textFullyRevealed;

        public VisualElement Build(
            CutsceneDefinition cutscene,
            CutsceneAudioPlayer audioPlayer,
            TicTacAudioController ticTacAudio,
            GameSettingsData settings,
            Action onFinished)
        {
            _cutscene = cutscene;
            _audioPlayer = audioPlayer;
            _ticTacAudio = ticTacAudio;
            _settings = settings;
            _onFinished = onFinished;

            _lineIndex = 0;
            _stage = LineStage.IntroCard;
            _stageTimer = IntroCardDuration;
            _sceneElapsed = 0f;
            _tickPulseAmount = 0f;
            _scrollToBottomFrames = 0;
            _textFullyRevealed = false;
            _activeBubble = null;
            _estimatedTotalDuration = Mathf.Max(14f, cutscene.Lines.Count * 6.0f);
            _progressDots.Clear();

            EnsureVignetteTexture();

            VisualElement root = new VisualElement();
            root.style.position = Position.Absolute;
            root.style.left = 0;
            root.style.right = 0;
            root.style.top = 0;
            root.style.bottom = 0;
            root.style.backgroundColor = LetterboxColor;
            root.style.overflow = Overflow.Hidden;
            root.RegisterCallback<PointerDownEvent>(evt =>
            {
                if (evt.button == 0)
                {
                    HandleAdvanceInput();
                }
            });

            // Background key art with Ken Burns slow zoom
            _bgLayer = new VisualElement();
            _bgLayer.style.position = Position.Absolute;
            _bgLayer.style.left = 0;
            _bgLayer.style.right = 0;
            _bgLayer.style.top = 0;
            _bgLayer.style.bottom = 0;
            Texture2D bgTex = Resources.Load<Texture2D>(cutscene.BackgroundResourcePath);
            if (bgTex != null)
            {
                _bgLayer.style.backgroundImage = new StyleBackground(bgTex);
                _bgLayer.style.backgroundSize = new BackgroundSize(BackgroundSizeType.Cover);
                _bgLayer.style.backgroundPositionX = new BackgroundPosition(BackgroundPositionKeyword.Center);
                _bgLayer.style.backgroundPositionY = new BackgroundPosition(BackgroundPositionKeyword.Center);
            }
            else
            {
                _bgLayer.style.backgroundColor = new Color(0.04f, 0.05f, 0.09f, 1f);
            }
            root.Add(_bgLayer);

            // Noir vignette
            VisualElement vignette = new VisualElement();
            vignette.style.position = Position.Absolute;
            vignette.style.left = 0;
            vignette.style.right = 0;
            vignette.style.top = 0;
            vignette.style.bottom = 0;
            vignette.style.backgroundImage = new StyleBackground(_vignetteTexture);
            vignette.style.backgroundSize = new BackgroundSize(BackgroundSizeType.Cover);
            vignette.pickingMode = PickingMode.Ignore;
            root.Add(vignette);

            // Main vertical layout (letterbox top / stage / letterbox bottom)
            VisualElement frame = new VisualElement();
            frame.style.position = Position.Absolute;
            frame.style.left = 0;
            frame.style.right = 0;
            frame.style.top = 0;
            frame.style.bottom = 0;
            frame.style.flexDirection = FlexDirection.Column;
            frame.style.justifyContent = Justify.SpaceBetween;
            root.Add(frame);

            // Top letterbox bar
            VisualElement topBar = new VisualElement();
            topBar.style.height = 44f;
            topBar.style.paddingLeft = 24f;
            topBar.style.paddingRight = 24f;
            topBar.style.backgroundColor = LetterboxColor;
            topBar.style.borderBottomWidth = 1f;
            topBar.style.borderBottomColor = BorderGoldSubtle;
            topBar.style.flexDirection = FlexDirection.Row;
            topBar.style.justifyContent = Justify.SpaceBetween;
            topBar.style.alignItems = Align.Center;
            topBar.style.flexShrink = 0f;

            VisualElement topLeft = new VisualElement();
            topLeft.style.flexDirection = FlexDirection.Row;
            topLeft.style.alignItems = Align.Center;

            _tickPulseDot = new VisualElement();
            _tickPulseDot.style.width = 8f;
            _tickPulseDot.style.height = 8f;
            _tickPulseDot.style.marginRight = 8f;
            _tickPulseDot.style.borderTopLeftRadius = 4f;
            _tickPulseDot.style.borderTopRightRadius = 4f;
            _tickPulseDot.style.borderBottomLeftRadius = 4f;
            _tickPulseDot.style.borderBottomRightRadius = 4f;
            _tickPulseDot.style.backgroundColor = GoldAccent;
            topLeft.Add(_tickPulseDot);

            Label eyebrow = new Label(cutscene.ChapterEyebrow);
            eyebrow.style.fontSize = 11;
            eyebrow.style.unityFontStyleAndWeight = FontStyle.Bold;
            eyebrow.style.color = GoldAccent;
            eyebrow.style.letterSpacing = 2.6f;
            topLeft.Add(eyebrow);
            topBar.Add(topLeft);

            Button skipBtn = new Button(HandleSkipInput) { text = "Saltar [Esc]" };
            skipBtn.style.paddingLeft = 12f;
            skipBtn.style.paddingRight = 12f;
            skipBtn.style.paddingTop = 4f;
            skipBtn.style.paddingBottom = 4f;
            skipBtn.style.fontSize = 11;
            skipBtn.style.color = MutedText;
            skipBtn.style.backgroundColor = new Color(0.10f, 0.12f, 0.18f, 0.85f);
            skipBtn.style.borderTopLeftRadius = 4f;
            skipBtn.style.borderTopRightRadius = 4f;
            skipBtn.style.borderBottomLeftRadius = 4f;
            skipBtn.style.borderBottomRightRadius = 4f;
            skipBtn.style.borderTopWidth = 1f;
            skipBtn.style.borderBottomWidth = 1f;
            skipBtn.style.borderLeftWidth = 1f;
            skipBtn.style.borderRightWidth = 1f;
            skipBtn.style.borderTopColor = new Color(0.45f, 0.50f, 0.62f, 0.35f);
            skipBtn.style.borderBottomColor = new Color(0.45f, 0.50f, 0.62f, 0.35f);
            skipBtn.style.borderLeftColor = new Color(0.45f, 0.50f, 0.62f, 0.35f);
            skipBtn.style.borderRightColor = new Color(0.45f, 0.50f, 0.62f, 0.35f);
            skipBtn.RegisterCallback<PointerDownEvent>(evt => evt.StopPropagation());
            topBar.Add(skipBtn);
            frame.Add(topBar);

            // Middle stage
            VisualElement stage = new VisualElement();
            stage.style.flexGrow = 1f;
            stage.style.flexShrink = 1f;
            stage.style.minHeight = 0f;
            stage.style.alignItems = Align.Center;
            stage.style.justifyContent = Justify.Center;
            stage.style.paddingLeft = 18f;
            stage.style.paddingRight = 18f;
            stage.style.paddingTop = 10f;
            stage.style.paddingBottom = 10f;
            stage.pickingMode = PickingMode.Ignore;

            _introCard = BuildIntroCard(cutscene);
            stage.Add(_introCard);

            _phoneFrame = BuildPhoneFrame(cutscene);
            _phoneFrame.style.display = DisplayStyle.None;
            stage.Add(_phoneFrame);

            frame.Add(stage);

            // Bottom letterbox bar
            VisualElement bottomBar = new VisualElement();
            bottomBar.style.height = 44f;
            bottomBar.style.paddingLeft = 24f;
            bottomBar.style.paddingRight = 24f;
            bottomBar.style.backgroundColor = LetterboxColor;
            bottomBar.style.borderTopWidth = 1f;
            bottomBar.style.borderTopColor = BorderGoldSubtle;
            bottomBar.style.flexDirection = FlexDirection.Row;
            bottomBar.style.justifyContent = Justify.SpaceBetween;
            bottomBar.style.alignItems = Align.Center;
            bottomBar.style.flexShrink = 0f;

            VisualElement spacer = new VisualElement();
            spacer.style.width = 160f;
            bottomBar.Add(spacer);

            VisualElement dotsRow = new VisualElement();
            dotsRow.style.flexDirection = FlexDirection.Row;
            dotsRow.style.alignItems = Align.Center;
            dotsRow.style.justifyContent = Justify.Center;
            for (int i = 0; i < cutscene.Lines.Count; i++)
            {
                VisualElement dot = new VisualElement();
                dot.style.width = 8f;
                dot.style.height = 8f;
                dot.style.marginLeft = 5f;
                dot.style.marginRight = 5f;
                dot.style.borderTopLeftRadius = 4f;
                dot.style.borderTopRightRadius = 4f;
                dot.style.borderBottomLeftRadius = 4f;
                dot.style.borderBottomRightRadius = 4f;
                dotsRow.Add(dot);
                _progressDots.Add(dot);
            }
            bottomBar.Add(dotsRow);

            Label hintLabel = new Label("Clic / Espacio para continuar");
            hintLabel.style.width = 160f;
            hintLabel.style.unityTextAlign = TextAnchor.MiddleRight;
            hintLabel.style.fontSize = 11;
            hintLabel.style.color = MutedText;
            bottomBar.Add(hintLabel);

            frame.Add(bottomBar);
            UpdateProgressDots();

            if (_audioPlayer != null)
            {
                _audioPlayer.BeginCutscene(cutscene.AmbientResourcePath, _settings);
            }

            if (_ticTacAudio != null)
            {
                _ticTacAudio.OnTickBeat -= HandleTickBeat;
                _ticTacAudio.OnTickBeat += HandleTickBeat;
                _ticTacAudio.StartTicking(cutscene.StartTickBpm, _settings, gainScale: 0.68f);
            }

            return root;
        }

        public void Update(float deltaTime)
        {
            if (_cutscene == null || _stage == LineStage.Completed)
            {
                return;
            }

            _sceneElapsed += deltaTime;
            if (_bgLayer != null)
            {
                float zoomProgress = Mathf.Clamp01(_sceneElapsed / _estimatedTotalDuration);
                float zoom = Mathf.Lerp(1.0f, 1.06f, zoomProgress);
                _bgLayer.style.scale = new StyleScale(new Scale(new Vector3(zoom, zoom, 1f)));
            }

            // Update TicTac beat indicator pulse
            if (_tickPulseDot != null)
            {
                _tickPulseAmount = Mathf.MoveTowards(_tickPulseAmount, 0f, deltaTime * 3.8f);
                float dotScale = Mathf.Lerp(0.85f, 1.55f, _tickPulseAmount);
                _tickPulseDot.style.scale = new StyleScale(new Scale(new Vector3(dotScale, dotScale, 1f)));
                float anxiety = _ticTacAudio != null ? _ticTacAudio.AnxietyFactor : 0f;
                Color baseColor = Color.Lerp(GoldAccent, AlertRed, anxiety * 0.75f);
                baseColor.a = Mathf.Lerp(0.45f, 1f, _tickPulseAmount);
                _tickPulseDot.style.backgroundColor = baseColor;
            }

            // Accelerate TicTac smoothly across the cutscene timeline
            if (_ticTacAudio != null && _cutscene.Lines.Count > 0)
            {
                float lineProgress = Mathf.Clamp01((_lineIndex + 0.35f) / Mathf.Max(1f, _cutscene.Lines.Count));
                float timeProgress = Mathf.Clamp01(_sceneElapsed / _estimatedTotalDuration);
                float combinedProgress = Mathf.Max(lineProgress, timeProgress);
                float targetBpm = TicTacTempoCalculator.CalculateCutsceneBpm(
                    _cutscene.StartTickBpm,
                    _cutscene.EndTickBpm,
                    combinedProgress);
                _ticTacAudio.SetTargetBpm(targetBpm);
            }

            // Deferred scroll-to-bottom after UI Toolkit recalculates layout
            if (_scrollToBottomFrames > 0 && _chatScroll != null)
            {
                _scrollToBottomFrames--;
                float maxScroll = _chatScroll.verticalScroller != null ? _chatScroll.verticalScroller.highValue : 0f;
                if (maxScroll > 0.5f)
                {
                    _chatScroll.scrollOffset = new Vector2(0f, maxScroll);
                }
            }

            switch (_stage)
            {
                case LineStage.IntroCard:
                    _stageTimer -= deltaTime;
                    if (_introCard != null)
                    {
                        float alpha = _stageTimer < 0.45f ? Mathf.Clamp01(_stageTimer / 0.45f) : 1f;
                        _introCard.style.opacity = alpha;
                    }

                    if (_stageTimer <= 0f)
                    {
                        RevealPhoneFrame();
                        StartLine(0);
                    }
                    break;

                case LineStage.PreSfx:
                    AnimateActiveWaveform(true);
                    _stageTimer -= deltaTime;
                    if (_stageTimer <= 0f)
                    {
                        BeginSpeakingCurrentLine();
                    }
                    break;

                case LineStage.Speaking:
                    UpdateTypewriter(deltaTime);
                    AnimateActiveWaveform(true);
                    _stageTimer -= deltaTime;
                    bool voiceDone = _audioPlayer == null || !_audioPlayer.IsVoicePlaying;
                    if (_stageTimer <= 0f && voiceDone)
                    {
                        RevealFullLine();
                        SettleActiveBubble();
                        BeginPostSfxOrPause();
                    }
                    break;

                case LineStage.PostSfx:
                    AnimateActiveWaveform(false);
                    _stageTimer -= deltaTime;
                    if (_stageTimer <= 0f)
                    {
                        _stage = LineStage.PauseAfter;
                        _stageTimer = _cutscene.Lines[_lineIndex].PauseAfterSeconds;
                    }
                    break;

                case LineStage.PauseAfter:
                    _stageTimer -= deltaTime;
                    if (_stageTimer <= 0f)
                    {
                        StartLine(_lineIndex + 1);
                    }
                    break;
            }
        }

        public void HandleAdvanceInput()
        {
            if (_cutscene == null || _stage == LineStage.Completed)
            {
                return;
            }

            if (_stage == LineStage.IntroCard)
            {
                RevealPhoneFrame();
                StartLine(0);
                return;
            }

            if (_stage == LineStage.PreSfx)
            {
                BeginSpeakingCurrentLine();
                return;
            }

            if (_stage == LineStage.Speaking && !_textFullyRevealed)
            {
                RevealFullLine();
                return;
            }

            _audioPlayer?.StopVoice();
            SettleActiveBubble();
            StartLine(_lineIndex + 1);
        }

        public void HandleSkipInput()
        {
            if (_stage == LineStage.Completed)
            {
                return;
            }

            FinishCutscene();
        }

        public void ReleaseTextures()
        {
            if (_ticTacAudio != null)
            {
                _ticTacAudio.OnTickBeat -= HandleTickBeat;
            }

            if (_vignetteTexture != null)
            {
                UnityEngine.Object.Destroy(_vignetteTexture);
                _vignetteTexture = null;
            }
        }

        private void HandleTickBeat(bool isTic)
        {
            _tickPulseAmount = isTic ? 1.0f : 0.72f;
        }

        private void RevealPhoneFrame()
        {
            if (_introCard != null)
            {
                _introCard.style.display = DisplayStyle.None;
            }

            if (_phoneFrame != null)
            {
                _phoneFrame.style.display = DisplayStyle.Flex;
            }
        }

        private void StartLine(int index)
        {
            if (_cutscene == null || index >= _cutscene.Lines.Count)
            {
                FinishCutscene();
                return;
            }

            _lineIndex = index;
            CutsceneLine line = _cutscene.Lines[_lineIndex];
            UpdateProgressDots();
            UpdatePhoneHeaderForRole(line);

            _activeBubble = AppendLineBubble(line);
            _scrollToBottomFrames = 3;
            _textFullyRevealed = false;
            _currentClipDuration = Mathf.Max(2.2f, line.Text.Length / DefaultCharsPerSecond + 0.5f);

            string preSfx = !string.IsNullOrWhiteSpace(line.PreSfxResourcePath)
                ? line.PreSfxResourcePath
                : line.Role == CutsceneSpeakerRole.Protagonist
                    ? "Audio/Cutscenes/sfx_voicenote_out"
                    : line.Role == CutsceneSpeakerRole.HiddenPhone
                        ? null
                        : "Audio/Cutscenes/sfx_voicenote_in";

            if (!string.IsNullOrWhiteSpace(preSfx) && _audioPlayer != null)
            {
                _audioPlayer.PlaySfx(preSfx, out float sfxLen);
                _stage = LineStage.PreSfx;
                _stageTimer = Mathf.Clamp(sfxLen * 0.78f, 0.22f, 1.85f);
                return;
            }

            BeginSpeakingCurrentLine();
        }

        private void BeginSpeakingCurrentLine()
        {
            CutsceneLine line = _cutscene.Lines[_lineIndex];
            float fallbackRead = Mathf.Max(2.2f, line.Text.Length / DefaultCharsPerSecond + 0.55f);
            float voiceLength = 0f;
            bool playedVoice = _audioPlayer != null && _audioPlayer.PlayVoice(line.VoiceResourcePath, out voiceLength);

            _currentClipDuration = playedVoice ? Mathf.Max(0.8f, voiceLength) : fallbackRead;
            _revealDuration = playedVoice ? Mathf.Max(0.75f, voiceLength * 0.88f) : Mathf.Max(1.0f, line.Text.Length / DefaultCharsPerSecond);
            _revealElapsed = 0f;
            _stage = LineStage.Speaking;
            _stageTimer = playedVoice ? voiceLength + 0.12f : fallbackRead;

            if (_activeBubble != null && _activeBubble.DurationLabel != null)
            {
                _activeBubble.DurationLabel.text = $"0:00 / {FormatShortDuration(_currentClipDuration)}";
            }
        }

        private void BeginPostSfxOrPause()
        {
            CutsceneLine line = _cutscene.Lines[_lineIndex];
            if (!string.IsNullOrWhiteSpace(line.PostSfxResourcePath) && _audioPlayer != null)
            {
                _audioPlayer.PlaySfx(line.PostSfxResourcePath, out float sfxLen);
                _stage = LineStage.PostSfx;
                _stageTimer = Mathf.Clamp(sfxLen + 0.15f, 0.5f, 1.8f);
                return;
            }

            _stage = LineStage.PauseAfter;
            _stageTimer = line.PauseAfterSeconds;
        }

        private void UpdateTypewriter(float deltaTime)
        {
            _revealElapsed += deltaTime;

            if (_activeBubble != null)
            {
                float audioProgress = Mathf.Clamp01(_revealElapsed / Mathf.Max(0.2f, _currentClipDuration));
                if (_activeBubble.ProgressFill != null)
                {
                    _activeBubble.ProgressFill.style.width = Length.Percent(audioProgress * 100f);
                }

                if (_activeBubble.DurationLabel != null)
                {
                    float elapsedSec = Mathf.Min(_revealElapsed, _currentClipDuration);
                    _activeBubble.DurationLabel.text = $"{FormatShortDuration(elapsedSec)} / {FormatShortDuration(_currentClipDuration)}";
                }
            }

            if (_textFullyRevealed || _activeBubble == null || _activeBubble.TextLabel == null)
            {
                return;
            }

            string fullText = _cutscene.Lines[_lineIndex].Text;
            float ratio = Mathf.Clamp01(_revealElapsed / Mathf.Max(0.2f, _revealDuration));
            int chars = Mathf.Clamp(Mathf.CeilToInt(fullText.Length * ratio), 0, fullText.Length);
            _activeBubble.TextLabel.text = fullText.Substring(0, chars);

            if (chars >= fullText.Length)
            {
                _textFullyRevealed = true;
            }
        }

        private void RevealFullLine()
        {
            if (_cutscene != null && _lineIndex < _cutscene.Lines.Count && _activeBubble != null && _activeBubble.TextLabel != null)
            {
                _activeBubble.TextLabel.text = _cutscene.Lines[_lineIndex].Text;
            }

            _textFullyRevealed = true;
        }

        private void AnimateActiveWaveform(bool playing)
        {
            if (_activeBubble == null)
            {
                return;
            }

            for (int i = 0; i < _activeBubble.WaveBars.Count; i++)
            {
                float baseH = _activeBubble.BarBaseHeights[i];
                float targetH;
                if (playing)
                {
                    float wave = Mathf.Abs(Mathf.Sin(_sceneElapsed * 9.5f + i * 0.72f));
                    float ripple = 0.65f + 0.35f * Mathf.Sin(_sceneElapsed * 4.3f + i * 1.15f);
                    targetH = Mathf.Lerp(5f, baseH + 10f, wave * ripple);
                }
                else
                {
                    targetH = Mathf.Max(4f, baseH * 0.55f);
                }

                _activeBubble.WaveBars[i].style.height = targetH;
            }
        }

        private void SettleActiveBubble()
        {
            if (_activeBubble == null)
            {
                return;
            }

            if (_activeBubble.ProgressFill != null)
            {
                _activeBubble.ProgressFill.style.width = Length.Percent(100f);
            }

            if (_activeBubble.DurationLabel != null)
            {
                string total = FormatShortDuration(_currentClipDuration);
                _activeBubble.DurationLabel.text = $"{total} / {total}";
            }

            if (_activeBubble.IsIncomingCall && _activeBubble.CallStatusLabel != null)
            {
                _activeBubble.CallStatusLabel.text = "LLAMADA FINALIZADA";
                _activeBubble.CallStatusLabel.style.color = MutedText;
            }

            AnimateActiveWaveform(false);
        }

        private void UpdatePhoneHeaderForRole(CutsceneLine line)
        {
            if (_chatHeader == null)
            {
                return;
            }

            Color accent = GetRoleColor(line.Role);
            (string initials, string statusText, string displayTitle) = line.Role switch
            {
                CutsceneSpeakerRole.Protagonist => ("YO", "Nota de voz enviada", _cutscene.ChatHeaderTitle),
                CutsceneSpeakerRole.AgencyMessage => ("CO", "Nota de voz recibida", "Coordinación · Agencia"),
                CutsceneSpeakerRole.Doorman => ("PR", "Portería · Nota de voz", "Portería Edificio"),
                CutsceneSpeakerRole.AnonymousContact => ("??", "Chat cifrado · Audio", "Contacto anónimo"),
                CutsceneSpeakerRole.HiddenPhone => ("!", "LLAMADA ENTRANTE...", "Número oculto"),
                _ => ("..", "Audio", _cutscene.ChatHeaderTitle)
            };

            _chatHeader.style.borderBottomColor = accent;
            _avatarCircle.style.backgroundColor = new Color(accent.r * 0.30f, accent.g * 0.30f, accent.b * 0.30f, 1f);
            _avatarCircle.style.borderTopColor = accent;
            _avatarCircle.style.borderBottomColor = accent;
            _avatarCircle.style.borderLeftColor = accent;
            _avatarCircle.style.borderRightColor = accent;
            _avatarLabel.text = initials;
            _avatarLabel.style.color = accent;
            _headerNameLabel.text = displayTitle;
            _headerStatusLabel.text = statusText;
            _headerStatusLabel.style.color = line.Role == CutsceneSpeakerRole.HiddenPhone ? AlertRed : accent;
        }

        private ActiveBubbleRefs AppendLineBubble(CutsceneLine line)
        {
            ActiveBubbleRefs refs = new ActiveBubbleRefs
            {
                Role = line.Role,
                IsIncomingCall = line.Role == CutsceneSpeakerRole.HiddenPhone
            };

            Color accent = GetRoleColor(line.Role);

            if (refs.IsIncomingCall)
            {
                VisualElement callCard = new VisualElement();
                callCard.style.width = Length.Percent(100);
                callCard.style.marginTop = 8f;
                callCard.style.marginBottom = 10f;
                callCard.style.paddingLeft = 16f;
                callCard.style.paddingRight = 16f;
                callCard.style.paddingTop = 12f;
                callCard.style.paddingBottom = 14f;
                callCard.style.backgroundColor = new Color(0.16f, 0.05f, 0.06f, 0.94f);
                callCard.style.borderTopLeftRadius = 12f;
                callCard.style.borderTopRightRadius = 12f;
                callCard.style.borderBottomLeftRadius = 12f;
                callCard.style.borderBottomRightRadius = 12f;
                callCard.style.borderTopWidth = 2f;
                callCard.style.borderBottomWidth = 1f;
                callCard.style.borderLeftWidth = 1f;
                callCard.style.borderRightWidth = 1f;
                callCard.style.borderTopColor = AlertRed;
                callCard.style.borderBottomColor = new Color(0.92f, 0.33f, 0.29f, 0.45f);
                callCard.style.borderLeftColor = new Color(0.92f, 0.33f, 0.29f, 0.45f);
                callCard.style.borderRightColor = new Color(0.92f, 0.33f, 0.29f, 0.45f);

                refs.CallStatusLabel = new Label("LLAMADA ENTRANTE  ·  NÚMERO OCULTO");
                refs.CallStatusLabel.style.fontSize = 10;
                refs.CallStatusLabel.style.unityFontStyleAndWeight = FontStyle.Bold;
                refs.CallStatusLabel.style.color = AlertRed;
                refs.CallStatusLabel.style.letterSpacing = 1.6f;
                refs.CallStatusLabel.style.unityTextAlign = TextAnchor.MiddleCenter;
                refs.CallStatusLabel.style.marginBottom = 8f;
                callCard.Add(refs.CallStatusLabel);

                VisualElement callWave = BuildWaveformRow(AlertRed, refs, true);
                callCard.Add(callWave);

                refs.TextLabel = new Label();
                refs.TextLabel.style.fontSize = 15;
                refs.TextLabel.style.color = IvoryText;
                refs.TextLabel.style.whiteSpace = WhiteSpace.Normal;
                refs.TextLabel.style.unityTextAlign = TextAnchor.MiddleCenter;
                refs.TextLabel.style.marginTop = 10f;
                callCard.Add(refs.TextLabel);

                _chatScroll.contentContainer.Add(callCard);
                return refs;
            }

            bool isOutgoing = line.Role == CutsceneSpeakerRole.Protagonist;
            VisualElement rowWrapper = new VisualElement();
            rowWrapper.style.width = Length.Percent(100);
            rowWrapper.style.flexDirection = FlexDirection.Row;
            rowWrapper.style.justifyContent = isOutgoing ? Justify.FlexEnd : Justify.FlexStart;
            rowWrapper.style.marginTop = 6f;
            rowWrapper.style.marginBottom = 6f;

            VisualElement bubble = new VisualElement();
            bubble.style.maxWidth = Length.Percent(88);
            bubble.style.minWidth = Length.Percent(72);
            bubble.style.paddingLeft = 12f;
            bubble.style.paddingRight = 12f;
            bubble.style.paddingTop = 9f;
            bubble.style.paddingBottom = 10f;
            bubble.style.backgroundColor = GetBubbleBackground(line.Role);
            bubble.style.borderTopLeftRadius = 12f;
            bubble.style.borderTopRightRadius = 12f;
            bubble.style.borderBottomLeftRadius = isOutgoing ? 12f : 3f;
            bubble.style.borderBottomRightRadius = isOutgoing ? 3f : 12f;
            bubble.style.borderTopWidth = 1f;
            bubble.style.borderBottomWidth = 1f;
            bubble.style.borderLeftWidth = isOutgoing ? 1f : 3f;
            bubble.style.borderRightWidth = isOutgoing ? 3f : 1f;
            Color subtleBorder = new Color(accent.r, accent.g, accent.b, 0.35f);
            bubble.style.borderTopColor = subtleBorder;
            bubble.style.borderBottomColor = subtleBorder;
            bubble.style.borderLeftColor = isOutgoing ? subtleBorder : accent;
            bubble.style.borderRightColor = isOutgoing ? accent : subtleBorder;

            // Header row inside bubble: speaker + voice note duration
            VisualElement bHeader = new VisualElement();
            bHeader.style.flexDirection = FlexDirection.Row;
            bHeader.style.justifyContent = Justify.SpaceBetween;
            bHeader.style.alignItems = Align.Center;
            bHeader.style.marginBottom = 6f;

            Label speakerLbl = new Label(line.SpeakerName);
            speakerLbl.style.fontSize = 10;
            speakerLbl.style.unityFontStyleAndWeight = FontStyle.Bold;
            speakerLbl.style.color = accent;
            speakerLbl.style.letterSpacing = 0.8f;
            bHeader.Add(speakerLbl);

            refs.DurationLabel = new Label("0:00");
            refs.DurationLabel.style.fontSize = 10;
            refs.DurationLabel.style.color = MutedText;
            bHeader.Add(refs.DurationLabel);
            bubble.Add(bHeader);

            // Animated voice waveform row
            VisualElement waveRow = BuildWaveformRow(accent, refs, false);
            bubble.Add(waveRow);

            // Progress track
            VisualElement progTrack = new VisualElement();
            progTrack.style.height = 3f;
            progTrack.style.backgroundColor = new Color(0.22f, 0.26f, 0.34f, 0.7f);
            progTrack.style.borderTopLeftRadius = 2f;
            progTrack.style.borderTopRightRadius = 2f;
            progTrack.style.borderBottomLeftRadius = 2f;
            progTrack.style.borderBottomRightRadius = 2f;
            progTrack.style.marginTop = 5f;
            progTrack.style.marginBottom = 7f;
            progTrack.style.overflow = Overflow.Hidden;

            refs.ProgressFill = new VisualElement();
            refs.ProgressFill.style.height = Length.Percent(100);
            refs.ProgressFill.style.width = Length.Percent(0);
            refs.ProgressFill.style.backgroundColor = accent;
            progTrack.Add(refs.ProgressFill);
            bubble.Add(progTrack);

            // Synchronized transcript
            refs.TextLabel = new Label();
            refs.TextLabel.style.fontSize = 13;
            refs.TextLabel.style.color = IvoryText;
            refs.TextLabel.style.whiteSpace = WhiteSpace.Normal;
            bubble.Add(refs.TextLabel);

            rowWrapper.Add(bubble);
            _chatScroll.contentContainer.Add(rowWrapper);
            return refs;
        }

        private static VisualElement BuildWaveformRow(Color barColor, ActiveBubbleRefs refs, bool centered)
        {
            VisualElement row = new VisualElement();
            row.style.flexDirection = FlexDirection.Row;
            row.style.alignItems = Align.Center;
            row.style.justifyContent = centered ? Justify.Center : Justify.FlexStart;
            row.style.height = 24f;

            if (!centered)
            {
                VisualElement playDot = new VisualElement();
                playDot.style.width = 16f;
                playDot.style.height = 16f;
                playDot.style.marginRight = 8f;
                playDot.style.borderTopLeftRadius = 8f;
                playDot.style.borderTopRightRadius = 8f;
                playDot.style.borderBottomLeftRadius = 8f;
                playDot.style.borderBottomRightRadius = 8f;
                playDot.style.backgroundColor = new Color(barColor.r, barColor.g, barColor.b, 0.25f);
                playDot.style.borderTopWidth = 1f;
                playDot.style.borderBottomWidth = 1f;
                playDot.style.borderLeftWidth = 1f;
                playDot.style.borderRightWidth = 1f;
                playDot.style.borderTopColor = barColor;
                playDot.style.borderBottomColor = barColor;
                playDot.style.borderLeftColor = barColor;
                playDot.style.borderRightColor = barColor;
                playDot.style.alignItems = Align.Center;
                playDot.style.justifyContent = Justify.Center;

                Label micTag = new Label("♪");
                micTag.style.fontSize = 9;
                micTag.style.color = barColor;
                playDot.Add(micTag);
                row.Add(playDot);
            }

            for (int i = 0; i < WaveBarCount; i++)
            {
                float baseHeight = 6f + ((i * 7 + 3) % 10);
                VisualElement bar = new VisualElement();
                bar.style.width = 4f;
                bar.style.height = baseHeight;
                bar.style.marginLeft = 2f;
                bar.style.marginRight = 2f;
                bar.style.borderTopLeftRadius = 2f;
                bar.style.borderTopRightRadius = 2f;
                bar.style.borderBottomLeftRadius = 2f;
                bar.style.borderBottomRightRadius = 2f;
                bar.style.backgroundColor = barColor;
                row.Add(bar);
                refs.WaveBars.Add(bar);
                refs.BarBaseHeights.Add(baseHeight);
            }

            return row;
        }

        private VisualElement BuildIntroCard(CutsceneDefinition cutscene)
        {
            VisualElement card = new VisualElement();
            card.style.alignItems = Align.Center;
            card.style.justifyContent = Justify.Center;
            card.style.maxWidth = 640f;
            card.pickingMode = PickingMode.Ignore;

            Label introTitle = new Label(cutscene.Title.ToUpperInvariant());
            introTitle.style.fontSize = 36;
            introTitle.style.unityFontStyleAndWeight = FontStyle.Bold;
            introTitle.style.color = IvoryText;
            introTitle.style.letterSpacing = 2.5f;
            introTitle.style.unityTextAlign = TextAnchor.MiddleCenter;
            introTitle.style.whiteSpace = WhiteSpace.Normal;
            card.Add(introTitle);

            VisualElement introLine = new VisualElement();
            introLine.style.width = 160f;
            introLine.style.height = 2f;
            introLine.style.marginTop = 10f;
            introLine.style.marginBottom = 10f;
            introLine.style.backgroundColor = GoldAccent;
            card.Add(introLine);

            Label introDesc = new Label(cutscene.SceneDescription);
            introDesc.style.fontSize = 14;
            introDesc.style.color = GoldMuted;
            introDesc.style.unityTextAlign = TextAnchor.MiddleCenter;
            introDesc.style.whiteSpace = WhiteSpace.Normal;
            card.Add(introDesc);
            return card;
        }

        private VisualElement BuildPhoneFrame(CutsceneDefinition cutscene)
        {
            VisualElement phone = new VisualElement();
            phone.style.width = 450f;
            phone.style.maxWidth = Length.Percent(94);
            phone.style.height = Length.Percent(94);
            phone.style.maxHeight = 560f;
            phone.style.backgroundColor = new Color(0.035f, 0.045f, 0.07f, 0.94f);
            phone.style.borderTopLeftRadius = 22f;
            phone.style.borderTopRightRadius = 22f;
            phone.style.borderBottomLeftRadius = 22f;
            phone.style.borderBottomRightRadius = 22f;
            phone.style.borderTopWidth = 2f;
            phone.style.borderBottomWidth = 3f;
            phone.style.borderLeftWidth = 2f;
            phone.style.borderRightWidth = 2f;
            Color chassisBorder = new Color(0.32f, 0.36f, 0.45f, 0.85f);
            phone.style.borderTopColor = chassisBorder;
            phone.style.borderBottomColor = new Color(0.20f, 0.23f, 0.30f, 0.95f);
            phone.style.borderLeftColor = chassisBorder;
            phone.style.borderRightColor = chassisBorder;
            phone.style.paddingLeft = 10f;
            phone.style.paddingRight = 10f;
            phone.style.paddingTop = 8f;
            phone.style.paddingBottom = 10f;
            phone.style.flexDirection = FlexDirection.Column;
            phone.style.overflow = Overflow.Hidden;
            phone.pickingMode = PickingMode.Position;

            // Speaker notch bar
            VisualElement notch = new VisualElement();
            notch.style.width = 76f;
            notch.style.height = 5f;
            notch.style.alignSelf = Align.Center;
            notch.style.marginBottom = 6f;
            notch.style.flexShrink = 0f;
            notch.style.backgroundColor = new Color(0.22f, 0.25f, 0.32f, 1f);
            notch.style.borderTopLeftRadius = 3f;
            notch.style.borderTopRightRadius = 3f;
            notch.style.borderBottomLeftRadius = 3f;
            notch.style.borderBottomRightRadius = 3f;
            phone.Add(notch);

            // Inner screen
            VisualElement screen = new VisualElement();
            screen.style.flexGrow = 1f;
            screen.style.flexShrink = 1f;
            screen.style.minHeight = 0f;
            screen.style.flexDirection = FlexDirection.Column;
            screen.style.backgroundColor = new Color(0.05f, 0.065f, 0.095f, 0.96f);
            screen.style.borderTopLeftRadius = 14f;
            screen.style.borderTopRightRadius = 14f;
            screen.style.borderBottomLeftRadius = 14f;
            screen.style.borderBottomRightRadius = 14f;
            screen.style.overflow = Overflow.Hidden;

            // Status bar
            VisualElement statusBar = new VisualElement();
            statusBar.style.flexDirection = FlexDirection.Row;
            statusBar.style.justifyContent = Justify.SpaceBetween;
            statusBar.style.alignItems = Align.Center;
            statusBar.style.flexShrink = 0f;
            statusBar.style.paddingLeft = 14f;
            statusBar.style.paddingRight = 14f;
            statusBar.style.paddingTop = 6f;
            statusBar.style.paddingBottom = 4f;
            statusBar.style.backgroundColor = new Color(0.03f, 0.04f, 0.065f, 1f);

            Label clockLbl = new Label(cutscene.PhoneClockTime);
            clockLbl.style.fontSize = 10;
            clockLbl.style.unityFontStyleAndWeight = FontStyle.Bold;
            clockLbl.style.color = IvoryText;
            statusBar.Add(clockLbl);

            Label signalLbl = new Label("4G  ·  34%");
            signalLbl.style.fontSize = 10;
            signalLbl.style.color = MutedText;
            statusBar.Add(signalLbl);
            screen.Add(statusBar);

            // Dynamic chat header (updates per speaker)
            _chatHeader = new VisualElement();
            _chatHeader.style.flexDirection = FlexDirection.Row;
            _chatHeader.style.alignItems = Align.Center;
            _chatHeader.style.flexShrink = 0f;
            _chatHeader.style.paddingLeft = 12f;
            _chatHeader.style.paddingRight = 12f;
            _chatHeader.style.paddingTop = 8f;
            _chatHeader.style.paddingBottom = 9f;
            _chatHeader.style.backgroundColor = new Color(0.07f, 0.09f, 0.135f, 1f);
            _chatHeader.style.borderBottomWidth = 2f;
            _chatHeader.style.borderBottomColor = GoldAccent;

            _avatarCircle = new VisualElement();
            _avatarCircle.style.width = 34f;
            _avatarCircle.style.height = 34f;
            _avatarCircle.style.marginRight = 10f;
            _avatarCircle.style.borderTopLeftRadius = 17f;
            _avatarCircle.style.borderTopRightRadius = 17f;
            _avatarCircle.style.borderBottomLeftRadius = 17f;
            _avatarCircle.style.borderBottomRightRadius = 17f;
            _avatarCircle.style.borderTopWidth = 1f;
            _avatarCircle.style.borderBottomWidth = 1f;
            _avatarCircle.style.borderLeftWidth = 1f;
            _avatarCircle.style.borderRightWidth = 1f;
            _avatarCircle.style.alignItems = Align.Center;
            _avatarCircle.style.justifyContent = Justify.Center;
            _avatarCircle.style.flexShrink = 0f;

            _avatarLabel = new Label("..");
            _avatarLabel.style.fontSize = 11;
            _avatarLabel.style.unityFontStyleAndWeight = FontStyle.Bold;
            _avatarCircle.Add(_avatarLabel);
            _chatHeader.Add(_avatarCircle);

            VisualElement headerMeta = new VisualElement();
            headerMeta.style.flexDirection = FlexDirection.Column;
            headerMeta.style.flexGrow = 1f;

            _headerNameLabel = new Label(cutscene.ChatHeaderTitle);
            _headerNameLabel.style.fontSize = 13;
            _headerNameLabel.style.unityFontStyleAndWeight = FontStyle.Bold;
            _headerNameLabel.style.color = IvoryText;
            headerMeta.Add(_headerNameLabel);

            _headerStatusLabel = new Label("Chat cifrado");
            _headerStatusLabel.style.fontSize = 10;
            _headerStatusLabel.style.color = GoldMuted;
            headerMeta.Add(_headerStatusLabel);

            _chatHeader.Add(headerMeta);
            screen.Add(_chatHeader);

            // Scrollable chat thread
            _chatScroll = new ScrollView(ScrollViewMode.Vertical);
            _chatScroll.style.flexGrow = 1f;
            _chatScroll.style.flexShrink = 1f;
            _chatScroll.style.minHeight = 0f;
            _chatScroll.verticalScrollerVisibility = ScrollerVisibility.Auto;
            _chatScroll.horizontalScrollerVisibility = ScrollerVisibility.Hidden;
            _chatScroll.contentContainer.style.paddingLeft = 10f;
            _chatScroll.contentContainer.style.paddingRight = 10f;
            _chatScroll.contentContainer.style.paddingTop = 10f;
            _chatScroll.contentContainer.style.paddingBottom = 14f;
            screen.Add(_chatScroll);

            phone.Add(screen);

            // Home indicator bar
            VisualElement homeBar = new VisualElement();
            homeBar.style.width = 110f;
            homeBar.style.height = 4f;
            homeBar.style.alignSelf = Align.Center;
            homeBar.style.marginTop = 8f;
            homeBar.style.flexShrink = 0f;
            homeBar.style.backgroundColor = new Color(0.45f, 0.50f, 0.60f, 0.55f);
            homeBar.style.borderTopLeftRadius = 2f;
            homeBar.style.borderTopRightRadius = 2f;
            homeBar.style.borderBottomLeftRadius = 2f;
            homeBar.style.borderBottomRightRadius = 2f;
            phone.Add(homeBar);

            return phone;
        }

        private void UpdateProgressDots()
        {
            for (int i = 0; i < _progressDots.Count; i++)
            {
                bool active = i == _lineIndex && _stage != LineStage.IntroCard;
                bool passed = i < _lineIndex;
                _progressDots[i].style.backgroundColor = active
                    ? GoldAccent
                    : passed ? GoldMuted : new Color(0.32f, 0.36f, 0.44f, 0.65f);
            }
        }

        private void FinishCutscene()
        {
            _stage = LineStage.Completed;
            if (_ticTacAudio != null)
            {
                _ticTacAudio.OnTickBeat -= HandleTickBeat;
                _ticTacAudio.StopTicking();
            }

            _audioPlayer?.StopAll();
            Action callback = _onFinished;
            _onFinished = null;
            callback?.Invoke();
        }

        private static string FormatShortDuration(float seconds)
        {
            int total = Mathf.Max(0, Mathf.FloorToInt(seconds));
            int mins = total / 60;
            int secs = total % 60;
            return $"{mins}:{secs:00}";
        }

        private static Color GetRoleColor(CutsceneSpeakerRole role)
        {
            return role switch
            {
                CutsceneSpeakerRole.Protagonist => ProtagonistGreen,
                CutsceneSpeakerRole.AgencyMessage => AgencyCyan,
                CutsceneSpeakerRole.Doorman => DoormanAmber,
                CutsceneSpeakerRole.AnonymousContact => GoldAccent,
                CutsceneSpeakerRole.HiddenPhone => AlertRed,
                _ => IvoryText
            };
        }

        private static Color GetBubbleBackground(CutsceneSpeakerRole role)
        {
            return role switch
            {
                CutsceneSpeakerRole.Protagonist => new Color(0.08f, 0.17f, 0.14f, 0.96f),
                CutsceneSpeakerRole.AgencyMessage => new Color(0.08f, 0.14f, 0.20f, 0.96f),
                CutsceneSpeakerRole.Doorman => new Color(0.17f, 0.13f, 0.08f, 0.96f),
                CutsceneSpeakerRole.AnonymousContact => new Color(0.14f, 0.12f, 0.08f, 0.96f),
                _ => new Color(0.10f, 0.12f, 0.17f, 0.96f)
            };
        }

        private void EnsureVignetteTexture()
        {
            if (_vignetteTexture != null)
            {
                return;
            }

            const int width = 64;
            const int height = 36;
            _vignetteTexture = new Texture2D(width, height, TextureFormat.RGBA32, false)
            {
                wrapMode = TextureWrapMode.Clamp,
                filterMode = FilterMode.Bilinear
            };

            for (int y = 0; y < height; y++)
            {
                float ny = y / (float)(height - 1);
                for (int x = 0; x < width; x++)
                {
                    float dx = (x / (float)(width - 1) - 0.5f) * 2f;
                    float dy = (ny - 0.5f) * 2f;
                    float radial = Mathf.Clamp01(Mathf.Sqrt(dx * dx + dy * dy) / 1.25f);
                    float alpha = Mathf.Lerp(0.32f, 0.84f, radial * radial);
                    _vignetteTexture.SetPixel(x, y, new Color(0.015f, 0.02f, 0.038f, alpha));
                }
            }

            _vignetteTexture.Apply();
        }
    }
}
