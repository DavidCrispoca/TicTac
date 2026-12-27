using System;
using System.Collections.Generic;
using ElServicio.Data;
using ElServicio.Domain;
using UnityEngine;
using UnityEngine.UIElements;

namespace ElServicio.Presentation
{
    public sealed class EventSummaryContext
    {
        public int NightCompleted { get; }
        public JobOffer Offer { get; }
        public EventOutcome Outcome { get; }
        public CareerState CurrentState { get; }
        public CareerProgressionService Progression { get; }
        public IReadOnlyList<BossMessage> NewMessagesThisNight { get; }
        public bool FiredThisNight { get; }
        public bool RehiredThisNight { get; }

        public EventSummaryContext(
            int nightCompleted,
            JobOffer offer,
            EventOutcome outcome,
            CareerState currentState,
            CareerProgressionService progression,
            IReadOnlyList<BossMessage> newMessagesThisNight,
            bool firedThisNight,
            bool rehiredThisNight)
        {
            NightCompleted = nightCompleted;
            Offer = offer;
            Outcome = outcome;
            CurrentState = currentState;
            Progression = progression;
            NewMessagesThisNight = newMessagesThisNight ?? Array.Empty<BossMessage>();
            FiredThisNight = firedThisNight;
            RehiredThisNight = rehiredThisNight;
        }
    }

    public sealed class CinematicSummaryUI
    {
        private static readonly Color IvoryText = new Color(0.97f, 0.95f, 0.91f, 1f);
        private static readonly Color GoldAccent = new Color(0.91f, 0.72f, 0.29f, 1f);
        private static readonly Color GoldMuted = new Color(0.76f, 0.64f, 0.36f, 1f);
        private static readonly Color MutedText = new Color(0.66f, 0.71f, 0.80f, 1f);
        private static readonly Color GoodColor = new Color(0.30f, 0.77f, 0.52f, 1f);
        private static readonly Color AlertColor = new Color(0.90f, 0.33f, 0.29f, 1f);
        private static readonly Color WarningColor = new Color(0.95f, 0.69f, 0.30f, 1f);
        private static readonly Color LetterboxColor = new Color(0.016f, 0.02f, 0.035f, 1f);
        private static readonly Color PanelBg = new Color(0.03f, 0.04f, 0.065f, 0.88f);
        private static readonly Color PrimaryGoldBg = new Color(0.56f, 0.40f, 0.13f, 0.96f);
        private static readonly Color EmeraldBg = new Color(0.18f, 0.44f, 0.32f, 0.96f);
        private static readonly Color SlateBg = new Color(0.12f, 0.15f, 0.22f, 0.95f);
        private static readonly Color BorderGoldSubtle = new Color(0.91f, 0.72f, 0.29f, 0.35f);
        private static readonly Color BorderSlate = new Color(0.45f, 0.50f, 0.62f, 0.28f);

        private const float InitialPauseSeconds = 1.6f;
        private const float AutoScrollPixelsPerSecond = 24f;

        private Texture2D _backgroundTexture;
        private Texture2D _vignetteTexture;

        private ScrollView _activeScrollView;
        private Button _autoScrollToggleBtn;
        private bool _autoScrollEnabled = true;
        private float _pauseTimer;

