using System;
using ZeldaGame.GameScripts.Projectiles;

namespace ZeldaGame.GameScripts.Players;

public enum EquippableItem
{
    None,
    Boomerang,
    Bomb,
    Bow,
    BlueCandle,
    BluePotion
}

public class PlayerInventory
{
    private const int DefaultMaxBombs = 8;
    private const int MaxRupees = 255;

    private static readonly EquippableItem[] EquipOrder =
    {
        EquippableItem.Boomerang,
        EquippableItem.Bomb,
        EquippableItem.Bow,
        EquippableItem.BlueCandle,
        EquippableItem.BluePotion
    };

    public EquippableItem EquippedItem { get; private set; } = EquippableItem.None;

    // Permanent unlocks
    public bool HasBoomerang { get; private set; }
    public bool HasBow { get; private set; }
    public bool HasArrow { get; private set; }
    public bool HasBlueCandle { get; private set; }

    // Consumables & counters
    public int BombCount { get; private set; }
    public int MaxBombs { get; private set; } = DefaultMaxBombs;
    public int PotionCount { get; private set; }
    public int RupeeCount { get; private set; }
    public int KeyCount { get; private set; }
    // Dungeon passives
    public bool HasMap { get; private set; }
    public bool HasCompass { get; private set; }

    public bool CanFireArrow => HasBow && RupeeCount > 0; // add && HasArrow back if we add arrows to the dungeon

    public bool IsItemAvailable(EquippableItem item) => item switch
    {
        EquippableItem.Boomerang => HasBoomerang,
        EquippableItem.Bomb => BombCount > 0,
        EquippableItem.Bow => HasBow,
        EquippableItem.BlueCandle => HasBlueCandle,
        EquippableItem.BluePotion => PotionCount > 0,
        _ => false
    };

    public bool TryEquip(EquippableItem item)
    {
        if (!IsItemAvailable(item))
        {
            return false;
        }

        EquippedItem = item;
        return true;
    }

    // --- Pickups ---

    public void CollectBoomerang()
    {
        HasBoomerang = true;
        AutoEquipIfEmpty(EquippableItem.Boomerang);
    }

    public void AddBombs(int amount = 4)
    {
        if (amount <= 0)
        {
            return;
        }

        BombCount = Math.Min(BombCount + amount, MaxBombs);
        AutoEquipIfEmpty(EquippableItem.Bomb);
    }

    public void CollectBow()
    {
        HasBow = true;
        AutoEquipIfEmpty(EquippableItem.Bow);
    }

    public void CollectArrow()
    {
        HasArrow = true;
        if (IsItemAvailable(EquippableItem.Bow))
        {
            AutoEquipIfEmpty(EquippableItem.Bow);
        }
    }

    public void CollectBlueCandle()
    {
        HasBlueCandle = true;
        AutoEquipIfEmpty(EquippableItem.BlueCandle);
    }

    public void CollectBluePotion(int amount = 1)
    {
        if (amount <= 0)
        {
            return;
        }

        PotionCount += amount;
        AutoEquipIfEmpty(EquippableItem.BluePotion);
    }

    public void AddRupees(int amount = 1)
    {
        if (amount <= 0)
        {
            return;
        }

        RupeeCount = Math.Min(RupeeCount + amount, MaxRupees);
    }

    public void AddKey(int amount = 1)
    {
        if (amount <= 0)
        {
            return;
        }

        KeyCount += amount;
    }

    public void CollectMap() => HasMap = true;

    public void CollectCompass() => HasCompass = true;

    // --- Consumption ---

    public bool TryUseBomb()
    {
        if (BombCount <= 0)
        {
            return false;
        }

        BombCount--;
        if (BombCount == 0 && EquippedItem == EquippableItem.Bomb)
        {
            EquipNextAvailable(EquippableItem.Bomb);
        }

        return true;
    }

    public bool TryUseArrow()
    {
        if (!CanFireArrow)
        {
            return false;
        }

        RupeeCount--;
        return true;
    }

    public bool TryUseBluePotion()
    {
        if (PotionCount <= 0)
        {
            return false;
        }

        PotionCount--;
        if (PotionCount == 0 && EquippedItem == EquippableItem.BluePotion)
        {
            EquipNextAvailable(EquippableItem.BluePotion);
        }

        return true;
    }

    public bool TryUseKey()
    {
        if (KeyCount <= 0)
        {
            return false;
        }

        KeyCount--;
        return true;
    }

    public void Reset()
    {
        EquippedItem = EquippableItem.None;

        HasBoomerang = false;
        HasBow = false;
        HasArrow = false;
        HasBlueCandle = false;

        BombCount = 0;
        MaxBombs = DefaultMaxBombs;
        PotionCount = 0;
        RupeeCount = 0;
        KeyCount = 0;

        HasMap = false;
        HasCompass = false;
    }

    private void AutoEquipIfEmpty(EquippableItem item)
    {
        if (EquippedItem == EquippableItem.None && IsItemAvailable(item))
        {
            EquippedItem = item;
        }
    }

    private void EquipNextAvailable(EquippableItem fromItem)
    {
        int startIndex = Array.IndexOf(EquipOrder, fromItem);
        if (startIndex < 0)
        {
            startIndex = 0;
        }

        for (int offset = 1; offset <= EquipOrder.Length; offset++)
        {
            EquippableItem candidate = EquipOrder[(startIndex + offset) % EquipOrder.Length];
            if (IsItemAvailable(candidate))
            {
                EquippedItem = candidate;
                return;
            }
        }

        EquippedItem = EquippableItem.None;
    }
}