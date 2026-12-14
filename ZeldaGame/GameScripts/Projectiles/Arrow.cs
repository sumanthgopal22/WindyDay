using Microsoft.Xna.Framework;
using MonoGameLibrary;
using ZeldaGame.GameScripts.Common;
using ZeldaGame.GameScripts.Interfaces;
using ZeldaGame.GameScripts.Sprites;
using ZeldaGame.GameScripts.Tilemapping;

namespace ZeldaGame.GameScripts.Projectiles;

public class Arrow : IProjectile
{
    private ISprite arrowSprite;
    private Vector2 position;
    private Vector2 startPosition;
    private Vector2 velocity;
    public bool hasHitWall = false;
    public bool hasHitEnemy = false;
    public bool isHostile { get; }
    public bool IsActive => !hasHitWall && !hasHitEnemy;
    public const double damage = 2.0;
    public double Damage { get{ return damage; } }

    // Link's own weapon, so it never hits Link
    public bool CanBeBlockedByShield { get { return false; } }
    public bool HasHitPlayer { get { return false; } }
    public void OnHitPlayer()
    {
    }

    public Rectangle BoundingBox => new Rectangle((int)position.X, (int)position.Y, (int)arrowSprite.Size.X, (int)arrowSprite.Size.Y);

    public Arrow(Vector2 startPosition, Vector2 velocity)
    {
        this.startPosition = startPosition;
        this.velocity = velocity;
        arrowSprite = ItemSpriteFactory.Instance.CreateWoodenArrowSprite();
        // startPosition is where the middle of the arrow should be, so shift back by half its size
        position = startPosition - arrowSprite.Size / 2;

        if (velocity.X > 0)
        {
            arrowSprite.SetDirection(SpriteDirection.Right);
        }
            
        else if (velocity.X < 0)
        {
            arrowSprite.SetDirection(SpriteDirection.Left);
        }
            
        else if (velocity.Y > 0)
        {
            arrowSprite.SetDirection(SpriteDirection.Down);
        }
            
        else
        {
            arrowSprite.SetDirection(SpriteDirection.Up);

        }

    }

    public void OnCollideWithObject(ICollidable target, CollisionSide side)
    {
        if (target is TileBlock tile && tile.IsCollidable)
        {
            hasHitWall = true;
        }
    }

    public void OnCollideWithEnemy(ICollidable target, CollisionSide side)
    {
        if (target is IEnemy enemy && enemy.IsCollidable)
        {
            hasHitEnemy = true;
        }
    }

    public void Update(GameTime gameTime)
    {
        position += velocity;
        if (position.Y >= Game1.GameHeight || position.X >= Game1.GameWidth || position.X < 0 || position.Y < 0)
        {
            hasHitWall = true;
        }

        arrowSprite.Update(gameTime);

    }

    public void Draw(GameTime gameTime)
    {
        arrowSprite.Draw(gameTime, position);
    }
}
