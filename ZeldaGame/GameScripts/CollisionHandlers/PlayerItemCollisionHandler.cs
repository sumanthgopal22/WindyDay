using System;

namespace ZeldaGame;

public static class PlayerItemCollisionHandler
{
    public static bool Handle(IPlayer player, IItem item)
    {
        // Concrete items apply their effects
        switch (item)
        {
            case WoodenBoomerangItem:
                player.Inventory.CollectBoomerang();
                break;
            case BombItem:
                player.Inventory.AddBombs();
                break;
            case BowItem:
                player.Inventory.CollectBow();
                break;
            case WoodenArrowItem:
                player.Inventory.CollectArrow();
                break;
            case BlueCandleItem:
                player.Inventory.CollectBlueCandle();
                break;
            case BluePotionItem:
                player.Inventory.CollectBluePotion();
                break;
            case MapItem:
                player.Inventory.CollectMap();
                break;
            case CompassItem:
                player.Inventory.CollectCompass();
                break;
            case RupeeItem:
                player.Inventory.AddRupees();
                break;
            case NormalKeyItem:
                player.Inventory.AddKey();
                break;
            case HeartItem:
                player.Health = Math.Min(player.Health + 2, player.MaxHealth);
                break;
            case FairyItem:
                player.Health = player.MaxHealth;
                break;
            case HeartContainerItem:
                player.Health = player.MaxHealth;
                break;
        }

        // Special items make Link hold them over his head
        if (IsSpecialItem(item))
        {
            player.PickUpItem(item);
            SoundManager.Instance.Play(Sfx.OverHeadItem);
        }
        else if (item is HeartItem)
        {
            SoundManager.Instance.Play(Sfx.GetHeart);
        }
        else
        {
            SoundManager.Instance.Play(Sfx.GetItem);
        }

        // Mark item collected so the room removes it from its active list
        item.IsActive = false;

        // So the game can end
        return item is TriforceShardItem;
    }

    private static bool IsSpecialItem(IItem item)
    {
        return item is BowItem
            || item is WoodenBoomerangItem
            || item is HeartContainerItem
            || item is TriforceShardItem
            || item is BlueCandleItem;
    }
}