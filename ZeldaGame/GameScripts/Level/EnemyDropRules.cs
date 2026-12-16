using System;
using Microsoft.Xna.Framework;
using ZeldaGame.GameScripts.Enemies;
using ZeldaGame.GameScripts.Interfaces;
using ZeldaGame.GameScripts.Items;
using ZeldaGame.GameScripts.Sprites;

namespace ZeldaGame.GameScripts.Level
{
    // Decides what item an enemy leaves behind when it dies
    internal static class EnemyDropRules
    {
        private const int DropChancePercent = 30;
        private const int HeartChancePercent = 50;
        private static readonly Random random = new();

        public static IItem CreateDrop(IEnemy enemy)
        {
            Vector2 enemyCenter = enemy.BoundingBox.Center.ToVector2();

            if (enemy is AquamentusEnemy)
            {
                ISprite heartContainerSprite = ItemSpriteFactory.Instance.CreateHeartContainerSprite();
                IItem heartContainer = new HeartContainerItem(heartContainerSprite, enemyCenter);
                CenterItemOn(heartContainer, enemyCenter);
                return heartContainer;
            }

            if (enemy is DodongoEnemy)
            {
                ISprite pirateTokenSprite = ItemSpriteFactory.Instance.CreatePirateToken();
                IItem pirateToken = new PirateTokenItem(pirateTokenSprite, enemyCenter);
                CenterItemOn(pirateToken, enemyCenter);
                return pirateToken;
            }

            if (enemy is KeeseEnemy || enemy is GelEnemy || enemy is ZolEnemy)
            {
                return null;
            } 

            int dropRoll = random.Next(100);
            bool dropsSomething = dropRoll < DropChancePercent;
            if (!dropsSomething)
            {
                return null;
            }

            IItem drop;
            int itemRoll = random.Next(100);
            bool dropsHeart = itemRoll < HeartChancePercent;
            if (dropsHeart)
            {
                ISprite heartSprite = ItemSpriteFactory.Instance.CreateHeartSprite();
                drop = new HeartItem(heartSprite, enemyCenter);
            }
            else
            {
                ISprite rupeeSprite = ItemSpriteFactory.Instance.CreateRupeeSprite();
                drop = new RupeeItem(rupeeSprite, enemyCenter);
            }

            CenterItemOn(drop, enemyCenter);
            return drop;
        }

        private static void CenterItemOn(IItem item, Vector2 center)
        {
            Vector2 halfSize = item.Size / 2f;
            item.Position = center - halfSize;
        }
    }
}
