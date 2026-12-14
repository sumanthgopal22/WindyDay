using Microsoft.Xna.Framework;
using ZeldaGame.GameScripts.Interfaces;
using ZeldaGame.GameScripts.Sprites;

namespace ZeldaGame.GameScripts.Enemies.EnemyEffects;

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
        poofSprite = EnemySpriteFactory.Instance.CreateEnemyDeathEffectSprite();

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
