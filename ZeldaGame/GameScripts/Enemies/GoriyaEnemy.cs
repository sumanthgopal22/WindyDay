using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using ZeldaGame.GameScripts.Common;
using ZeldaGame.GameScripts.Interfaces;
using ZeldaGame.GameScripts.Projectiles;
using ZeldaGame.GameScripts.Sprites;

namespace ZeldaGame.GameScripts.Enemies;

public class GoriyaEnemy : BaseEnemy
{
    private const int StepsBeforeTurning = 80;
    private const double SecondsBetweenAttacks = 3.0;
    private const float BoomerangSpeed = 4 * 4;
    private const int BoomerangStepsOut = 128 / 4;

    private Dictionary<SpriteDirection, ISprite> goriyaSprites;
    private Boomerang boomerang = null; // null when Goriya is not throwing

    // Goriya has a different sprite for each direction it faces
    protected override ISprite Sprite
    {
        get { return goriyaSprites[direction]; }
    }

    public GoriyaEnemy(Vector2 startPosition) : base(startPosition, health: 3.0)
    {
        direction = SpriteDirection.Down;
    }

    public override void LoadContent()
    {
        goriyaSprites = new Dictionary<SpriteDirection, ISprite>();
        foreach (SpriteDirection dir in Enum.GetValues<SpriteDirection>())
        {
            goriyaSprites[dir] = EnemySpriteFactory.Instance.CreateGoriyaSprite(dir);
        }
    }

    public override void Attack()
    {
        Vector2 velocity = DirectionHelper.ToVector(direction) * BoomerangSpeed;
        Vector2 throwPosition = new Vector2(position.X + 8, position.Y + 12);

        boomerang = new Boomerang(throwPosition, velocity, BoomerangStepsOut, isHostile: true);
        SpawnProjectile(boomerang);
    }

    protected override void UpdateBehavior(GameTime gameTime)
    {
        // While the boomerang is flying, Goriya stands still and waits for it to come back
        if (boomerang != null)
        {
            if (boomerang.IsActive)
            {
                return;
            }

            boomerang = null;
        }

        WalkAndTurnRandomly(StepsBeforeTurning);
        AttackEvery(SecondsBetweenAttacks, gameTime);
    }
}
