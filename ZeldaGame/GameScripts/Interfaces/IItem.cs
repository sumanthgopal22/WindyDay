using Microsoft.Xna.Framework;

namespace ZeldaGame.GameScripts.Interfaces;

public interface IItem : IGameObject, ICollidable
{
    Vector2 Position { get; set; }
    Vector2 Size { get; }
    bool IsActive { get; set; }
}