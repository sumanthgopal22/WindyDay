using Microsoft.Xna.Framework;
using ZeldaGame.GameScripts.Interfaces;
using ZeldaGame.GameScripts.Sprites;

namespace ZeldaGame.GameScripts.Projectiles;

// Aquamentus's fireball. Flies in a straight line (through walls) and hurts Link.
public class Fireball : IProjectile
{
    private const int LifetimeFrames = 500;
    public const double damage = 1.0;

    private ISprite fireballSprite;
    private Vector2 position;
    private Vector2 velocity; // how many pixels the fireball moves each frame
    private int framesAlive = 0;

    public double Damage { get { return damage; } }
    public bool isHostile { get { return true; } }

    // Link's regular shield can't stop fireballs
    public bool CanBeBlockedByShield { get { return false; } }
    public bool HasHitPlayer { get; private set; } = false;

    // Disappears once it hits Link or has been flying for a while
    public bool IsActive
    {
        get { return !HasHitPlayer && framesAlive < LifetimeFrames; }
    }

    public Rectangle BoundingBox
    {
        get { return new Rectangle((int)position.X, (int)position.Y, (int)fireballSprite.Size.X, (int)fireballSprite.Size.Y); }
    }

    public Fireball(Vector2 startPosition, Vector2 velocity)
    {
        position = startPosition;
        this.velocity = velocity;
        fireballSprite = EnemySpriteFactory.Instance.CreateFireballSprite();
    }

    public void OnHitPlayer()
    {
        HasHitPlayer = true;
    }

    public void OnCollideWithObject(ICollidable target, CollisionSide side)
    {
        // Fireballs fly through walls
    }

    public void OnCollideWithEnemy(ICollidable target, CollisionSide side)
    {
        // Enemy projectiles don't hit enemies
    }

    public void Update(GameTime gameTime)
    {
        position += velocity;
        fireballSprite.Update(gameTime);
        framesAlive++;
    }

    public void Draw(GameTime gameTime)
    {
        fireballSprite.Draw(gameTime, position);
    }
}
