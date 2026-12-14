using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using MonoGameLibrary;
using ZeldaGame.GameScripts.Interfaces;
using ZeldaGame.GameScripts.Level;
using ZeldaGame.GameScripts.Players;
using ZeldaGame.GameScripts.Projectiles;

namespace ZeldaGame.GameScripts.Sprites;

public class HUDSprites
{
    private Texture2D HUDelements;
    private Texture2D background;
    private Texture2D pixel;
    private const int scale = 4;
    private readonly Game1 game;
    private readonly IPlayer player;

    public HUDSprites(Game1 game)
    {
        this.game = game;
        player = game.Player;
    }

    public void LoadContent(GraphicsDevice graphicsDevice)
    {
        Texture2D rawSheet = Core.Content.Load<Texture2D>("spritesheets/HUDandPause");

        // Strip the gray icon background so A/B items render cleanly on black
        Color[] pixels = new Color[rawSheet.Width * rawSheet.Height];
        rawSheet.GetData(pixels);
        Color iconSheetGray = new Color(116, 116, 116);

        for (int i = 0; i < pixels.Length; i++)
        {
            if (pixels[i] == iconSheetGray)
            {
                pixels[i] = Color.Transparent;
            }
        }

        HUDelements = new Texture2D(graphicsDevice, rawSheet.Width, rawSheet.Height);
        HUDelements.SetData(pixels);

        background = new Texture2D(graphicsDevice, 1, 1);
        background.SetData(new[] { Color.Black });

        pixel = new Texture2D(graphicsDevice, 1, 1);
        pixel.SetData(new[] { Color.White });
    }

    private void DrawAt(SpriteBatch spriteBatch, Rectangle source, int destinationX, int destinationY)
    {
        Rectangle destination = new Rectangle(
            destinationX * scale,
            destinationY * scale,
            source.Width * scale,
            source.Height * scale
        );
        spriteBatch.Draw(HUDelements, destination, source, Color.White);
    }

    public void Draw(SpriteBatch spriteBatch, string currentRoomFile = null)
    {
        spriteBatch.Draw(background, new Rectangle(0, 0, Game1.GameWidth, 256), Color.Black);
        DrawAt(spriteBatch, new Rectangle(258, 11, 256, 56), 0, 0);

        // Mask out placeholder areas (minimap, B/A item boxes, hearts)
        spriteBatch.Draw(background, new Rectangle(16 * scale, 8 * scale, 64 * scale, 40 * scale), Color.Black);
        spriteBatch.Draw(background, new Rectangle(128 * scale, 24 * scale, 8 * scale, 16 * scale), Color.Black);
        spriteBatch.Draw(background, new Rectangle(152 * scale, 24 * scale, 8 * scale, 16 * scale), Color.Black);
        spriteBatch.Draw(background, new Rectangle(176 * scale, 32 * scale, 64 * scale, 16 * scale), Color.Black);

        DrawRupeeCount(spriteBatch);
        DrawKeyCount(spriteBatch);
        DrawBombCount(spriteBatch);
        DrawItemB(spriteBatch);
        DrawItemA(spriteBatch);
        DrawHearts(spriteBatch, player, 32);
        if (game.IsTwoPlayerMode)
        {
            DrawHearts(spriteBatch, game.PlayerTwo, 8);
        }
        DrawMap(spriteBatch);
        DrawLinkMarker(spriteBatch, currentRoomFile);
        DrawCompassMarker(spriteBatch);
    }

    private void DrawFont(SpriteBatch spriteBatch, int destinationX, int destinationY, int choice)
    {
        switch (choice)
        {
            case 0:
                DrawAt(spriteBatch, new Rectangle(528, 117, 8, 8), destinationX, destinationY);
                break;
            case 1:
                DrawAt(spriteBatch, new Rectangle(537, 117, 8, 8), destinationX, destinationY);
                break;
            case 2:
                DrawAt(spriteBatch, new Rectangle(546, 117, 8, 8), destinationX, destinationY);
                break;
            case 3:
                DrawAt(spriteBatch, new Rectangle(555, 117, 8, 8), destinationX, destinationY);
                break;
            case 4:
                DrawAt(spriteBatch, new Rectangle(564, 117, 8, 8), destinationX, destinationY);
                break;
            case 5:
                DrawAt(spriteBatch, new Rectangle(573, 117, 8, 8), destinationX, destinationY);
                break;
            case 6:
                DrawAt(spriteBatch, new Rectangle(582, 117, 8, 8), destinationX, destinationY);
                break;
            case 7:
                DrawAt(spriteBatch, new Rectangle(591, 117, 8, 8), destinationX, destinationY);
                break;
            case 8:
                DrawAt(spriteBatch, new Rectangle(600, 117, 8, 8), destinationX, destinationY);
                break;
            case 9:
                DrawAt(spriteBatch, new Rectangle(609, 117, 8, 8), destinationX, destinationY);
                break;
            // A
            case 10:
                DrawAt(spriteBatch, new Rectangle(618, 117, 8, 8), destinationX, destinationY);
                break;
            // Empty Heart
            case 11:
                DrawAt(spriteBatch, new Rectangle(627, 117, 8, 8), destinationX, destinationY);
                break;
            // Half Heart
            case 12:
                DrawAt(spriteBatch, new Rectangle(636, 117, 8, 8), destinationX, destinationY);
                break;
            // Full Heart
            case 13:
                DrawAt(spriteBatch, new Rectangle(645, 117, 8, 8), destinationX, destinationY);
                break;
            // X
            case 14:
                DrawAt(spriteBatch, new Rectangle(519, 117, 8, 8), destinationX, destinationY);
                break;
        }
    }

