using Microsoft.Xna.Framework;
using ZeldaGame.GameScripts.Interfaces;
using ZeldaGame.GameScripts.Sprites;

namespace ZeldaGame.GameScripts.Enemies;

// Keese has no ranged attack, it only hurts Link by flying into him.
// Unlike the other enemies it can fly diagonally, so it keeps its own list of directions.
public class KeeseEnemy : BaseEnemy
{
    private const int StepsBeforeTurning = 40;

    private static readonly Vector2[] FlyDirections =
    {
        new Vector2(1, 0),   // right
        new Vector2(0, 1),   // down
        new Vector2(-1, 0),  // left
        new Vector2(0, -1),  // up
        new Vector2(1, -1),  // up-right
        new Vector2(1, 1),   // down-right
        new Vector2(-1, 1),  // down-left
        new Vector2(-1, -1), // up-left
    };

    private ISprite keeseSprite;
    private Vector2 flyDirection = FlyDirections[0];

    protected override ISprite Sprite
    {
        get { return keeseSprite; }
    }

    protected override bool BoomerangDoesDamage
    {
        get { return true; }
    }

    public KeeseEnemy(Vector2 startPosition) : base(startPosition, health: 1.0)
    {
    }

    public override void LoadContent()
    {
        keeseSprite = EnemySpriteFactory.Instance.CreateKeeseSprite();
    }

    protected override void UpdateBehavior(GameTime gameTime)
    {
        position += flyDirection;

        stepsTaken++;
        if (stepsTaken >= StepsBeforeTurning)
        {
            stepsTaken = 0;
            flyDirection = RandomFlyDirection();
        }
    }

    protected override void OnHitWall()
    {
        base.OnHitWall();
        flyDirection = RandomFlyDirection();
    }

    private Vector2 RandomFlyDirection()
    {
        return FlyDirections[random.Next(FlyDirections.Length)];
    }
}