        public VisualElement BuildEventSummary(EventSummaryContext ctx, Action onContinueToApartment)
        {
            EnsureTextures();
            ResetScrollState();

            VisualElement root = BuildCinematicShell(
                "TICTAC  ·  REGISTRO NOCTURNO",
                out VisualElement panel);

            EventOutcome outcome = ctx.Outcome;
            EventLevelDefinition lvl = ctx.Offer.LevelDefinition;
            CareerState state = ctx.CurrentState;

            string eyebrow = $"NOCHE {ctx.NightCompleted}  ·  {lvl.LocationInBogota.ToUpperInvariant()}";
            string mainTitle;
            Color titleColor;
            if (outcome.WasCaught)
            {
                mainTitle = "EXPULSADO DEL EVENTO";
                titleColor = AlertColor;
            }
            else if (outcome.WasCleanShift)
            {
                mainTitle = "TURNO LIMPIO";
                titleColor = GoodColor;
            }
            else
            {
                mainTitle = "RESUMEN DEL TURNO";
                titleColor = IvoryText;
            }

            string subtitle = $"{lvl.Title}  ·  Cierre {outcome.FinalClockTime}";
            string extraSubtitle = outcome.WasCaught ? outcome.ExpulsionReason : null;
            panel.Add(BuildHeaderBlock(eyebrow, mainTitle, titleColor, subtitle, extraSubtitle));

            ScrollView scroll = CreateCreditsScrollView();
            VisualElement content = scroll.contentContainer;

            // Section 1: Night balance
            content.Add(MakeCreditsSectionHeader("BALANCE DE LA NOCHE"));
            string resultLabel = outcome.WasCaught
                ? $"Expulsado ({FormatDetectionSource(outcome.ExpulsionSource)})"
                : outcome.WasCleanShift ? "Turno limpio" : "Turno completado";
            Color resultColor = outcome.WasCaught ? AlertColor : outcome.WasCleanShift ? GoodColor : IvoryText;

            content.Add(MakeCreditRow("RESULTADO", resultLabel, resultColor));
            content.Add(MakeCreditRow("SERVICIO", $"{outcome.CompletedTasks} completadas · {outcome.AbandonedTasks} abandonadas", IvoryText));
            content.Add(MakeCreditRow(
                "PAGO BASE",
                outcome.WasCaught ? "$0 (perdido)" : $"+${outcome.EarnedPay:N0}",
                outcome.WasCaught ? AlertColor : IvoryText));
            content.Add(MakeCreditRow(
                "PROPINAS",
                outcome.WasCaught ? "$0" : $"+${outcome.TipsEarned:N0}",
                outcome.WasCaught ? MutedText : IvoryText));

            int totalPaid = outcome.WasCaught ? 0 : outcome.EarnedPay + outcome.TipsEarned;
            content.Add(MakeCreditRow("TOTAL COBRADO", totalPaid > 0 ? $"+${totalPaid:N0}" : "$0", totalPaid > 0 ? GoldAccent : MutedText));
            content.Add(MakeCreditRow(
                "REPUTACIÓN",
                $"{outcome.ReputationDelta:+0;-0;0}  (Actual: {state.Reputation}/100)",
                outcome.ReputationDelta >= 0 ? GoodColor : AlertColor));
            content.Add(MakeCreditRow(
                "SOSPECHA",
                $"{outcome.SuspicionDelta:+0;-0;0}  (Actual: {state.Suspicion}/100)",
                outcome.SuspicionDelta <= 0 ? GoodColor : outcome.SuspicionDelta >= 25 ? AlertColor : WarningColor));
            content.Add(MakeCreditRow("CAPITAL TOTAL", $"${state.Money:N0} / ${ctx.Progression.EscapeMoneyTarget:N0}", GoldAccent));

            // Section 2: Loot of the night
            content.Add(MakeCreditsSectionHeader("BOTÍN DE LA NOCHE"));
            int stashedTotal = 0;
            for (int i = 0; i < outcome.StashedLoot.Count; i++)
            {
                LootItemDefinition item = outcome.StashedLoot[i];
                stashedTotal += item.Value;
                content.Add(MakeCreditRow("EN MALETA", $"{item.DisplayName} · ${item.Value:N0}", IvoryText));
            }

            if (outcome.StashedLoot.Count > 0)
            {
                content.Add(MakeCreditRow("VALOR ESTIMADO", $"${stashedTotal:N0}", GoldAccent));
            }

            for (int i = 0; i < outcome.ConfiscatedLoot.Count; i++)
            {
                LootItemDefinition item = outcome.ConfiscatedLoot[i];
                content.Add(MakeCreditRow("CONFISCADO", $"{item.DisplayName} · Perdido", AlertColor));
            }

            if (outcome.StashedLoot.Count == 0 && outcome.ConfiscatedLoot.Count == 0)
            {
                content.Add(MakeCreditRow("BOTÍN", "Ninguno (perfil limpio)", GoodColor));
            }

            // Section 3: Full chronological activity log
            content.Add(MakeCreditsSectionHeader("CRÓNICA DE LO OCURRIDO"));
            if (outcome.ActivityLog.Count == 0)
            {
                content.Add(MakeLogRow("20:00", "SISTEMA", MutedText, "Salida inmediata sin actividad registrada", string.Empty));
            }
            else
            {
                for (int i = 0; i < outcome.ActivityLog.Count; i++)
                {
                    EventLogEntry entry = outcome.ActivityLog[i];
                    (string tag, Color color) = FormatLogCategory(entry.Category);
                    content.Add(MakeLogRow(entry.ClockTime, tag, color, entry.Title, entry.Detail));
                }
            }

            // Section 4: Consequences & updates (shown only when relevant)
            bool presidentialCompletedTonight = !outcome.WasCaught && lvl.Tier == EventTier.PresidentialInauguration;
            bool hasConsequences = ctx.FiredThisNight ||
                                   ctx.RehiredThisNight ||
                                   ctx.NewMessagesThisNight.Count > 0 ||
                                   outcome.CollectedHints.Count > 0 ||
                                   presidentialCompletedTonight;
            if (hasConsequences)
            {
                content.Add(MakeCreditsSectionHeader("CONSECUENCIAS Y NOVEDADES"));
                if (ctx.FiredThisNight)
                {
                    content.Add(MakeCreditRow("AGENCIA", "DESPEDIDO — Deberás buscar turnos manuales", AlertColor));
                }

                if (ctx.RehiredThisNight)
                {
                    content.Add(MakeCreditRow("AGENCIA", "RECONTRATADO — Vuelven las ofertas oficiales", GoodColor));
                }

                if (presidentialCompletedTonight)
                {
                    content.Add(MakeCreditRow("HITO", "Golpe Presidencial completado", GoldAccent));
                }

                for (int i = 0; i < outcome.CollectedHints.Count; i++)
                {
                    content.Add(MakeCreditRow("PISTA OBTENIDA", outcome.CollectedHints[i], GoldMuted));
                }

                for (int i = 0; i < ctx.NewMessagesThisNight.Count; i++)
                {
                    BossMessage msg = ctx.NewMessagesThisNight[i];
                    Color msgColor = msg.Severity switch
                    {
                        BossMessageSeverity.Fired => AlertColor,
                        BossMessageSeverity.Critical => AlertColor,
                        BossMessageSeverity.Warning => WarningColor,
                        _ => IvoryText
                    };

                    content.Add(MakeCreditRow("MENSAJE NUEVO", $"{msg.Subject} ({msg.SenderName})", msgColor));
                    if (!string.IsNullOrWhiteSpace(msg.Body))
                    {
                        Label bodyLabel = MakeCenteredBody(msg.Body, 11, MutedText);
                        bodyLabel.style.marginTop = 2f;
                        bodyLabel.style.marginBottom = 8f;
                        content.Add(bodyLabel);
                    }
                }
            }

            content.Add(BuildOrnamentalDivider(120f));
            panel.Add(scroll);

            // Footer
            VisualElement footer = BuildFooterBar();
            Button continueBtn = MakeActionButton("Regresar al apartamento", EmeraldBg, IvoryText, 280f, onContinueToApartment);
            footer.Add(continueBtn);
            footer.Add(BuildAutoScrollToggleButton());
            panel.Add(footer);

            return root;
        }

