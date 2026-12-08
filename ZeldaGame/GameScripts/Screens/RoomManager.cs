using Microsoft.Xna.Framework;
using MonoGameLibrary;
using System;
using System.Collections.Generic;
using ZeldaGame.GameScripts.Tilemapping;

namespace ZeldaGame.GameScripts.Screens
{
    internal sealed class RoomEntities
    {
        public List<IEnemy> Enemies { get; } = new();
        public List<IItem> Items { get; } = new();
        public List<IProjectile> Projectiles { get; } = new();
        public List<EnemyDeathEffect> DeathEffects { get; } = new();
        public List<Vector2> SpawnPositions { get; } = new();
    }

    internal sealed class RoomState
    {
        public string LevelFile { get; init; }
        public Tilemap Tilemap { get; init; }
        public Rectangle Bounds { get; init; }
        public RoomEntities Entities { get; init; }
    }

    internal sealed class RoomTransition
    {
        public RoomState Source { get; init; }
        public RoomState Destination { get; init; }
        public RoomDoor Door { get; init; }
        public float ElapsedSeconds { get; set; }
    }

    internal sealed class RoomManager
    {
        private const float RoomTransitionDuration = 0.35f;
        private const float DoorReturnCooldownDuration = 0.75f;

        private readonly Dictionary<string, RoomState> roomsByFile = new();
        private readonly EntitySpawner spawner;
        private string blockedDoorDestination;
        private DoorDirection? blockedDoorDirection;
        private float doorReturnCooldownRemaining;

        public RoomManager(EntitySpawner spawner)
        {
            this.spawner = spawner;
        }

        public RoomState CurrentRoom { get; private set; }
        public RoomTransition ActiveTransition { get; private set; }
        public bool IsTransitioning => ActiveTransition != null;

        public void ClearAll()
        {
            ActiveTransition = null;
            ClearDoorReturnLock();
            roomsByFile.Clear();
            CurrentRoom = null;
        }

        public void LoadRoom(string levelFile, Game1 game)
        {
            System.Diagnostics.Debug.WriteLine($"Active Room: {levelFile}");
            ClearDoorReturnLock();
            RoomState room = GetOrCreateRoom(levelFile);
            ActivateRoom(room);
            game.Player.Position = spawner.GetSafePlayerSpawnPosition(room, game.Player);
        }

        public RoomState GetOrCreateRoom(string levelFile)
        {
            if (roomsByFile.TryGetValue(levelFile, out RoomState existingRoom))
            {
                return existingRoom;
            }

            Tilemap tilemap = Tilemap.FromFile(Core.Content, levelFile, new Vector2(4.0f, 4.0f));
            Rectangle screenBounds = new Rectangle(0, 0, Game1.GameWidth, Game1.GameHeight);
            Rectangle bounds = new Rectangle(
                (int)tilemap.TileWidth,
                (int)tilemap.TileHeight,
                screenBounds.Width - (int)tilemap.TileWidth * 2,
                screenBounds.Height - (int)tilemap.TileHeight * 2
            );

            RoomState createdRoom = new RoomState
            {
                LevelFile = levelFile,
                Tilemap = tilemap,
                Bounds = bounds,
                Entities = spawner.CreateEntitiesForRoom(levelFile, tilemap, bounds)
            };

            roomsByFile.Add(levelFile, createdRoom);
            return createdRoom;
        }

        public void ActivateRoom(RoomState room)
        {
            CurrentRoom = room;
        }

        public void UpdateCooldowns(float deltaSeconds)
        {
            doorReturnCooldownRemaining = Math.Max(0f, doorReturnCooldownRemaining - deltaSeconds);
        }

