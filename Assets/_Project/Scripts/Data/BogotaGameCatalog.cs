using System;
using System.Collections.Generic;
using ElServicio.Domain;

namespace ElServicio.Data
{
    public static class BogotaGameCatalog
    {
        private static readonly IReadOnlyList<EventLevelDefinition> LevelsCache = BuildLevels();
        private static readonly IReadOnlyList<ApartmentDefinition> ApartmentsCache = BuildApartments();
        private static readonly IReadOnlyList<ApartmentUpgradeDefinition> UpgradesCache = BuildUpgrades();
        private static readonly Dictionary<string, LootItemDefinition> LootLookup = BuildLootLookup(LevelsCache);

        public static IReadOnlyList<EventLevelDefinition> GetAllLevels() => LevelsCache;
        public static IReadOnlyList<ApartmentDefinition> GetAllApartments() => ApartmentsCache;
        public static IReadOnlyList<ApartmentUpgradeDefinition> GetAllUpgrades() => UpgradesCache;

        public static EventLevelDefinition GetLevel(EventTier tier)
        {
            for (int i = 0; i < LevelsCache.Count; i++)
            {
                if (LevelsCache[i].Tier == tier)
                {
                    return LevelsCache[i];
                }
            }

            return LevelsCache[0];
        }

        public static ApartmentDefinition GetApartment(ApartmentTier tier)
        {
            for (int i = 0; i < ApartmentsCache.Count; i++)
            {
                if (ApartmentsCache[i].Tier == tier)
                {
                    return ApartmentsCache[i];
                }
            }

            return ApartmentsCache[0];
        }

        public static LootItemDefinition FindLootById(string id)
        {
            if (string.IsNullOrWhiteSpace(id))
            {
                return null;
            }

            return LootLookup.TryGetValue(id, out LootItemDefinition item) ? item : null;
        }

        private static Dictionary<string, LootItemDefinition> BuildLootLookup(IReadOnlyList<EventLevelDefinition> levels)
        {
            Dictionary<string, LootItemDefinition> lookup = new Dictionary<string, LootItemDefinition>(StringComparer.OrdinalIgnoreCase);
            for (int i = 0; i < levels.Count; i++)
            {
                IReadOnlyList<LootItemDefinition> pool = levels[i].LootPool;
                for (int j = 0; j < pool.Count; j++)
                {
                    lookup[pool[j].Id] = pool[j];
                }
            }

            return lookup;
        }

        private static IReadOnlyList<EventLevelDefinition> BuildLevels()
        {
            return new[]
            {
                BuildFamilyLevel(),
                BuildCorporateLevel(),
                BuildVipPremiereLevel(),
                BuildPresidentialLevel()
            };
        }

