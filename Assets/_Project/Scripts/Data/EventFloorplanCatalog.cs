using System.Collections.Generic;
using ElServicio.Domain;

namespace ElServicio.Data
{
    public static class EventFloorplanCatalog
    {
        private static readonly IReadOnlyList<EventFloorplanDefinition> FloorplansCache = new[]
        {
            BuildFamilyFloorplan(),
            BuildCorporateFloorplan(),
            BuildVipPremiereFloorplan(),
            BuildPresidentialFloorplan()
        };

        public static EventFloorplanDefinition GetFloorplan(EventTier tier)
        {
            for (int i = 0; i < FloorplansCache.Count; i++)
            {
                if (FloorplansCache[i].Tier == tier)
                {
                    return FloorplansCache[i];
                }
            }

            return FloorplansCache[0];
        }

        private static EventFloorplanDefinition BuildFamilyFloorplan()
        {
            // 22 x 14 = 308 sq units | 4 rooms | 6 ambient NPCs
            RoomDefinition[] rooms =
            {
                new RoomDefinition("fam_living", "Sala principal", -11f, 1f, -7f, 0f, isEntryRoom: true, floorThemeIndex: 0),
                new RoomDefinition("fam_dining", "Mesa del comedor", -11f, 1f, 0f, 7f, floorThemeIndex: 0),
                new RoomDefinition("fam_balcony", "Balcón lateral", 1f, 11f, -7f, 0f, floorThemeIndex: 1),
                new RoomDefinition("fam_storage", "Bodega de servicio", 1f, 11f, 0f, 7f, isStorageRoom: true, isRestrictedZone: true, floorThemeIndex: 3)
            };

            DoorwayConnection[] doors =
            {
                new DoorwayConnection("fam_living", "fam_dining", -5f, 0f, 2.6f, true),
                new DoorwayConnection("fam_living", "fam_balcony", 1f, -3.5f, 2.6f, false),
                new DoorwayConnection("fam_dining", "fam_storage", 1f, 3.5f, 2.4f, false)
            };

            return new EventFloorplanDefinition(
                tier: EventTier.FamilyEvent,
                totalWidth: 22f,
                totalHeight: 14f,
                rooms: rooms,
                doorways: doors,
                ambientNpcCount: 6,
                eventDurationSeconds: 120f,
                playerSpawnX: -6f,
                playerSpawnY: -4.2f,
                suitcaseX: 8.2f,
                suitcaseY: 4.8f,
                exitX: -9.5f,
                exitY: -5.4f);
        }

        private static EventFloorplanDefinition BuildCorporateFloorplan()
        {
            // 30 x 18 = 540 sq units | 6 rooms | 12 ambient NPCs
            RoomDefinition[] rooms =
            {
                new RoomDefinition("corp_reception", "Recepción", -15f, -5f, -9f, 0f, isEntryRoom: true, floorThemeIndex: 1),
                new RoomDefinition("corp_conf", "Salón de conferencias", -5f, 5f, -9f, 0f, floorThemeIndex: 1),
                new RoomDefinition("corp_coat", "Perchero ejecutivo", 5f, 15f, -9f, 0f, floorThemeIndex: 0),
                new RoomDefinition("corp_bar", "Barra norte", -15f, -5f, 0f, 9f, floorThemeIndex: 2),
                new RoomDefinition("corp_board", "Mesa de socios", -5f, 5f, 0f, 9f, isRestrictedZone: true, floorThemeIndex: 0),
                new RoomDefinition("corp_storage", "Bodega de insumos", 5f, 15f, 0f, 9f, isStorageRoom: true, isRestrictedZone: true, floorThemeIndex: 3)
            };

            DoorwayConnection[] doors =
            {
                new DoorwayConnection("corp_reception", "corp_conf", -5f, -4.5f, 2.6f, false),
                new DoorwayConnection("corp_conf", "corp_coat", 5f, -4.5f, 2.6f, false),
                new DoorwayConnection("corp_reception", "corp_bar", -10f, 0f, 2.6f, true),
                new DoorwayConnection("corp_conf", "corp_board", 0f, 0f, 2.6f, true),
                new DoorwayConnection("corp_bar", "corp_board", -5f, 4.5f, 2.4f, false),
                new DoorwayConnection("corp_coat", "corp_storage", 10f, 0f, 2.4f, true),
                new DoorwayConnection("corp_board", "corp_storage", 5f, 4.5f, 2.4f, false)
            };

            return new EventFloorplanDefinition(
                tier: EventTier.CorporateEvent,
                totalWidth: 30f,
                totalHeight: 18f,
                rooms: rooms,
                doorways: doors,
                ambientNpcCount: 12,
                eventDurationSeconds: 140f,
                playerSpawnX: -10f,
                playerSpawnY: -5.5f,
                suitcaseX: 12.4f,
                suitcaseY: 6.2f,
                exitX: -13.2f,
                exitY: -7.2f);
        }

