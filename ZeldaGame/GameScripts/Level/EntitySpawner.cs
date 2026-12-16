using Microsoft.Xna.Framework;
using System;
using System.Collections.Generic;
using ZeldaGame.GameScripts.Enemies;
using ZeldaGame.GameScripts.Interfaces;
using ZeldaGame.GameScripts.Items;
using ZeldaGame.GameScripts.Sprites;
using ZeldaGame.GameScripts.Tilemapping;

namespace ZeldaGame.GameScripts.Level
{
    internal sealed class EntitySpawner
    {
        private readonly Random random = new();

        private readonly List<Func<Vector2, IItem>> randomItemFactories;

        public EntitySpawner()
        {
            randomItemFactories = new List<Func<Vector2, IItem>>
            {
                pos => new BlueCandleItem(ItemSpriteFactory.Instance.CreateBlueCandleSprite(), pos),
                pos => new BluePotionItem(ItemSpriteFactory.Instance.CreateBluePotionSprite(), pos),
                pos => new BombItem(ItemSpriteFactory.Instance.CreateBombSprite(), pos),
                pos => new BowItem(ItemSpriteFactory.Instance.CreateBowSprite(), pos),
                pos => new ClockItem(ItemSpriteFactory.Instance.CreateClockSprite(), pos),
                pos => new CompassItem(ItemSpriteFactory.Instance.CreateCompassSprite(), pos),
                pos => new FairyItem(ItemSpriteFactory.Instance.CreateFairySprite(), pos),
                pos => new HeartContainerItem(ItemSpriteFactory.Instance.CreateHeartContainerSprite(), pos),
                pos => new HeartItem(ItemSpriteFactory.Instance.CreateHeartSprite(), pos),
                pos => new MapItem(ItemSpriteFactory.Instance.CreateMapSprite(), pos),
                pos => new NormalKeyItem(ItemSpriteFactory.Instance.CreateNormalKeySprite(), pos),
                pos => new RupeeItem(ItemSpriteFactory.Instance.CreateRupeeSprite(), pos),
                pos => new TriforceShardItem(ItemSpriteFactory.Instance.CreateTriforceShardSprite(), pos),
                pos => new WoodenArrowItem(ItemSpriteFactory.Instance.CreateWoodenArrowSprite(), pos),
                pos => new WoodenBoomerangItem(ItemSpriteFactory.Instance.CreateWoodenBoomerangSprite(), pos),
                pos => new PirateTokenItem(ItemSpriteFactory.Instance.CreatePirateToken(), pos),
            };
        }

        public RoomEntities CreateEntitiesForRoom(string levelFile, Tilemap tilemap, Rectangle bounds)
        {
            RoomEntities entities = new RoomEntities();

            if (tilemap.HasItemConfiguration)
            {
                foreach (ItemSpawn spawn in tilemap.ItemSpawns)
                {
                    entities.Items.Add(CreateConfiguredItem(spawn, levelFile));
                }
            }
            else
            {
                Vector2 position = GetSpawnPosition(entities, tilemap, bounds);
                entities.Items.Add(randomItemFactories[random.Next(randomItemFactories.Count)](position));
            }

            if (tilemap.HasEnemyConfiguration)
            {
                foreach (EnemySpawn spawn in tilemap.EnemySpawns)
                {
                    // Bosses spawn exactly where the level file puts them
                    bool isBoss = spawn.Type.Equals("Aquamentus", StringComparison.OrdinalIgnoreCase)
                        || spawn.Type.Equals("Dodongo", StringComparison.OrdinalIgnoreCase);
                    Vector2 position = isBoss
                        ? spawn.Position
                        : GetRandomizedEnemyPosition(entities, tilemap, spawn);

                    IEnemy enemy = CreateEnemy(spawn.Type, position, levelFile);
                    LoadEnemy(entities, enemy);
                }
            }
            else
            {
                Vector2 position = GetSpawnPosition(entities, tilemap, bounds);
                string enemyType = random.Next(6) switch
                {
                    0 => "aquamentus",
                    1 => "gel",
                    2 => "goriya",
                    3 => "keese",
                    4 => "stalfos",
                    _ => "wallmaster"
                };
                LoadEnemy(entities, CreateEnemy(enemyType, position, levelFile));
            }

            return entities;
        }

