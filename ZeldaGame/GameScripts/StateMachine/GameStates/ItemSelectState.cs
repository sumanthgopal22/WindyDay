using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Input;
using ZeldaGame.GameScripts.Interfaces;
using ZeldaGame.GameScripts.Screens;

namespace ZeldaGame.GameScripts.StateMachine.GameStates
{
    public class ItemSelectState : IState
    {
        private Game1 game;
        private ItemSelectScreen itemSelectScreen;
        private KeyboardState previousKeyboardState;

        public ItemSelectState(Game1 game)
        {
            this.game = game;
            itemSelectScreen = (ItemSelectScreen)game.ItemSelectScreen;
        }

        public void Enter()
        {
            System.Diagnostics.Debug.WriteLine("Entering ItemSelectState.");
            game.CurrentScreen = itemSelectScreen;
            itemSelectScreen.Open();
            previousKeyboardState = Keyboard.GetState();
        }

        public void Update(GameTime gameTime)
        {
            KeyboardState currentKeyboardState = Keyboard.GetState();

            itemSelectScreen.Update(gameTime);

            if (itemSelectScreen.IsClosed)
            {
                game.ChangeState(new GameplayState(game));
                return;
            }

            if (itemSelectScreen.IsOpen)
            {
                // Start closing when pressing Enter, Tab, or I (ignored while still sliding)
                if (IsKeyPressed(currentKeyboardState, Keys.Enter) ||
                    IsKeyPressed(currentKeyboardState, Keys.Tab) ||
                    IsKeyPressed(currentKeyboardState, Keys.I))
                {
                    itemSelectScreen.Close();
                    previousKeyboardState = currentKeyboardState;
                    return;
                }

                // Cursor navigation across owned inventory items
                if (IsKeyPressed(currentKeyboardState, Keys.Left) || IsKeyPressed(currentKeyboardState, Keys.A))
                {
                    itemSelectScreen.MoveCursorLeft();
                }
                else if (IsKeyPressed(currentKeyboardState, Keys.Right) || IsKeyPressed(currentKeyboardState, Keys.D))
                {
                    itemSelectScreen.MoveCursorRight();
                }
                else if (IsKeyPressed(currentKeyboardState, Keys.Up) || IsKeyPressed(currentKeyboardState, Keys.W))
                {
                    itemSelectScreen.MoveCursorUp();
                }
                else if (IsKeyPressed(currentKeyboardState, Keys.Down) || IsKeyPressed(currentKeyboardState, Keys.S))
                {
                    itemSelectScreen.MoveCursorDown();
                }
            }

            previousKeyboardState = currentKeyboardState;
        }

        public void Exit()
        {
            System.Diagnostics.Debug.WriteLine("Exiting ItemSelectState.");
            game.CurrentScreen = null;
        }

        private bool IsKeyPressed(KeyboardState current, Keys key)
        {
            return current.IsKeyDown(key) && previousKeyboardState.IsKeyUp(key);
        }
    }
}