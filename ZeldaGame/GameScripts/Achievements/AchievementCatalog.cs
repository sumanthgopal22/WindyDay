using System.Collections.Generic;
using ZeldaGame.GameScripts.Interfaces;

namespace ZeldaGame.GameScripts.Achievements
{
    public static class AchievementCatalog
    {
        /// IDs that have already been unlocked this run
        public static readonly HashSet<string> Unlocked = new();

        private static readonly Dictionary<string, string> ItemText = new()
        {
            ["bluecandle"] = "Achievement: Blue Candle!",
            ["bluepotion"] = "Achievement: Blue Potion!",
            ["bomb"] = "Achievement: Bomb!",
            ["bow"] = "Achievement: Bow!",
            ["clock"] = "Achievement: Clock!",
            ["compass"] = "Achievement: Compass!",
            ["fairy"] = "Achievement: Fairy!",
            ["heartcontainer"] = "Achievement: Heart Container!",
            ["heart"] = "Achievement: Heart!",
            ["map"] = "Achievement: Map!",
            ["key"] = "Achievement: Key!",
            ["rupee"] = "Achievement: Rupee!",
            ["triforce"] = "Achievement: Triforce Shard!",
            ["triforceshard"] = "Achievement: Triforce Shard!",
            ["arrow"] = "Achievement: Wooden Arrow!",
            ["woodenarrow"] = "Achievement: Wooden Arrow!",
            ["boomerang"] = "Achievement: Wooden Boomerang!",
            ["woodenboomerang"] = "Achievement: Wooden Boomerang!",
            ["piratetoken"] = "Achievement: PIRATE TOKEN ACCESS!",
        };


        public static IAchievement TryCreateForItem(string itemType)
        {
            if (itemType == null) return null;

            string key = itemType.ToLowerInvariant();
            if (!ItemText.TryGetValue(key, out string text)) return null;

            string id = "item." + key;
            if (!Unlocked.Add(id)) return null; // already unlocked

            return new Achievement(id, text);
        }

        public static void Reset()
        {
            Unlocked.Clear();
        }
    }
}