using Microsoft.Xna.Framework;
using ZeldaGame.GameScripts.Interfaces;
using ZeldaGame.GameScripts.StateMachine.GameStates;
using ZeldaGame.GameScripts.Tilemapping;

namespace ZeldaGame.GameScripts.Screens
{
    internal sealed class RoomCollisionResolver
    {
        public void Resolve(Game1 game, RoomState room)
        {
            if (game.Player.IsDead || room?.Tilemap?.Blocks == null)
            {
                return;
            }

            RoomEntities entities = room.Entities;

            foreach (IItem item in entities.Items)
            {
                if (CollisionDetector.CheckCollision(game.Player, item, out CollisionSide side, out _))
                {
                    bool collectedTriforce = PlayerItemCollisionHandler.Handle(game.Player, item);
                    if (collectedTriforce)
                    {
                        game.ChangeState(new GameWinState(game));
                        return;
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

            foreach (TileBlock block in room.Tilemap.Blocks)
            {
                if (CollisionDetector.CheckCollision(game.Player.WallBoundingBox, block.BoundingBox, out CollisionSide side, out Rectangle overlap))
                {
                    PlayerBlockCollisionHandler.Handle(game.Player, block, side, overlap);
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

                if (CollisionDetector.CheckCollision(game.Player, projectile, out _, out _))
                {
                    PlayerProjectileCollisionHandler.Handle(game.Player, projectile);
                }
            }

            foreach (IEnemy enemy in entities.Enemies)
            {
                if (CollisionDetector.CheckCollision(game.Player, enemy, out CollisionSide side, out _))
                {
                    PlayerEnemyCollisionHandler.Handle(game.Player, enemy, side);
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