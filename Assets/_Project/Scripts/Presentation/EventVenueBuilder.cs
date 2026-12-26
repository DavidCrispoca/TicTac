using System.Collections.Generic;
using ElServicio.Domain;
using UnityEngine;

namespace ElServicio.Presentation
{
    public sealed class EventVenueBuildResult
    {
        public List<Rect> WallColliders { get; } = new List<Rect>();
        public Dictionary<string, SpriteRenderer> RoomDimOverlays { get; } = new Dictionary<string, SpriteRenderer>();
        public Rect OuterBounds { get; set; }
    }

    public static class EventVenueBuilder
    {
        private const float WallThickness = 0.38f;

        public static EventVenueBuildResult Build(Transform parent, EventFloorplanDefinition floorplan)
        {
            EventVenueBuildResult result = new EventVenueBuildResult
            {
                OuterBounds = new Rect(
                    -floorplan.TotalWidth * 0.5f + 0.35f,
                    -floorplan.TotalHeight * 0.5f + 0.35f,
                    floorplan.TotalWidth - 0.7f,
                    floorplan.TotalHeight - 0.7f)
            };

            Sprite wallSprite = PixelSpriteFactory.CreateSolidSquare(8, new Color(0.14f, 0.15f, 0.19f), new Color(0.06f, 0.06f, 0.09f), 8f);
            Sprite dimSprite = PixelSpriteFactory.CreateSolidSquare(4, new Color(0.03f, 0.04f, 0.06f, 1f), new Color(0.03f, 0.04f, 0.06f, 1f), 4f);
            Sprite tableSprite = PixelSpriteFactory.CreateSolidSquare(16, new Color(0.38f, 0.28f, 0.20f), new Color(0.18f, 0.13f, 0.09f), 16f);
            Sprite crateSprite = PixelSpriteFactory.CreateSolidSquare(14, new Color(0.34f, 0.30f, 0.22f), new Color(0.16f, 0.13f, 0.09f), 14f);

            // 1. Rooms: floor, furniture cues, and per-room dim overlay
            for (int i = 0; i < floorplan.Rooms.Count; i++)
            {
                RoomDefinition room = floorplan.Rooms[i];
                Color floorColor = GetFloorColor(room, floorplan.Tier);
                Sprite floorSprite = PixelSpriteFactory.CreateSolidSquare(16, floorColor, floorColor * 0.85f, 16f);

                GameObject floorObj = CreateSprite(
                    parent,
                    $"Floor_{room.Id}",
                    floorSprite,
                    new Vector3(room.CenterX, room.CenterY, 0f),
                    -20);
                floorObj.transform.localScale = new Vector3(room.Width, room.Height, 1f);

                // Subtle doorway threshold mats / storage crates / room tables
                if (room.IsStorageRoom)
                {
                    CreateSprite(parent, $"CrateA_{room.Id}", crateSprite, new Vector3(room.MinX + 1.4f, room.MaxY - 1.2f, 0f), 1);
                    CreateSprite(parent, $"CrateB_{room.Id}", crateSprite, new Vector3(room.MinX + 2.6f, room.MaxY - 1.2f, 0f), 1);
                    CreateSprite(parent, $"CrateC_{room.Id}", crateSprite, new Vector3(room.MaxX - 1.5f, room.MinY + 1.3f, 0f), 1);
                }
                else
                {
                    GameObject decor = CreateSprite(
                        parent,
                        $"Table_{room.Id}",
                        tableSprite,
                        new Vector3(room.CenterX, room.CenterY + room.Height * 0.16f, 0f),
                        1);
                    decor.transform.localScale = new Vector3(Mathf.Clamp(room.Width * 0.24f, 1.4f, 2.6f), 1.0f, 1f);
                }

                // Per-room dim overlay used to focus visually on the player's current room only
                GameObject dimObj = CreateSprite(
                    parent,
                    $"DimOverlay_{room.Id}",
                    dimSprite,
                    new Vector3(room.CenterX, room.CenterY, 0f),
                    40);
                dimObj.transform.localScale = new Vector3(room.Width, room.Height, 1f);
                SpriteRenderer dimSr = dimObj.GetComponent<SpriteRenderer>();
                dimSr.color = new Color(0.02f, 0.03f, 0.05f, room.IsEntryRoom ? 0f : 0.88f);
                result.RoomDimOverlays[room.Id] = dimSr;
            }

            // 2. Build solid walls from unique horizontal & vertical room segments, carving doorways
            HashSet<string> builtSegments = new HashSet<string>();
            for (int i = 0; i < floorplan.Rooms.Count; i++)
            {
                RoomDefinition r = floorplan.Rooms[i];
                AddSegmentedHorizontalWall(parent, wallSprite, builtSegments, result.WallColliders, r.MinY, r.MinX, r.MaxX, floorplan.Doorways);
                AddSegmentedHorizontalWall(parent, wallSprite, builtSegments, result.WallColliders, r.MaxY, r.MinX, r.MaxX, floorplan.Doorways);
                AddSegmentedVerticalWall(parent, wallSprite, builtSegments, result.WallColliders, r.MinX, r.MinY, r.MaxY, floorplan.Doorways);
                AddSegmentedVerticalWall(parent, wallSprite, builtSegments, result.WallColliders, r.MaxX, r.MinY, r.MaxY, floorplan.Doorways);
            }

            // Door threshold markers for clarity
            Sprite doorMatSprite = PixelSpriteFactory.CreateSolidSquare(8, new Color(0.62f, 0.52f, 0.30f, 0.55f), new Color(0.32f, 0.25f, 0.14f, 0.55f), 8f);
            for (int i = 0; i < floorplan.Doorways.Count; i++)
            {
                DoorwayConnection door = floorplan.Doorways[i];
                GameObject mat = CreateSprite(parent, $"DoorMat_{i}", doorMatSprite, new Vector3(door.CenterX, door.CenterY, 0f), -10);
                mat.transform.localScale = door.IsHorizontalWall
                    ? new Vector3(door.Width, 0.55f, 1f)
                    : new Vector3(0.55f, door.Width, 1f);
            }

            return result;
        }

