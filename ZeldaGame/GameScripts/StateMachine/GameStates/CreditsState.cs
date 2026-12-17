using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Input;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using ZeldaGame.GameScripts.Interfaces;
using ZeldaGame.GameScripts.Screens;

namespace ZeldaGame.GameScripts.StateMachine.GameStates
{
    public class CreditsState : IState
    {
        private readonly Game1 game;
        private KeyboardState previousKeyboardState;

        public CreditsState(Game1 game)
        {
            this.game = game;
        }

        public void Enter()
        {
            System.Diagnostics.Debug.WriteLine("Entering PauseGameState.");

            game.CurrentScreen = game.CreditsScreen;

            previousKeyboardState = Keyboard.GetState();
        }

        public void Update(GameTime gameTime)
        {
            KeyboardState currentKeyboardState = Keyboard.GetState();
            bool subtractPressed =
                currentKeyboardState.IsKeyDown(Keys.B) &&
                previousKeyboardState.IsKeyUp(Keys.B);

            if (subtractPressed)
            {
                game.ChangeState(new GameplayState(game));
                return;
            }
            previousKeyboardState = currentKeyboardState;
        }

        public void Exit()
        {
            System.Diagnostics.Debug.WriteLine("Exiting CreditsState.");
        }
    }
}
