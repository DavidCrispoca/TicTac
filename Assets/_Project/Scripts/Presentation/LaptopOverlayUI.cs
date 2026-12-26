using System;
using System.Collections.Generic;
using ElServicio.Data;
using ElServicio.Domain;
using UnityEngine;
using UnityEngine.UIElements;

namespace ElServicio.Presentation
{
    public enum LaptopTab
    {
        Jobs,
        Home,
        Character,
        Messages
    }

    public sealed class LaptopOverlayUI
    {
        private LaptopTab _activeTab = LaptopTab.Jobs;
        private JobOffer _preparingOffer;

        public LaptopTab ActiveTab => _activeTab;

        public void Open(LaptopTab initialTab = LaptopTab.Jobs)
        {
            _activeTab = initialTab;
            _preparingOffer = null;
        }

        public void ShowPreparation(JobOffer offer)
        {
            _activeTab = LaptopTab.Jobs;
            _preparingOffer = offer;
        }

        public void ClearPreparation()
        {
            _preparingOffer = null;
        }

        public VisualElement Build(
            CareerState state,
            CareerProgressionService progression,
            IReadOnlyList<JobOffer> offers,
            IReadOnlyList<ApartmentUpgradeDefinition> homeUpgrades,
            IReadOnlyList<ApartmentUpgradeDefinition> characterStock,
            Action onClose,
            Action<LaptopTab> onTabChanged,
            Action onSearchManualOffers,
            Action onSellAllLoot,
            Action onBuyFakeDocuments,
            Action onTriggerEscapeEnding,
            Action<JobOffer> onSelectOffer,
            Action<JobOffer> onStartEvent,
            Action<ApartmentUpgradeDefinition> onPurchaseUpgrade,
            Action<ApartmentDefinition> onMoveApartment)
        {
            VisualElement backdrop = new VisualElement();
            backdrop.style.position = Position.Absolute;
            backdrop.style.left = 0;
            backdrop.style.right = 0;
            backdrop.style.top = 0;
            backdrop.style.bottom = 0;
            backdrop.style.backgroundColor = new Color(0.03f, 0.04f, 0.07f, 0.72f);
            backdrop.style.alignItems = Align.Center;
            backdrop.style.justifyContent = Justify.Center;

            // Laptop bezel frame
            VisualElement chassis = new VisualElement();
            chassis.style.width = Length.Percent(92);
            chassis.style.maxWidth = 1080f;
            chassis.style.height = Length.Percent(90);
            chassis.style.maxHeight = 670f;
            chassis.style.backgroundColor = new Color(0.11f, 0.12f, 0.15f, 1f);
            chassis.style.borderTopLeftRadius = 18f;
            chassis.style.borderTopRightRadius = 18f;
            chassis.style.borderBottomLeftRadius = 12f;
            chassis.style.borderBottomRightRadius = 12f;
            chassis.style.paddingLeft = 18f;
            chassis.style.paddingRight = 18f;
            chassis.style.paddingTop = 10f;
            chassis.style.paddingBottom = 14f;
            chassis.style.flexDirection = FlexDirection.Column;
            chassis.style.borderLeftWidth = 2f;
            chassis.style.borderRightWidth = 2f;
            chassis.style.borderTopWidth = 2f;
            chassis.style.borderBottomWidth = 4f;
            Color frameBorder = new Color(0.28f, 0.31f, 0.38f, 1f);
            chassis.style.borderLeftColor = frameBorder;
            chassis.style.borderRightColor = frameBorder;
            chassis.style.borderTopColor = frameBorder;
            chassis.style.borderBottomColor = new Color(0.20f, 0.22f, 0.28f, 1f);

            // Webcam dot
            VisualElement camRow = new VisualElement();
            camRow.style.alignItems = Align.Center;
            camRow.style.marginBottom = 8f;
            camRow.style.flexShrink = 0f;
            VisualElement webcam = new VisualElement();
            webcam.style.width = 8f;
            webcam.style.height = 8f;
            webcam.style.borderTopLeftRadius = 4f;
            webcam.style.borderTopRightRadius = 4f;
            webcam.style.borderBottomLeftRadius = 4f;
            webcam.style.borderBottomRightRadius = 4f;
            webcam.style.backgroundColor = new Color(0.04f, 0.24f, 0.32f, 1f);
            camRow.Add(webcam);
            chassis.Add(camRow);

            // Inner glowing laptop screen
            VisualElement screen = new VisualElement();
            screen.style.flexGrow = 1f;
            screen.style.flexShrink = 1f;
            screen.style.minHeight = 0f;
            screen.style.flexDirection = FlexDirection.Column;
            screen.style.backgroundColor = new Color(0.06f, 0.08f, 0.12f, 1f);
            screen.style.borderTopLeftRadius = 8f;
            screen.style.borderTopRightRadius = 8f;
            screen.style.borderBottomLeftRadius = 8f;
            screen.style.borderBottomRightRadius = 8f;
            screen.style.overflow = Overflow.Hidden;
            screen.style.borderLeftWidth = 1f;
            screen.style.borderRightWidth = 1f;
            screen.style.borderTopWidth = 1f;
            screen.style.borderBottomWidth = 1f;
            Color screenBorder = new Color(0.18f, 0.42f, 0.56f, 0.65f);
            screen.style.borderLeftColor = screenBorder;
            screen.style.borderRightColor = screenBorder;
            screen.style.borderTopColor = screenBorder;
            screen.style.borderBottomColor = screenBorder;

            // OS top bar
            VisualElement topBar = new VisualElement();
            topBar.style.flexDirection = FlexDirection.Row;
            topBar.style.justifyContent = Justify.SpaceBetween;
            topBar.style.alignItems = Align.Center;
            topBar.style.flexShrink = 0f;
            topBar.style.backgroundColor = new Color(0.09f, 0.13f, 0.19f, 1f);
            topBar.style.paddingLeft = 18f;
            topBar.style.paddingRight = 18f;
            topBar.style.paddingTop = 10f;
            topBar.style.paddingBottom = 10f;
            topBar.style.borderBottomWidth = 1f;
            topBar.style.borderBottomColor = new Color(0.18f, 0.28f, 0.38f, 1f);

            Label osBrand = MakeLabel($"BogotáOS  ·  Noche {state.NightNumber}", 13, new Color(0.45f, 0.84f, 0.98f), true);
            osBrand.style.marginBottom = 0f;
            Label statusRight = MakeLabel(
                $"${state.Money:N0}   |   Rep {state.Reputation}   |   Sospecha {state.Suspicion}   |   Wi-Fi OK  ·  92%",
                12,
                new Color(0.84f, 0.89f, 0.95f),
                false);
            statusRight.style.marginBottom = 0f;

            Button closeBtn = MakeButton("Cerrar [Esc]", onClose, new Color(0.36f, 0.16f, 0.18f));
            closeBtn.style.marginTop = 0f;
            closeBtn.style.paddingTop = 5f;
            closeBtn.style.paddingBottom = 5f;

            VisualElement rightGroup = new VisualElement { style = { flexDirection = FlexDirection.Row, alignItems = Align.Center } };
            statusRight.style.marginRight = 14f;
            rightGroup.Add(statusRight);
            rightGroup.Add(closeBtn);
            topBar.Add(osBrand);
            topBar.Add(rightGroup);
            screen.Add(topBar);

            // Tab navigation bar
            VisualElement tabsBar = new VisualElement();
            tabsBar.style.flexDirection = FlexDirection.Row;
            tabsBar.style.flexShrink = 0f;
            tabsBar.style.backgroundColor = new Color(0.07f, 0.10f, 0.15f, 1f);
            tabsBar.style.paddingLeft = 18f;
            tabsBar.style.paddingRight = 18f;
            tabsBar.style.paddingTop = 10f;
            tabsBar.style.paddingBottom = 10f;
            tabsBar.style.borderBottomWidth = 1f;
            tabsBar.style.borderBottomColor = new Color(0.15f, 0.20f, 0.28f, 1f);

            tabsBar.Add(MakeTabButton("Trabajos", LaptopTab.Jobs, () => { _preparingOffer = null; onTabChanged(LaptopTab.Jobs); }));
            tabsBar.Add(MakeTabButton("Hogar", LaptopTab.Home, () => onTabChanged(LaptopTab.Home)));
            tabsBar.Add(MakeTabButton("Personaje", LaptopTab.Character, () => onTabChanged(LaptopTab.Character)));
            tabsBar.Add(MakeTabButton($"Mensajes ({state.InboxMessages.Count})", LaptopTab.Messages, () => onTabChanged(LaptopTab.Messages)));
            screen.Add(tabsBar);

            // Main scrollable viewport (flexShrink + minHeight: 0 ensures Unity UI Toolkit always scrolls)
            ScrollView scroll = new ScrollView(ScrollViewMode.Vertical);
            scroll.style.flexGrow = 1f;
            scroll.style.flexShrink = 1f;
            scroll.style.minHeight = 0f;
            scroll.verticalScrollerVisibility = ScrollerVisibility.AlwaysVisible;
            scroll.horizontalScrollerVisibility = ScrollerVisibility.Hidden;
            scroll.mouseWheelScrollSize = 32f;
            scroll.contentContainer.style.paddingLeft = 24f;
            scroll.contentContainer.style.paddingRight = 24f;
            scroll.contentContainer.style.paddingTop = 18f;
            scroll.contentContainer.style.paddingBottom = 28f;

            switch (_activeTab)
            {
                case LaptopTab.Jobs:
                    if (_preparingOffer != null)
                    {
                        BuildPreparationView(scroll, _preparingOffer, onStartEvent, () => { _preparingOffer = null; onTabChanged(LaptopTab.Jobs); });
                    }
                    else
                    {
                        BuildJobsTab(scroll, state, progression, offers, onSearchManualOffers, onSellAllLoot, onBuyFakeDocuments, onTriggerEscapeEnding, onSelectOffer);
                    }
                    break;
                case LaptopTab.Home:
                    BuildHomeTab(scroll, state, homeUpgrades, onPurchaseUpgrade, onMoveApartment);
                    break;
                case LaptopTab.Character:
                    BuildCharacterTab(scroll, state, characterStock, onPurchaseUpgrade);
                    break;
                case LaptopTab.Messages:
                    BuildMessagesTab(scroll, state);
                    break;
            }

            screen.Add(scroll);
            chassis.Add(screen);

            // Laptop bottom hinge bar
            VisualElement hinge = new VisualElement();
            hinge.style.height = 6f;
            hinge.style.width = 140f;
            hinge.style.alignSelf = Align.Center;
            hinge.style.marginTop = 8f;
            hinge.style.borderTopLeftRadius = 3f;
            hinge.style.borderTopRightRadius = 3f;
            hinge.style.borderBottomLeftRadius = 3f;
            hinge.style.borderBottomRightRadius = 3f;
            hinge.style.flexShrink = 0f;
            hinge.style.backgroundColor = new Color(0.24f, 0.27f, 0.34f, 1f);
            chassis.Add(hinge);

            backdrop.Add(chassis);
            return backdrop;
        }