        private static EventLevelDefinition BuildFamilyLevel()
        {
            LootItemDefinition[] pool =
            {
                new LootItemDefinition("fam_watch_basic", "Reloj de pulsera sencillo", 140, EventTier.FamilyEvent, LootRarity.Common, StealMinigameType.KeySequence, 1),
                new LootItemDefinition("fam_ring_silver", "Anillo de plata", 165, EventTier.FamilyEvent, LootRarity.Common, StealMinigameType.MousePrecision, 1),
                new LootItemDefinition("fam_wallet_cash", "Billetera con efectivo", 190, EventTier.FamilyEvent, LootRarity.Common, StealMinigameType.KeySequence, 1),
                new LootItemDefinition("fam_perfume", "Frasco de perfume importado", 120, EventTier.FamilyEvent, LootRarity.Common, StealMinigameType.MousePrecision, 1),
                new LootItemDefinition("fam_gold_chain", "Cadena fina olvidada", 240, EventTier.FamilyEvent, LootRarity.Medium, StealMinigameType.KeySequence, 2),
                new LootItemDefinition("fam_ornament", "Adorno antiguo de sala", 210, EventTier.FamilyEvent, LootRarity.Medium, StealMinigameType.MousePrecision, 2)
            };

            WaiterTaskDefinition[] tasks =
            {
                new WaiterTaskDefinition("fam_task_1", "Servir bebidas en la mesa central", 35f, 5, 45, 10),
                new WaiterTaskDefinition("fam_task_2", "Recoger platos vacíos en el comedor", 35f, 5, 35, 10),
                new WaiterTaskDefinition("fam_task_3", "Llevar café a los invitados del balcón", 40f, 6, 50, 12)
            };

            NpcDialogueDefinition[] dialogues =
            {
                new NpcDialogueDefinition(
                    "npc_fam_host",
                    "Marta Ospina",
                    "Anfitriona",
                    "Gracias por venir tan puntual. Por favor atiende primero a los mayores en el comedor.",
                    new[]
                    {
                        new NpcDialogueOption("fam_opt_1", "Claro que sí, enseguida les llevo las bebidas.", "Excelente, cualquier cosa me avisas en la cocina.", -2),
                        new NpcDialogueOption("fam_opt_2", "¿Dónde suelen guardar los abrigos y bolsos?", "Qué pregunta tan rara... están en la alcoba del fondo, pero no es necesario que entres.", 16, true, "Los bolsos de valor suelen quedar cerca del corredor lateral.")
                    }),
                new NpcDialogueDefinition(
                    "npc_fam_uncle",
                    "Hernán Pérez",
                    "Invitado",
                    "Qué noche tan fría está haciendo en Bogotá.",
                    new[]
                    {
                        new NpcDialogueOption("fam_opt_3", "Así es, ya le traigo un café caliente.", "Qué amable, muchacho.", -1),
                        new NpcDialogueOption("fam_opt_4", "Me encanta ese reloj, ¿se lo quita al lavarse las manos?", "Mmm, mejor concéntrate en tu trabajo.", 26)
                    })
            };

            return new EventLevelDefinition(
                tier: EventTier.FamilyEvent,
                id: "level_01_family",
                title: "Evento Familiar Sencillo",
                locationInBogota: "Barrio La Soledad, Teusaquillo",
                description: "Reunión familiar íntima en una casa tradicional. Ritmo tranquilo y seguridad mínima: ideal para aprender el equilibrio entre servicio y sigilo.",
                mapPreviewSummary: "4 habitaciones: Sala principal, comedor, balcón lateral y Bodega de servicio aparte.",
                basePay: 220,
                minimumReputationRequired: 0,
                cameraCount: 0,
                guardCount: 0,
                requiredWaiterTasks: 2,
                backpackHideoutName: "Bodega de servicio",
                spawnZones: new[] { "Sala principal", "Mesa del comedor", "Balcón lateral" },
                lootPool: pool,
                minRandomLootCount: 3,
                maxRandomLootCount: 5,
                tasks: tasks,
                dialogues: dialogues);
        }