        public VisualElement BuildEndingCredits(
            CareerState state,
            CareerProgressionService progression,
            Action onNewGame,
            Action onReturnToMenu)
        {
            EnsureTextures();
            ResetScrollState();

            VisualElement root = BuildCinematicShell(
                "TICTAC  ·  CRÉDITOS FINALES",
                out VisualElement panel);

            panel.Add(BuildHeaderBlock(
                "TICTAC  ·  FIN DE LA HISTORIA",
                "SALIDA DE BOGOTÁ",
                GoldAccent,
                "Una nueva identidad lejos de los cerros",
                null));

            ScrollView scroll = CreateCreditsScrollView();
            VisualElement content = scroll.contentContainer;

            Label epilogue1 = MakeCenteredBody(
                "Con el capital asegurado, los documentos falsos en la maleta y el golpe de la Posesión Presidencial atrás, logras abordar un vuelo hacia otro país.",
                14,
                IvoryText);
            epilogue1.style.marginTop = 10f;
            epilogue1.style.marginBottom = 10f;
            epilogue1.style.maxWidth = 560f;
            epilogue1.style.alignSelf = Align.Center;
            content.Add(epilogue1);

            Label epilogue2 = MakeCenteredBody(
                "Ya no necesitas servir una mesa ni vigilar las cámaras. Pero al cerrar la puerta del nuevo apartamento, entiendes el precio real: no tienes familia ni amigos, vives escondido bajo otro nombre y no hay nadie con quien compartir el futuro.",
                14,
                MutedText);
            epilogue2.style.marginBottom = 14f;
            epilogue2.style.maxWidth = 560f;
            epilogue2.style.alignSelf = Align.Center;
            content.Add(epilogue2);

            content.Add(MakeCreditsSectionHeader("BALANCE DE TU CARRERA"));

            ApartmentDefinition lastApt = BogotaGameCatalog.GetApartment(state.CurrentApartment);
            content.Add(MakeCreditRow("NOCHES EN BOGOTÁ", $"{state.NightNumber}", IvoryText));
            content.Add(MakeCreditRow("CAPITAL FINAL", $"${state.Money:N0}", GoldAccent));
            content.Add(MakeCreditRow("ÚLTIMA RESIDENCIA", $"{lastApt.DisplayName}", IvoryText));
            content.Add(MakeCreditRow("REPUTACIÓN FINAL", $"{state.Reputation}/100", state.Reputation >= 50 ? GoodColor : IvoryText));
            content.Add(MakeCreditRow("SOSPECHA FINAL", $"{state.Suspicion}/100", state.Suspicion >= 60 ? WarningColor : GoodColor));
            content.Add(MakeCreditRow("VECES DESCUBIERTO", $"{state.TimesCaught}", state.TimesCaught > 0 ? AlertColor : GoodColor));
            content.Add(MakeCreditRow("MEJORAS ADQUIRIDAS", $"{state.OwnedUpgradeIds.Count}", IvoryText));
            content.Add(MakeCreditRow("IDENTIDAD", state.FakeDocumentsPurchased ? "Documentos falsos activos" : "Original", GoldMuted));
            content.Add(MakeCreditRow("GOLPE FINAL", state.PresidentialHeistCompleted ? "Completado" : "Pendiente", GoldAccent));

            content.Add(BuildOrnamentalDivider(180f));

            Label finLabel = new Label("FIN");
            finLabel.style.fontSize = 28;
            finLabel.style.unityFontStyleAndWeight = FontStyle.Bold;
            finLabel.style.color = IvoryText;
            finLabel.style.letterSpacing = 8f;
            finLabel.style.unityTextAlign = TextAnchor.MiddleCenter;
            finLabel.style.marginTop = 16f;
            finLabel.style.marginBottom = 14f;
            content.Add(finLabel);

            panel.Add(scroll);

            VisualElement footer = BuildFooterBar();
            VisualElement buttonsRow = new VisualElement();
            buttonsRow.style.flexDirection = FlexDirection.Row;
            buttonsRow.style.justifyContent = Justify.Center;

            Button newGameBtn = MakeActionButton("Nueva Partida", PrimaryGoldBg, IvoryText, 200f, onNewGame);
            newGameBtn.style.marginRight = 12f;
            Button menuBtn = MakeActionButton("Volver al menú", SlateBg, IvoryText, 200f, onReturnToMenu);

            buttonsRow.Add(newGameBtn);
            buttonsRow.Add(menuBtn);
            footer.Add(buttonsRow);
            footer.Add(BuildAutoScrollToggleButton());
            panel.Add(footer);

            return root;
        }