        private void BuildJobsTab(
            VisualElement container,
            CareerState state,
            CareerProgressionService progression,
            IReadOnlyList<JobOffer> offers,
            Action onSearchManualOffers,
            Action onSellAllLoot,
            Action onBuyFakeDocuments,
            Action onTriggerEscapeEnding,
            Action<JobOffer> onSelectOffer)
        {
            // Loot sale panel
            if (state.StashedLootToSell.Count > 0)
            {
                int estValue = 0;
                for (int i = 0; i < state.StashedLootToSell.Count; i++)
                {
                    estValue += state.StashedLootToSell[i].Value;
                }

                VisualElement sellCard = MakeSectionCard(new Color(0.11f, 0.16f, 0.14f, 1f));
                sellCard.Add(MakeLabel("Venta de botín guardado", 14, new Color(0.56f, 0.92f, 0.68f), true));
                sellCard.Add(MakeLabel($"Tienes {state.StashedLootToSell.Count} objeto(s) listos para liquidar por ${estValue:N0}.", 12, new Color(0.86f, 0.91f, 0.88f), false));
                sellCard.Add(MakeButton($"Vender todo (+${estValue:N0})", onSellAllLoot, new Color(0.19f, 0.45f, 0.31f)));
                container.Add(sellCard);
            }

            // Escape & fake documents panel
            if (progression.CanTriggerEscapeEnding(state))
            {
                VisualElement escapeCard = MakeSectionCard(new Color(0.22f, 0.11f, 0.11f, 1f));
                escapeCard.Add(MakeLabel("Salida de Bogotá disponible", 14, new Color(0.98f, 0.72f, 0.56f), true));
                escapeCard.Add(MakeLabel("Tienes el capital, los documentos falsos y el golpe presidencial completado.", 12, Color.white, false));
                escapeCard.Add(MakeButton("Huir del país (Final)", onTriggerEscapeEnding, new Color(0.65f, 0.25f, 0.20f)));
                container.Add(escapeCard);
            }
            else if (state.FakeDocumentsContactUnlocked && !state.FakeDocumentsPurchased)
            {
                VisualElement docsCard = MakeSectionCard(new Color(0.14f, 0.13f, 0.20f, 1f));
                docsCard.Add(MakeLabel("Contacto de documentos falsos", 14, new Color(0.76f, 0.72f, 0.98f), true));
                docsCard.Add(MakeLabel($"Costo de pasaporte e identidad nueva: ${progression.FakeDocumentsCost:N0}", 12, new Color(0.86f, 0.88f, 0.94f), false));
                bool canBuy = state.Money >= progression.FakeDocumentsCost;
                docsCard.Add(MakeButton(
                    $"Comprar documentos falsos (${progression.FakeDocumentsCost:N0})",
                    onBuyFakeDocuments,
                    canBuy ? new Color(0.32f, 0.28f, 0.58f) : new Color(0.22f, 0.23f, 0.27f)));
                container.Add(docsCard);
            }

            container.Add(MakeSectionTitle("Ofertas de trabajo disponibles", new Color(0.95f, 0.86f, 0.54f)));
            if (offers.Count == 0)
            {
                VisualElement emptyCard = MakeSectionCard(new Color(0.11f, 0.13f, 0.18f, 1f));
                emptyCard.Add(MakeLabel("Sin invitaciones entrantes de la agencia.", 13, new Color(0.92f, 0.65f, 0.58f), true));
                emptyCard.Add(MakeLabel("Puedes buscar turnos manualmente (menor paga y pocos botines) o ir a dormir en el camarote para recargar el portal.", 12, new Color(0.82f, 0.86f, 0.92f), false));
                emptyCard.Add(MakeButton("Buscar trabajos manualmente", onSearchManualOffers, new Color(0.24f, 0.34f, 0.46f)));
                container.Add(emptyCard);
                return;
            }

            for (int i = 0; i < offers.Count; i++)
            {
                JobOffer offer = offers[i];
                VisualElement card = MakeSectionCard(new Color(0.10f, 0.13f, 0.19f, 1f));
                string badge = offer.IsCleanShiftRecommended ? "  ·  [SUGERIDO: EN LIMPIO]" : string.Empty;
                string source = offer.Source == OfferSource.ManualSearch ? " (Turno manual)" : string.Empty;
                card.Add(MakeLabel($"{offer.LevelDefinition.Title}{source}{badge}", 14, new Color(0.95f, 0.96f, 0.99f), true));
                card.Add(MakeLabel($"{offer.LevelDefinition.LocationInBogota}  |  Pago base: ${offer.EffectiveBasePay:N0}  |  Botines posibles: {offer.PlannedLoot.Count}", 12, new Color(0.75f, 0.82f, 0.90f), false));
                card.Add(MakeLabel(offer.LevelDefinition.Description, 11, new Color(0.68f, 0.74f, 0.82f), false));
                card.Add(MakeButton("Preparar golpe y ver mapa", () => onSelectOffer(offer), new Color(0.18f, 0.36f, 0.52f)));
                container.Add(card);
            }
        }