        private static EventLevelDefinition BuildCorporateLevel()
        {
            LootItemDefinition[] pool =
            {
                new LootItemDefinition("corp_watch_exec", "Reloj ejecutivo de acero", 480, EventTier.CorporateEvent, LootRarity.Medium, StealMinigameType.KeySequence, 2),
                new LootItemDefinition("corp_tablet", "Tableta corporativa", 420, EventTier.CorporateEvent, LootRarity.Medium, StealMinigameType.MousePrecision, 2),
                new LootItemDefinition("corp_fountain_pen", "Estilográfica de lujo", 360, EventTier.CorporateEvent, LootRarity.Medium, StealMinigameType.KeySequence, 2),
                new LootItemDefinition("corp_envelope", "Sobre con bonos en efectivo", 620, EventTier.CorporateEvent, LootRarity.High, StealMinigameType.MousePrecision, 3),
                new LootItemDefinition("corp_sunglasses", "Gafas de diseñador", 390, EventTier.CorporateEvent, LootRarity.Medium, StealMinigameType.MousePrecision, 2),
                new LootItemDefinition("corp_earbuds", "Auriculares premium", 450, EventTier.CorporateEvent, LootRarity.Medium, StealMinigameType.KeySequence, 2)
            };

            WaiterTaskDefinition[] tasks =
            {
                new WaiterTaskDefinition("corp_task_1", "Entregar canapés en la sala de juntas", 30f, 6, 80, 14),
                new WaiterTaskDefinition("corp_task_2", "Rellenar copas junto al escenario", 30f, 6, 75, 14),
                new WaiterTaskDefinition("corp_task_3", "Atender mesa de socios directores", 28f, 8, 95, 16)
            };

            NpcDialogueDefinition[] dialogues =
            {
                new NpcDialogueDefinition(
                    "npc_corp_dir",
                    "Andrés Salgado",
                    "Director de Operaciones",
                    "Necesitamos que la ronda de copas esté lista antes del discurso.",
                    new[]
                    {
                        new NpcDialogueOption("corp_opt_1", "En dos minutos está servida toda la fila.", "Perfecto, buen ritmo.", -3),
                        new NpcDialogueOption("corp_opt_2", "¿Las cámaras del salón graban todo el tiempo?", "Sí, por política de la firma. ¿Por qué lo preguntas?", 18, true, "La cámara central barre cada pocos segundos.")
                    }),
                new NpcDialogueDefinition(
                    "npc_corp_hr",
                    "Camila Rojas",
                    "Invitada Ejecutiva",
                    "Esta cena se está extendiendo más de lo previsto.",
                    new[]
                    {
                        new NpcDialogueOption("corp_opt_3", "¿Le traigo agua con gas?", "Por favor, te lo agradezco.", -1),
                        new NpcDialogueOption("corp_opt_4", "Vi que dejó un sobre en el abrigo.", "¿Disculpa? No te metas en mis cosas.", 28)
                    })
            };

            return new EventLevelDefinition(
                tier: EventTier.CorporateEvent,
                id: "level_02_corporate",
                title: "Evento Empresarial",
                locationInBogota: "Centro Financiero, Calle 72",
                description: "Cóctel corporativo con vigilancia activa. Aparecen cámaras fijas y guardias atentos a las zonas ejecutivas.",
                mapPreviewSummary: "6 habitaciones: Recepción, conferencias, barra norte, mesa de socios, perchero y Bodega de insumos aparte.",
                basePay: 480,
                minimumReputationRequired: 30,
                cameraCount: 2,
                guardCount: 1,
                requiredWaiterTasks: 2,
                backpackHideoutName: "Bodega de insumos",
                spawnZones: new[] { "Mesa de socios", "Barra norte", "Perchero ejecutivo", "Salón de conferencias" },
                lootPool: pool,
                minRandomLootCount: 4,
                maxRandomLootCount: 5,
                tasks: tasks,
                dialogues: dialogues);
        }