        public void UpdateCreditsScroll(float deltaTime)
        {
            if (!_autoScrollEnabled || _activeScrollView == null)
            {
                return;
            }

            if (_pauseTimer > 0f)
            {
                _pauseTimer -= deltaTime;
                return;
            }

            float maxOffset = _activeScrollView.verticalScroller != null
                ? _activeScrollView.verticalScroller.highValue
                : 0f;
            if (maxOffset <= 1f)
            {
                return;
            }

            Vector2 offset = _activeScrollView.scrollOffset;
            float nextY = offset.y + AutoScrollPixelsPerSecond * deltaTime;
            if (nextY >= maxOffset)
            {
                _activeScrollView.scrollOffset = new Vector2(offset.x, maxOffset);
                _autoScrollEnabled = false;
                UpdateAutoScrollButtonText();
                return;
            }

            _activeScrollView.scrollOffset = new Vector2(offset.x, nextY);
        }

        public void ReleaseTextures()
        {
            if (_vignetteTexture != null)
            {
                UnityEngine.Object.Destroy(_vignetteTexture);
                _vignetteTexture = null;
            }
        }

        private VisualElement BuildCinematicShell(string letterboxText, out VisualElement panel)
        {
            VisualElement root = new VisualElement();
            root.style.position = Position.Absolute;
            root.style.left = 0;
            root.style.right = 0;
            root.style.top = 0;
            root.style.bottom = 0;
            root.style.flexDirection = FlexDirection.Column;
            root.style.justifyContent = Justify.SpaceBetween;
            root.style.alignItems = Align.Center;
            root.style.overflow = Overflow.Hidden;

            // Background art
            VisualElement bg = new VisualElement();
            bg.style.position = Position.Absolute;
            bg.style.left = 0;
            bg.style.right = 0;
            bg.style.top = 0;
            bg.style.bottom = 0;
            bg.style.backgroundImage = new StyleBackground(_backgroundTexture);
            bg.style.backgroundSize = new BackgroundSize(BackgroundSizeType.Cover);
            bg.style.backgroundPositionX = new BackgroundPosition(BackgroundPositionKeyword.Center);
            bg.style.backgroundPositionY = new BackgroundPosition(BackgroundPositionKeyword.Center);
            root.Add(bg);

            // Noir radial/vertical vignette overlay
            VisualElement vignette = new VisualElement();
            vignette.style.position = Position.Absolute;
            vignette.style.left = 0;
            vignette.style.right = 0;
            vignette.style.top = 0;
            vignette.style.bottom = 0;
            vignette.style.backgroundImage = new StyleBackground(_vignetteTexture);
            vignette.style.backgroundSize = new BackgroundSize(BackgroundSizeType.Cover);
            root.Add(vignette);

            // Top letterbox bar
            VisualElement topBar = BuildLetterboxBar(true, letterboxText);
            root.Add(topBar);

            // Centered stage wrapper
            VisualElement stage = new VisualElement();
            stage.style.flexGrow = 1f;
            stage.style.flexShrink = 1f;
            stage.style.minHeight = 0f;
            stage.style.width = Length.Percent(100);
            stage.style.alignItems = Align.Center;
            stage.style.justifyContent = Justify.Center;
            stage.style.paddingTop = 12f;
            stage.style.paddingBottom = 12f;

            panel = new VisualElement();
            panel.style.width = Length.Percent(92);
            panel.style.maxWidth = 760f;
            panel.style.height = Length.Percent(92);
            panel.style.backgroundColor = PanelBg;
            panel.style.borderTopLeftRadius = 10f;
            panel.style.borderTopRightRadius = 10f;
            panel.style.borderBottomLeftRadius = 10f;
            panel.style.borderBottomRightRadius = 10f;
            panel.style.borderTopWidth = 1f;
            panel.style.borderBottomWidth = 2f;
            panel.style.borderLeftWidth = 1f;
            panel.style.borderRightWidth = 1f;
            panel.style.borderTopColor = BorderGoldSubtle;
            panel.style.borderBottomColor = BorderGoldSubtle;
            panel.style.borderLeftColor = BorderSlate;
            panel.style.borderRightColor = BorderSlate;
            panel.style.paddingLeft = 28f;
            panel.style.paddingRight = 28f;
            panel.style.paddingTop = 20f;
            panel.style.paddingBottom = 16f;
            panel.style.flexDirection = FlexDirection.Column;
            stage.Add(panel);
            root.Add(stage);

            // Bottom letterbox bar
            root.Add(BuildLetterboxBar(false, string.Empty));
            return root;
        }