        private void BuildPreparationView(
            VisualElement container,
            JobOffer offer,
            Action<JobOffer> onStartEvent,
            Action onBack)
        {
            EventLevelDefinition lvl = offer.LevelDefinition;
            EventFloorplanDefinition floorplan = EventFloorplanCatalog.GetFloorplan(lvl.Tier);
            int totalPeople = floorplan.AmbientNpcCount + lvl.Dialogues.Count + lvl.GuardCount;

            VisualElement card = MakeSectionCard(new Color(0.09f, 0.12f, 0.18f, 1f));
            card.Add(MakeLabel($"Preparación del golpe: {lvl.Title}", 16, new Color(0.56f, 0.86f, 0.98f), true));
            card.Add(MakeLabel($"Ubicación: {lvl.LocationInBogota}", 12, new Color(0.84f, 0.89f, 0.94f), false));
            card.Add(MakeLabel($"Escala: {floorplan.Rooms.Count} habitaciones  |  ~{totalPeople} personas  |  Dimensión: {floorplan.TotalWidth:0}×{floorplan.TotalHeight:0}", 12, new Color(0.76f, 0.88f, 0.98f), false));
            card.Add(MakeLabel($"Mapa: {lvl.MapPreviewSummary}", 12, new Color(0.84f, 0.89f, 0.94f), false));
            card.Add(MakeLabel($"Seguridad: {lvl.CameraCount} cámara(s), {lvl.GuardCount} guardia(s)  |  Maleta en bodega aparte: {lvl.BackpackHideoutName}", 12, new Color(0.96f, 0.78f, 0.52f), false));
            card.Add(MakeLabel(offer.MapNotes, 11, new Color(0.72f, 0.78f, 0.86f), false));

            VisualElement lootBox = MakeSectionCard(new Color(0.07f, 0.09f, 0.14f, 1f));
            lootBox.Add(MakeLabel("Posibles botines aleatorios y horarios de aparición (inicio 20:00)", 13, new Color(0.95f, 0.82f, 0.42f), true));
            for (int i = 0; i < offer.PlannedLoot.Count; i++)
            {
                SpawnedLootInstance loot = offer.PlannedLoot[i];
                string gameType = loot.Definition.MinigameType == StealMinigameType.KeySequence ? "Teclas" : "Precisión mouse";
                lootBox.Add(MakeLabel(
                    $"• [{loot.ScheduledTimeLabel}] {loot.Definition.DisplayName} — ${loot.Definition.Value:N0}  |  Habitación: {loot.ZoneName}  |  {gameType} (Nv.{loot.Definition.MinigameDifficulty})",
                    12,
                    new Color(0.88f, 0.90f, 0.94f),
                    false));
            }
            card.Add(lootBox);

            VisualElement actions = new VisualElement { style = { flexDirection = FlexDirection.Row, marginTop = 8f } };
            Button startBtn = MakeButton("Iniciar evento", () => onStartEvent(offer), new Color(0.19f, 0.48f, 0.34f));
            startBtn.style.marginRight = 10f;
            actions.Add(startBtn);
            actions.Add(MakeButton("Volver a ofertas", onBack, new Color(0.26f, 0.29f, 0.36f)));
            card.Add(actions);

            container.Add(card);
        }