        private static void AddSegmentedHorizontalWall(
            Transform parent,
            Sprite wallSprite,
            HashSet<string> builtSegments,
            List<Rect> colliders,
            float y,
            float minX,
            float maxX,
            IReadOnlyList<DoorwayConnection> doorways)
        {
            string key = $"H_{Mathf.RoundToInt(y * 100)}_{Mathf.RoundToInt(minX * 100)}_{Mathf.RoundToInt(maxX * 100)}";
            if (!builtSegments.Add(key))
            {
                return;
            }

            List<(float start, float end)> cuts = new List<(float, float)>();
            for (int i = 0; i < doorways.Count; i++)
            {
                DoorwayConnection d = doorways[i];
                if (d.IsHorizontalWall && Mathf.Abs(d.CenterY - y) < 0.05f)
                {
                    float s = Mathf.Max(minX, d.CenterX - d.Width * 0.5f);
                    float e = Mathf.Min(maxX, d.CenterX + d.Width * 0.5f);
                    if (e > s + 0.05f)
                    {
                        cuts.Add((s, e));
                    }
                }
            }

            cuts.Sort((a, b) => a.start.CompareTo(b.start));
            float cursor = minX;
            for (int i = 0; i < cuts.Count; i++)
            {
                if (cuts[i].start > cursor + 0.08f)
                {
                    SpawnHorizontalWallPiece(parent, wallSprite, colliders, y, cursor, cuts[i].start);
                }

                cursor = Mathf.Max(cursor, cuts[i].end);
            }

            if (maxX > cursor + 0.08f)
            {
                SpawnHorizontalWallPiece(parent, wallSprite, colliders, y, cursor, maxX);
            }
        }