        private static VisualElement BuildLetterboxBar(bool isTop, string labelText)
        {
            VisualElement bar = new VisualElement();
            bar.style.height = 28f;
            bar.style.width = Length.Percent(100);
            bar.style.flexShrink = 0f;
            bar.style.backgroundColor = LetterboxColor;
            bar.style.alignItems = Align.Center;
            bar.style.justifyContent = Justify.Center;

            if (isTop)
            {
                bar.style.borderBottomWidth = 1f;
                bar.style.borderBottomColor = BorderGoldSubtle;
            }
            else
            {
                bar.style.borderTopWidth = 1f;
                bar.style.borderTopColor = BorderGoldSubtle;
            }

            if (!string.IsNullOrEmpty(labelText))
            {
                Label brand = new Label(labelText);
                brand.style.fontSize = 10;
                brand.style.color = GoldMuted;
                brand.style.letterSpacing = 3f;
                brand.style.unityFontStyleAndWeight = FontStyle.Bold;
                bar.Add(brand);
            }

            return bar;
        }

        private static VisualElement BuildHeaderBlock(
            string eyebrow,
            string mainTitle,
            Color titleColor,
            string subtitle,
            string extraSubtitle)
        {
            VisualElement header = new VisualElement();
            header.style.flexShrink = 0f;
            header.style.alignItems = Align.Center;
            header.style.marginBottom = 8f;

            Label eyebrowLabel = new Label(eyebrow);
            eyebrowLabel.style.fontSize = 11;
            eyebrowLabel.style.color = GoldAccent;
            eyebrowLabel.style.letterSpacing = 3f;
            eyebrowLabel.style.unityFontStyleAndWeight = FontStyle.Bold;
            eyebrowLabel.style.unityTextAlign = TextAnchor.MiddleCenter;
            eyebrowLabel.style.marginBottom = 4f;
            header.Add(eyebrowLabel);

            Label titleLabel = new Label(mainTitle);
            titleLabel.style.fontSize = 34;
            titleLabel.style.unityFontStyleAndWeight = FontStyle.Bold;
            titleLabel.style.color = titleColor;
            titleLabel.style.letterSpacing = 2f;
            titleLabel.style.unityTextAlign = TextAnchor.MiddleCenter;
            titleLabel.style.whiteSpace = WhiteSpace.Normal;
            titleLabel.style.marginBottom = 4f;
            header.Add(titleLabel);

            if (!string.IsNullOrEmpty(subtitle))
            {
                Label sub = new Label(subtitle);
                sub.style.fontSize = 13;
                sub.style.color = MutedText;
                sub.style.unityTextAlign = TextAnchor.MiddleCenter;
                header.Add(sub);
            }

            if (!string.IsNullOrEmpty(extraSubtitle))
            {
                Label extra = new Label(extraSubtitle);
                extra.style.fontSize = 12;
                extra.style.color = new Color(0.95f, 0.56f, 0.52f, 1f);
                extra.style.unityTextAlign = TextAnchor.MiddleCenter;
                extra.style.whiteSpace = WhiteSpace.Normal;
                extra.style.marginTop = 4f;
                header.Add(extra);
            }

            header.Add(BuildOrnamentalDivider(220f));
            return header;
        }

