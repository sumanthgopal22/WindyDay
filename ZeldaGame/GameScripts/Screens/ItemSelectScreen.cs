using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Content;
using Microsoft.Xna.Framework.Graphics;
using ZeldaGame.GameScripts.HUD;
using ZeldaGame.GameScripts.Interfaces;
using ZeldaGame.GameScripts.Level;
using ZeldaGame.GameScripts.Players;
using ZeldaGame.GameScripts.Projectiles;

namespace ZeldaGame.GameScripts.Screens
{
    public class ItemSelectScreen : IScreen
    {
        private readonly Game1 game;
        private Texture2D hudSpriteSheet;
        private Texture2D pixel;
        private Texture2D background;
        private HeadsUpDisplay hud;

        private const float Scale = 4f;
        private const int GridColumns = 4;
        private const int GridRows = 2;
        private const int SlotSpacingX = 24;
        private const int SlotSpacingY = 16;

        // Background Template Source Rectangles
        private readonly Rectangle topInventoryTemplate = new Rectangle(1, 11, 256, 88);
        private readonly Rectangle bottomDungeonTemplate = new Rectangle(258, 112, 256, 88);

        // Placeholder Guide Masks
        private readonly Rectangle equippedSlotMask = new Rectangle(64, 48, 16, 16);
        private readonly Rectangle topCyanGuidesMask = new Rectangle(124, 24, 96, 20);
        private readonly Rectangle inventoryGridMask = new Rectangle(128, 48, 92, 32);
        private readonly Rectangle mapIconMask = new Rectangle(40, 112, 16, 16);
        private readonly Rectangle compassIconMask = new Rectangle(40, 152, 16, 16);
        private readonly Rectangle dungeonMapGridMask = new Rectangle(128, 96, 64, 64);

        // Item & UI Sprite Source Rectangles (verify newly added X values against HUDandPause.png if any look shifted by 1-2px)
        private readonly Rectangle boomerang = new Rectangle(584, 137, 8, 16);
        private readonly Rectangle bomb = new Rectangle(604, 137, 8, 16);
        private readonly Rectangle woodenArrow = new Rectangle(615, 137, 8, 16);
        private readonly Rectangle bow = new Rectangle(633, 137, 8, 16);
        private readonly Rectangle blueCandle = new Rectangle(644, 137, 8, 16);
        private readonly Rectangle bluePotion = new Rectangle(695, 137, 8, 16);
        private readonly Rectangle mapItem = new Rectangle(601, 156, 8, 16);
        private readonly Rectangle compassItem = new Rectangle(612, 156, 15, 16);
        private readonly Rectangle selectionCursor = new Rectangle(519, 137, 16, 16);

        // Native Destination Positions (16x16 slot origins)
        private readonly Vector2 equippedSlotOrigin = new Vector2(64, 48);
        private readonly Vector2 gridOrigin = new Vector2(128, 48);
        private readonly Vector2 mapItemPos = new Vector2(44, 112);
        private readonly Vector2 compassItemPos = new Vector2(40, 152);

        // Authentic NES 4x2 grid layout (Blue Potion in Row 1, Col 2)
        private readonly EquippableItem[] gridSlots =
        {
            EquippableItem.Boomerang,
            EquippableItem.Bomb,
            EquippableItem.Bow,
            EquippableItem.BlueCandle,
            EquippableItem.None,
            EquippableItem.None,
            EquippableItem.BluePotion,
            EquippableItem.None
        };

        private int selectedSlotIndex = -1;

        // Where the inventory sits on screen
        private sealed class InventoryState
        {
            public Vector2 Offset { get; init; }
        }

        // Same idea as RoomTransition: slide from Source to Destination over a fixed duration
        private sealed class InventoryTransition
        {
            public InventoryState Source { get; init; }
            public InventoryState Destination { get; init; }
            public float ElapsedSeconds { get; set; }
        }

        private const float InventoryTransitionDuration = 0.5f;

        // Closed means parked one full screen above the view, Open means covering the view
        private static readonly InventoryState ClosedState = new() { Offset = new Vector2(0f, -Game1.GameHeight) };
        private static readonly InventoryState OpenState = new() { Offset = Vector2.Zero };