        private static EventFloorplanDefinition BuildVipPremiereFloorplan()
        {
            // 38 x 22 = 836 sq units | 8 rooms | 18 ambient NPCs
            RoomDefinition[] rooms =
            {
                new RoomDefinition("vip_redcarpet", "Alfombra roja", -19f, -9.5f, -11f, 0f, isEntryRoom: true, floorThemeIndex: 2),
                new RoomDefinition("vip_lobby", "Lobby principal", -9.5f, 0f, -11f, 0f, floorThemeIndex: 1),
                new RoomDefinition("vip_bar", "Barra de champaña", 0f, 9.5f, -11f, 0f, floorThemeIndex: 2),
                new RoomDefinition("vip_backhall", "Pasillo trasero", 9.5f, 19f, -11f, 0f, isRestrictedZone: true, floorThemeIndex: 1),
                new RoomDefinition("vip_press", "Palco de prensa", -19f, -9.5f, 0f, 11f, floorThemeIndex: 1),
                new RoomDefinition("vip_lounge", "Lounge VIP", -9.5f, 0f, 0f, 11f, isRestrictedZone: true, floorThemeIndex: 2),
                new RoomDefinition("vip_dressing", "Camerinos", 0f, 9.5f, 0f, 11f, isRestrictedZone: true, floorThemeIndex: 0),
                new RoomDefinition("vip_storage", "Bodega de catering", 9.5f, 19f, 0f, 11f, isStorageRoom: true, isRestrictedZone: true, floorThemeIndex: 3)
            };

            DoorwayConnection[] doors =
            {
                new DoorwayConnection("vip_redcarpet", "vip_lobby", -9.5f, -5.5f, 2.8f, false),
                new DoorwayConnection("vip_lobby", "vip_bar", 0f, -5.5f, 2.8f, false),
                new DoorwayConnection("vip_bar", "vip_backhall", 9.5f, -5.5f, 2.6f, false),
                new DoorwayConnection("vip_redcarpet", "vip_press", -14.25f, 0f, 2.6f, true),
                new DoorwayConnection("vip_lobby", "vip_lounge", -4.75f, 0f, 2.6f, true),
                new DoorwayConnection("vip_bar", "vip_dressing", 4.75f, 0f, 2.4f, true),
                new DoorwayConnection("vip_press", "vip_lounge", -9.5f, 5.5f, 2.4f, false),
                new DoorwayConnection("vip_lounge", "vip_dressing", 0f, 5.5f, 2.6f, false),
                new DoorwayConnection("vip_backhall", "vip_storage", 14.25f, 0f, 2.4f, true),
                new DoorwayConnection("vip_dressing", "vip_storage", 9.5f, 5.5f, 2.4f, false)
            };

            return new EventFloorplanDefinition(
                tier: EventTier.VipMoviePremiere,
                totalWidth: 38f,
                totalHeight: 22f,
                rooms: rooms,
                doorways: doors,
                ambientNpcCount: 18,
                eventDurationSeconds: 160f,
                playerSpawnX: -14.25f,
                playerSpawnY: -6.5f,
                suitcaseX: 16.0f,
                suitcaseY: 7.8f,
                exitX: -17.2f,
                exitY: -9.0f);
        }

