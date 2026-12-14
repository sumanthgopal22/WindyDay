using Microsoft.Xna.Framework;
using ZeldaGame.GameScripts.Common;
using ZeldaGame.GameScripts.Interfaces;

namespace ZeldaGame.GameScripts.Projectiles;

public class Sword : IProjectile
{
    private const float SpriteScale = 4f; // same scale Link's sprite is drawn at
    private const float BladeLengthUp = 12 * SpriteScale;
    private const float BladeLengthDown = 11 * SpriteScale;
    private const float BladeLengthSideways = 11 * SpriteScale;

    private readonly IPlayer link;
    private readonly Rectangle hitbox;

    public const double damage = 1.0;
    public double Damage { get { return damage; } }
    public bool isHostile { get { return false; } }

    // Link's own weapon, so it never hits Link
    public bool CanBeBlockedByShield { get { return false; } }
    public bool HasHitPlayer { get { return false; } }
    public void OnHitPlayer()
    {
    }

    public bool IsActive { get { return link.IsSwingingSword; } }

    public Rectangle BoundingBox { get { return hitbox; } }

    // The sword Link shoots this swing, or null if he can't shoot one
    public SwordBeam Beam { get; }

    // Link can't move while swinging, so the hitbox is worked out once when the swing starts.
    // beamAlreadyFlying: like the original, only one beam can be on screen at a time
    public Sword(IPlayer link, Vector2 linkPosition, Vector2 linkSize, SpriteDirection facing, bool beamAlreadyFlying)
    {
        this.link = link;

        int linkLeft = (int)linkPosition.X;
        int linkTop = (int)linkPosition.Y;
        int linkWidth = (int)linkSize.X;
        int linkHeight = (int)linkSize.Y;

        switch (facing)
        {
            case SpriteDirection.Up:
                hitbox = new Rectangle(linkLeft, linkTop - (int)BladeLengthUp, linkWidth, (int)BladeLengthUp);
                break;
            case SpriteDirection.Down:
                hitbox = new Rectangle(linkLeft, linkTop + linkHeight, linkWidth, (int)BladeLengthDown);
                break;
            case SpriteDirection.Left:
                hitbox = new Rectangle(linkLeft - (int)BladeLengthSideways, linkTop, (int)BladeLengthSideways, linkHeight);
                break;
            default: // Right
                hitbox = new Rectangle(linkLeft + linkWidth, linkTop, (int)BladeLengthSideways, linkHeight);
                break;
        }

        // Full hearts means the sword shoots a beam, starting from where the blade is
        bool hasFullHealth = link.Health >= link.MaxHealth;
        if (hasFullHealth && !beamAlreadyFlying)
        {
            Beam = new SwordBeam(hitbox.Center.ToVector2(), facing);
        }
    }

    public void OnCollideWithObject(ICollidable target, CollisionSide side)
    {
        // The sword is not stopped by walls
    }

    public void OnCollideWithEnemy(ICollidable target, CollisionSide side)
    {
        // Nothing to do here, the enemy handles taking damage itself
    }

    public void Update(GameTime gameTime)
    {
        // The hitbox does not move during a swing
    }

    public void Draw(GameTime gameTime)
    {
        // Link's sprite already draws the sword
    }
}