        private void BuildHomeTab(
            VisualElement container,
            CareerState state,
            IReadOnlyList<ApartmentUpgradeDefinition> homeUpgrades,
            Action<ApartmentUpgradeDefinition> onPurchaseUpgrade,
            Action<ApartmentDefinition> onMoveApartment)
        {
            ApartmentDefinition currentApt = BogotaGameCatalog.GetApartment(state.CurrentApartment);
            VisualElement currentCard = MakeSectionCard(new Color(0.10f, 0.13f, 0.19f, 1f));
            currentCard.Add(MakeLabel($"Vivienda actual: {currentApt.DisplayName} ({currentApt.DistrictInBogota})", 14, new Color(0.95f, 0.88f, 0.62f), true));
            currentCard.Add(MakeLabel(currentApt.Description, 12, new Color(0.84f, 0.88f, 0.92f), false));
            currentCard.Add(MakeLabel(currentApt.LonelinessNote, 11, new Color(0.62f, 0.68f, 0.78f), false));
            container.Add(currentCard);

            container.Add(MakeSectionTitle("Personalizar habitación", new Color(0.56f, 0.86f, 0.98f)));
            if (homeUpgrades.Count == 0)
            {
                container.Add(MakeLabel("Ya adquiriste todas las mejoras disponibles para tu habitación.", 12, new Color(0.75f, 0.82f, 0.90f), false));
            }
            else
            {
                for (int i = 0; i < homeUpgrades.Count; i++)
                {
                    ApartmentUpgradeDefinition upg = homeUpgrades[i];
                    VisualElement itemCard = MakeSectionCard(new Color(0.10f, 0.12f, 0.17f, 1f));
                    itemCard.Add(MakeLabel($"{upg.DisplayName} — ${upg.Cost:N0}", 13, Color.white, true));
                    itemCard.Add(MakeLabel(upg.Description, 11, new Color(0.74f, 0.80f, 0.88f), false));
                    bool affordable = state.Money >= upg.Cost;
                    itemCard.Add(MakeButton(
                        affordable ? $"Comprar e instalar (${upg.Cost:N0})" : $"Dinero insuficiente (${upg.Cost:N0})",
                        () => onPurchaseUpgrade(upg),
                        affordable ? new Color(0.20f, 0.42f, 0.50f) : new Color(0.22f, 0.23f, 0.27f)));
                    container.Add(itemCard);
                }
            }

            container.Add(MakeSectionTitle("Mudarse de apartamento", new Color(0.56f, 0.86f, 0.98f)));
            IReadOnlyList<ApartmentDefinition> allApts = BogotaGameCatalog.GetAllApartments();
            bool hasBetterApt = false;
            for (int i = 0; i < allApts.Count; i++)
            {
                ApartmentDefinition apt = allApts[i];
                if (apt.Tier <= state.CurrentApartment)
                {
                    continue;
                }

                hasBetterApt = true;
                VisualElement aptCard = MakeSectionCard(new Color(0.11f, 0.12f, 0.18f, 1f));
                aptCard.Add(MakeLabel($"{apt.DisplayName} — {apt.DistrictInBogota} (${apt.PurchaseCost:N0})", 13, Color.white, true));
                aptCard.Add(MakeLabel(apt.Description, 11, new Color(0.74f, 0.80f, 0.88f), false));
                bool canAfford = state.Money >= apt.PurchaseCost;
                aptCard.Add(MakeButton(
                    $"Mudarse (${apt.PurchaseCost:N0})",
                    () => onMoveApartment(apt),
                    canAfford ? new Color(0.32f, 0.44f, 0.28f) : new Color(0.22f, 0.23f, 0.27f)));
                container.Add(aptCard);
            }

            if (!hasBetterApt)
            {
                container.Add(MakeLabel("Ya vives en la vivienda de mayor nivel en Bogotá.", 12, new Color(0.75f, 0.82f, 0.90f), false));
            }
        }