        private static EventFloorplanDefinition BuildPresidentialFloorplan()
        {
            // 46 x 26 = 1196 sq units | 10 rooms | 26 ambient NPCs
            RoomDefinition[] rooms =
            {
                new RoomDefinition("pres_entry", "Gran recibidor", -23f, -13.8f, -13f, 0f, isEntryRoom: true, floorThemeIndex: 1),
                new RoomDefinition("pres_proto", "Salón protocolar", -13.8f, -4.6f, -13f, 0f, floorThemeIndex: 2),
                new RoomDefinition("pres_honor", "Mesa de honor", -4.6f, 4.6f, -13f, 0f, isRestrictedZone: true, floorThemeIndex: 2),
                new RoomDefinition("pres_terrace", "Terraza interior", 4.6f, 13.8f, -13f, 0f, floorThemeIndex: 1),
                new RoomDefinition("pres_kitchen", "Cocina principal", 13.8f, 23f, -13f, 0f, floorThemeIndex: 3),
                new RoomDefinition("pres_gallery", "Galería de retratos", -23f, -13.8f, 0f, 13f, floorThemeIndex: 0),
                new RoomDefinition("pres_diplomatic", "Antesala diplomática", -13.8f, -4.6f, 0f, 13f, isRestrictedZone: true, floorThemeIndex: 0),
                new RoomDefinition("pres_private", "Salón privado", -4.6f, 4.6f, 0f, 13f, isRestrictedZone: true, floorThemeIndex: 2),
                new RoomDefinition("pres_escort", "Corredor de escoltas", 4.6f, 13.8f, 0f, 13f, isRestrictedZone: true, floorThemeIndex: 1),
                new RoomDefinition("pres_storage", "Bodega del montacargas", 13.8f, 23f, 0f, 13f, isStorageRoom: true, isRestrictedZone: true, floorThemeIndex: 3)
            };

            DoorwayConnection[] doors =
            {
                new DoorwayConnection("pres_entry", "pres_proto", -13.8f, -6.5f, 2.8f, false),
                new DoorwayConnection("pres_proto", "pres_honor", -4.6f, -6.5f, 2.8f, false),
                new DoorwayConnection("pres_honor", "pres_terrace", 4.6f, -6.5f, 2.8f, false),
                new DoorwayConnection("pres_terrace", "pres_kitchen", 13.8f, -6.5f, 2.6f, false),
                new DoorwayConnection("pres_entry", "pres_gallery", -18.4f, 0f, 2.6f, true),
                new DoorwayConnection("pres_proto", "pres_diplomatic", -9.2f, 0f, 2.6f, true),
                new DoorwayConnection("pres_honor", "pres_private", 0f, 0f, 2.6f, true),
                new DoorwayConnection("pres_terrace", "pres_escort", 9.2f, 0f, 2.6f, true),
                new DoorwayConnection("pres_kitchen", "pres_storage", 18.4f, 0f, 2.4f, true),
                new DoorwayConnection("pres_gallery", "pres_diplomatic", -13.8f, 6.5f, 2.6f, false),
                new DoorwayConnection("pres_diplomatic", "pres_private", -4.6f, 6.5f, 2.6f, false),
                new DoorwayConnection("pres_private", "pres_escort", 4.6f, 6.5f, 2.4f, false),
                new DoorwayConnection("pres_escort", "pres_storage", 13.8f, 6.5f, 2.4f, false)
            };

            return new EventFloorplanDefinition(
                tier: EventTier.PresidentialInauguration,
                totalWidth: 46f,
                totalHeight: 26f,
                rooms: rooms,
                doorways: doors,
                ambientNpcCount: 26,
                eventDurationSeconds: 180f,
                playerSpawnX: -18.4f,
                playerSpawnY: -7.5f,
                suitcaseX: 19.6f,
                suitcaseY: 9.2f,
                exitX: -21.2f,
                exitY: -10.8f);
        }
    }
}
