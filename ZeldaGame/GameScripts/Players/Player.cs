using System;
using Microsoft.Xna.Framework;
using MonoGameLibrary;
using ZeldaGame.GameScripts.Audio;
using ZeldaGame.GameScripts.Common;
using ZeldaGame.GameScripts.Interfaces;
using ZeldaGame.GameScripts.Projectiles;
using ZeldaGame.GameScripts.Sprites;
using ZeldaGame.GameScripts.StateMachine;
using ZeldaGame.GameScripts.StateMachine.LinkStates;

namespace ZeldaGame.GameScripts.Players;

public class Player : IPlayer
{
    public event Action<IProjectile> ProjectileSpawned;

    private IActionSprite sprite;
    private Vector2 position, movement;
    private LinkStateMachine stateMachine;
    public bool IsActionPlaying => sprite.IsActionPlaying;
    public bool IsIdle { get; set; }
    public bool IsWalking { get; set; }
    public bool IsUsingItem { get; set; }
    public bool IsSwingingSword { get; set; }
    public bool IsDamaged { get; set; }
    public bool IsDead { get; set; }
    public int MaxHealth { get; set; } = 6;
    public int Health { get; set; } = 6;
    public PlayerInventory Inventory { get; }
    public bool IsDeathAnimationComplete => 
        stateMachine.CurrentState is DeadLinkState deadState && deadState.IsDeathSequenceComplete;

    public Rectangle BoundingBox => sprite != null 
    ? new Rectangle((int)position.X, (int)position.Y, (int)sprite.Size.X, (int)sprite.Size.Y)
    : Rectangle.Empty;

    // A smaller hitbox used only for walls and blocks, so Link doesn't snag on corners.
    private const int WallHitboxSideTrim = 8;

    public Rectangle WallBoundingBox
    {
        get
        {
            Rectangle fullBox = BoundingBox;
            int halfHeight = fullBox.Height / 2;

            int left = fullBox.X + WallHitboxSideTrim;
            int top = fullBox.Y + halfHeight;
            int width = fullBox.Width - WallHitboxSideTrim * 2;
            int height = fullBox.Height - halfHeight;

            return new Rectangle(left, top, width, height);
        }
    }

    public Vector2 Position
    {
        get => position;
        set => position = value;
    }

    public void CancelMovement()
    {
        movement = Vector2.Zero;
    }

    private SpriteDirection finalDirection;
    public SpriteDirection FacingDirection => finalDirection;
    private Boomerang activeBoomerang;
    private Arrow activeArrow;
    private SwordBeam activeSwordBeam;
    private Flame activeFlame;
    private Bomb bomb;
    private IItem heldItem;
    private readonly Color spriteTint;
    private readonly bool useAlternateSpriteSheet;

    public Player() : this(Color.White, null)
    {
    }

    public Player(Color spriteTint, PlayerInventory inventory = null, bool useAlternateSpriteSheet = false)
    {
        this.spriteTint = spriteTint;
        this.useAlternateSpriteSheet = useAlternateSpriteSheet;
        Inventory = inventory ?? new PlayerInventory();
    }

    public void MoveRight()
    {
        if (IsUsingItem || IsSwingingSword || IsDead)
        {
            return;
        }

        if (!IsWalking && !IsDamaged)
        {
            ChangeState(new WalkingLinkState(this));
        }

        finalDirection = SpriteDirection.Right;
        movement = new Vector2(4f, 0f);
        sprite.SetDirection(finalDirection);
    }

    public void MoveLeft()
    {
        if (IsUsingItem || IsSwingingSword || IsDead)
        {
            return;
        }

        if (!IsWalking && !IsDamaged)
        {
            ChangeState(new WalkingLinkState(this));
        }

        finalDirection = SpriteDirection.Left;
        movement = new Vector2(-4f, 0f);
        sprite.SetDirection(finalDirection);
    }

    public void MoveUp()
    {
        if (IsUsingItem || IsSwingingSword || IsDead)
        {
            return;
        }

        if (!IsWalking && !IsDamaged)
        {
            ChangeState(new WalkingLinkState(this));
        }

        finalDirection = SpriteDirection.Up;
        movement = new Vector2(0f, -4f);
        sprite.SetDirection(finalDirection);
    }