        private void BuildCharacterTab(
            VisualElement container,
            CareerState state,
            IReadOnlyList<ApartmentUpgradeDefinition> characterStock,
            Action<ApartmentUpgradeDefinition> onPurchaseUpgrade)
        {
            VisualElement statsCard = MakeSectionCard(new Color(0.10f, 0.13f, 0.19f, 1f));
            statsCard.Add(MakeLabel("Perfil del protagonista", 14, new Color(0.95f, 0.86f, 0.54f), true));
            statsCard.Add(MakeLabel(
                $"Bolsillos: {state.PocketCapacity} objetos   |   Mochila: {state.BackpackCapacity} objetos   |   Reputación: {state.Reputation}/100",
                12, Color.white, false));
            statsCard.Add(MakeLabel(
                $"Sospecha actual: {state.Suspicion}/100   |   Veces pillado: {state.TimesCaught}   |   Equipamiento adquirido: {state.OwnedUpgradeIds.Count}",
                12, new Color(0.80f, 0.86f, 0.92f), false));
            container.Add(statsCard);

            container.Add(MakeSectionTitle("Artículos de personaje (rotación nocturna)", new Color(0.56f, 0.86f, 0.98f)));
            container.Add(MakeLabel("Ve a dormir en el camarote para recargar las ofertas de trabajo y renovar estos artículos.", 11, new Color(0.68f, 0.76f, 0.86f), false));

            if (characterStock.Count == 0)
            {
                container.Add(MakeLabel("No hay artículos nuevos disponibles en este momento.", 12, new Color(0.75f, 0.82f, 0.90f), false));
                return;
            }

            for (int i = 0; i < characterStock.Count; i++)
            {
                ApartmentUpgradeDefinition gear = characterStock[i];
                VisualElement card = MakeSectionCard(new Color(0.11f, 0.13f, 0.20f, 1f));
                card.Add(MakeLabel($"{gear.DisplayName} — ${gear.Cost:N0}", 13, Color.white, true));
                card.Add(MakeLabel(gear.Description, 11, new Color(0.74f, 0.80f, 0.88f), false));
                bool canAfford = state.Money >= gear.Cost;
                card.Add(MakeButton(
                    canAfford ? $"Equipar / comprar (${gear.Cost:N0})" : $"Dinero insuficiente (${gear.Cost:N0})",
                    () => onPurchaseUpgrade(gear),
                    canAfford ? new Color(0.24f, 0.42f, 0.56f) : new Color(0.22f, 0.23f, 0.27f)));
                container.Add(card);
            }
        }

