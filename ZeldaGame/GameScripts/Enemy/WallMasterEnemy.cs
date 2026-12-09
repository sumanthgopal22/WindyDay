using Microsoft.Xna.Framework;

namespace ZeldaGame;

// Wall Master crawls around by picking a random direction every so often
public class WallMasterEnemy : BaseEnemy
{
    private const int StepsBeforeTurning = 40;

    private ISprite wallMasterSprite;

    protected override ISprite Sprite
    {
        get { return wallMasterSprite; }
    }

    public WallMasterEnemy(Vector2 startPosition) : base(startPosition, health: 3.0)
    {
    }

    public override void LoadContent()
    {
        wallMasterSprite = EnemySpriteFactory.Instance.CreateWallMasterSprite();
    }

    protected override void UpdateBehavior(GameTime gameTime)
    {
        WalkAndTurnRandomly(StepsBeforeTurning);
    }
}
