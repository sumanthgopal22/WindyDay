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
    private int side = 0; // 0 = right, 1 = down, 2 = left, 3 = up
    private int stepsTaken = 0;
    private Boomerang boomerang = null; // null when Goriya is not throwing
    private const double SecondsBetweenAttacks = 3.0;
    private double secondsSinceLastAttack = 0;

    public event System.Action<IProjectile> ProjectileSpawned;
    public Rectangle BoundingBox => new Rectangle((int)position.X, (int)position.Y, (int)currentDrection.Size.X, (int)currentDrection.Size.Y);
    public bool IsCollidable { get; set; }
    public bool IsAlive { get; set; } = true;
    public double Health { get; set; } = 3.0;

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
        switch (side)
        {
            case 0: 
                velocity = new Vector2(BoomerangSpeed, 0); 
                break;  // right
            case 1: 
                velocity = new Vector2(0, BoomerangSpeed); 
                break;  // down
            case 2: 
                velocity = new Vector2(-BoomerangSpeed, 0); 
                break; // left
            default: 
                velocity = new Vector2(0, -BoomerangSpeed); 
                break; // up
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

            this.side = random.Next(4);
            stepsTaken = 0;
        }
        if (target is IProjectile weapon)
        {
            Health = Health - weapon.Damage;
            if (Health <= 0)
            {
                IsAlive = false;
                IsCollidable = false;

            }
        }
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

        switch (side)
        {
            case 0: 
                MoveRight(); 
                break;
            case 1: 
                MoveDown(); 
                break;
            case 2: 
                MoveLeft(); 
                break;
            case 3: 
                MoveUp(); 
                break;
        }

        stepsTaken++;
        if (stepsTaken >= SideLength)
        {
            stepsTaken = 0;
            side = random.Next(4);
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
        currentDrection.Draw(gameTime, position);
    }
}