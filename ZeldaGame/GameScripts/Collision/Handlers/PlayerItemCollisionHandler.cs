using System;
using ZeldaGame.GameScripts.Audio;
using ZeldaGame.GameScripts.Interfaces;
using ZeldaGame.GameScripts.Items;
using ZeldaGame.GameScripts.Screens;

namespace ZeldaGame.GameScripts.Collision.Handlers;

public static class PlayerItemCollisionHandler
{
    public static bool Handle(IPlayer player, IItem item)
    {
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
                player.MaxHealth += 2;
                player.Health = player.MaxHealth;
                break;
            case PirateTokenItem:
                player.MaxHealth += 100;
                player.Health = player.MaxHealth;
                break;
        }

        GameplayScreen.NotifyItemCollected(GetItemTypeKey(item));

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

        item.IsActive = false;
        return item is TriforceShardItem;
    }

    private static bool IsSpecialItem(IItem item)
    {
        return item is BowItem
            || item is WoodenBoomerangItem
            || item is HeartContainerItem
            || item is TriforceShardItem
            || item is BlueCandleItem
            || item is PirateTokenItem;
    }

    private static string GetItemTypeKey(IItem item) => item switch
    {
        BlueCandleItem => "bluecandle",
        BluePotionItem => "bluepotion",
        BombItem => "bomb",
        BowItem => "bow",
        ClockItem => "clock",
        CompassItem => "compass",
        FairyItem => "fairy",
        HeartContainerItem => "heartcontainer",
        HeartItem => "heart",
        MapItem => "map",
        NormalKeyItem => "key",
        RupeeItem => "rupee",
        TriforceShardItem => "triforce",
        WoodenArrowItem => "woodenarrow",
        WoodenBoomerangItem => "woodenboomerang",
        PirateTokenItem => "piratetoken",
        _ => null
    };
}