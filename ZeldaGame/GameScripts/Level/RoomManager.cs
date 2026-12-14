using Microsoft.Xna.Framework;
using MonoGameLibrary;
using System;
using System.Collections.Generic;
using ZeldaGame.GameScripts.Enemies.EnemyEffects;
using ZeldaGame.GameScripts.Interfaces;
using ZeldaGame.GameScripts.Players;
using ZeldaGame.GameScripts.Tilemapping;

namespace ZeldaGame.GameScripts.Level
{
    internal sealed class RoomEntities
    {
        public List<IEnemy> Enemies { get; } = new();
        public List<IItem> Items { get; } = new();
        public List<IProjectile> Projectiles { get; } = new();
        public List<EnemyDeathEffect> DeathEffects { get; } = new();
        public List<EnemySpawnEffect> SpawnEffects { get; } = new();

        // Enemies stay hidden and frozen until their spawn clouds finish
        public bool IsSpawning => SpawnEffects.Count > 0;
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
        private const float TrapCooldownDuration = 0.5f;

        private readonly Dictionary<string, RoomState> roomsByFile = new();
        private readonly EntitySpawner spawner;
        private string blockedDoorDestination;
        private DoorDirection? blockedDoorDirection;
        private float doorReturnCooldownRemaining;
        private float trapCooldownRemaining;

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
            trapCooldownRemaining = 0f;
            roomsByFile.Clear();
            CurrentRoom = null;
        }

        public void LoadRoom(string levelFile, Game1 game)
        {
            System.Diagnostics.Debug.WriteLine($"Active Room: {levelFile}");
            ClearDoorReturnLock();
            LeaveRoom(CurrentRoom, game);
            RoomState room = GetOrCreateRoom(levelFile);
            ActivateRoom(room);
            game.Player.Position = spawner.GetSafePlayerSpawnPosition(room, game.Player);
            game.PlayerTwo.Position = spawner.GetSafePlayerSpawnPosition(room, game.PlayerTwo, game.Player.Position);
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
            StartSpawnEffects(room);
        }

        private static void LeaveRoom(RoomState room, Game1 game)
        {
            if (room == null)
            {
                return;
            }

            room.Entities.Projectiles.RemoveAll(projectile => !projectile.isHostile);
            game.Player.ClearProjectiles();
            game.PlayerTwo.ClearProjectiles();
        }

        // Plays a spawn cloud over every enemy in the room as Link enters it
        private static void StartSpawnEffects(RoomState room)
        {
            room.Entities.SpawnEffects.Clear();
            foreach (IEnemy enemy in room.Entities.Enemies)
            {
                Vector2 enemyCenter = enemy.BoundingBox.Center.ToVector2();
                room.Entities.SpawnEffects.Add(new EnemySpawnEffect(enemyCenter));
            }
        }

        public void UpdateCooldowns(float deltaSeconds)
        {
            doorReturnCooldownRemaining = Math.Max(0f, doorReturnCooldownRemaining - deltaSeconds);
            trapCooldownRemaining = Math.Max(0f, trapCooldownRemaining - deltaSeconds);
        }

