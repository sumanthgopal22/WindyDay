using Microsoft.Xna.Framework;
using ZeldaGame.GameScripts.Common;
using ZeldaGame.GameScripts.Interfaces;
using ZeldaGame.GameScripts.Sprites;
using ZeldaGame.GameScripts.Tilemapping;

namespace ZeldaGame.GameScripts.Projectiles;

// The sword Link shoots when his hearts are full.
// It flies straight ahead and disappears when it hits a wall, an enemy, or the edge of the screen.
public class SwordBeam : IProjectile
{
    private const float Speed = 4 * 4;

    private readonly ISprite sprite;
    private readonly Vector2 velocity;
    private Vector2 position;
    private bool hasHitSomething;
    public double Damage { get { return Sword.damage; } }
    public bool isHostile { get { return false; } }
    public bool IsActive { get { return !hasHitSomething; } }
    public bool CanBeBlockedByShield { get { return false; } }
    public bool HasHitPlayer { get { return false; } }
    public void OnHitPlayer()
    {
    }

    public Rectangle BoundingBox
    {
        get { return new Rectangle((int)position.X, (int)position.Y, (int)sprite.Size.X, (int)sprite.Size.Y); }
    }

    public SwordBeam(Vector2 startCenter, SpriteDirection facing)
    {
        sprite = LinkSpriteFactory.Instance.CreateSwordBeamSprite(facing);
        velocity = DirectionHelper.ToVector(facing) * Speed;
        position = startCenter - sprite.Size / 2;
    }

    public void OnCollideWithObject(ICollidable target, CollisionSide side)
    {
        if (target is TileBlock tile && tile.IsCollidable)
        {
            hasHitSomething = true;
        }
    }

    public void OnCollideWithEnemy(ICollidable target, CollisionSide side)
    {
        // The enemy takes the damage itself, the beam just goes away
        if (target is IEnemy enemy && enemy.IsCollidable)
        {
            hasHitSomething = true;
        }
    }

    public void Update(GameTime gameTime)
    {
        position += velocity;

        bool offScreen = position.X < 0 || position.Y < 0
                         || position.X >= Game1.GameWidth || position.Y >= Game1.GameHeight;
        if (offScreen)
        {
            hasHitSomething = true;
        }

        sprite.Update(gameTime);
    }

    public void Draw(GameTime gameTime)
    {
        sprite.Draw(gameTime, position);
    }
}
