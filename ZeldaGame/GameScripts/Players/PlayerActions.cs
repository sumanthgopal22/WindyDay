using System;
using Microsoft.Xna.Framework;
using ZeldaGame.GameScripts.Audio;
using ZeldaGame.GameScripts.Common;
using ZeldaGame.GameScripts.Interfaces;
using ZeldaGame.GameScripts.Projectiles;
using ZeldaGame.GameScripts.Sprites;
using ZeldaGame.GameScripts.StateMachine.LinkStates;

namespace ZeldaGame.GameScripts.Players;

public class PlayerActions
{
    private const float BoomerangSpeed = 4 * 4;
    private const int BoomerangStepsOut = 128 / 4;
    private const float ArrowSpeed = 4 * 4;

    private readonly Player player;
    private readonly IActionSprite sprite;
    private readonly Action<IProjectile> spawnProjectile;

    private Boomerang activeBoomerang;
    private Arrow activeArrow;
    private Flame activeFlame;
    private Bomb bomb;

    public PlayerActions(Player player, IActionSprite sprite, Action<IProjectile> spawnProjectile)
    {
        this.player = player;
        this.sprite = sprite;
        this.spawnProjectile = spawnProjectile;
    }

    private Vector2 LinkCenter
    {
        get { return player.Position + sprite.Size / 2; }
    }

    public void UseEquippedItem()
    {
        if (player.IsUsingItem || player.IsSwingingSword || player.IsDamaged || player.IsDead)
        {
            return;
        }

        PlayerInventory inventory = player.Inventory;

        switch (inventory.EquippedItem)
        {
            case EquippableItem.Boomerang:
                if (!inventory.HasBoomerang || (activeBoomerang != null && activeBoomerang.IsActive))
                {
                    return;
                }

                BoomerangThrow();
                sprite.PlayAction(LinkSpriteAction.UseItem);
                player.ChangeState(new UsingItemLinkState(player));
                break;

            case EquippableItem.Bow:
                if ((activeArrow != null && activeArrow.IsActive) || !inventory.TryUseArrow())
                {
                    return;
                }

                FireArrow();
                sprite.PlayAction(LinkSpriteAction.UseItem);
                player.ChangeState(new UsingItemLinkState(player));
                break;

            case EquippableItem.Bomb:
                if (!inventory.TryUseBomb())
                {
                    return;
                }

                PlaceBomb();
                player.ChangeState(new UsingItemLinkState(player));
                break;

            case EquippableItem.BlueCandle:
                // Only one flame can be burning at a time
                if (!inventory.HasBlueCandle || (activeFlame != null && activeFlame.IsActive))
                {
                    return;
                }

                UseBlueCandle();
                sprite.PlayAction(LinkSpriteAction.UseItem);
                player.ChangeState(new UsingItemLinkState(player));
                break;

            case EquippableItem.BluePotion:
                if (player.Health >= player.MaxHealth || !inventory.TryUseBluePotion())
                {
                    return;
                }

                player.Health = player.MaxHealth;
                SoundManager.Instance.Play(Sfx.GetHeart);
                break;

            case EquippableItem.None:
            default:
                return;
        }
    }

    public void ClearProjectiles()
    {
        activeBoomerang = null;
        activeArrow = null;
        activeFlame = null;
        bomb = null;
    }

    private void BoomerangThrow()
    {
        Vector2 velocity = DirectionHelper.ToVector(player.FacingDirection) * BoomerangSpeed;

        Vector2 throwPosition = new Vector2(player.Position.X + 13, player.Position.Y + 16);
        activeBoomerang = new Boomerang(throwPosition, velocity, BoomerangStepsOut, isHostile: false,
                                        returnTarget: () => LinkCenter);
        spawnProjectile(activeBoomerang);
        SoundManager.Instance.Play(Sfx.BoomerangThrow);
    }

    private void FireArrow()
    {
        Vector2 velocity = DirectionHelper.ToVector(player.FacingDirection) * ArrowSpeed;

        activeArrow = new Arrow(LinkCenter, velocity);
        spawnProjectile(activeArrow);
    }

    private void UseBlueCandle()
    {
        SpriteDirection facing = player.FacingDirection;
        Vector2 flameStart = LinkCenter + DirectionHelper.ToVector(facing) * sprite.Size;
        activeFlame = new Flame(flameStart, facing);
        spawnProjectile(activeFlame);
    }

    private void PlaceBomb()
    {
        bomb = new Bomb(LinkCenter);

        if (bomb is IProjectile projectile)
        {
            spawnProjectile(projectile);
        }
    }
}
