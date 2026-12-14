using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Content;
using Microsoft.Xna.Framework.Graphics;
using ZeldaGame.GameScripts.Sprites;

namespace ZeldaGame.GameScripts.Tilemapping
{
    public class Tilemap
    {
        private readonly Tileset _tileset;
        private readonly int[] _tiles;
        private readonly TileBlock[] _blocks;

        public TileBlock[] Blocks => _blocks;
        public List<EnemySpawn> EnemySpawns { get; } = new();
        public List<ItemSpawn> ItemSpawns { get; } = new();
        public List<RoomDoor> Doors { get; } = new();
        public List<TrapDoor> TrapDoors { get; } = new();
        public bool HasEnemyConfiguration { get; internal set; }
        public bool HasItemConfiguration { get; internal set; }

        public int Rows { get; }
        public int Columns { get; }
        public int Count { get; }
        public Vector2 Scale { get; set; }
        public float TileWidth => _tileset.TileWidth * Scale.X;
        public float TileHeight => _tileset.TileHeight * Scale.Y;

        public Tilemap(Tileset tileset, int cols, int rows)
        {
            _tileset = tileset;
            Rows = rows;
            Columns = cols;
            Count = Columns * Rows;
            Scale = Vector2.One;
            _tiles = new int[Count];
            _blocks = new TileBlock[Count];
        }

        public static Tilemap FromFile(ContentManager content, string filename, Vector2 scale)
            => TilemapLoader.LoadFromFile(content, filename, scale);

        public void SetTile(int index, int tilesetID) => _tiles[index] = tilesetID;

        public void SetTile(int col, int row, int tilesetID) => SetTile(row * Columns + col, tilesetID);

        public NonAnimatedSprite GetTile(int index) => _tileset.GetTile(_tiles[index]);

        public NonAnimatedSprite GetTile(int col, int row) => GetTile(row * Columns + col);

        public int GetTileId(int index) => _tiles[index];

        public int GetTileId(int col, int row) => GetTileId(row * Columns + col);

        public TileBlock GetBlock(int index) => _blocks[index];

        public TileBlock GetBlock(int col, int row) => _blocks[row * Columns + col];

        internal void SetBlock(int index, TileBlock block) => _blocks[index] = block;

        public void Draw(SpriteBatch spriteBatch)
        {
            for (int i = 0; i < Count; i++)
            {
                NonAnimatedSprite tile = _tileset.GetTile(_tiles[i]);
                int x = i % Columns;
                int y = i / Columns;
                Vector2 pos = new Vector2(x * TileWidth, y * TileHeight);
                tile.Draw(spriteBatch, pos, Color.White, Scale);
            }
        }
    }
}