        private InventoryState inventoryState = ClosedState;
        private InventoryTransition transition;

        public bool IsTransitioning => transition != null;
        public bool IsOpen => transition == null && inventoryState == OpenState;
        public bool IsClosed => transition == null && inventoryState == ClosedState;

        public ItemSelectScreen(Game1 game)
        {
            this.game = game;
        }

        public void Open()
        {
            SyncCursorToEquipped();
            StartTransition(OpenState);
        }

        public void Close() => StartTransition(ClosedState);

        public void MoveCursorLeft() => MoveCursorHorizontal(-1);

        public void MoveCursorRight() => MoveCursorHorizontal(1);

        public void MoveCursorUp() => MoveCursorVertical();

        public void MoveCursorDown() => MoveCursorVertical();

        private void SyncCursorToEquipped()
        {
            PlayerInventory inventory = game.Player.Inventory;

            if (inventory.EquippedItem != EquippableItem.None)
            {
                int equippedIndex = Array.IndexOf(gridSlots, inventory.EquippedItem);
                if (equippedIndex >= 0 && IsSlotAvailable(equippedIndex))
                {
                    selectedSlotIndex = equippedIndex;
                    return;
                }
            }

            // Fall back to the first owned item if nothing is equipped
            for (int i = 0; i < gridSlots.Length; i++)
            {
                if (IsSlotAvailable(i))
                {
                    selectedSlotIndex = i;
                    inventory.TryEquip(gridSlots[i]);
                    return;
                }
            }

            selectedSlotIndex = -1;
        }

        private void MoveCursorHorizontal(int direction)
        {
            if (selectedSlotIndex < 0)
            {
                SyncCursorToEquipped();
                return;
            }

            for (int offset = 1; offset <= gridSlots.Length; offset++)
            {
                int candidate = (selectedSlotIndex + direction * offset + gridSlots.Length) % gridSlots.Length;
                if (IsSlotAvailable(candidate))
                {
                    SelectSlot(candidate);
                    return;
                }
            }
        }

        private void MoveCursorVertical()
        {
            if (selectedSlotIndex < 0)
            {
                SyncCursorToEquipped();
                return;
            }

            int currentRow = selectedSlotIndex / GridColumns;
            int currentCol = selectedSlotIndex % GridColumns;
            int targetRow = (currentRow + 1) % GridRows;

            int directCandidate = targetRow * GridColumns + currentCol;
            if (IsSlotAvailable(directCandidate))
            {
                SelectSlot(directCandidate);
                return;
            }

            // If the slot directly above/below is empty, snap to the nearest owned item on that row
            int bestCandidate = -1;
            int bestDistance = int.MaxValue;

            for (int col = 0; col < GridColumns; col++)
            {
                int candidate = targetRow * GridColumns + col;
                if (!IsSlotAvailable(candidate))
                {
                    continue;
                }

                int distance = Math.Abs(col - currentCol);
                if (distance < bestDistance)
                {
                    bestDistance = distance;
                    bestCandidate = candidate;
                }
            }

            if (bestCandidate >= 0)
            {
                SelectSlot(bestCandidate);
            }
        }

        private void SelectSlot(int slotIndex)
        {
            selectedSlotIndex = slotIndex;
            game.Player.Inventory.TryEquip(gridSlots[slotIndex]);
        }

        private bool IsSlotAvailable(int slotIndex)
        {
            EquippableItem item = gridSlots[slotIndex];
            return item != EquippableItem.None && game.Player.Inventory.IsItemAvailable(item);
        }

        private Vector2 GetSlotOrigin(int slotIndex)
        {
            int col = slotIndex % GridColumns;
            int row = slotIndex / GridColumns;
            return new Vector2(
                gridOrigin.X + col * SlotSpacingX,
                gridOrigin.Y + row * SlotSpacingY
            );
        }

        private void StartTransition(InventoryState destination)
        {
            if (transition != null || inventoryState == destination)
            {
                return;
            }

            transition = new InventoryTransition
            {
                Source = inventoryState,
                Destination = destination
            };
        }

