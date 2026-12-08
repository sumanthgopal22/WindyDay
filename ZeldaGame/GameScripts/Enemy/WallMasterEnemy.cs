using System;
using Microsoft.Xna.Framework;
using ZeldaGame.GameScripts.Sprites;
using ZeldaGame.GameScripts.Tilemapping;

namespace ZeldaGame;

public class WallMasterEnemy : IEnemy
{
    private ISprite wallMasterSprite;
    private Vector2 position;
    private Vector2 previousPosition;
    private const int SideLength = 40; // how many steps Wall Master crawls before picking a new direction
    private SpriteDirection direction = SpriteDirection.Right;
    private int stepsTaken = 0;
    private Random random = new Random();
    public event Action<IProjectile> ProjectileSpawned;
    public Rectangle BoundingBox => new Rectangle((int)position.X, (int)position.Y, (int)wallMasterSprite.Size.X, (int)wallMasterSprite.Size.Y);
    public bool IsCollidable { get; set; }
    public bool IsAlive { get; set; } = true;
    public double Health { get; set; } = 3.0;
    private InvincibilityTimer invincibility = new InvincibilityTimer();

    public WallMasterEnemy(Vector2 startPosition)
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
        wallMasterSprite = EnemySpriteFactory.Instance.CreateWallMasterSprite();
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

        // Wall Master crawls around by picking a random direction every so often
        stepsTaken++;
        if (stepsTaken >= SideLength)
        {
            stepsTaken = 0;
            direction = RandomDirection();
        }

        wallMasterSprite.Update(gameTime);
    }

    public void Draw(GameTime gameTime)
    {
        // Blink while invincible after being hit
        if (invincibility.ShouldDraw())
        {
            wallMasterSprite.Draw(gameTime, position);
        }
    }
}
