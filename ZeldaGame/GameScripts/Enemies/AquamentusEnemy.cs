using Microsoft.Xna.Framework;
using ZeldaGame.GameScripts.Common;
using ZeldaGame.GameScripts.Interfaces;
using ZeldaGame.GameScripts.Projectiles;
using ZeldaGame.GameScripts.Sprites;

namespace ZeldaGame.GameScripts.Enemies;

public class AquamentusEnemy : BaseEnemy
{
    private const int StepsBeforeTurning = 100;
    private const double SecondsBetweenAttacks = 2.0;

    private ISprite aquamentusSprite;

    protected override ISprite Sprite
    {
        get { return aquamentusSprite; }
    }

    protected override bool CanBeKnockedBack
    {
        get { return false; }
    }

    public AquamentusEnemy(Vector2 startPosition) : base(startPosition, health: 6.0)
    {
    }

    public override void LoadContent()
    {
        aquamentusSprite = EnemySpriteFactory.Instance.CreateAquamentusSprite();
    }

    protected override void OnHitWall()
    {
    }

    public override void Attack()
    {
        Vector2 mouthPosition = new Vector2(position.X, position.Y + 20);

        Vector2 upAndLeft = new Vector2(-2, -1);
        Vector2 straightLeft = new Vector2(-2, 0);
        Vector2 downAndLeft = new Vector2(-2, 1);

        SpawnProjectile(new Fireball(mouthPosition, upAndLeft));
        SpawnProjectile(new Fireball(mouthPosition, straightLeft));
        SpawnProjectile(new Fireball(mouthPosition, downAndLeft));
    }

    protected override void UpdateBehavior(GameTime gameTime)
    {
        position += DirectionHelper.ToVector(direction);

        stepsTaken++;
        if (stepsTaken >= StepsBeforeTurning)
        {
            stepsTaken = 0;
            TurnAround();
        }

        AttackEvery(SecondsBetweenAttacks, gameTime);
    }

    private void TurnAround()
    {
        if (direction == SpriteDirection.Right)
        {
            direction = SpriteDirection.Left;
        }
        else
        {
            direction = SpriteDirection.Right;
        }
    }
}
