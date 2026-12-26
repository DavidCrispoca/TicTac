using System;
using System.Collections.Generic;

namespace ElServicio.Domain
{
    public sealed class RoomDefinition
    {
        public string Id { get; }
        public string DisplayName { get; }
        public float MinX { get; }
        public float MaxX { get; }
        public float MinY { get; }
        public float MaxY { get; }
        public bool IsStorageRoom { get; }
        public bool IsEntryRoom { get; }
        public bool IsRestrictedZone { get; }
        public int FloorThemeIndex { get; }

        public float Width => MaxX - MinX;
        public float Height => MaxY - MinY;
        public float CenterX => (MinX + MaxX) * 0.5f;
        public float CenterY => (MinY + MaxY) * 0.5f;

        public RoomDefinition(
            string id,
            string displayName,
            float minX,
            float maxX,
            float minY,
            float maxY,
            bool isStorageRoom = false,
            bool isEntryRoom = false,
            bool isRestrictedZone = false,
            int floorThemeIndex = 0)
        {
            if (string.IsNullOrWhiteSpace(id))
            {
                throw new ArgumentException("Room id cannot be empty.", nameof(id));
            }

            Id = id;
            DisplayName = displayName ?? id;
            MinX = Math.Min(minX, maxX);
            MaxX = Math.Max(minX, maxX);
            MinY = Math.Min(minY, maxY);
            MaxY = Math.Max(minY, maxY);
            IsStorageRoom = isStorageRoom;
            IsEntryRoom = isEntryRoom;
            IsRestrictedZone = isRestrictedZone;
            FloorThemeIndex = floorThemeIndex;
        }

        public bool Contains(float x, float y)
        {
            return x >= MinX && x <= MaxX && y >= MinY && y <= MaxY;
        }
    }

    public sealed class DoorwayConnection
    {
        public string RoomAId { get; }
        public string RoomBId { get; }
        public float CenterX { get; }
        public float CenterY { get; }
        public float Width { get; }
        public bool IsHorizontalWall { get; }

        public DoorwayConnection(
            string roomAId,
            string roomBId,
            float centerX,
            float centerY,
            float width,
            bool isHorizontalWall)
        {
            RoomAId = roomAId ?? throw new ArgumentNullException(nameof(roomAId));
            RoomBId = roomBId ?? throw new ArgumentNullException(nameof(roomBId));
            CenterX = centerX;
            CenterY = centerY;
            Width = Math.Max(1.6f, width);
            IsHorizontalWall = isHorizontalWall;
        }
    }

    public sealed class EventFloorplanDefinition
    {
        public EventTier Tier { get; }
        public float TotalWidth { get; }
        public float TotalHeight { get; }
        public IReadOnlyList<RoomDefinition> Rooms { get; }
        public IReadOnlyList<DoorwayConnection> Doorways { get; }
        public int AmbientNpcCount { get; }
        public float EventDurationSeconds { get; }
        public float PlayerSpawnX { get; }
        public float PlayerSpawnY { get; }
        public float SuitcaseX { get; }
        public float SuitcaseY { get; }
        public float ExitX { get; }
        public float ExitY { get; }

        public float TotalArea => TotalWidth * TotalHeight;

        public EventFloorplanDefinition(
            EventTier tier,
            float totalWidth,
            float totalHeight,
            IReadOnlyList<RoomDefinition> rooms,
            IReadOnlyList<DoorwayConnection> doorways,
            int ambientNpcCount,
            float eventDurationSeconds,
            float playerSpawnX,
            float playerSpawnY,
            float suitcaseX,
            float suitcaseY,
            float exitX,
            float exitY)
        {
            Tier = tier;
            TotalWidth = Math.Max(10f, totalWidth);
            TotalHeight = Math.Max(8f, totalHeight);
            Rooms = rooms ?? Array.Empty<RoomDefinition>();
            Doorways = doorways ?? Array.Empty<DoorwayConnection>();
            AmbientNpcCount = Math.Max(0, ambientNpcCount);
            EventDurationSeconds = Math.Max(30f, eventDurationSeconds);
            PlayerSpawnX = playerSpawnX;
            PlayerSpawnY = playerSpawnY;
            SuitcaseX = suitcaseX;
            SuitcaseY = suitcaseY;
            ExitX = exitX;
            ExitY = exitY;
        }

        public RoomDefinition FindRoomContaining(float x, float y)
        {
            for (int i = 0; i < Rooms.Count; i++)
            {
                if (Rooms[i].Contains(x, y))
                {
                    return Rooms[i];
                }
            }

            return Rooms.Count > 0 ? Rooms[0] : null;
        }

        public RoomDefinition FindRoomByName(string zoneName)
        {
            if (!string.IsNullOrWhiteSpace(zoneName))
            {
                for (int i = 0; i < Rooms.Count; i++)
                {
                    if (string.Equals(Rooms[i].DisplayName, zoneName, StringComparison.OrdinalIgnoreCase))
                    {
                        return Rooms[i];
                    }
                }
            }

            for (int i = 0; i < Rooms.Count; i++)
            {
                if (!Rooms[i].IsStorageRoom)
                {
                    return Rooms[i];
                }
            }

            return Rooms.Count > 0 ? Rooms[0] : null;
        }

        public RoomDefinition GetStorageRoom()
        {
            for (int i = 0; i < Rooms.Count; i++)
            {
                if (Rooms[i].IsStorageRoom)
                {
                    return Rooms[i];
                }
            }

            return null;
        }

        public IReadOnlyList<RoomDefinition> GetNonStorageRooms()
        {
            List<RoomDefinition> list = new List<RoomDefinition>();
            for (int i = 0; i < Rooms.Count; i++)
            {
                if (!Rooms[i].IsStorageRoom)
                {
                    list.Add(Rooms[i]);
                }
            }

            return list;
        }
    }
}
