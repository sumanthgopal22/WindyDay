using Microsoft.Xna.Framework;

namespace ZeldaGame.GameScripts.Sprites;

public static class DirectionHelper
{
    // Turns a direction into a one-pixel step that way.
    // Multiply the result by a speed to move faster, e.g. ToVector(direction) * 16
    public static Vector2 ToVector(SpriteDirection direction)
    {
        switch (direction)
        {
            case SpriteDirection.Right:
                return new Vector2(1, 0);
            case SpriteDirection.Left:
                return new Vector2(-1, 0);
            case SpriteDirection.Down:
                return new Vector2(0, 1);
            default: // Up
                return new Vector2(0, -1);
        }
    }
}
