using Microsoft.Xna.Framework;
using ZeldaGame.GameScripts.Interfaces;
using ZeldaGame.GameScripts.Screens;

namespace ZeldaGame.GameScripts.StateMachine.GameStates
{
    public class TriforceGetState : IState
    {
        private const double HoldDuration = 3.0;

        private readonly Game1 game;
        private double elapsedTime;

        public TriforceGetState(Game1 game)
        {
            this.game = game;
        }

        public void Enter()
        {
            System.Diagnostics.Debug.WriteLine("Entering TriforceGetState.");
            game.CurrentScreen = game.GameplayScreen;
            elapsedTime = 0;
        }

        public void Update(GameTime gameTime)
        {
            elapsedTime += gameTime.ElapsedGameTime.TotalSeconds;

            if (elapsedTime >= HoldDuration)
            {
                game.ChangeState(new GameWinState(game));
            }
        }

        public void Exit()
        {
            System.Diagnostics.Debug.WriteLine("Exiting TriforceGetState.");
            game.CurrentScreen = null;
        }
    }
}