        private static EventLevelDefinition BuildVipPremiereLevel()
        {
            LootItemDefinition[] pool =
            {
                new LootItemDefinition("vip_necklace", "Collar de esmeraldas pequeñas", 1450, EventTier.VipMoviePremiere, LootRarity.High, StealMinigameType.KeySequence, 3),
                new LootItemDefinition("vip_watch_swiss", "Reloj suizo de colección", 1650, EventTier.VipMoviePremiere, LootRarity.High, StealMinigameType.MousePrecision, 4),
                new LootItemDefinition("vip_bag_luxury", "Bolso de edición limitada", 1180, EventTier.VipMoviePremiere, LootRarity.High, StealMinigameType.KeySequence, 3),
                new LootItemDefinition("vip_camera_lens", "Lente profesional de cine", 1320, EventTier.VipMoviePremiere, LootRarity.High, StealMinigameType.MousePrecision, 3),
                new LootItemDefinition("vip_cufflinks", "Mancornas de oro", 980, EventTier.VipMoviePremiere, LootRarity.Medium, StealMinigameType.KeySequence, 3),
                new LootItemDefinition("vip_cash_pouch", "Estuche con dólares de producción", 1800, EventTier.VipMoviePremiere, LootRarity.Legendary, StealMinigameType.MousePrecision, 4)
            };

            WaiterTaskDefinition[] tasks =
            {
                new WaiterTaskDefinition("vip_task_1", "Servir champaña en el salón VIP", 26f, 8, 150, 18),
                new WaiterTaskDefinition("vip_task_2", "Reponer bandejas en la alfombra roja", 26f, 8, 140, 18),
                new WaiterTaskDefinition("vip_task_3", "Atender mesa del elenco principal", 24f, 10, 190, 20)
            };

            NpcDialogueDefinition[] dialogues =
            {
                new NpcDialogueDefinition(
                    "npc_vip_prod",
                    "Valentina Mora",
                    "Productora Ejecutiva",
                    "La prensa entra en cinco minutos. No quiero una sola mesa desatendida.",
                    new[]
                    {
                        new NpcDialogueOption("vip_opt_1", "Todo listo en el sector VIP, señora.", "Así se trabaja. Mantén la discreción.", -3),
                        new NpcDialogueOption("vip_opt_2", "¿Los guardias rotan hacia los camerinos?", "Ese detalle solo lo maneja seguridad. Vuelve al salón.", 19, true, "El pasillo de camerinos queda descubierto durante el brindis.")
                    }),
                new NpcDialogueDefinition(
                    "npc_vip_actor",
                    "Sebastián Vélez",
                    "Invitado VIP",
                    "Demasiados flashes esta noche.",
                    new[]
                    {
                        new NpcDialogueOption("vip_opt_3", "Le dejo un vaso de agua lejos de las cámaras.", "Me salvaste la noche.", -2),
                        new NpcDialogueOption("vip_opt_4", "Dicen que guarda su reloj en el estuche del fondo.", "¿Cómo sabes eso? Seguridad debería revisar al personal.", 30)
                    })
            };

            return new EventLevelDefinition(
                tier: EventTier.VipMoviePremiere,
                id: "level_03_vip_premiere",
                title: "Estreno VIP de Película",
                locationInBogota: "Zona T, Chapinero Alto",
                description: "Gala privada con alta densidad de invitados, prensa y seguridad reforzada. Es el escalón clave para acercarse al contacto de documentos falsos.",
                mapPreviewSummary: "8 habitaciones: Alfombra roja, lobby, barra, lounge VIP, palco, pasillo trasero, camerinos y Bodega de catering aparte.",
                basePay: 950,
                minimumReputationRequired: 55,
                cameraCount: 3,
                guardCount: 2,
                requiredWaiterTasks: 3,
                backpackHideoutName: "Bodega de catering",
                spawnZones: new[] { "Lounge VIP", "Alfombra roja", "Camerinos", "Barra de champaña", "Palco de prensa" },
                lootPool: pool,
                minRandomLootCount: 4,
                maxRandomLootCount: 6,
                tasks: tasks,
                dialogues: dialogues);
        }

