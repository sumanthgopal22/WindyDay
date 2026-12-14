using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;

namespace ZeldaGame.GameScripts.Level;

public static class DungeonMinimapLayout
{
    private static readonly Dictionary<string, Point> RoomGridPositions = new(StringComparer.OrdinalIgnoreCase)
    {
        // Room positions based on the XML file's <Doors> destinations
        ["levels/d01r03.xml"] = new Point(2, 5),
        ["levels/d01r04.xml"] = new Point(1, 5), 
        ["levels/d01r05.xml"] = new Point(3, 5),
        ["levels/d01r06.xml"] = new Point(2, 4),
        ["levels/d01r07.xml"] = new Point(2, 3),
        ["levels/d01r08.xml"] = new Point(3, 3),
        ["levels/d01r09.xml"] = new Point(1, 3),
        ["levels/d01r11.xml"] = new Point(1, 2),
        ["levels/d01r12.xml"] = new Point(2, 2),
        ["levels/d01r13.xml"] = new Point(2, 1),
        ["levels/d01r14.xml"] = new Point(2, 0),
        ["levels/d01r15.xml"] = new Point(1, 0),
        ["levels/d01r17.xml"] = new Point(3, 2),
        ["levels/d01r18.xml"] = new Point(4, 2),
        ["levels/d01r19.xml"] = new Point(4, 1),
        ["levels/d01r20.xml"] = new Point(5, 1),
    };

    public static bool TryGetRoomGridPosition(string levelFile, out Point gridPosition)
    {
        if (string.IsNullOrWhiteSpace(levelFile))
        {
            gridPosition = Point.Zero;
            return false;
        }

        return RoomGridPositions.TryGetValue(levelFile, out gridPosition);
    }
}