        private void BuildMessagesTab(VisualElement container, CareerState state)
        {
            container.Add(MakeSectionTitle("Bandeja de mensajes", new Color(0.56f, 0.86f, 0.98f)));
            if (state.InboxMessages.Count == 0)
            {
                container.Add(MakeLabel("No hay mensajes nuevos.", 12, new Color(0.75f, 0.82f, 0.90f), false));
                return;
            }

            for (int i = state.InboxMessages.Count - 1; i >= 0; i--)
            {
                BossMessage msg = state.InboxMessages[i];
                Color cardColor = msg.Severity switch
                {
                    BossMessageSeverity.Fired => new Color(0.28f, 0.11f, 0.12f, 1f),
                    BossMessageSeverity.Critical => new Color(0.24f, 0.13f, 0.11f, 1f),
                    BossMessageSeverity.Warning => new Color(0.22f, 0.18f, 0.11f, 1f),
                    _ => new Color(0.10f, 0.13f, 0.19f, 1f)
                };

                VisualElement card = MakeSectionCard(cardColor);
                card.Add(MakeLabel($"[Noche {msg.NightNumber} · {msg.SenderName}]  {msg.Subject}", 13, new Color(0.96f, 0.94f, 0.88f), true));
                card.Add(MakeLabel(msg.Body, 12, new Color(0.84f, 0.88f, 0.92f), false));
                container.Add(card);
            }
        }

