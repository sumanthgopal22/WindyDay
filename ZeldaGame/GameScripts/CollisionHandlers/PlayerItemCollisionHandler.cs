namespace ZeldaGame;

public static class PlayerItemCollisionHandler
{
    public static bool Handle(IPlayer player, IItem item)
    {
        // Concrete items apply their effects
        switch (item)
        {
            case RupeeItem:
                player.Rupees++;
                break;
            case HeartItem:
                player.Health += 2;
                break;
            case NormalKeyItem:
                player.Keys++;
                break;
            case BombItem:
                player.Bombs++;
                break;
            case MapItem:
                player.CollectedMap = true;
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
