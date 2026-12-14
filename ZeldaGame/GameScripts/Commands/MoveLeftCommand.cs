using ZeldaGame.GameScripts.Interfaces;

namespace ZeldaGame.GameScripts.Commands;

public class MoveLeftCommand : ICommand
{
    private IPlayer player;

    public MoveLeftCommand(IPlayer player)
    {
        this.player = player;
    }

    public void Execute()
    {
        player.MoveLeft();
    }

}