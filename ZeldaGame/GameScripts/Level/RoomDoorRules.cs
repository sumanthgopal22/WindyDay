using System.Collections.Generic;
using Microsoft.Xna.Framework;
using ZeldaGame.GameScripts.Common;
using ZeldaGame.GameScripts.Interfaces;
using ZeldaGame.GameScripts.Tilemapping;

namespace ZeldaGame.GameScripts.Level
{
    // Decides when Link may go through a room's doors: facing the door, room cleared, and a key for locked doors
    internal static class RoomDoorRules
    {
        private const int DoorSizeInTiles = 4;
        private const int LockedToOpenTileOffset = 4;
        private const int DoorwayTriggerInset = 16;
        private static readonly HashSet<int> LockedDoorTileIds = new() { 716, 844, 972, 1100 };

        public static bool IsPlayerEnteringDoorway(RoomDoor door, IPlayer player)
        {
            // Link has to be facing the door, so walking along the wall past it doesn't count
            SpriteDirection doorDirection = ToSpriteDirection(door.Direction);
            bool isFacingDoor = player.FacingDirection == doorDirection;
            if (!isFacingDoor)
            {
                return false;
            }

            Rectangle activationBounds = door.TriggerBounds;
            activationBounds.Inflate(-DoorwayTriggerInset, -DoorwayTriggerInset);

            Point playerCenter = player.BoundingBox.Center;
            bool isInsideDoorway = activationBounds.Contains(playerCenter);
            return isInsideDoorway;
        }

        public static bool HasKillableEnemiesLeft(RoomState room)
        {
            if (room.Entities == null)
            {
                return false;
            }

            foreach (IEnemy enemy in room.Entities.Enemies)
            {
                if (enemy.IsAlive && enemy.IsKillable)
                {
                    return true;
                }
            }

            return false;
        }

        public static bool IsDoorLocked(Tilemap tilemap, RoomDoor door)
        {
            Point origin = GetDoorTileOrigin(door.Direction);
            int topLeftTileId = tilemap.GetTileId(origin.X, origin.Y);

            bool isLocked = LockedDoorTileIds.Contains(topLeftTileId);
            return isLocked;
        }

        public static void UnlockDoor(Tilemap tilemap, RoomDoor door)
        {
            Point origin = GetDoorTileOrigin(door.Direction);

            // Swap each of the door's 4x4 tiles from its locked version to its open version
            for (int row = 0; row < DoorSizeInTiles; row++)
            {
                for (int col = 0; col < DoorSizeInTiles; col++)
                {
                    int tileX = origin.X + col;
                    int tileY = origin.Y + row;

                    int lockedTileId = tilemap.GetTileId(tileX, tileY);
                    int openTileId = lockedTileId - LockedToOpenTileOffset;

                    tilemap.SetTile(tileX, tileY, openTileId);
                }
            }
        }

        private static Point GetDoorTileOrigin(DoorDirection direction)
        {
            switch (direction)
            {
                case DoorDirection.Up:
                    return new Point(14, 0);
                case DoorDirection.Down:
                    return new Point(14, 18);
                case DoorDirection.Left:
                    return new Point(0, 9);
                default:
                    return new Point(28, 9);
            }
        }

        private static SpriteDirection ToSpriteDirection(DoorDirection direction)
        {
            switch (direction)
            {
                case DoorDirection.Up:
                    return SpriteDirection.Up;
                case DoorDirection.Down:
                    return SpriteDirection.Down;
                case DoorDirection.Left:
                    return SpriteDirection.Left;
                default:
                    return SpriteDirection.Right;
            }
        }
    }
}