        private static EventLevelDefinition BuildPresidentialLevel()
        {
            LootItemDefinition[] pool =
            {
                new LootItemDefinition("pres_brooch", "Broche ceremonial de esmeraldas", 4200, EventTier.PresidentialInauguration, LootRarity.Legendary, StealMinigameType.KeySequence, 5),
                new LootItemDefinition("pres_watch", "Reloj conmemorativo oficial", 3600, EventTier.PresidentialInauguration, LootRarity.Legendary, StealMinigameType.MousePrecision, 5),
                new LootItemDefinition("pres_medallion", "Medallón histórico de colección", 3900, EventTier.PresidentialInauguration, LootRarity.Legendary, StealMinigameType.KeySequence, 4),
                new LootItemDefinition("pres_briefcase", "Portafolios diplomático con divisas", 4800, EventTier.PresidentialInauguration, LootRarity.Legendary, StealMinigameType.MousePrecision, 5),
                new LootItemDefinition("pres_tiara", "Peineta de gala de diseñador", 3100, EventTier.PresidentialInauguration, LootRarity.High, StealMinigameType.KeySequence, 4),
                new LootItemDefinition("pres_seal_pen", "Pluma ceremonial de firma", 2850, EventTier.PresidentialInauguration, LootRarity.High, StealMinigameType.MousePrecision, 4)
            };

            WaiterTaskDefinition[] tasks =
            {
                new WaiterTaskDefinition("pres_task_1", "Servir vino en la mesa de honor", 24f, 10, 260, 22),
                new WaiterTaskDefinition("pres_task_2", "Atender delegación diplomática", 24f, 10, 250, 22),
                new WaiterTaskDefinition("pres_task_3", "Retirar cristalería antes del protocolo", 22f, 12, 300, 25)
            };

            NpcDialogueDefinition[] dialogues =
            {
                new NpcDialogueDefinition(
                    "npc_pres_proto",
                    "Roberto Lleras",
                    "Jefe de Protocolo",
                    "Cualquier movimiento fuera de lugar se reporta de inmediato al esquema de seguridad.",
                    new[]
                    {
                        new NpcDialogueOption("pres_opt_1", "Entendido, mantendré la línea de servicio.", "Bien. No se salga del guion.", -3),
                        new NpcDialogueOption("pres_opt_2", "¿Dónde queda la bóveda de obsequios?", "Eso está estrictamente restringido. No vuelva a preguntar.", 24, true, "La antesala diplomática tiene un punto ciego junto a los ventanales.")
                    }),
                new NpcDialogueDefinition(
                    "npc_pres_guest",
                    "Elena Vargas",
                    "Delegada Internacional",
                    "Qué noche tan solemne en el centro de Bogotá.",
                    new[]
                    {
                        new NpcDialogueOption("pres_opt_3", "Es un honor atender su mesa.", "Muchas gracias por su atención.", -2),
                        new NpcDialogueOption("pres_opt_4", "Necesito que me deje pasar al salón privado.", "Voy a llamar a un escolta ahora mismo.", 35)
                    })
            };

            return new EventLevelDefinition(
                tier: EventTier.PresidentialInauguration,
                id: "level_04_presidential",
                title: "Posesión Presidencial",
                locationInBogota: "Centro Histórico, Palacio de Nariño",
                description: "El golpe final. Máxima vigilancia, protocolo estricto y botines de altísimo valor que permiten asegurar la huida del país.",
                mapPreviewSummary: "10 habitaciones: Recibidor, salón protocolar, mesa de honor, galería, antesala, salón privado, terraza, escoltas, cocina y Bodega del montacargas aparte.",
                basePay: 1800,
                minimumReputationRequired: 80,
                cameraCount: 4,
                guardCount: 4,
                requiredWaiterTasks: 3,
                backpackHideoutName: "Bodega del montacargas",
                spawnZones: new[] { "Mesa de honor", "Galería de retratos", "Antesala diplomática", "Salón protocolar", "Terraza interior", "Salón privado" },
                lootPool: pool,
                minRandomLootCount: 4,
                maxRandomLootCount: 6,
                tasks: tasks,
                dialogues: dialogues);
        }