        public bool TryStartTransition(Game1 game)
        {
            if (CurrentRoom?.Tilemap?.Doors == null)
            {
                return false;
            }

            foreach (RoomDoor door in CurrentRoom.Tilemap.Doors)
            {
                bool playerAtDoor = IsPlayerCenteredInDoorway(door, game.Player.BoundingBox.Center);
                bool isBlockedReturnDoor = door.Destination == blockedDoorDestination
                    && door.Direction == blockedDoorDirection;

                if (isBlockedReturnDoor)
                {
                    if (doorReturnCooldownRemaining > 0f || playerAtDoor)
                    {
                        continue;
                    }

                    ClearDoorReturnLock();
                }

                if (!playerAtDoor)
                {
                    continue;
                }

                ActiveTransition = new RoomTransition
                {
                    Source = CurrentRoom,
                    Destination = GetOrCreateRoom(door.Destination),
                    Door = door
                };
                return true;
            }

            return false;
        }

        public void UpdateTransition(float deltaSeconds, Game1 game)
        {
            if (ActiveTransition == null)
            {
                return;
            }

            game.Player.CancelMovement();
            ActiveTransition.ElapsedSeconds += deltaSeconds;

            if (ActiveTransition.ElapsedSeconds >= RoomTransitionDuration)
            {
                blockedDoorDestination = ActiveTransition.Source.LevelFile;
                blockedDoorDirection = GetOppositeDirection(ActiveTransition.Door.Direction);
                doorReturnCooldownRemaining = DoorReturnCooldownDuration;
                ActivateRoom(ActiveTransition.Destination);
                game.Player.Position = ActiveTransition.Door.ArrivalPosition;
                ActiveTransition = null;
            }
        }

        public (float Progress, Vector2 SourceOffset, Vector2 DestinationOffset) GetTransitionOffsets(Vector2 screenOffset)
        {
            float progress = MathHelper.Clamp(
                ActiveTransition.ElapsedSeconds / RoomTransitionDuration,
                0f,
                1f
            );

            Vector2 sourceOffset = GetTransitionMovement(ActiveTransition.Door.Direction, progress) + screenOffset;
            Vector2 destinationOffset = GetTransitionStartOffset(ActiveTransition.Door.Direction) + sourceOffset;
            return (progress, sourceOffset, destinationOffset);
        }

        private static bool IsPlayerCenteredInDoorway(RoomDoor door, Point playerCenter)
        {
            Rectangle activationBounds = door.TriggerBounds;
            activationBounds.Inflate(-16, -16);
            return activationBounds.Contains(playerCenter);
        }

        private static Vector2 GetTransitionMovement(DoorDirection direction, float progress)
        {
            return direction switch
            {
                DoorDirection.Left => new Vector2(progress * Game1.GameWidth, 0f),
                DoorDirection.Right => new Vector2(-progress * Game1.GameWidth, 0f),
                DoorDirection.Up => new Vector2(0f, progress * Game1.GameHeight),
                DoorDirection.Down => new Vector2(0f, -progress * Game1.GameHeight),
                _ => Vector2.Zero
            };
        }

        private static Vector2 GetTransitionStartOffset(DoorDirection direction)
        {
            return direction switch
            {
                DoorDirection.Left => new Vector2(-Game1.GameWidth, 0f),
                DoorDirection.Right => new Vector2(Game1.GameWidth, 0f),
                DoorDirection.Up => new Vector2(0f, -Game1.GameHeight),
                DoorDirection.Down => new Vector2(0f, Game1.GameHeight),
                _ => Vector2.Zero
            };
        }

        private static DoorDirection GetOppositeDirection(DoorDirection direction)
        {
            return direction switch
            {
                DoorDirection.Left => DoorDirection.Right,
                DoorDirection.Right => DoorDirection.Left,
                DoorDirection.Up => DoorDirection.Down,
                DoorDirection.Down => DoorDirection.Up,
                _ => throw new ArgumentOutOfRangeException(nameof(direction), direction, null)
            };
        }

        private void ClearDoorReturnLock()
        {
            blockedDoorDestination = null;
            blockedDoorDirection = null;
            doorReturnCooldownRemaining = 0f;
        }
    }
}