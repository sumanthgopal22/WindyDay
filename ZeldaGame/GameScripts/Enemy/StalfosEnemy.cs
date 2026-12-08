using System;
using Microsoft.Xna.Framework;
using ZeldaGame.GameScripts.Sprites;
using ZeldaGame.GameScripts.Tilemapping;

namespace ZeldaGame;

public class StalfosEnemy : IEnemy
{
    private ISprite stalfosSprite;
    private Vector2 position;
    private Vector2 previousPosition;
    private const int StepsBeforeTurning = 60; // how many steps (pixels) Stalfos walks before picking a new direction
    private SpriteDirection direction = SpriteDirection.Right;
    private int stepsTaken = 0;
    private Random random = new Random();
    public event Action<IProjectile> ProjectileSpawned;
    public Rectangle BoundingBox => new Rectangle((int)position.X, (int)position.Y, (int)stalfosSprite.Size.X, (int)stalfosSprite.Size.Y);
    public bool IsCollidable { get; set; }
    public bool IsAlive { get; set; } = true;
    public double Health { get; set; } = 2.0;
    private InvincibilityTimer invincibility = new InvincibilityTimer();


    public StalfosEnemy(Vector2 startPosition)
    {
        position = startPosition;
    }

    public void MoveRight()
    {
        position.X += 1;
    }

    public void MoveLeft()
    {
        position.X -= 1;
    }

    public void MoveUp()
    {
        position.Y -= 1;
    }

    public void MoveDown()
    {
        position.Y += 1;
    }

    public void Attack()
    {
        // Stalfos does not have a ranged attack, it only hurts Link by walking into him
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
        stalfosSprite = EnemySpriteFactory.Instance.CreateStalfosSprite();
    }

    public void Update(GameTime gameTime)
    {
        invincibility.Update(gameTime);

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
        if (stepsTaken >= StepsBeforeTurning)
        {
            stepsTaken = 0;
            direction = RandomDirection();
        }

        stalfosSprite.Update(gameTime);
    }

    public void Draw(GameTime gameTime)
    {
        // Blink while invincible after being hit
        if (invincibility.ShouldDraw())
        {
            stalfosSprite.Draw(gameTime, position);
        }
    }
}
