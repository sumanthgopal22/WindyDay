using Microsoft.Xna.Framework;
using ZeldaGame.GameScripts.Tilemapping;

namespace ZeldaGame.GameScripts.Interfaces
{
    public interface IScreenGameplay : IScreen
    {
        string LevelFile { get; }
        Tilemap Tilemap { get; }
        Rectangle RoomBounds { get; }
        void Reset();
    }
}