        private Vector2 GetCurrentOffset()
        {
            if (transition == null)
            {
                return inventoryState.Offset;
            }

            float progress = MathHelper.Clamp(
                transition.ElapsedSeconds / InventoryTransitionDuration,
                0f,
                1f
            );
            // Start at the source, then move "progress" of the way toward the destination
            // (progress 0 = at source, 0.5 = halfway, 1 = at destination)
            return Vector2.Lerp(transition.Source.Offset, transition.Destination.Offset, progress);
        }

        public void LoadContent(ContentManager content, GraphicsDevice device)
        {
            Texture2D rawSheet = content.Load<Texture2D>("spritesheets/HUDandPause");
            background = new Texture2D(device, 1, 1);
            background.SetData(new[] { Color.Black });

            // Strip the gray icon background from the sprite sheet
            // so items and the selection cursor have transparent backgrounds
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

            hudSpriteSheet = new Texture2D(device, rawSheet.Width, rawSheet.Height);
            hudSpriteSheet.SetData(pixels);

            pixel = new Texture2D(device, 1, 1);
            pixel.SetData(new[] { Color.White });
            hud = new HeadsUpDisplay(game);
            hud.LoadContent(device);
        }

        public void Update(GameTime gameTime)
        {
            if (transition != null)
            {
                transition.ElapsedSeconds += (float)gameTime.ElapsedGameTime.TotalSeconds;
                if (transition.ElapsedSeconds >= InventoryTransitionDuration)
                {
                    inventoryState = transition.Destination;
                    transition = null;
                }
            }
        }

        public void Draw(SpriteBatch spriteBatch, GameTime gameTime)
        {
            string currentRoomFile = (game.GameplayScreen as GameplayScreen)?.LevelFile;

            Vector2 inventoryOffset = GetCurrentOffset();

            // Gameplay sits directly below the inventory, so it gets pushed down as the inventory slides in
            if (!IsOpen && game.GameplayScreen is GameplayScreen gameplayScreen)
            {
                Vector2 gameplayOffset = inventoryOffset + new Vector2(0f, Game1.GameHeight);
                gameplayScreen.Draw(spriteBatch, gameTime, gameplayOffset);
            }

            Matrix scale = Matrix.CreateScale(Game1.WindowScale, Game1.WindowScale, 1f);
            Matrix camera = Matrix.CreateTranslation(inventoryOffset.X, inventoryOffset.Y, 0f) * scale;
            spriteBatch.Begin(samplerState: SamplerState.PointClamp, transformMatrix: camera);
            DrawInventory(spriteBatch, currentRoomFile);
            spriteBatch.End();

            // Draw the HUD attached to the bottom of the inventory (slides from Y=0 to Y=GameHeight)
            Matrix hudCamera = Matrix.CreateTranslation(inventoryOffset.X, inventoryOffset.Y + Game1.GameHeight, 0f) * scale;
            spriteBatch.Begin(samplerState: SamplerState.PointClamp, transformMatrix: hudCamera);
            hud.Draw(spriteBatch, currentRoomFile);
            spriteBatch.End();
        }

