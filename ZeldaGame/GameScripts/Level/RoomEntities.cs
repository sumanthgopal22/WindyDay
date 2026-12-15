using System.Collections.Generic;
using Microsoft.Xna.Framework;
using ZeldaGame.GameScripts.Enemies.EnemyEffects;
using ZeldaGame.GameScripts.Interfaces;

namespace ZeldaGame.GameScripts.Level
{
    // Everything that in one room: enemies, items, projectiles and effects
    internal sealed class RoomEntities
    {
        public List<IEnemy> Enemies { get; } = new();
        public List<IItem> Items { get; } = new();
        public List<IProjectile> Projectiles { get; } = new();
        public List<EnemyDeathEffect> DeathEffects { get; } = new();
        public List<EnemySpawnEffect> SpawnEffects { get; } = new();

        // Enemies stay hidden and frozen until their spawn clouds finish
        public bool IsSpawning => SpawnEffects.Count > 0;
        public List<Vector2> SpawnPositions { get; } = new();
    }
}
