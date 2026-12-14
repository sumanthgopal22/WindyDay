using Microsoft.Xna.Framework;
using ZeldaGame.GameScripts.Interfaces;

namespace ZeldaGame.GameScripts.Collision;

public static class CollisionDetector
{
    public static bool CheckCollision(ICollidable first, ICollidable second, out CollisionSide side, out Rectangle overlap)
    {
        return CheckCollision(first.BoundingBox, second.BoundingBox, out side, out overlap);
    }

    // Same check, but with rectangles directly (e.g. Link's smaller wall hitbox)
    public static bool CheckCollision(Rectangle firstBox, Rectangle secondBox, out CollisionSide side, out Rectangle overlap)
    {
        overlap = Rectangle.Intersect(firstBox, secondBox);
        if (overlap.IsEmpty)
        {
            side = CollisionSide.None;
            return false;
        }

        // Horizontal contact takes precedence when overlap width is narrower than overlap height
        if (overlap.Width < overlap.Height)
        {
            if (firstBox.Center.X < secondBox.Center.X)
            {
                side = CollisionSide.Right;
            }
            else
            {
                side = CollisionSide.Left;
            }
            
        }
        else
        {
            if (firstBox.Center.Y < secondBox.Center.Y)
            {
                side = CollisionSide.Bottom;
            }
            else
            {
                side = CollisionSide.Top;
            }
        }

        return true;
    }
}