        private static IReadOnlyList<ApartmentDefinition> BuildApartments()
        {
            return new[]
            {
                new ApartmentDefinition(
                    ApartmentTier.SharedRoomChapinero,
                    "apt_chapinero",
                    "Cuarto en Chapinero",
                    "Chapinero Central",
                    0,
                    7,
                    7,
                    "Habitación compacta y moderna cerca de la carrera séptima: camarote, cocina integrada, escritorio con portátil y espacio para moverte.",
                    "Se escucha el tráfico afuera, pero nadie toca la puerta."),
                new ApartmentDefinition(
                    ApartmentTier.StudioTeusaquillo,
                    "apt_teusaquillo",
                    "Apartaestudio en Teusaquillo",
                    "Teusaquillo",
                    1800,
                    8,
                    8,
                    "Espacio propio con luz fría de mañana, cocina equipada y mejor seguridad para guardar efectivo.",
                    "Compraste una segunda silla. Sigue sin usarse."),
                new ApartmentDefinition(
                    ApartmentTier.LoftUsaquen,
                    "apt_usaquen",
                    "Loft en Usaquén",
                    "Usaquén",
                    4800,
                    9,
                    9,
                    "Apartamento amplio con acabados oscuros, ventanales altos y espacio de sobra para preparar los golpes.",
                    "Desde arriba se ven las luces de la ciudad, pero no tienes a quién llamar."),
                new ApartmentDefinition(
                    ApartmentTier.PenthouseRosales,
                    "apt_rosales",
                    "Penthouse en Los Rosales",
                    "Los Rosales",
                    9500,
                    10,
                    10,
                    "Lujo absoluto sobre los cerros orientales. Mármol, silencio y una vista que podría ser de cualquiera que no necesite esconderse.",
                    "Es el lugar más grande que has habitado y el más vacío.")
            };
        }

        private static IReadOnlyList<ApartmentUpgradeDefinition> BuildUpgrades()
        {
            return new[]
            {
                // Home upgrades (shown in the laptop "Hogar" tab and rendered in the room)
                new ApartmentUpgradeDefinition("upg_desk_lamp", "Lámpara cálida de escritorio", 450, 0, 0, "Ilumina el área de trabajo en la habitación.", ShopItemCategory.Home),
                new ApartmentUpgradeDefinition("upg_rug_modern", "Tapete moderno oscuro", 600, 0, 0, "Aporta calidez y textura al centro del cuarto.", ShopItemCategory.Home),
                new ApartmentUpgradeDefinition("upg_plant_corner", "Planta de interior en maceta", 520, 0, 0, "Un detalle verde junto a la pared iluminada.", ShopItemCategory.Home),
                new ApartmentUpgradeDefinition("upg_wall_poster", "Cuadro nocturno de Bogotá", 750, 0, 0, "Enmarcado en la pared sobre el escritorio.", ShopItemCategory.Home),
                new ApartmentUpgradeDefinition("upg_safe_box", "Caja fuerte empotrada", 1900, 0, 2, "Mochila +2 y pieza de seguridad visible en tu base.", ShopItemCategory.Home),

                // Character gear (rotating stock of 3 items per night in the "Personaje" tab)
                new ApartmentUpgradeDefinition("upg_jacket_lining", "Forro oculto en chaqueta", 450, 1, 0, "Aumenta la capacidad de bolsillos en +1 objeto.", ShopItemCategory.Character),
                new ApartmentUpgradeDefinition("upg_backpack_pro", "Mochila táctica discreta", 850, 0, 3, "Aumenta la capacidad de la mochila en +3 objetos.", ShopItemCategory.Character),
                new ApartmentUpgradeDefinition("upg_tailor_suit", "Uniforme oscuro a medida", 1400, 1, 1, "Bolsillos +1 y mochila +1 con apariencia impecable.", ShopItemCategory.Character),
                new ApartmentUpgradeDefinition("upg_precision_gloves", "Guantes finos de agarre", 950, 1, 0, "Bolsillos +1 y mejor control al manipular botines.", ShopItemCategory.Character),
                new ApartmentUpgradeDefinition("upg_silent_shoes", "Zapatos suela silenciosa", 720, 0, 1, "Mochila +1 y pisada discreta en salones formales.", ShopItemCategory.Character),
                new ApartmentUpgradeDefinition("upg_catering_satchel", "Maletín falso de servicio", 1650, 0, 3, "Mochila +3 con apariencia de equipo de catering.", ShopItemCategory.Character)
            };
        }
    }
}
