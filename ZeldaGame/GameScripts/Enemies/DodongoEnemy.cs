using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using ZeldaGame.GameScripts.Common;
using ZeldaGame.GameScripts.Interfaces;
using ZeldaGame.GameScripts.Sprites;

namespace ZeldaGame.GameScripts.Enemies;

public class DodongoEnemy : BaseEnemy
{
    private const int MinStepsBeforeTurning = 48;
    private const int MaxStepsBeforeTurning = 160;

    private const double BloatedSeconds = 1.0;

    private Dictionary<SpriteDirection, ISprite> dodongoSprites;
    private Dictionary<SpriteDirection, ISprite> bloatedSprites;
    private double bloatedSecondsLeft = 0;
    private int stepsUntilTurn;

    protected override ISprite Sprite
    {
        get
        {
            if (IsBloated)
            {
                return bloatedSprites[direction];
            }
            return dodongoSprites[direction];
        }
    }

    private bool IsBloated
    {
        get { return bloatedSecondsLeft > 0; }
    }

    protected override bool CanBeKnockedBack
    {
        get { return false; }
    }

    public DodongoEnemy(Vector2 startPosition) : base(startPosition, health: 6.0)
    {
        stepsUntilTurn = PickWalkLength();
    }

    public override void LoadContent()
    {
        dodongoSprites = new Dictionary<SpriteDirection, ISprite>();
        bloatedSprites = new Dictionary<SpriteDirection, ISprite>();
        foreach (SpriteDirection dir in Enum.GetValues<SpriteDirection>())
        {
            dodongoSprites[dir] = EnemySpriteFactory.Instance.CreateDodongoSprite(dir);
            bloatedSprites[dir] = EnemySpriteFactory.Instance.CreateDodongoBloatedSprite(dir);
        }
    }

    protected override void OnDamaged()
    {
        bloatedSecondsLeft = BloatedSeconds;
    }

    protected override void UpdateBehavior(GameTime gameTime)
    {
        if (IsBloated)
        {
            bloatedSecondsLeft -= gameTime.ElapsedGameTime.TotalSeconds;
            return;
        }

        position += DirectionHelper.ToVector(direction);

        stepsTaken++;
        if (stepsTaken >= stepsUntilTurn)
        {
            TurnToNewDirection();
        }
    }

    protected override void OnHitWall()
    {
        if (IsBloated)
        {
            position = previousPosition;
            return;
        }

        SpriteDirection blockedDirection = direction;
        base.OnHitWall();

        while (direction == blockedDirection)
        {
            direction = RandomDirection();
        }

        stepsUntilTurn = PickWalkLength();
    }

    private void TurnToNewDirection()
    {
        SpriteDirection oldDirection = direction;
        while (direction == oldDirection)
        {
            direction = RandomDirection();
        }

        stepsTaken = 0;
        stepsUntilTurn = PickWalkLength();
    }

    private int PickWalkLength()
    {
        return random.Next(MinStepsBeforeTurning, MaxStepsBeforeTurning + 1);
    }
}
