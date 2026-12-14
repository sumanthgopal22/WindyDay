using System;
using ZeldaGame.GameScripts.Interfaces;
using ZeldaGame.GameScripts.StateMachine.GameStates;

namespace ZeldaGame.GameScripts.Commands
{
    public class StartGameCommand : ICommand
    {
        private readonly Game1 _game;
        private readonly bool _twoPlayerMode;

        public StartGameCommand(Game1 game, bool twoPlayerMode)
        {
            _game = game ?? throw new ArgumentNullException(nameof(game));
            _twoPlayerMode = twoPlayerMode;
        }

        public void Execute()
        {
            _game.SetPlayerMode(_twoPlayerMode);
            _game.ResetLevel();
            _game.ChangeState(new GameplayState(_game));
        }
    }
}
