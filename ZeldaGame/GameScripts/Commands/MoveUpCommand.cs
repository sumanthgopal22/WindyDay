using ZeldaGame.GameScripts.Interfaces;

namespace ZeldaGame.GameScripts.Commands;

public class MoveUpCommand : ICommand
{
    private IPlayer player;

    public MoveUpCommand(IPlayer player)
    {
        this.player = player;
    }

    public void Execute()
    {
        player.MoveUp();
    }
}