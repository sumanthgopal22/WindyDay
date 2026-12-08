using Microsoft.Xna.Framework;

namespace ZeldaGame.GameScripts.Tilemapping
{
    public enum DoorDirection
    {
        Up,
        Down,
        Left,
        Right
    }

    public sealed record EnemySpawn(string Type, Vector2 Position);

    public sealed record ItemSpawn(string Type, Vector2 Position);

    public sealed record RoomDoor(
        DoorDirection Direction,
        string Destination,
        Rectangle TriggerBounds,
        Vector2 ArrivalPosition
    );

    public sealed record TrapDoor(
        int[] TileIds,
        string Destination,
        Vector2 ArrivalPosition
    );
}