        private ScrollView CreateCreditsScrollView()
        {
            ScrollView scroll = new ScrollView(ScrollViewMode.Vertical);
            scroll.style.flexGrow = 1f;
            scroll.style.flexShrink = 1f;
            scroll.style.minHeight = 0f;
            scroll.verticalScrollerVisibility = ScrollerVisibility.Auto;
            scroll.horizontalScrollerVisibility = ScrollerVisibility.Hidden;
            scroll.mouseWheelScrollSize = 28f;
            scroll.contentContainer.style.paddingLeft = 10f;
            scroll.contentContainer.style.paddingRight = 14f;
            scroll.contentContainer.style.paddingBottom = 18f;

            scroll.RegisterCallback<WheelEvent>(_ => DisableAutoScroll());
            scroll.RegisterCallback<PointerDownEvent>(_ => DisableAutoScroll());

            _activeScrollView = scroll;
            return scroll;
        }

        private static VisualElement MakeCreditsSectionHeader(string title)
        {
            VisualElement wrapper = new VisualElement();
            wrapper.style.alignItems = Align.Center;
            wrapper.style.marginTop = 18f;
            wrapper.style.marginBottom = 8f;
            wrapper.style.paddingBottom = 5f;
            wrapper.style.borderBottomWidth = 1f;
            wrapper.style.borderBottomColor = new Color(0.91f, 0.72f, 0.29f, 0.22f);

            Label label = new Label(title);
            label.style.fontSize = 12;
            label.style.unityFontStyleAndWeight = FontStyle.Bold;
            label.style.color = GoldAccent;
            label.style.letterSpacing = 2.5f;
            label.style.unityTextAlign = TextAnchor.MiddleCenter;
            wrapper.Add(label);
            return wrapper;
        }

        private static VisualElement MakeCreditRow(string roleLabel, string valueText, Color valueColor)
        {
            VisualElement row = new VisualElement();
            row.style.flexDirection = FlexDirection.Row;
            row.style.alignItems = Align.FlexStart;
            row.style.justifyContent = Justify.Center;
            row.style.paddingTop = 3f;
            row.style.paddingBottom = 3f;

            Label left = new Label(roleLabel);
            left.style.width = Length.Percent(46);
            left.style.fontSize = 11;
            left.style.color = MutedText;
            left.style.letterSpacing = 1.2f;
            left.style.unityTextAlign = TextAnchor.MiddleRight;
            left.style.paddingTop = 2f;
            left.style.whiteSpace = WhiteSpace.Normal;

            VisualElement gap = new VisualElement();
            gap.style.width = 18f;
            gap.style.flexShrink = 0f;

            Label right = new Label(valueText);
            right.style.width = Length.Percent(46);
            right.style.fontSize = 13;
            right.style.unityFontStyleAndWeight = FontStyle.Bold;
            right.style.color = valueColor;
            right.style.unityTextAlign = TextAnchor.MiddleLeft;
            right.style.whiteSpace = WhiteSpace.Normal;

            row.Add(left);
            row.Add(gap);
            row.Add(right);
            return row;
        }

        private static VisualElement MakeLogRow(string clockTime, string tag, Color tagColor, string title, string detail)
        {
            VisualElement row = new VisualElement();
            row.style.flexDirection = FlexDirection.Row;
            row.style.alignItems = Align.Center;
            row.style.paddingTop = 4f;
            row.style.paddingBottom = 4f;
            row.style.paddingLeft = 10f;
            row.style.paddingRight = 10f;
            row.style.marginBottom = 3f;
            row.style.backgroundColor = new Color(0.08f, 0.10f, 0.15f, 0.55f);
            row.style.borderTopLeftRadius = 4f;
            row.style.borderTopRightRadius = 4f;
            row.style.borderBottomLeftRadius = 4f;
            row.style.borderBottomRightRadius = 4f;
            row.style.borderLeftWidth = 2f;
            row.style.borderLeftColor = tagColor;

            Label timeLabel = new Label($"[{clockTime}]");
            timeLabel.style.width = 58f;
            timeLabel.style.flexShrink = 0f;
            timeLabel.style.fontSize = 11;
            timeLabel.style.color = MutedText;

            Label tagLabel = new Label(tag);
            tagLabel.style.width = 78f;
            tagLabel.style.flexShrink = 0f;
            tagLabel.style.fontSize = 10;
            tagLabel.style.unityFontStyleAndWeight = FontStyle.Bold;
            tagLabel.style.color = tagColor;
            tagLabel.style.letterSpacing = 0.8f;

            Label titleLabel = new Label(title);
            titleLabel.style.flexGrow = 1f;
            titleLabel.style.flexShrink = 1f;
            titleLabel.style.fontSize = 12;
            titleLabel.style.color = IvoryText;
            titleLabel.style.whiteSpace = WhiteSpace.Normal;

            row.Add(timeLabel);
            row.Add(tagLabel);
            row.Add(titleLabel);

            if (!string.IsNullOrEmpty(detail))
            {
                Label detailLabel = new Label(detail);
                detailLabel.style.flexShrink = 0f;
                detailLabel.style.fontSize = 11;
                detailLabel.style.color = GoldMuted;
                detailLabel.style.marginLeft = 10f;
                row.Add(detailLabel);
            }

            return row;
        }