        private static void AddSegmentedVerticalWall(
            Transform parent,
            Sprite wallSprite,
            HashSet<string> builtSegments,
            List<Rect> colliders,
            float x,
            float minY,
            float maxY,
            IReadOnlyList<DoorwayConnection> doorways)
        {
            string key = $"V_{Mathf.RoundToInt(x * 100)}_{Mathf.RoundToInt(minY * 100)}_{Mathf.RoundToInt(maxY * 100)}";
            if (!builtSegments.Add(key))
            {
                return;
            }

            List<(float start, float end)> cuts = new List<(float, float)>();
            for (int i = 0; i < doorways.Count; i++)
            {
                DoorwayConnection d = doorways[i];
                if (!d.IsHorizontalWall && Mathf.Abs(d.CenterX - x) < 0.05f)
                {
                    float s = Mathf.Max(minY, d.CenterY - d.Width * 0.5f);
                    float e = Mathf.Min(maxY, d.CenterY + d.Width * 0.5f);
                    if (e > s + 0.05f)
                    {
                        cuts.Add((s, e));
                    }
                }
            }

            cuts.Sort((a, b) => a.start.CompareTo(b.start));
            float cursor = minY;
            for (int i = 0; i < cuts.Count; i++)
            {
                if (cuts[i].start > cursor + 0.08f)
                {
                    SpawnVerticalWallPiece(parent, wallSprite, colliders, x, cursor, cuts[i].start);
                }

                cursor = Mathf.Max(cursor, cuts[i].end);
            }

            if (maxY > cursor + 0.08f)
            {
                SpawnVerticalWallPiece(parent, wallSprite, colliders, x, cursor, maxY);
            }
        }

        private static void SpawnHorizontalWallPiece(Transform parent, Sprite wallSprite, List<Rect> colliders, float y, float x0, float x1)
        {
            float width = x1 - x0;
            float cx = (x0 + x1) * 0.5f;
            GameObject wall = CreateSprite(parent, "WallH", wallSprite, new Vector3(cx, y, 0f), 15);
            wall.transform.localScale = new Vector3(width, WallThickness, 1f);
            colliders.Add(new Rect(x0, y - WallThickness * 0.5f, width, WallThickness));
        }

        private static void SpawnVerticalWallPiece(Transform parent, Sprite wallSprite, List<Rect> colliders, float x, float y0, float y1)
        {
            float height = y1 - y0;
            float cy = (y0 + y1) * 0.5f;
            GameObject wall = CreateSprite(parent, "WallV", wallSprite, new Vector3(x, cy, 0f), 15);
            wall.transform.localScale = new Vector3(WallThickness, height, 1f);
            colliders.Add(new Rect(x - WallThickness * 0.5f, y0, WallThickness, height));
        }

        private static Color GetFloorColor(RoomDefinition room, EventTier tier)
        {
            if (room.IsStorageRoom)
            {
                return new Color(0.18f, 0.21f, 0.20f);
            }

            return room.FloorThemeIndex switch
            {
                0 => tier == EventTier.FamilyEvent ? new Color(0.32f, 0.26f, 0.21f) : new Color(0.28f, 0.23f, 0.19f),
                1 => new Color(0.25f, 0.27f, 0.31f),
                2 => tier == EventTier.VipMoviePremiere ? new Color(0.34f, 0.16f, 0.21f) : new Color(0.29f, 0.20f, 0.20f),
                _ => new Color(0.22f, 0.24f, 0.26f)
            };
        }

        private static GameObject CreateSprite(Transform parent, string name, Sprite sprite, Vector3 pos, int sortOrder)
        {
            GameObject go = new GameObject(name);
            go.transform.SetParent(parent, false);
            go.transform.position = pos;
            SpriteRenderer sr = go.AddComponent<SpriteRenderer>();
            sr.sprite = sprite;
            sr.sortingOrder = sortOrder;
            return go;
        }
    }
}