        private void DrawInventory(SpriteBatch spriteBatch, string currentRoomFile = null)
        {
            PlayerInventory inventory = game.Player.Inventory;

            // Draw the black backdrop across the screen
            DrawRect(spriteBatch, new Rectangle(0, 0, 256, 176), Color.Black);

            // Draw top half (inventory, B-Button box, item grid) and bottom half (map, compass, parchment)
            DrawSprite(spriteBatch, topInventoryTemplate, Vector2.Zero);
            DrawSprite(spriteBatch, bottomDungeonTemplate, new Vector2(0, 88));

            // Mask out the bright template placeholder rectangles with pure black
            DrawRect(spriteBatch, equippedSlotMask, Color.Black);
            DrawRect(spriteBatch, topCyanGuidesMask, Color.Black);
            DrawRect(spriteBatch, inventoryGridMask, Color.Black);
            DrawRect(spriteBatch, mapIconMask, Color.Black);
            DrawRect(spriteBatch, compassIconMask, Color.Black);

            // Mask out the checkerboard on the map with the actual map color
            Color parchmentOrange = new Color(252, 152, 56);
            DrawRect(spriteBatch, dungeonMapGridMask, parchmentOrange);

            // Draw the currently equipped B-button item
            if (inventory.EquippedItem != EquippableItem.None && inventory.IsItemAvailable(inventory.EquippedItem))
            {
                DrawEquippableItem(spriteBatch, inventory.EquippedItem, equippedSlotOrigin, inventory);
            }

            // Draw collected items in the 4x2 inventory grid
            for (int i = 0; i < gridSlots.Length; i++)
            {
                EquippableItem slotItem = gridSlots[i];
                if (slotItem == EquippableItem.None)
                {
                    continue;
                }

                Vector2 slotOrigin = GetSlotOrigin(i);

                if (slotItem == EquippableItem.Bow)
                {
                    DrawBowSlot(spriteBatch, slotOrigin, inventory);
                }
                else if (inventory.IsItemAvailable(slotItem))
                {
                    DrawEquippableItem(spriteBatch, slotItem, slotOrigin, inventory);
                }
            }

            // Draw the red selection cursor around the active owned slot
            if (selectedSlotIndex >= 0 && IsSlotAvailable(selectedSlotIndex))
            {
                DrawSprite(spriteBatch, selectionCursor, GetSlotOrigin(selectedSlotIndex));
            }

            // Draw dungeon passive items
            if (inventory.HasMap)
            {
                DrawSprite(spriteBatch, mapItem, mapItemPos);
            }

            if (inventory.HasCompass)
            {
                DrawSprite(spriteBatch, compassItem, compassItemPos);
            }

            // Draw the dungeon room layout and compass marker, as well as Link's position dot
            DrawDungeonMinimap(spriteBatch, inventory.HasMap, inventory.HasCompass, currentRoomFile);
        }

        private void DrawEquippableItem(
            SpriteBatch spriteBatch,
            EquippableItem item,
            Vector2 slotOrigin,
            PlayerInventory inventory)
        {
            if (item == EquippableItem.Bow)
            {
                DrawBowSlot(spriteBatch, slotOrigin, inventory);
                return;
            }

            Rectangle? sourceRect = item switch
            {
                EquippableItem.Boomerang => boomerang,
                EquippableItem.Bomb => bomb,
                EquippableItem.BlueCandle => blueCandle,
                EquippableItem.BluePotion => bluePotion,
                _ => null
            };

            if (sourceRect.HasValue)
            {
                // Offset by +4 native X to center an 8x16 sprite inside a 16x16 slot
                DrawSprite(spriteBatch, sourceRect.Value, slotOrigin + new Vector2(4, 0));
            }
        }

        private void DrawBowSlot(SpriteBatch spriteBatch, Vector2 slotOrigin, PlayerInventory inventory)
        {
            if (inventory.HasArrow && inventory.HasBow)
            {
                DrawSprite(spriteBatch, woodenArrow, slotOrigin);
                DrawSprite(spriteBatch, bow, slotOrigin + new Vector2(8, 0));
            }
            else if (inventory.HasBow)
            {
                DrawSprite(spriteBatch, bow, slotOrigin + new Vector2(4, 0));
            }
            else if (inventory.HasArrow)
            {
                DrawSprite(spriteBatch, woodenArrow, slotOrigin + new Vector2(4, 0));
            }
        }

