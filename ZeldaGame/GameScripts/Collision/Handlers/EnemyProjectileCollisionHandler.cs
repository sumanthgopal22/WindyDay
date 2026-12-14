using ZeldaGame.GameScripts.Interfaces;

namespace ZeldaGame.GameScripts.Collision.Handlers;

public static class EnemyProjectileCollisionHandler
{
    public static void Handle(IProjectile projectile, IEnemy enemy, CollisionSide side)
    {
        projectile.OnCollideWithEnemy(enemy, side);
        enemy.OnCollideWithObject(projectile, side);
    }
}