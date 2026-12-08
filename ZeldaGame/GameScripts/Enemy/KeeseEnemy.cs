using System;
using Microsoft.Xna.Framework;
using ZeldaGame.GameScripts.Tilemapping;

namespace ZeldaGame;

public class KeeseEnemy : IEnemy
{
    private ISprite keeseSprite;
    private Vector2 position;
    private Vector2 previousPosition;
    private const int SideLength = 40; // how many steps Keese flies before picking a new direction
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
    private Vector2 direction = FlyDirections[0];
    private int stepsTaken = 0;
    public event Action<IProjectile> ProjectileSpawned;
    private Random random = new Random();
    public Rectangle BoundingBox => new Rectangle((int)position.X, (int)position.Y, (int)keeseSprite.Size.X, (int)keeseSprite.Size.Y);
    public bool IsCollidable { get; set; }
    public bool IsAlive { get; set; } = true;
    public double Health { get; set; } = 1.0;
    private InvincibilityTimer invincibility = new InvincibilityTimer();


    public KeeseEnemy(Vector2 startPosition)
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
        // Keese does not have a ranged attack, it only hurts Link by flying into him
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

    private Vector2 RandomDirection()
    {
        return FlyDirections[random.Next(FlyDirections.Length)];
    }

    public void LoadContent()
    {
        keeseSprite = EnemySpriteFactory.Instance.CreateKeeseSprite();
    }

    public void Update(GameTime gameTime)
    {
        invincibility.Update(gameTime);

        previousPosition = position;
        position += direction;

        stepsTaken++;
        if (stepsTaken >= SideLength)
        {
            stepsTaken = 0;
            direction = RandomDirection();
        }

        keeseSprite.Update(gameTime);
    }

    public void Draw(GameTime gameTime)
    {
        // Blink while invincible after being hit
        if (invincibility.ShouldDraw())
        {
            keeseSprite.Draw(gameTime, position);
        }
    }
}
