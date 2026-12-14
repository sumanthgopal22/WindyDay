using System;
using Microsoft.Xna.Framework;
using MonoGameLibrary;
using ZeldaGame.GameScripts.Interfaces;
using ZeldaGame.GameScripts.Sprites;
using ZeldaGame.GameScripts.Tilemapping;

namespace ZeldaGame.GameScripts.Projectiles;

//Goriya and Link both use this class
public class Boomerang : IProjectile
{
    private ISprite boomerangSprite;
    private Vector2 position;
    private Vector2 startPosition;
    private Vector2 velocity; // how many pixels the boomerang moves each frame while flying out
    private int stepsBeforeComingBack; // how far the boomerang flies out before turning around
    private int stepsTaken = 0;
    private bool isComingBack = false;
    private readonly Func<Vector2> returnTarget;
    public bool HasReturned { get; private set; } = false;
    public bool isHostile { get; }
    public bool hasHitEnemy = false;
    public bool IsActive => !HasReturned;
    public const double damage = 1.0;
    public double Damage { get{ return damage; } }

    // Goriya's boomerang can be blocked by Link's shield
    public bool CanBeBlockedByShield { get { return true; } }
    public bool HasHitPlayer { get; private set; } = false;

    // Whether it hits Link or his shield, the boomerang turns around and heads home
    public void OnHitPlayer()
    {
        HasHitPlayer = true;
        TriggerReturn();
    }

    public Rectangle BoundingBox => new Rectangle((int)position.X, (int)position.Y, (int)boomerangSprite.Size.X, (int)boomerangSprite.Size.Y);

    public Boomerang(Vector2 startPosition, Vector2 velocity, int stepsBeforeComingBack = 30, bool isHostile = false, Func<Vector2> returnTarget = null)
    {
        this.returnTarget = returnTarget;
        this.startPosition = startPosition;
        this.velocity = velocity;
        this.stepsBeforeComingBack = stepsBeforeComingBack;
        this.isHostile = isHostile;
        position = startPosition;
        boomerangSprite = ItemSpriteFactory.Instance.CreateThrownBoomerangSprite();
    }

    public void TriggerReturn()
    {
        isComingBack = true;
    }

    public void OnCollideWithObject(ICollidable target, CollisionSide side)
    {
        if (target is TileBlock tile && tile.IsCollidable && !isComingBack)
        {
            TriggerReturn();
        }
    }

    public void OnCollideWithEnemy(ICollidable target, CollisionSide side)
    {
        if (!isComingBack && target is IEnemy enemy && enemy.IsCollidable)
        {
            hasHitEnemy = true;
            TriggerReturn();
        }
    }

    public void Update(GameTime gameTime)
    {
        if (isComingBack)
        {
            // Home in on the target each frame, so the return path can be diagonal
            Vector2 target;
            if (returnTarget != null)
            {
                Vector2 linkCenter = returnTarget();
                Vector2 halfBoomerangSize = boomerangSprite.Size / 2;
                target = linkCenter - halfBoomerangSize;
            }
            else
            {
                target = startPosition;
            }

            Vector2 toTarget = target - position;

            float speed = velocity.Length();

            float distanceToTarget = toTarget.Length();

            if (distanceToTarget <= speed)
            {
                position = target;
                HasReturned = true;
            }
            else
            {
                Vector2 directionToTarget = Vector2.Normalize(toTarget);
                position += directionToTarget * speed;
            }
        }
        else
        {
            position += velocity;
        }

        int screenWidth = Game1.GameWidth;
        int screenHeight = Game1.GameHeight;

        bool hitScreenEdge =
            position.X < 0 ||
            position.Y < 0 ||
            position.X + boomerangSprite.Size.X > screenWidth ||
            position.Y + boomerangSprite.Size.Y > screenHeight;

        if (hitScreenEdge && !isComingBack)
        {
            TriggerReturn();
        }

        if (!isComingBack)
        {
            stepsTaken++;
            if (stepsTaken >= stepsBeforeComingBack)
            {
                isComingBack = true;
            }
        }


        boomerangSprite.Update(gameTime);
    }

    public void Draw(GameTime gameTime)
    {
        boomerangSprite.Draw(gameTime, position);
    }
}
