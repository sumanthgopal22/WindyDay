using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Xml;
using System.Xml.Linq;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Content;
using Microsoft.Xna.Framework.Graphics;
using ZeldaGame.GameScripts.Sprites;

namespace ZeldaGame.GameScripts.Tilemapping
{
    public static class TilemapLoader
    {
        private static readonly HashSet<int> PassableTileIds = new()
        {
            1216, 1217, 1248, 1249, 1226, 1227, 1258, 1259,
            1224, 1225, 1256, 1257,
            1234, 1235, 1266, 1267,
            1230, 1231, 1262, 1263   // trap tiles are walkable
        };

        public static Tilemap LoadFromFile(ContentManager content, string filename, Vector2 scale)
        {
            string filePath = Path.Combine(content.RootDirectory, filename);

            using Stream stream = TitleContainer.OpenStream(filePath);
            using XmlReader reader = XmlReader.Create(stream);
            XDocument doc = XDocument.Load(reader);
            XElement root = doc.Root ?? throw new InvalidDataException("Tilemap XML is missing a root element.");

            Tileset tileset = ParseTileset(content, root);
            XElement tilesElement = root.Element("Tiles")
                ?? throw new InvalidDataException("Tilemap XML is missing a <Tiles> element.");

            string[] rows = tilesElement.Value.Trim().Split('\n', StringSplitOptions.RemoveEmptyEntries);
            if (rows.Length == 0)
                throw new InvalidDataException("Tilemap <Tiles> section is empty.");

            int columnCount = rows[0].Split(' ', StringSplitOptions.RemoveEmptyEntries).Length;
            var tilemap = new Tilemap(tileset, columnCount, rows.Length) { Scale = scale };

            XElement? enemiesElement = root.Element("Enemies");
            tilemap.HasEnemyConfiguration = enemiesElement is not null;
            tilemap.EnemySpawns.AddRange(ParseSpawns(enemiesElement, "Enemy", (type, pos) => new EnemySpawn(type, pos)));

            XElement? itemsElement = root.Element("Items");
            tilemap.HasItemConfiguration = itemsElement is not null;
            tilemap.ItemSpawns.AddRange(ParseSpawns(itemsElement, "Item", (type, pos) => new ItemSpawn(type, pos)));

            tilemap.Doors.AddRange(ParseDoors(root.Element("Doors")));
            tilemap.TrapDoors.AddRange(ParseTrapDoors(root.Element("TrapDoors")));
            PopulateTilesAndBlocks(tilemap, rows, columnCount);

            return tilemap;
        }

        private static Tileset ParseTileset(ContentManager content, XElement root)
        {
            XElement tilesetElement = root.Element("Tileset")
                ?? throw new InvalidDataException("Missing <Tileset> element.");

            string regionAttribute = (string?)tilesetElement.Attribute("region")
                ?? throw new InvalidDataException("Missing 'region' attribute on <Tileset>.");
            string[] split = regionAttribute.Split(' ', StringSplitOptions.RemoveEmptyEntries);
            if (split.Length != 4)
                throw new InvalidDataException("Tileset 'region' must have 4 integer values.");

            int x = int.Parse(split[0], CultureInfo.InvariantCulture);
            int y = int.Parse(split[1], CultureInfo.InvariantCulture);
            int width = int.Parse(split[2], CultureInfo.InvariantCulture);
            int height = int.Parse(split[3], CultureInfo.InvariantCulture);

            int tileWidth = ParseInt(tilesetElement, "tileWidth");
            int tileHeight = ParseInt(tilesetElement, "tileHeight");
            string contentPath = tilesetElement.Value.Trim();

            Texture2D texture = content.Load<Texture2D>(contentPath);
            var sprite = new NonAnimatedSprite(texture, x, y, width, height);
            return new Tileset(sprite, tileWidth, tileHeight);
        }

        private static List<TSpawn> ParseSpawns<TSpawn>(
            XElement? parent,
            string elementName,
            Func<string, Vector2, TSpawn> factory)
        {
            var result = new List<TSpawn>();
            if (parent is null)
                return result;

            foreach (XElement element in parent.Elements(elementName))
            {
                string type = (string?)element.Attribute("type")
                    ?? throw new InvalidDataException($"{elementName} entries must have a 'type' attribute.");
                float x = ParseFloat(element, "x");
                float y = ParseFloat(element, "y");
                result.Add(factory(type, new Vector2(x, y)));
            }

            return result;
        }