    public void MoveDown()
    {
        if (IsUsingItem || IsSwingingSword || IsDead)
        {
            return;
        }
        
        if (!IsWalking && !IsDamaged)
        {
            ChangeState(new WalkingLinkState(this));
        }

        finalDirection = SpriteDirection.Down;
        movement = new Vector2(0f, 4f);
        sprite.SetDirection(finalDirection);
    }

    public void UseEquippedItem()
    {
        if (IsUsingItem || IsSwingingSword || IsDamaged || IsDead)
        {
            return;
        }

        switch (Inventory.EquippedItem)
        {
            case EquippableItem.Boomerang:
                if (!Inventory.HasBoomerang || (activeBoomerang != null && activeBoomerang.IsActive))
                {
                    return;
                }

                BoomerangThrow();
                sprite.PlayAction(LinkSpriteAction.UseItem);
                ChangeState(new UsingItemLinkState(this));
                break;

            case EquippableItem.Bow:
                if ((activeArrow != null && activeArrow.IsActive) || !Inventory.TryUseArrow())
                {
                    return;
                }

                FireArrow();
                sprite.PlayAction(LinkSpriteAction.UseItem);
                ChangeState(new UsingItemLinkState(this));
                break;

            case EquippableItem.Bomb:
                if (!Inventory.TryUseBomb())
                {
                    return;
                }

                PlaceBomb();
                ChangeState(new UsingItemLinkState(this));
                break;

            case EquippableItem.BlueCandle:
                // Only one flame can be burning at a time
                if (!Inventory.HasBlueCandle || (activeFlame != null && activeFlame.IsActive))
                {
                    return;
                }

                UseBlueCandle();
                sprite.PlayAction(LinkSpriteAction.UseItem);
                ChangeState(new UsingItemLinkState(this));
                break;

            case EquippableItem.BluePotion:
                if (Health >= MaxHealth || !Inventory.TryUseBluePotion())
                {
                    return;
                }

                Health = MaxHealth;
                SoundManager.Instance.Play(Sfx.GetHeart);
                break;

            case EquippableItem.None:
            default:
                return;
        }
    }

    public void PickUpItem(IItem item)
    {
        heldItem = item;
        ChangeState(new PickingUpItemLinkState(this));
        sprite.PlayAction(LinkSpriteAction.PickUpItem);
    }

    public void DropHeldItem()
    {
        heldItem = null;
    }

    // Matches the original Zelda
    private const float BoomerangSpeed = 4 * 4;
    private const int BoomerangStepsOut = 128 / 4;

    public void BoomerangThrow()
    {
        Vector2 velocity = DirectionHelper.ToVector(finalDirection) * BoomerangSpeed;

        Vector2 throwPosition = new Vector2(position.X + 13, position.Y + 16);
        activeBoomerang = new Boomerang(throwPosition, velocity, BoomerangStepsOut, isHostile: false,
                                        returnTarget: () => position + sprite.Size / 2);
        ProjectileSpawned?.Invoke(activeBoomerang);
        SoundManager.Instance.Play(Sfx.BoomerangThrow);
    }


    private const float ArrowSpeed = 4 * 4;

    public void FireArrow()
    {
        Vector2 velocity = DirectionHelper.ToVector(finalDirection) * ArrowSpeed;

        Vector2 linkCenter = position + sprite.Size / 2;
        activeArrow = new Arrow(linkCenter, velocity);
        ProjectileSpawned?.Invoke(activeArrow);
    }

    public void UseBlueCandle()
    {
        Vector2 linkCenter = position + sprite.Size / 2;
        Vector2 flameStart = linkCenter + DirectionHelper.ToVector(finalDirection) * sprite.Size;
        activeFlame = new Flame(flameStart, finalDirection);
        ProjectileSpawned?.Invoke(activeFlame);
    }

    public void PlaceBomb()
    {
        Vector2 linkCenter = position + sprite.Size / 2;
        bomb = new Bomb(linkCenter);

        if (bomb is IProjectile projectile)
        {
            ProjectileSpawned?.Invoke(projectile);
        }
    }

    public void SwingSword()
    {
        if (IsUsingItem || IsSwingingSword || IsDamaged || IsDead)
        {
            return;
        }
        
        ChangeState(new AttackingLinkState(this));
        sprite.PlayAction(LinkSpriteAction.SwingSword);
        SoundManager.Instance.Play(Sfx.SwordSlash);

        // Spawn the sword's hitbox so it can damage enemies during the swing
        bool beamAlreadyFlying = activeSwordBeam != null && activeSwordBeam.IsActive;
        Sword sword = new Sword(this, position, sprite.Size, finalDirection, beamAlreadyFlying);
        ProjectileSpawned?.Invoke(sword);

        if (sword.Beam != null)
        {
            activeSwordBeam = sword.Beam;
            ProjectileSpawned?.Invoke(activeSwordBeam);
            SoundManager.Instance.Play(Sfx.SwordShoot);
        }
    }

