using Microsoft.Xna.Framework;
using ZeldaGame.GameScripts.Interfaces;
using ZeldaGame.GameScripts.Sprites;

namespace ZeldaGame.GameScripts.Enemies;

// Stalfos has no ranged attack, it only hurts Link by walking into him
public class StalfosEnemy : BaseEnemy
{
    private const int StepsBeforeTurning = 60;

    private ISprite stalfosSprite;

    protected override ISprite Sprite
    {
        get { return stalfosSprite; }
    }

    public StalfosEnemy(Vector2 startPosition) : base(startPosition, health: 2.0)
    {
    }

    public override void LoadContent()
    {
        stalfosSprite = EnemySpriteFactory.Instance.CreateStalfosSprite();
    }

    protected override void UpdateBehavior(GameTime gameTime)
    {
        WalkAndTurnRandomly(StepsBeforeTurning);
    }
}