        private static VisualElement BuildOrnamentalDivider(float width)
        {
            VisualElement div = new VisualElement();
            div.style.flexDirection = FlexDirection.Row;
            div.style.alignItems = Align.Center;
            div.style.justifyContent = Justify.Center;
            div.style.alignSelf = Align.Center;
            div.style.width = width;
            div.style.marginTop = 10f;
            div.style.marginBottom = 6f;

            VisualElement leftLine = new VisualElement();
            leftLine.style.flexGrow = 1f;
            leftLine.style.height = 1f;
            leftLine.style.backgroundColor = BorderGoldSubtle;

            VisualElement dot = new VisualElement();
            dot.style.width = 6f;
            dot.style.height = 6f;
            dot.style.marginLeft = 10f;
            dot.style.marginRight = 10f;
            dot.style.backgroundColor = GoldAccent;
            dot.style.borderTopLeftRadius = 3f;
            dot.style.borderTopRightRadius = 3f;
            dot.style.borderBottomLeftRadius = 3f;
            dot.style.borderBottomRightRadius = 3f;

            VisualElement rightLine = new VisualElement();
            rightLine.style.flexGrow = 1f;
            rightLine.style.height = 1f;
            rightLine.style.backgroundColor = BorderGoldSubtle;

            div.Add(leftLine);
            div.Add(dot);
            div.Add(rightLine);
            return div;
        }

        private static VisualElement BuildFooterBar()
        {
            VisualElement footer = new VisualElement();
            footer.style.flexShrink = 0f;
            footer.style.alignItems = Align.Center;
            footer.style.paddingTop = 12f;
            footer.style.marginTop = 6f;
            footer.style.borderTopWidth = 1f;
            footer.style.borderTopColor = BorderSlate;
            return footer;
        }

        private Button BuildAutoScrollToggleButton()
        {
            _autoScrollToggleBtn = new Button(() =>
            {
                _autoScrollEnabled = !_autoScrollEnabled;
                if (_autoScrollEnabled)
                {
                    _pauseTimer = 0f;
                }

                UpdateAutoScrollButtonText();
            });
            _autoScrollToggleBtn.style.marginTop = 6f;
            _autoScrollToggleBtn.style.paddingLeft = 10f;
            _autoScrollToggleBtn.style.paddingRight = 10f;
            _autoScrollToggleBtn.style.paddingTop = 3f;
            _autoScrollToggleBtn.style.paddingBottom = 3f;
            _autoScrollToggleBtn.style.fontSize = 10;
            _autoScrollToggleBtn.style.letterSpacing = 1f;
            _autoScrollToggleBtn.style.color = MutedText;
            _autoScrollToggleBtn.style.backgroundColor = new Color(0.08f, 0.10f, 0.15f, 0.45f);
            _autoScrollToggleBtn.style.borderTopWidth = 0f;
            _autoScrollToggleBtn.style.borderBottomWidth = 0f;
            _autoScrollToggleBtn.style.borderLeftWidth = 0f;
            _autoScrollToggleBtn.style.borderRightWidth = 0f;
            UpdateAutoScrollButtonText();
            return _autoScrollToggleBtn;
        }

        private void UpdateAutoScrollButtonText()
        {
            if (_autoScrollToggleBtn != null)
            {
                _autoScrollToggleBtn.text = _autoScrollEnabled ? "Auto-scroll: ON" : "Auto-scroll: OFF";
            }
        }

        private void DisableAutoScroll()
        {
            if (_autoScrollEnabled)
            {
                _autoScrollEnabled = false;
                UpdateAutoScrollButtonText();
            }
        }

        private void ResetScrollState()
        {
            _autoScrollEnabled = true;
            _pauseTimer = InitialPauseSeconds;
            _activeScrollView = null;
            _autoScrollToggleBtn = null;
        }

