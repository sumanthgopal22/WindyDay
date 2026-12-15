using Microsoft.Xna.Framework;
using ZeldaGame.GameScripts.Tilemapping;

namespace ZeldaGame.GameScripts.Level
{
    // One loaded room: its level file, tiles, play area and what's in it
    internal sealed class RoomState
    {
        public string LevelFile { get; init; }
        public Tilemap Tilemap { get; init; }
        public Rectangle Bounds { get; init; }
        public RoomEntities Entities { get; init; }
    }
}