        public bool TryStartTransition(Game1 game)
        {
            if (CurrentRoom?.Tilemap?.Doors == null)
            {
                return false;
            }

            // Link can't leave until every killable enemy in the room is dead
            if (RoomDoorRules.HasKillableEnemiesLeft(CurrentRoom))
            {
                return false;
            }

            foreach (RoomDoor door in CurrentRoom.Tilemap.Doors)
            {
                bool playerAtDoor = RoomDoorRules.IsPlayerEnteringDoorway(door, game.Player)
                    || (game.IsTwoPlayerMode
                        && RoomDoorRules.IsPlayerEnteringDoorway(door, game.PlayerTwo));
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

                // Locked doors need a key; using one opens the door for good
                if (RoomDoorRules.IsDoorLocked(CurrentRoom.Tilemap, door))
                {
                    if (!game.Player.Inventory.TryUseKey())
                    {
                        continue;
                    }

                    RoomDoorRules.UnlockDoor(CurrentRoom.Tilemap, door);
                }

                LeaveRoom(CurrentRoom, game);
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
            game.PlayerTwo.CancelMovement();
            ActiveTransition.ElapsedSeconds += deltaSeconds;

            if (ActiveTransition.ElapsedSeconds >= RoomTransitionDuration)
            {
                blockedDoorDestination = ActiveTransition.Source.LevelFile;
                blockedDoorDirection = GetOppositeDirection(ActiveTransition.Door.Direction);
                doorReturnCooldownRemaining = DoorReturnCooldownDuration;
                ActivateRoom(ActiveTransition.Destination);
                game.Player.Position = ActiveTransition.Door.ArrivalPosition;
                game.PlayerTwo.Position = spawner.GetSafePlayerSpawnPosition(
                    ActiveTransition.Destination,
                    game.PlayerTwo,
                    game.Player.Position,
                    game.Player.Position
                );
                ActiveTransition = null;
            }
        }

        public bool TryTriggerTrap(Game1 game)
        {
            if (CurrentRoom?.Tilemap?.TrapDoors == null || trapCooldownRemaining > 0f)
            {
                return false;
            }

            if (RoomDoorRules.HasKillableEnemiesLeft(CurrentRoom))
            {
                return false;
            }

            RoomState room = CurrentRoom;
            Point playerOneCenter = game.Player.BoundingBox.Center;
            Point playerTwoCenter = game.PlayerTwo.BoundingBox.Center;

            foreach (TrapDoor trap in room.Tilemap.TrapDoors)
            {
                if (!IsPlayerOnTrap(room, trap, playerOneCenter)
                    && (!game.IsTwoPlayerMode || !IsPlayerOnTrap(room, trap, playerTwoCenter)))
                {
                    continue;
                }

                trapCooldownRemaining = TrapCooldownDuration;
                LeaveRoom(room, game);

                RoomState destination = GetOrCreateRoom(trap.Destination);
                ActivateRoom(destination);
                Vector2 arrivalPosition = FindSafeTrapArrival(destination, trap.ArrivalPosition);
                game.Player.Position = arrivalPosition;
                game.PlayerTwo.Position = spawner.GetSafePlayerSpawnPosition(
                    destination,
                    game.PlayerTwo,
                    game.Player.Position,
                    arrivalPosition
                );
                game.Player.CancelMovement();
                game.PlayerTwo.CancelMovement();
                return true;
            }

            return false;
        }

        private static bool IsPlayerOnTrap(RoomState room, TrapDoor trap, Point playerCenter)
        {
            int col = (int)(playerCenter.X / room.Tilemap.TileWidth);
            int row = (int)(playerCenter.Y / room.Tilemap.TileHeight);
            return col >= 0
                && row >= 0
                && col < room.Tilemap.Columns
                && row < room.Tilemap.Rows
                && Array.IndexOf(trap.TileIds, room.Tilemap.GetTileId(col, row)) >= 0;
        }

        private Vector2 FindSafeTrapArrival(RoomState destination, Vector2 requestedArrival)
        {
            var tilemap = destination.Tilemap;
            if (tilemap?.TrapDoors == null || tilemap.TrapDoors.Count == 0)
            {
                return requestedArrival;
            }

            var trapIds = new HashSet<int>();
            foreach (TrapDoor t in tilemap.TrapDoors)
            {
                foreach (int id in t.TileIds)
                {
                    trapIds.Add(id);
                }
            }
            if (trapIds.Count == 0)
            {
                return requestedArrival;
            }

            int col = (int)(requestedArrival.X / tilemap.TileWidth);
            int row = (int)(requestedArrival.Y / tilemap.TileHeight);

            for (int attempt = 0; attempt < tilemap.Rows; attempt++)
            {
                if (row + attempt >= tilemap.Rows)
                {
                    break;
                }

                int tileId = tilemap.GetTileId(col, row + attempt);
                if (!trapIds.Contains(tileId))
                {
                    return new Vector2(col * tilemap.TileWidth, (row + attempt) * tilemap.TileHeight);
                }
            }

            return requestedArrival;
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