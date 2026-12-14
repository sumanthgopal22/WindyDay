using ZeldaGame.GameScripts.Interfaces;

namespace ZeldaGame.GameScripts.Commands;

public class MoveDownCommand : ICommand
{
    private IPlayer player;

    public MoveDownCommand(IPlayer player)
    {
        this.player = player;
    }

    public void Execute()
    {
        player.MoveDown();
    }
}