using Microsoft.Xna.Framework;
using ZeldaGame.GameScripts.Interfaces;
using ZeldaGame.GameScripts.Sprites;

namespace ZeldaGame.GameScripts.Enemies.EnemyEffects;

public class EnemySpawnEffect : IGameObject
{
    private const double EffectSeconds = 0.3;

    private ISprite cloudSprite;
    private Vector2 position;
    private double elapsedSeconds = 0;

    public bool IsFinished
    {
        get { return elapsedSeconds >= EffectSeconds; }
    }

    public EnemySpawnEffect(Vector2 enemyCenter)
    {
        cloudSprite = ItemSpriteFactory.Instance.CreateCloudEffectSprite();

        Vector2 halfPoofSize = cloudSprite.Size / 2;
        position = enemyCenter - halfPoofSize;
    }

    public void Update(GameTime gameTime)
    {
        elapsedSeconds = elapsedSeconds + gameTime.ElapsedGameTime.TotalSeconds;
        cloudSprite.Update(gameTime);
    }

    public void Draw(GameTime gameTime)
    {
        cloudSprite.Draw(gameTime, position);
    }
}