        private static List<RoomDoor> ParseDoors(XElement? doorsElement)
        {
            var doors = new List<RoomDoor>();
            if (doorsElement is null)
                return doors;

            foreach (XElement doorElement in doorsElement.Elements("Door"))
            {
                string directionText = (string?)doorElement.Attribute("direction")
                    ?? throw new InvalidDataException("Door entries must have a direction.");
                if (!Enum.TryParse(directionText, ignoreCase: true, out DoorDirection direction)
                    || !Enum.IsDefined(typeof(DoorDirection), direction))
                {
                    throw new InvalidDataException($"Unknown door direction '{directionText}'.");
                }

                string destination = (string?)doorElement.Attribute("destination")
                    ?? throw new InvalidDataException("Door entries must have a destination.");
                int triggerX = ParseInt(doorElement, "triggerX");
                int triggerY = ParseInt(doorElement, "triggerY");
                int triggerWidth = ParseInt(doorElement, "triggerWidth");
                int triggerHeight = ParseInt(doorElement, "triggerHeight");
                if (triggerWidth <= 0 || triggerHeight <= 0)
                    throw new InvalidDataException("Door trigger dimensions must be positive.");

                float arrivalX = ParseFloat(doorElement, "arrivalX");
                float arrivalY = ParseFloat(doorElement, "arrivalY");

                doors.Add(new RoomDoor(
                    direction,
                    destination,
                    new Rectangle(triggerX, triggerY, triggerWidth, triggerHeight),
                    new Vector2(arrivalX, arrivalY)
                ));
            }

            return doors;
        }

        private static List<TrapDoor> ParseTrapDoors(XElement? trapDoorsElement)
        {
            var traps = new List<TrapDoor>();
            if (trapDoorsElement is null)
                return traps;

            foreach (XElement trapElement in trapDoorsElement.Elements("TrapDoor"))
            {
                string tileIdsText = (string?)trapElement.Attribute("tileIds")
                    ?? throw new InvalidDataException("TrapDoor entries must have a 'tileIds' attribute.");

                int[] tileIds = tileIdsText
                    .Split(' ', StringSplitOptions.RemoveEmptyEntries)
                    .Select(s => int.Parse(s, CultureInfo.InvariantCulture))
                    .ToArray();

                if (tileIds.Length == 0)
                    throw new InvalidDataException("TrapDoor 'tileIds' must contain at least one tile ID.");

                string destination = (string?)trapElement.Attribute("destination")
                    ?? throw new InvalidDataException("TrapDoor entries must have a 'destination'.");

                float arrivalX = ParseFloat(trapElement, "arrivalX");
                float arrivalY = ParseFloat(trapElement, "arrivalY");

                traps.Add(new TrapDoor(tileIds, destination, new Vector2(arrivalX, arrivalY)));
            }

            return traps;
        }

        private static void PopulateTilesAndBlocks(Tilemap tilemap, string[] rows, int columnCount)
        {
            for (int row = 0; row < rows.Length; row++)
            {
                string[] columns = rows[row].Trim().Split(' ', StringSplitOptions.RemoveEmptyEntries);
                if (columns.Length != columnCount)
                    throw new InvalidDataException($"Row {row} has {columns.Length} columns; expected {columnCount}.");

                for (int column = 0; column < columnCount; column++)
                {
                    int tilesetIndex = int.Parse(columns[column], CultureInfo.InvariantCulture);
                    tilemap.SetTile(column, row, tilesetIndex);

                    Vector2 pos = new Vector2(column * tilemap.TileWidth, row * tilemap.TileHeight);
                    bool collidable = !PassableTileIds.Contains(tilesetIndex);
                    var block = new TileBlock(pos, (int)tilemap.TileWidth, (int)tilemap.TileHeight, tilesetIndex, collidable);

                    tilemap.SetBlock(row * columnCount + column, block);
                }
            }
        }

        private static int ParseInt(XElement element, string attributeName)
        {
            string value = (string?)element.Attribute(attributeName)
                ?? throw new InvalidDataException($"Missing '{attributeName}' attribute on {element.Name}.");
            return int.Parse(value, CultureInfo.InvariantCulture);
        }

        private static float ParseFloat(XElement element, string attributeName)
        {
            string value = (string?)element.Attribute(attributeName)
                ?? throw new InvalidDataException($"Missing '{attributeName}' attribute on {element.Name}.");
            return float.Parse(value, CultureInfo.InvariantCulture);
        }
    }
}