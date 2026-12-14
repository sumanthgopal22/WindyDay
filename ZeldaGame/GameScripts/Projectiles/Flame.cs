using Microsoft.Xna.Framework;
using ZeldaGame.GameScripts.Common;
using ZeldaGame.GameScripts.Interfaces;
using ZeldaGame.GameScripts.Sprites;
using ZeldaGame.GameScripts.Tilemapping;

namespace ZeldaGame.GameScripts.Projectiles;

// The blue candle's flame
public class Flame : IProjectile
{
    private const float Speed = 1 * 4;
    private const int StepsToTravel = 64 / 4;
    private const double BurnSeconds = 1.0;

    private ISprite flameSprite;
    private Vector2 position;
    private Vector2 velocity;
    private int stepsTaken = 0;
    private double burnSecondsElapsed = 0;

    public const double damage = 1.0;
    public double Damage { get { return damage; } }
    public bool isHostile { get { return false; } }

    // The flame keeps burning through enemies; it only goes out once its burn time is up
    public bool IsActive
    {
        get { return burnSecondsElapsed < BurnSeconds; }
    }

    public bool CanBeBlockedByShield { get { return false; } }
    public bool HasHitPlayer { get { return false; } }
    public void OnHitPlayer()
    {
    }

    public Rectangle BoundingBox => new Rectangle((int)position.X, (int)position.Y, (int)flameSprite.Size.X, (int)flameSprite.Size.Y);

    private bool IsMoving
    {
        get { return velocity != Vector2.Zero; }
    }

    public Flame(Vector2 startCenter, SpriteDirection direction)
    {
        flameSprite = ItemSpriteFactory.Instance.CreateBlueCandleFlameSprite();
        position = startCenter - flameSprite.Size / 2;
        velocity = DirectionHelper.ToVector(direction) * Speed;
    }

    public void OnCollideWithObject(ICollidable target, CollisionSide side)
    {
        if (target is TileBlock tile && tile.IsCollidable && IsMoving)
        {
            position -= velocity;
            velocity = Vector2.Zero;
        }
    }

    public void OnCollideWithEnemy(ICollidable target, CollisionSide side)
    {
    }

    public void Update(GameTime gameTime)
    {
        if (IsMoving)
        {
            position += velocity;
            stepsTaken++;
            if (stepsTaken >= StepsToTravel)
            {
                velocity = Vector2.Zero;
            }
        }
        else
        {
            burnSecondsElapsed += gameTime.ElapsedGameTime.TotalSeconds;
        }

        flameSprite.Update(gameTime);
    }

    public void Draw(GameTime gameTime)
    {
        flameSprite.Draw(gameTime, position);
    }
}