        private static Button MakeActionButton(string text, Color bg, Color fg, float width, Action onClick)
        {
            Button btn = new Button(onClick) { text = text };
            btn.style.width = width;
            btn.style.height = 46f;
            btn.style.fontSize = 15;
            btn.style.unityFontStyleAndWeight = FontStyle.Bold;
            btn.style.backgroundColor = bg;
            btn.style.color = fg;
            btn.style.borderTopLeftRadius = 6f;
            btn.style.borderTopRightRadius = 6f;
            btn.style.borderBottomLeftRadius = 6f;
            btn.style.borderBottomRightRadius = 6f;
            btn.style.borderTopWidth = 1f;
            btn.style.borderBottomWidth = 2f;
            btn.style.borderLeftWidth = 1f;
            btn.style.borderRightWidth = 1f;
            btn.style.borderTopColor = BorderGoldSubtle;
            btn.style.borderBottomColor = new Color(0.05f, 0.06f, 0.09f, 1f);
            btn.style.borderLeftColor = BorderGoldSubtle;
            btn.style.borderRightColor = BorderGoldSubtle;

            Color hoverBg = new Color(
                Mathf.Clamp01(bg.r + 0.09f),
                Mathf.Clamp01(bg.g + 0.09f),
                Mathf.Clamp01(bg.b + 0.09f),
                1f);
            btn.RegisterCallback<PointerEnterEvent>(_ =>
            {
                btn.style.backgroundColor = hoverBg;
                btn.style.borderTopColor = GoldAccent;
                btn.style.borderLeftColor = GoldAccent;
                btn.style.borderRightColor = GoldAccent;
            });
            btn.RegisterCallback<PointerLeaveEvent>(_ =>
            {
                btn.style.backgroundColor = bg;
                btn.style.borderTopColor = BorderGoldSubtle;
                btn.style.borderLeftColor = BorderGoldSubtle;
                btn.style.borderRightColor = BorderGoldSubtle;
            });
            return btn;
        }

        private static Label MakeCenteredBody(string text, int fontSize, Color color)
        {
            Label lbl = new Label(text);
            lbl.style.fontSize = fontSize;
            lbl.style.color = color;
            lbl.style.whiteSpace = WhiteSpace.Normal;
            lbl.style.unityTextAlign = TextAnchor.MiddleCenter;
            return lbl;
        }

        private static (string Tag, Color Color) FormatLogCategory(EventLogCategory category)
        {
            return category switch
            {
                EventLogCategory.Service => ("SERVICIO", GoodColor),
                EventLogCategory.Theft => ("ROBO", GoldAccent),
                EventLogCategory.Stash => ("MALETA", new Color(0.45f, 0.78f, 0.96f, 1f)),
                EventLogCategory.Dialogue => ("DIÁLOGO", new Color(0.76f, 0.68f, 0.96f, 1f)),
                EventLogCategory.Alert => ("ALERTA", AlertColor),
                _ => ("EVENTO", MutedText)
            };
        }

        private static string FormatDetectionSource(DetectionSource? source)
        {
            return source switch
            {
                DetectionSource.Camera => "Cámara",
                DetectionSource.Guard => "Guardia",
                DetectionSource.Guest => "Invitado",
                DetectionSource.SuspiciousDialogue => "Diálogo",
                _ => "Seguridad"
            };
        }

        private void EnsureTextures()
        {
            if (_backgroundTexture == null)
            {
                _backgroundTexture = Resources.Load<Texture2D>("UI/StartMenuBackground");
                if (_backgroundTexture == null)
                {
                    _backgroundTexture = CreateFallbackTexture();
                }
            }

            if (_vignetteTexture == null)
            {
                _vignetteTexture = CreateVignetteTexture();
            }
        }

        private static Texture2D CreateVignetteTexture()
        {
            const int width = 64;
            const int height = 36;
            Texture2D tex = new Texture2D(width, height, TextureFormat.RGBA32, false)
            {
                wrapMode = TextureWrapMode.Clamp,
                filterMode = FilterMode.Bilinear
            };

            for (int y = 0; y < height; y++)
            {
                for (int x = 0; x < width; x++)
                {
                    float dx = (x / (float)(width - 1) - 0.5f) * 2f;
                    float dy = (y / (float)(height - 1) - 0.42f) * 2f;
                    float dist = Mathf.Clamp01(Mathf.Sqrt(dx * dx + dy * dy) / 1.25f);
                    float alpha = Mathf.Lerp(0.68f, 0.94f, dist * dist);
                    tex.SetPixel(x, y, new Color(0.02f, 0.028f, 0.048f, alpha));
                }
            }

            tex.Apply();
            return tex;
        }

        private static Texture2D CreateFallbackTexture()
        {
            const int size = 8;
            Texture2D tex = new Texture2D(size, size, TextureFormat.RGBA32, false);
            Color baseColor = new Color(0.04f, 0.05f, 0.09f, 1f);
            for (int y = 0; y < size; y++)
            {
                for (int x = 0; x < size; x++)
                {
                    tex.SetPixel(x, y, baseColor);
                }
            }

            tex.Apply();
            return tex;
        }
    }
}
