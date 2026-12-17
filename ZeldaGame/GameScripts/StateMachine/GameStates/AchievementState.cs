using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Input;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ZeldaGame.GameScripts.Interfaces;
using ZeldaGame.GameScripts.Screens;

namespace ZeldaGame.GameScripts.StateMachine.GameStates
{
    public class AchievementState : IState
    {
        private readonly Game1 game;
        private KeyboardState previousKeyboardState;

        public AchievementState(Game1 game)
        {
            this.game = game;
        }

        public void Enter()
        {
            System.Diagnostics.Debug.WriteLine("Entering AchievementState.");

            game.CurrentScreen = game.AchievementScreen;

            // So holding P doesn't immediately resume.
            previousKeyboardState = Keyboard.GetState();
        }

        public void Update(GameTime gameTime)
        {
            KeyboardState currentKeyboardState = Keyboard.GetState();

            bool achievePressed =
                currentKeyboardState.IsKeyDown(Keys.O) &&
                previousKeyboardState.IsKeyUp(Keys.O);

            if (achievePressed)
            {
                game.ChangeState(new GameplayState(game));
                return;
            }

            previousKeyboardState = currentKeyboardState;
        }

        public void Exit()
        {
            System.Diagnostics.Debug.WriteLine("Exiting AchievementState.");
        }
    }
}