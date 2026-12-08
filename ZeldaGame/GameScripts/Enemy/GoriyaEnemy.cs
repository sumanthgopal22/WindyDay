using Microsoft.Xna.Framework;
using ZeldaGame.GameScripts.Sprites;
using ZeldaGame.GameScripts.Tilemapping;
using System;
using System.Collections.Generic;

namespace ZeldaGame;

public class GoriyaEnemy : IEnemy
{
    private Dictionary<SpriteDirection, ISprite> goriyaSprites;
    private SpriteDirection direction = SpriteDirection.Down;
    private ISprite currentDrection => goriyaSprites[direction];
    private Vector2 position;
    private Vector2 previousPosition;
    private Random random = new Random();
    private const int SideLength = 80; // pixels per side of the square basically the max amount of steps sprite can take before changing directions
    private int stepsTaken = 0;
    private Boomerang boomerang = null; // null when Goriya is not throwing
    private const double SecondsBetweenAttacks = 3.0;
    private double secondsSinceLastAttack = 0;

    public event System.Action<IProjectile> ProjectileSpawned;
    public Rectangle BoundingBox => new Rectangle((int)position.X, (int)position.Y, (int)currentDrection.Size.X, (int)currentDrection.Size.Y);
    public bool IsCollidable { get; set; }
    public bool IsAlive { get; set; } = true;
    public double Health { get; set; } = 3.0;
    private InvincibilityTimer invincibility = new InvincibilityTimer();

    public GoriyaEnemy(Vector2 startPosition)
    {
        position = startPosition;
    }
    public void MoveRight()
    {
        position.X += 1;
        direction = SpriteDirection.Right;
    }

    public void MoveLeft()
    {
        position.X -= 1;
        direction = SpriteDirection.Left;
    }

    public void MoveUp()
    {
        position.Y -= 1;
        direction = SpriteDirection.Up;
    }

    public void MoveDown()
    {
        position.Y += 1;
        direction = SpriteDirection.Down;
    }

    private const float BoomerangSpeed = 4 * 4;
    private const int BoomerangStepsOut = 128 / 4;

    // Throws a boomerang in the direction Goriya is facing
    public void Attack()
    {
        Vector2 velocity;
        switch (direction)
        {
            case SpriteDirection.Right:
                velocity = new Vector2(BoomerangSpeed, 0);
                break;
            case SpriteDirection.Down:
                velocity = new Vector2(0, BoomerangSpeed);
                break;
            case SpriteDirection.Left:
                velocity = new Vector2(-BoomerangSpeed, 0);
                break;
            default: // Up
                velocity = new Vector2(0, -BoomerangSpeed);
                break;
        }

        Vector2 throwPosition = new Vector2(position.X + 8, position.Y + 12);

        boomerang = new Boomerang(throwPosition, velocity, BoomerangStepsOut, isHostile: true);
        ProjectileSpawned?.Invoke(boomerang);
    }

    public void OnCollideWithObject(ICollidable target, CollisionSide side)
    {
        if (target is TileBlock tile && tile.IsCollidable)
        {
            position = previousPosition;

            direction = RandomDirection();
            stepsTaken = 0;
        }
        if (target is IProjectile weapon && !invincibility.IsInvincible)
        {
            Health = Health - weapon.Damage;
            invincibility.Start();
            if (Health <= 0)
            {
                IsAlive = false;
                IsCollidable = false;

            }
        }
    }
    
    private SpriteDirection RandomDirection()
    {
        return (SpriteDirection)random.Next(4);
    }

    public void LoadContent()
    {
        goriyaSprites = new Dictionary<SpriteDirection, ISprite>();
        foreach (SpriteDirection dir in Enum.GetValues<SpriteDirection>())
        {
            goriyaSprites[dir] = EnemySpriteFactory.Instance.CreateGoriyaSprite(dir);
        }
    }

    public void Update(GameTime gameTime)
    {
        invincibility.Update(gameTime);

        // While the boomerang is flying, Goriya stands still and waits for it to come back
        if (boomerang != null)
        {
            if (boomerang.IsActive)
            {
                currentDrection.Update(gameTime);
                return;
            }

            boomerang = null;
        }

        previousPosition = position;

        switch (direction)
        {
            case SpriteDirection.Right:
                MoveRight();
                break;
            case SpriteDirection.Down:
                MoveDown();
                break;
            case SpriteDirection.Left:
                MoveLeft();
                break;
            case SpriteDirection.Up:
                MoveUp();
                break;
        }

        stepsTaken++;
        if (stepsTaken >= SideLength)
        {
            stepsTaken = 0;
            direction = RandomDirection();
        }

        // Attack every few seconds
        secondsSinceLastAttack += gameTime.ElapsedGameTime.TotalSeconds;
        if (secondsSinceLastAttack >= SecondsBetweenAttacks)
        {
            secondsSinceLastAttack = 0;
            Attack();
        }

        currentDrection.Update(gameTime);
    }

    public void Draw(GameTime gameTime)
    {
        // Blink while invincible after being hit
        if (invincibility.ShouldDraw())
        {
            currentDrection.Draw(gameTime, position);
        }
    }
}