using System.Collections.Generic;
using Microsoft.Xna.Framework;
using ZeldaGame.GameScripts.Sprites;

namespace ZeldaGame;

public class AquamentusEnemy : BaseEnemy
{
    private const int StepsBeforeTurning = 100;
    private const double SecondsBetweenAttacks = 2.0;
    private const int FireballLifetimeFrames = 500;

    private ISprite aquamentusSprite;
    private List<Fireball> fireballs = new List<Fireball>();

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

    public override void MoveUp()
    {
    }

    public override void MoveDown()
    {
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

        fireballs.Add(new Fireball(mouthPosition, upAndLeft));
        fireballs.Add(new Fireball(mouthPosition, straightLeft));
        fireballs.Add(new Fireball(mouthPosition, downAndLeft));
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
        UpdateFireballs(gameTime);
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

    private void UpdateFireballs(GameTime gameTime)
    {
        // Go through the list backwards so removing a fireball does not skip the next one
        for (int i = fireballs.Count - 1; i >= 0; i--)
        {
            Fireball fireball = fireballs[i];
            fireball.Update(gameTime);

            if (fireball.elapsedFramesFireball() > FireballLifetimeFrames)
            {
                fireballs.RemoveAt(i);
            }
        }
    }

    public override void Draw(GameTime gameTime)
    {
        base.Draw(gameTime);

        foreach (Fireball fireball in fireballs)
        {
            fireball.Draw(gameTime);
        }
    }
}
