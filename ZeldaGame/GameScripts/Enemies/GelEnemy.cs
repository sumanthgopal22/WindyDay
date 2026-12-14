using Microsoft.Xna.Framework;
using ZeldaGame.GameScripts.Interfaces;
using ZeldaGame.GameScripts.Sprites;

namespace ZeldaGame.GameScripts.Enemies;

public class GelEnemy : BaseEnemy
{
    private const int StepsBeforeTurning = 80;

    private ISprite gelSprite;

    protected override ISprite Sprite
    {
        get { return gelSprite; }
    }

    protected override bool BoomerangDoesDamage
    {
        get { return true; }
    }

    public GelEnemy(Vector2 startPosition) : base(startPosition, health: 1.0)
    {
        // Nothing needed here
    }

    public override void LoadContent()
    {
        gelSprite = EnemySpriteFactory.Instance.CreateGelSprite();
    }

    protected override void UpdateBehavior(GameTime gameTime)
    {
        WalkAndTurnRandomly(StepsBeforeTurning);
    }
}