        public Vector2 GetSafePlayerSpawnPosition(
            RoomState room,
            IPlayer player,
            Vector2? avoidPosition = null,
            Vector2? preferredPosition = null)
        {
            if (room.Tilemap == null || room.Tilemap.Blocks == null)
            {
                return new Vector2(Game1.GameWidth / 2f - 32, Game1.GameHeight / 2f - 32);
            }

            float pWidth = player.BoundingBox.Width > 0 ? player.BoundingBox.Width : 64f;
            float pHeight = player.BoundingBox.Height > 0 ? player.BoundingBox.Height : 64f;
            Rectangle avoidBox = avoidPosition.HasValue
                ? new Rectangle((int)avoidPosition.Value.X, (int)avoidPosition.Value.Y, (int)pWidth, (int)pHeight)
                : Rectangle.Empty;
            Vector2 bestPosition = Vector2.Zero;
            float bestDistance = float.MaxValue;

            for (int row = room.Tilemap.Rows - 5; row >= 1; row--)
            {
                for (int col = 1; col < room.Tilemap.Columns - 1; col++)
                {
                    TileBlock candidate = room.Tilemap.GetBlock(col, row);
                    if (candidate == null || candidate.IsCollidable)
                    {
                        continue;
                    }

                    Rectangle proposedBox = new Rectangle((int)candidate.Position.X, (int)candidate.Position.Y, (int)pWidth, (int)pHeight);
                    if (avoidPosition.HasValue && proposedBox.Intersects(avoidBox))
                    {
                        continue;
                    }

                    bool overlapsSolid = false;

                    foreach (TileBlock block in room.Tilemap.Blocks)
                    {
                        if (block.IsCollidable && block.BoundingBox.Intersects(proposedBox))
                        {
                            overlapsSolid = true;
                            break;
                        }
                    }

                    if (!overlapsSolid)
                    {
                        if (!preferredPosition.HasValue)
                        {
                            return candidate.Position;
                        }

                        float distance = Vector2.DistanceSquared(candidate.Position, preferredPosition.Value);
                        if (distance < bestDistance)
                        {
                            bestPosition = candidate.Position;
                            bestDistance = distance;
                        }
                    }
                }
            }

            if (bestDistance < float.MaxValue)
            {
                return bestPosition;
            }

            return new Vector2(room.Bounds.Center.X - pWidth / 2f, room.Bounds.Center.Y - pHeight / 2f);
        }

        private static IItem CreateConfiguredItem(ItemSpawn spawn, string levelFile)
        {
            return spawn.Type.ToLowerInvariant() switch
            {
                "bluecandle" => new BlueCandleItem(ItemSpriteFactory.Instance.CreateBlueCandleSprite(), spawn.Position),
                "bluepotion" => new BluePotionItem(ItemSpriteFactory.Instance.CreateBluePotionSprite(), spawn.Position),
                "bomb" => new BombItem(ItemSpriteFactory.Instance.CreateBombSprite(), spawn.Position),
                "bow" => new BowItem(ItemSpriteFactory.Instance.CreateBowSprite(), spawn.Position),
                "clock" => new ClockItem(ItemSpriteFactory.Instance.CreateClockSprite(), spawn.Position),
                "compass" => new CompassItem(ItemSpriteFactory.Instance.CreateCompassSprite(), spawn.Position),
                "fairy" => new FairyItem(ItemSpriteFactory.Instance.CreateFairySprite(), spawn.Position),
                "heartcontainer" => new HeartContainerItem(ItemSpriteFactory.Instance.CreateHeartContainerSprite(), spawn.Position),
                "heart" => new HeartItem(ItemSpriteFactory.Instance.CreateHeartSprite(), spawn.Position),
                "map" => new MapItem(ItemSpriteFactory.Instance.CreateMapSprite(), spawn.Position),
                "key" => new NormalKeyItem(ItemSpriteFactory.Instance.CreateNormalKeySprite(), spawn.Position),
                "rupee" => new RupeeItem(ItemSpriteFactory.Instance.CreateRupeeSprite(), spawn.Position),
                "triforce" or "triforceshard" => new TriforceShardItem(ItemSpriteFactory.Instance.CreateTriforceShardSprite(), spawn.Position),
                "arrow" or "woodenarrow" => new WoodenArrowItem(ItemSpriteFactory.Instance.CreateWoodenArrowSprite(), spawn.Position),
                "boomerang" => new WoodenBoomerangItem(ItemSpriteFactory.Instance.CreateWoodenBoomerangSprite(), spawn.Position),
                "piratetoken" => new PirateTokenItem(ItemSpriteFactory.Instance.CreatePirateToken(), spawn.Position),
                _ => throw new InvalidOperationException($"Unknown item type '{spawn.Type}' in room '{levelFile}'.")
            };
        }

        private static IEnemy CreateEnemy(string type, Vector2 position, string levelFile)
        {
            return type.ToLowerInvariant() switch
            {
                "aquamentus" => new AquamentusEnemy(position),
                "gel" => new GelEnemy(position),
                "goriya" => new GoriyaEnemy(position),
                "keese" => new KeeseEnemy(position),
                "stalfos" => new StalfosEnemy(position),
                "wallmaster" => new WallMasterEnemy(position),
                "dodongo" => new DodongoEnemy(position),
                _ => throw new InvalidOperationException($"Unknown enemy type '{type}' in room '{levelFile}'.")
            };
        }

