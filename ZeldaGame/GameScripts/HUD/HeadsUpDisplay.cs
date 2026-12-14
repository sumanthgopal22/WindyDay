using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Content;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input; 
using MonoGameLibrary;
using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using ZeldaGame.GameScripts.Sprites;

namespace ZeldaGame.GameScripts.HUD
{
    public class HeadsUpDisplay
    {
        private readonly HUDSprites HUDsprt;

        public HeadsUpDisplay(Game1 game)
        {
            HUDsprt = new HUDSprites(game);
        }
        public void LoadContent(GraphicsDevice graphicsDevice)
        {
            HUDsprt.LoadContent(graphicsDevice);
        }
        public void Draw(SpriteBatch spriteBatch, string currentRoomFile = null)
        {
            HUDsprt.Draw(spriteBatch, currentRoomFile);
        }
    }
}