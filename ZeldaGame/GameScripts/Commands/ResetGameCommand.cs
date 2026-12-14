using ZeldaGame.GameScripts.Interfaces;
using ZeldaGame.GameScripts.StateMachine.GameStates;

namespace ZeldaGame.GameScripts.Commands;

public class ResetGameCommand : ICommand
{
    Game1 game;
    public ResetGameCommand(Game1 game)
    {
        this.game = game;
    }
    public void Execute()
    {
        game.ResetLevel();
        game.ChangeState(new MainMenuState(game));
    }
}