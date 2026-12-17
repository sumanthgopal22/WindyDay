using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Input;
using ZeldaGame.GameScripts.Interfaces;
using ZeldaGame.GameScripts.Players;
using ZeldaGame.GameScripts.Screens;

namespace ZeldaGame.GameScripts.StateMachine.GameStates
{
    public class GameplayState : IState
    {
        private Game1 game;
        private KeyboardState previousKeyboardState;

        public GameplayState(Game1 game)
        {
            this.game = game;
        }

        public void Enter()
        {
            System.Diagnostics.Debug.WriteLine("Entering GameplayState.");
            game.CurrentScreen = game.GameplayScreen;
            previousKeyboardState = Keyboard.GetState();
        }

        public void Update(GameTime gameTime)
        {
            KeyboardState currentKeyboardState = Keyboard.GetState();

            // Pause game
            if (currentKeyboardState.IsKeyDown(Keys.P) &&
                previousKeyboardState.IsKeyUp(Keys.P))
            {
                previousKeyboardState = currentKeyboardState;
                game.ChangeState(new PauseGameState(game));
                return;
            }

            // Open Item Selection screen on single key press
            if ((currentKeyboardState.IsKeyDown(Keys.Enter) && previousKeyboardState.IsKeyUp(Keys.Enter)) ||
                (currentKeyboardState.IsKeyDown(Keys.Tab) && previousKeyboardState.IsKeyUp(Keys.Tab)) ||
                (currentKeyboardState.IsKeyDown(Keys.I) && previousKeyboardState.IsKeyUp(Keys.I)))
            {
                game.ChangeState(new ItemSelectState(game));
                return;
            }

            if (currentKeyboardState.IsKeyDown(Keys.O) &&
                previousKeyboardState.IsKeyUp(Keys.O))
            {
                previousKeyboardState = currentKeyboardState;
                game.ChangeState(new AchievementState(game));
                return;
            }
            

            // Update controllers and player when playing 
            foreach (IController controller in game.ControllerList)
            {
                controller.Update(gameTime);
            }

            game.CurrentScreen.Update(gameTime);

            if (game.Player.IsDeathAnimationComplete
                && (!game.IsTwoPlayerMode || game.PlayerTwo.IsDeathAnimationComplete))
            {
                game.ChangeState(new GameOverState(game));
                return;
            }

            previousKeyboardState = currentKeyboardState;
        }

        public void Exit()
        {
            System.Diagnostics.Debug.WriteLine("Exiting GameplayState.");
            game.CurrentScreen = null;
        }
    }
}