        private Vector2 GetRandomizedEnemyPosition(RoomEntities entities, Tilemap tilemap, EnemySpawn spawn)
        {
            (int width, int height) = spawn.Type.ToLowerInvariant() switch
            {
                "gel" => (32, 64),
                "goriya" => (52, 64),
                "keese" => (64, 64),
                "stalfos" => (60, 64),
                "wallmaster" => (64, 64),
                _ => throw new InvalidOperationException($"Cannot randomize spawn for enemy type '{spawn.Type}'.")
            };

            List<Vector2> candidates = new();
            for (int offsetY = -64; offsetY <= 64; offsetY += 32)
            {
                for (int offsetX = -64; offsetX <= 64; offsetX += 32)
                {
                    candidates.Add(spawn.Position + new Vector2(offsetX, offsetY));
                }
            }

            foreach (Vector2 candidate in Shuffle(candidates))
            {
                Rectangle proposedBounds = new Rectangle((int)candidate.X, (int)candidate.Y, width, height);
                if (proposedBounds.Left < 0
                    || proposedBounds.Top < 0
                    || proposedBounds.Right > tilemap.Columns * tilemap.TileWidth
                    || proposedBounds.Bottom > tilemap.Rows * tilemap.TileHeight)
                {
                    continue;
                }

                bool overlapsSolidTile = false;
                foreach (TileBlock block in tilemap.Blocks)
                {
                    if (block.IsCollidable && block.BoundingBox.Intersects(proposedBounds))
                    {
                        overlapsSolidTile = true;
                        break;
                    }
                }

                if (overlapsSolidTile)
                {
                    continue;
                }

                bool overlapsEntity = entities.Enemies.Exists(enemy => enemy.BoundingBox.Intersects(proposedBounds))
                    || entities.Items.Exists(item => item.BoundingBox.Intersects(proposedBounds));
                if (!overlapsEntity)
                {
                    return candidate;
                }
            }

            throw new InvalidOperationException(
                $"No clear randomized spawn position found near ({spawn.Position.X}, {spawn.Position.Y}) for {spawn.Type}."
            );
        }

        private static void LoadEnemy(RoomEntities entities, IEnemy enemy)
        {
            enemy.LoadContent();
            enemy.ProjectileSpawned += projectile => entities.Projectiles.Add(projectile);
            entities.Enemies.Add(enemy);
        }

        private Vector2 GetSpawnPosition(RoomEntities entities, Tilemap tilemap, Rectangle bounds)
        {
            var roomCenter = new Vector2((bounds.Left + bounds.Right) / 2f, (bounds.Top + bounds.Bottom) / 2f);
            int horizontalRange = bounds.Width / 4;
            int verticalRange = bounds.Height / 4;
            int minX = (int)roomCenter.X - horizontalRange;
            int maxX = (int)roomCenter.X + horizontalRange;
            int minY = (int)roomCenter.Y - verticalRange;
            int maxY = (int)roomCenter.Y + verticalRange;

            for (int attempt = 0; attempt < 50; attempt++)
            {
                var position = new Vector2(random.Next(minX, maxX), random.Next(minY, maxY));
                if (Vector2.Distance(position, roomCenter) < 96)
                {
                    continue;
                }

                Rectangle proposedBounds = new Rectangle((int)position.X, (int)position.Y, 32, 32);
                bool insideSolidBlock = false;

                if (tilemap?.Blocks != null)
                {
                    foreach (TileBlock block in tilemap.Blocks)
                    {
                        if (block.IsCollidable && block.BoundingBox.Intersects(proposedBounds))
                        {
                            insideSolidBlock = true;
                            break;
                        }
                    }
                }

                if (insideSolidBlock)
                {
                    continue;
                }

                bool overlaps = false;
                foreach (Vector2 existingPosition in entities.SpawnPositions)
                {
                    if (Vector2.Distance(position, existingPosition) < 48)
                    {
                        overlaps = true;
                        break;
                    }
                }

                if (!overlaps)
                {
                    entities.SpawnPositions.Add(position);
                    return position;
                }
            }

            var fallbackPosition = new Vector2(random.Next(minX, maxX), random.Next(minY, maxY));
            entities.SpawnPositions.Add(fallbackPosition);
            return fallbackPosition;
        }

        private List<T> Shuffle<T>(List<T> source)
        {
            var shuffled = new List<T>(source);
            for (int i = shuffled.Count - 1; i > 0; i--)
            {
                int swapIndex = random.Next(i + 1);
                (shuffled[i], shuffled[swapIndex]) = (shuffled[swapIndex], shuffled[i]);
            }

            return shuffled;
        }
    }
}