        private void DrawDungeonMinimap(SpriteBatch spriteBatch, bool hasMap, bool hasCompass, string currentRoomFile)
        {
            const int offsetX = 6;
            const int offsetY = 3;

            if (hasMap)
            {
                Point[] rooms = new[]
                {
                    // Row 0
                    new Point(136 + offsetX, 112 + offsetY), new Point(144 + offsetX, 112 + offsetY),
                    // Row 1
                    new Point(144 + offsetX, 120 + offsetY), new Point(160 + offsetX, 120 + offsetY), new Point(168 + offsetX, 120 + offsetY),
                    // Row 2
                    new Point(128 + offsetX, 128 + offsetY), new Point(136 + offsetX, 128 + offsetY), new Point(144 + offsetX, 128 + offsetY),
                    new Point(152 + offsetX, 128 + offsetY), new Point(160 + offsetX, 128 + offsetY),
                    // Row 3
                    new Point(136 + offsetX, 136 + offsetY), new Point(144 + offsetX, 136 + offsetY), new Point(152 + offsetX, 136 + offsetY),
                    // Row 4
                    new Point(144 + offsetX, 144 + offsetY),
                    // Row 5
                    new Point(136 + offsetX, 152 + offsetY), new Point(144 + offsetX, 152 + offsetY), new Point(152 + offsetX, 152 + offsetY)
                };

                foreach (Point room in rooms)
                {
                    DrawRect(spriteBatch, new Rectangle(room.X, room.Y, 7, 7), Color.Black);
                }

                // Horizontal hallways
                DrawRect(spriteBatch, new Rectangle(143 + offsetX, 115 + offsetY, 2, 2), Color.Black);  // Row 0: (1,0)-(2,0)
                DrawRect(spriteBatch, new Rectangle(167 + offsetX, 123 + offsetY, 2, 2), Color.Black);  // Row 1: (4,1)-(5,1)
                DrawRect(spriteBatch, new Rectangle(135 + offsetX, 131 + offsetY, 26, 2), Color.Black); // Row 2: main horizontal corridor
                DrawRect(spriteBatch, new Rectangle(143 + offsetX, 139 + offsetY, 10, 2), Color.Black); // Row 3: (1,3)-(2,3)-(3,3)
                DrawRect(spriteBatch, new Rectangle(143 + offsetX, 155 + offsetY, 10, 2), Color.Black); // Row 5: bottom entrance connectors

                // Vertical hallways
                DrawRect(spriteBatch, new Rectangle(147 + offsetX, 119 + offsetY, 2, 34), Color.Black); // Col 2: main vertical spine
                DrawRect(spriteBatch, new Rectangle(163 + offsetX, 127 + offsetY, 2, 2), Color.Black);  // Col 4: (4,1)-(4,2)
                DrawRect(spriteBatch, new Rectangle(139 + offsetX, 135 + offsetY, 2, 2), Color.Black);  // Col 1: (1,2)-(1,3)
                DrawRect(spriteBatch, new Rectangle(155 + offsetX, 135 + offsetY, 2, 2), Color.Black);  // Col 3: (3,2)-(3,3)

                // Live bright-green Link position dot
                if (DungeonMinimapLayout.TryGetRoomGridPosition(currentRoomFile, out Point gridPos))
                {
                    int markerX = 128 + gridPos.X * 8 + offsetX + 2;
                    int markerY = 112 + gridPos.Y * 8 + offsetY + 2;
                    DrawRect(spriteBatch, new Rectangle(markerX, markerY, 3, 3), new Color(128, 208, 16));
                }
            }

            // Red marker for the Triforce/goal room when Link has the Compass
            if (hasCompass)
            {
                DrawRect(spriteBatch, new Rectangle(170 + offsetX, 122 + offsetY, 3, 3), new Color(216, 40, 0));
            }
        }

        private void DrawSprite(SpriteBatch spriteBatch, Rectangle sourceRect, Vector2 nativePosition)
        {
            spriteBatch.Draw(
                hudSpriteSheet,
                nativePosition * Scale,
                sourceRect,
                Color.White,
                0f,
                Vector2.Zero,
                Scale,
                SpriteEffects.None,
                0f
            );
        }

        private void DrawRect(SpriteBatch spriteBatch, Rectangle nativeRect, Color color)
        {
            Rectangle scaledRect = new Rectangle(
                (int)(nativeRect.X * Scale),
                (int)(nativeRect.Y * Scale),
                (int)(nativeRect.Width * Scale),
                (int)(nativeRect.Height * Scale)
            );
            spriteBatch.Draw(pixel, scaledRect, color);
        }
    }
}