using ZeldaGame.GameScripts.Tilemapping;

namespace ZeldaGame.GameScripts.Level
{
    // A door scroll in progress from one room to the next
    internal sealed class RoomTransition
    {
        public RoomState Source { get; init; }
        public RoomState Destination { get; init; }
        public RoomDoor Door { get; init; }
        public float ElapsedSeconds { get; set; }
    }
}
