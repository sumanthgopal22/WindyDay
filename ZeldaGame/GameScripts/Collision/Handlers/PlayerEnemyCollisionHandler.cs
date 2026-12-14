using ZeldaGame.GameScripts.Interfaces;

namespace ZeldaGame.GameScripts.Collision.Handlers;

public static class PlayerEnemyCollisionHandler
{
    public static void Handle(IPlayer player, IEnemy enemy, CollisionSide side)
    {
        player.OnCollideWithEnemy(enemy, side);
    }
}