    public void ClearProjectiles()
    {
        activeBoomerang = null;
        activeArrow = null;
        activeSwordBeam = null;
        activeFlame = null;
        bomb = null;
    }

    public void OnCollideWithEnemy(ICollidable target, CollisionSide side)
    {
        if (IsDamaged || IsDead)
        {
            return;
        }

        TakeDamage();
    }

    public void OnHitByProjectile(IProjectile projectile)
    {
        // While flashing after a hit, Link can't be hurt, so projectiles pass through him
        if (IsDamaged || IsDead)
        {
            return;
        }

        projectile.OnHitPlayer();

        if (projectile.CanBeBlockedByShield && IsShieldFacing(projectile))
        {
            SoundManager.Instance.Play(Sfx.ShieldDeflect);
            return;
        }

        TakeDamage();
    }

    // Shield only blocks when Link is facing the attack
    private bool IsShieldFacing(IProjectile projectile)
    {
        if (IsSwingingSword || IsUsingItem)
        {
            return false;
        }

        Vector2 linkCenter = BoundingBox.Center.ToVector2();
        Vector2 projectileCenter = projectile.BoundingBox.Center.ToVector2();

        // Which side of Link the projectile is on
        Vector2 towardProjectile = projectileCenter - linkCenter;
        SpriteDirection sideOfLink = DirectionHelper.FromVector(towardProjectile);

        return sideOfLink == finalDirection;
    }

    private void TakeDamage()
    {
        Health--;
        if (Health <= 0)
        {
            ChangeState(new DeadLinkState(this));
            sprite.PlayAction(LinkSpriteAction.Death);
            SoundManager.Instance.Play(Sfx.Hurt);
            return;
        }

        ChangeState(new DamagedLinkState(this));
        sprite.PlayAction(LinkSpriteAction.Damaged);
        SoundManager.Instance.Play(Sfx.Hurt);
    }

    public void UpdateSprite(GameTime gameTime)
    {
        sprite.Update(gameTime);
    }

    public void ResetSprite()
    {
        sprite.Reset();
    }

    public void LoadContent()
    {
        position = new Vector2(Game1.GameWidth, Game1.GameHeight) * 0.5f;
        sprite = LinkSpriteFactory.Instance.CreateLinkSprite(spriteTint, useAlternateSpriteSheet);
        stateMachine = new LinkStateMachine(this);
        IsIdle = true;
    }

    public void Update(GameTime gameTime)
    {
        stateMachine.Update(gameTime);

        Vector2 nextPosition = position + movement;
        
        int windowWidth = Game1.GameWidth;
        int windowHeight = Game1.GameHeight;

        nextPosition.X = MathHelper.Clamp(nextPosition.X, 0, windowWidth - sprite.Size.X);
        nextPosition.Y = MathHelper.Clamp(nextPosition.Y, 0, windowHeight - sprite.Size.Y);

        position = nextPosition;

        if (movement == Vector2.Zero && IsWalking)
        {
            ChangeState(new IdleLinkState(this));
        }

        movement = Vector2.Zero;
    }

    public void Draw(GameTime gameTime)
    {
        sprite.Draw(gameTime, position);

        if (heldItem != null)
        {
            //Positions item over his head
            float itemX = position.X + (sprite.Size.X - heldItem.Size.X) / 2;
            float itemY = position.Y - heldItem.Size.Y;

            heldItem.Position = new Vector2(itemX, itemY);
            heldItem.Draw(gameTime);
        }

    }

    public void ChangeState(IState state)
    {
        stateMachine.ChangeState(state);
    }

    public void Reset()
    {
        Health = MaxHealth;
        IsDead = false;
        IsDamaged = false;
        IsWalking = false;
        IsUsingItem = false;
        IsSwingingSword = false;
        IsIdle = true;
        heldItem = null;
        ClearProjectiles();
        movement = Vector2.Zero;
        finalDirection = SpriteDirection.Down;
        MaxHealth = 6;

        sprite.SetDirection(finalDirection);
        sprite.Reset();
        Inventory.Reset();
        ChangeState(new IdleLinkState(this));
    }
}