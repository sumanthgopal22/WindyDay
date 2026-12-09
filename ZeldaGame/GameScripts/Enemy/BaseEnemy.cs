using System;
using Microsoft.Xna.Framework;
using ZeldaGame.GameScripts.Sprites;
using ZeldaGame.GameScripts.Tilemapping;

namespace ZeldaGame;

// Everything all enemies have in common: health, taking damage, blinking,
// knockback, being stunned, bouncing off walls, and drawing.
public abstract class BaseEnemy : IEnemy
{
    protected Vector2 position;
    protected Vector2 previousPosition;
    protected SpriteDirection direction = SpriteDirection.Right;
    protected int stepsTaken = 0;
    protected Random random = new Random();

    private InvincibilityTimer invincibility = new InvincibilityTimer();
    private Knockback knockback = new Knockback();
    private StunTimer stun = new StunTimer();
    private double secondsSinceLastAttack = 0;

    public event Action<IProjectile> ProjectileSpawned;
    public bool IsCollidable { get; set; } = true;
    public bool IsAlive { get; set; } = true;
    public double Health { get; set; }
    public virtual bool IsKillable => true;

    public Rectangle BoundingBox
    {
        get { return new Rectangle((int)position.X, (int)position.Y, (int)Sprite.Size.X, (int)Sprite.Size.Y); }
    }

    protected BaseEnemy(Vector2 startPosition, double health)
    {
        position = startPosition;
        Health = health;
    }

    // ---- Things each enemy must fill in ----

    // The sprite to draw right now
    protected abstract ISprite Sprite { get; }

    public abstract void LoadContent();

    // What the enemy does each frame (walk, attack, etc.) when it isn't being knocked back
    protected abstract void UpdateBehavior(GameTime gameTime);

    // ---- Things an enemy can change if it needs to ----

    protected virtual bool CanBeKnockedBack
    {
        get { return true; }
    }

    // Like the original, the boomerang only stuns most enemies.
    // Weak enemies (Keese and Gel) override this to take damage from it instead.
    protected virtual bool BoomerangDoesDamage
    {
        get { return false; }
    }

    public virtual void Attack()
    {
        // Most enemies only hurt Link by touching him
    }

    // By default, step back out of the wall and pick a new random direction
    protected virtual void OnHitWall()
    {
        position = previousPosition;
        knockback.Stop();
        direction = RandomDirection();
        stepsTaken = 0;
    }

    // ---- Shared behavior ----

    public void OnCollideWithObject(ICollidable target, CollisionSide side)
    {
        if (target is TileBlock tile && tile.IsCollidable)
        {
            OnHitWall();
        }

        if (target is IProjectile weapon && !weapon.isHostile)
        {
            bool weaponIsBoomerang = weapon is Boomerang;

            if (weaponIsBoomerang && !BoomerangDoesDamage)
            {
                // Freeze in place for a moment. No damage, no blinking, no knockback.
                stun.Start();
            }
            else if (!invincibility.IsInvincible)
            {
                TakeDamage(weapon);
            }
        }
    }

    private void TakeDamage(IProjectile weapon)
    {
        Health = Health - weapon.Damage;
        invincibility.Start();

        if (CanBeKnockedBack)
        {
            knockback.Start(BoundingBox.Center.ToVector2(), weapon.BoundingBox.Center.ToVector2());
        }

        if (Health <= 0)
        {
            IsAlive = false;
            IsCollidable = false;
        }
    }

    public void Update(GameTime gameTime)
    {
        invincibility.Update(gameTime);
        stun.Update(gameTime);
        previousPosition = position;

        if (knockback.IsActive)
        {
            // While being knocked back, the enemy only slides and does nothing else
            position += knockback.Update();
        }
        else if (stun.IsStunned)
        {
            // While stunned, the enemy doesn't move or attack
        }
        else
        {
            UpdateBehavior(gameTime);
        }

        // Keeps animating even while stunned or knocked back
        Sprite.Update(gameTime);
    }

    public virtual void Draw(GameTime gameTime)
    {
        if (invincibility.ShouldDraw())
        {
            Sprite.Draw(gameTime, position);
        }
    }

    // ---- Helpers enemies can use in UpdateBehavior ----

    protected void WalkAndTurnRandomly(int stepsBeforeTurning)
    {
        position += DirectionHelper.ToVector(direction);

        stepsTaken++;
        if (stepsTaken >= stepsBeforeTurning)
        {
            stepsTaken = 0;
            direction = RandomDirection();
        }
    }

    protected void AttackEvery(double secondsBetweenAttacks, GameTime gameTime)
    {
        secondsSinceLastAttack += gameTime.ElapsedGameTime.TotalSeconds;
        if (secondsSinceLastAttack >= secondsBetweenAttacks)
        {
            secondsSinceLastAttack = 0;
            Attack();
        }
    }

    protected SpriteDirection RandomDirection()
    {
        return (SpriteDirection)random.Next(4);
    }

    // Hands a projectile (like Goriya's boomerang) to the room so it gets updated and drawn
    protected void SpawnProjectile(IProjectile projectile)
    {
        ProjectileSpawned?.Invoke(projectile);
    }
}
