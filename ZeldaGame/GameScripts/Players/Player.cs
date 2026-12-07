using System;
using Microsoft.Xna.Framework;
using MonoGameLibrary;
using ZeldaGame.GameScripts.Interfaces;
using ZeldaGame.GameScripts.Sprites;
using ZeldaGame.GameScripts.StateMachine;
using ZeldaGame.GameScripts.StateMachine.LinkStates;

namespace ZeldaGame;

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
    public int MaxHealth { get; } = 6;
    public int Health { get; set; } = 6;
    public PlayerInventory Inventory { get; } = new();
    public bool IsDeathAnimationComplete => 
        stateMachine.CurrentState is DeadLinkState deadState && deadState.IsDeathSequenceComplete;

    public Rectangle BoundingBox => sprite != null 
    ? new Rectangle((int)position.X, (int)position.Y, (int)sprite.Size.X, (int)sprite.Size.Y)
    : Rectangle.Empty;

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
    private Boomerang activeBoomerang;
    private Arrow activeArrow;
    private Bomb bomb;
    private IItem heldItem;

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

    public void UseItem(ProjectileType projectileType)
    {
        if (IsUsingItem || IsSwingingSword || (activeBoomerang != null && activeBoomerang.IsActive) || (activeArrow != null && activeArrow.IsActive) || IsDamaged || IsDead)
        {
            return;
        }
        switch (projectileType)
        {
            case ProjectileType.Boomerang:
                BoomerangThrow();
                sprite.PlayAction(LinkSpriteAction.UseItem);
                break;
            case ProjectileType.Arrow:
                FireArrow();
                sprite.PlayAction(LinkSpriteAction.UseItem);
                break;
            case ProjectileType.Bomb:
                if (Bombs >= 1)
                {
                    PlaceBomb();
                    Bombs--;
                }
                break;
        }

        ChangeState(new UsingItemLinkState(this));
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
                if (!Inventory.HasBlueCandle)
                {
                    return;
                }

                // Spawn flame projectile here once implemented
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
        Vector2 velocity = finalDirection switch
        {
            SpriteDirection.Right => new Vector2(BoomerangSpeed, 0),
            SpriteDirection.Down  => new Vector2(0, BoomerangSpeed),
            SpriteDirection.Left  => new Vector2(-BoomerangSpeed, 0),
            _                     => new Vector2(0, -BoomerangSpeed)
        };

        Vector2 throwPosition = new Vector2(position.X + 13, position.Y + 16);
        activeBoomerang = new Boomerang(throwPosition, velocity, BoomerangStepsOut, isHostile: false);
        ProjectileSpawned?.Invoke(activeBoomerang);
        SoundManager.Instance.Play(Sfx.BoomerangThrow);
    }

    private const float ArrowSpeed = 4 * 4;

    public void FireArrow()
    {
        Vector2 velocity = finalDirection switch
        {
            SpriteDirection.Right => new Vector2(ArrowSpeed, 0),
            SpriteDirection.Down  => new Vector2(0, ArrowSpeed),
            SpriteDirection.Left  => new Vector2(-ArrowSpeed, 0),
            _                     => new Vector2(0, -ArrowSpeed)
        };

        Vector2 linkCenter = position + sprite.Size / 2;
        activeArrow = new Arrow(linkCenter, velocity);
        ProjectileSpawned?.Invoke(activeArrow);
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
    }

    public void OnCollideWithEnemy(ICollidable target, CollisionSide side)
    {
        if (IsDamaged || IsDead)
        {
            return;
        }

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
        sprite = LinkSpriteFactory.Instance.CreateLinkSprite();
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
        activeBoomerang = null;
        activeArrow = null;
        bomb = null;
        Rupees = 0;
        Keys = 0;
        Bombs = 0;
        movement = Vector2.Zero;
        finalDirection = SpriteDirection.Down;

        sprite.SetDirection(finalDirection);
        sprite.Reset();
        Inventory.Reset();
        ChangeState(new IdleLinkState(this));
    }
}