        private Button MakeTabButton(string label, LaptopTab tab, Action onClick)
        {
            bool active = _activeTab == tab;
            Button btn = MakeButton(
                label,
                onClick,
                active ? new Color(0.18f, 0.42f, 0.58f) : new Color(0.12f, 0.15f, 0.21f));
            btn.style.marginTop = 0f;
            btn.style.marginRight = 8f;
            btn.style.paddingLeft = 14f;
            btn.style.paddingRight = 14f;
            return btn;
        }

        private static VisualElement MakeSectionCard(Color bg)
        {
            VisualElement card = new VisualElement();
            card.style.backgroundColor = bg;
            card.style.paddingLeft = 18f;
            card.style.paddingRight = 18f;
            card.style.paddingTop = 14f;
            card.style.paddingBottom = 14f;
            card.style.marginTop = 10f;
            card.style.marginBottom = 12f;
            card.style.borderTopLeftRadius = 8f;
            card.style.borderTopRightRadius = 8f;
            card.style.borderBottomLeftRadius = 8f;
            card.style.borderBottomRightRadius = 8f;
            card.style.borderLeftWidth = 1f;
            card.style.borderRightWidth = 1f;
            card.style.borderTopWidth = 1f;
            card.style.borderBottomWidth = 1f;
            Color border = new Color(0.32f, 0.42f, 0.56f, 0.28f);
            card.style.borderLeftColor = border;
            card.style.borderRightColor = border;
            card.style.borderTopColor = border;
            card.style.borderBottomColor = border;
            return card;
        }

        private static Label MakeSectionTitle(string text, Color color)
        {
            Label label = MakeLabel(text, 16, color, true);
            label.style.marginTop = 16f;
            label.style.marginBottom = 8f;
            return label;
        }

        private static Label MakeLabel(string text, int size, Color color, bool bold)
        {
            Label label = new Label(text);
            label.style.fontSize = size;
            label.style.color = color;
            label.style.whiteSpace = WhiteSpace.Normal;
            label.style.marginBottom = 6f;
            if (bold)
            {
                label.style.unityFontStyleAndWeight = FontStyle.Bold;
            }

            return label;
        }

        private static Button MakeButton(string text, Action onClick, Color bg)
        {
            Button button = new Button(onClick) { text = text };
            button.style.marginTop = 10f;
            button.style.paddingTop = 9f;
            button.style.paddingBottom = 9f;
            button.style.paddingLeft = 14f;
            button.style.paddingRight = 14f;
            button.style.backgroundColor = bg;
            button.style.color = Color.white;
            button.style.borderTopLeftRadius = 5f;
            button.style.borderTopRightRadius = 5f;
            button.style.borderBottomLeftRadius = 5f;
            button.style.borderBottomRightRadius = 5f;
            return button;
        }
    }
}
