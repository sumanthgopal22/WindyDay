using ZeldaGame.GameScripts.Interfaces;

namespace ZeldaGame.GameScripts.Collision.Handlers;

public static class PlayerProjectileCollisionHandler
{
    public static void Handle(IPlayer player, IProjectile projectile)
    {
        // Each enemy projectile can only hit (or be blocked by) Link once
        if (projectile.HasHitPlayer)
        {
            return;
        }

        player.OnHitByProjectile(projectile);
    }
}
