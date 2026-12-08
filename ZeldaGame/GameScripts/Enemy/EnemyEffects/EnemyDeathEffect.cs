using Microsoft.Xna.Framework;

namespace ZeldaGame;

public class EnemyDeathEffect : IGameObject
{
    private const double EffectSeconds = 0.3;

    private ISprite poofSprite;
    private Vector2 position;
    private double elapsedSeconds = 0;

    public bool IsFinished
    {
        get { return elapsedSeconds >= EffectSeconds; }
    }

    public EnemyDeathEffect(Vector2 enemyCenter)
    {
        poofSprite = ItemSpriteFactory.Instance.CreateBombExplosionEffectSprite();

        Vector2 halfPoofSize = poofSprite.Size / 2;
        position = enemyCenter - halfPoofSize;
    }

    public void Update(GameTime gameTime)
    {
        elapsedSeconds = elapsedSeconds + gameTime.ElapsedGameTime.TotalSeconds;
        poofSprite.Update(gameTime);
    }

    public void Draw(GameTime gameTime)
    {
        poofSprite.Draw(gameTime, position);
    }
}