    private void DrawCounter(SpriteBatch spriteBatch, int destinationY, int value)
    {
        int clamped = Math.Clamp(value, 0, 255);

        if (clamped >= 100)
        {
            DrawFont(spriteBatch, 96, destinationY, clamped / 100);
            DrawFont(spriteBatch, 104, destinationY, (clamped / 10) % 10);
            DrawFont(spriteBatch, 112, destinationY, clamped % 10);
        }
        else
        {
            DrawFont(spriteBatch, 96, destinationY, 14); // X
            DrawFont(spriteBatch, 104, destinationY, clamped / 10);
            DrawFont(spriteBatch, 112, destinationY, clamped % 10);
        }
    }

    private void DrawRupeeCount(SpriteBatch spriteBatch)
    {
        DrawCounter(spriteBatch, 16, player.Inventory.RupeeCount);
    }

    private void DrawKeyCount(SpriteBatch spriteBatch)
    {
        DrawCounter(spriteBatch, 32, player.Inventory.KeyCount);
    }

    private void DrawBombCount(SpriteBatch spriteBatch)
    {
        DrawCounter(spriteBatch, 40, player.Inventory.BombCount);
    }

    private void DrawItemB(SpriteBatch spriteBatch)
    {
        PlayerInventory inventory = player.Inventory;
        if (inventory.EquippedItem == EquippableItem.None || !inventory.IsItemAvailable(inventory.EquippedItem))
        {
            return;
        }

        Rectangle? sourceRect = inventory.EquippedItem switch
        {
            EquippableItem.Boomerang => new Rectangle(584, 137, 8, 16),
            EquippableItem.Bomb => new Rectangle(604, 137, 8, 16),
            EquippableItem.Bow => new Rectangle(633, 137, 8, 16),
            EquippableItem.BlueCandle => new Rectangle(644, 137, 8, 16),
            EquippableItem.BluePotion => new Rectangle(695, 137, 8, 16),
            _ => null
        };

        if (sourceRect.HasValue)
        {
            DrawAt(spriteBatch, sourceRect.Value, 128, 24);
        }
    }

    private void DrawItemA(SpriteBatch spriteBatch)
    {
        // Wooden Sword
        DrawAt(spriteBatch, new Rectangle(555, 137, 8, 16), 152, 24);
    }

    private void DrawHearts(SpriteBatch spriteBatch, IPlayer healthPlayer, int topRowY)
    {
        int totalHearts = (healthPlayer.MaxHealth + 1) / 2;

        for (int i = 0; i < totalHearts; i++)
        {
            int heartHealth = healthPlayer.Health - (i * 2);
            int spriteChoice = heartHealth >= 2 ? 13 : (heartHealth == 1 ? 12 : 11);

            int col = i % 8;
            int row = i / 8;
            int destX = 176 + col * 8;
            int destY = row == 0 ? topRowY + 8 : topRowY;

            DrawFont(spriteBatch, destX, destY, spriteChoice);
        }
    }

    private void DrawMap(SpriteBatch spriteBatch)
    {
        if (player.Inventory.HasMap)
        {
            DrawAt(spriteBatch, new Rectangle(681, 108, 8, 8), 48, 16);
            DrawAt(spriteBatch, new Rectangle(681, 108, 8, 8), 48, 24);
            DrawAt(spriteBatch, new Rectangle(681, 108, 8, 8), 48, 32);
            DrawAt(spriteBatch, new Rectangle(681, 108, 8, 8), 56, 24);
            DrawAt(spriteBatch, new Rectangle(681, 108, 8, 8), 40, 24);
            DrawAt(spriteBatch, new Rectangle(681, 108, 8, 8), 64, 20);
            DrawAt(spriteBatch, new Rectangle(663, 108, 8, 8), 72, 20);
            DrawAt(spriteBatch, new Rectangle(663, 108, 8, 8), 40, 16);
            DrawAt(spriteBatch, new Rectangle(672, 108, 8, 8), 40, 32);
            DrawAt(spriteBatch, new Rectangle(672, 108, 8, 8), 56, 32);
            DrawAt(spriteBatch, new Rectangle(663, 108, 8, 8), 32, 24);
        }
    }

    private void DrawLinkMarker(SpriteBatch spriteBatch, string currentRoomFile)
    {
        if (!player.Inventory.HasMap ||
            !DungeonMinimapLayout.TryGetRoomGridPosition(currentRoomFile, out Point gridPos))
        {
            return;
        }

        int nativeX = 32 + gridPos.X * 8 + 2;
        int nativeY = 16 + gridPos.Y * 4;

        Rectangle markerRect = new Rectangle(
            nativeX * scale,
            nativeY * scale,
            3 * scale,
            3 * scale
        );

        spriteBatch.Draw(pixel, markerRect, new Color(128, 208, 16));
    }

    private void DrawCompassMarker(SpriteBatch spriteBatch)
    {
        if (!player.Inventory.HasMap || !player.Inventory.HasCompass)
        {
            return;
        }

        // (5, 1) = NES Dungeon 1 Triforce room (use (2, 0) if your Triforce is in the top-center room)
        Point compassGridPos = new Point(5, 1);

        int nativeX = 32 + compassGridPos.X * 8 + 2;
        int nativeY = 16 + compassGridPos.Y * 4;

        Rectangle markerRect = new Rectangle(
            nativeX * scale,
            nativeY * scale,
            3 * scale,
            3 * scale
        );

        spriteBatch.Draw(pixel, markerRect, new Color(216, 40, 0));
    }
}