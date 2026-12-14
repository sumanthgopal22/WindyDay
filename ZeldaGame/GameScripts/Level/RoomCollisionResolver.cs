using Microsoft.Xna.Framework;
using ZeldaGame.GameScripts.Collision;
using ZeldaGame.GameScripts.Collision.Handlers;
using ZeldaGame.GameScripts.Interfaces;
using ZeldaGame.GameScripts.Players;
using ZeldaGame.GameScripts.StateMachine.GameStates;
using ZeldaGame.GameScripts.Tilemapping;

namespace ZeldaGame.GameScripts.Level
{
    internal sealed class RoomCollisionResolver
    {
        public void Resolve(Game1 game, RoomState room)
        {
            if (room?.Tilemap?.Blocks == null)
            {
                return;
            }

            RoomEntities entities = room.Entities;
            IPlayer[] players = game.IsTwoPlayerMode
                ? [game.Player, game.PlayerTwo]
                : [game.Player];

            foreach (IItem item in entities.Items)
            {
                foreach (IPlayer player in players)
                {
                    if (!player.IsDead
                        && item.IsActive
                        && CollisionDetector.CheckCollision(player, item, out _, out _))
                    {
                        bool collectedTriforce = PlayerItemCollisionHandler.Handle(player, item);
                        if (collectedTriforce)
                        {
                            // Hold the Triforce up first, then the end screen
                            game.ChangeState(new TriforceGetState(game));
                            return;
                        }
                    }
                }
            }

            foreach (IProjectile projectile in entities.Projectiles)
            {
                foreach (TileBlock block in room.Tilemap.Blocks)
                {
                    if (CollisionDetector.CheckCollision(projectile, block, out CollisionSide side, out _))
                    {
                        ProjectileBlockCollisionHandler.Handle(projectile, block, side);
                    }
                }
            }

            foreach (IPlayer player in players)
            {
                if (player.IsDead)
                {
                    continue;
                }

                foreach (TileBlock block in room.Tilemap.Blocks)
                {
                    if (CollisionDetector.CheckCollision(player.WallBoundingBox, block.BoundingBox, out CollisionSide side, out Rectangle overlap))
                    {
                        PlayerBlockCollisionHandler.Handle(player, block, side, overlap);
                    }
                }
            }

            foreach (IItem item in entities.Items)
            {
                foreach (TileBlock block in room.Tilemap.Blocks)
                {
                    if (CollisionDetector.CheckCollision(item, block, out CollisionSide side, out Rectangle overlap))
                    {
                        ItemBlockCollisionHandler.Handle(item, block, side, overlap);
                    }
                }
            }

            foreach (IProjectile projectile in entities.Projectiles)
            {
                if (!projectile.isHostile)
                {
                    continue;
                }

                foreach (IPlayer player in players)
                {
                    if (!player.IsDead && CollisionDetector.CheckCollision(player, projectile, out _, out _))
                    {
                        PlayerProjectileCollisionHandler.Handle(player, projectile);
                    }
                }
            }

            // Enemies cant be touched until spawn
            if (entities.IsSpawning)
            {
                return;
            }

            foreach (IEnemy enemy in entities.Enemies)
            {
                foreach (IPlayer player in players)
                {
                    if (!player.IsDead
                        && CollisionDetector.CheckCollision(player, enemy, out CollisionSide side, out _))
                    {
                        PlayerEnemyCollisionHandler.Handle(player, enemy, side);
                    }
                }
            }

            foreach (IEnemy enemy in entities.Enemies)
            {
                foreach (TileBlock block in room.Tilemap.Blocks)
                {
                    if (CollisionDetector.CheckCollision(enemy, block, out CollisionSide side, out _))
                    {
                        EnemyBlockTileCollisionHandler.Handle(enemy, block, side);
                    }
                }
            }

            foreach (IEnemy enemy in entities.Enemies)
            {
                foreach (IProjectile projectile in entities.Projectiles)
                {
                    if (projectile.isHostile)
                    {
                        continue;
                    }

                    if (CollisionDetector.CheckCollision(projectile, enemy, out CollisionSide side, out _))
                    {
                        EnemyProjectileCollisionHandler.Handle(projectile, enemy, side);
                    }
                }
            }
        }
    }
}