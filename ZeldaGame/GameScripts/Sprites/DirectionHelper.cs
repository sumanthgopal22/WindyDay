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

    // The opposite of ToVector: which of the 4 directions an arrow mostly points in.
    // For example (10, -2) is mostly sideways to the right, so it returns Right.
    public static SpriteDirection FromVector(Vector2 vector)
    {
        bool mostlySideways = System.Math.Abs(vector.X) >= System.Math.Abs(vector.Y);

        if (mostlySideways)
        {
            if (vector.X >= 0)
            {
                return SpriteDirection.Right;
            }
            return SpriteDirection.Left;
        }

        if (vector.Y >= 0)
        {
            return SpriteDirection.Down;
        }
        return SpriteDirection.Up;
    }
}
