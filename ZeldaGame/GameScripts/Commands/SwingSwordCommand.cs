using ZeldaGame.GameScripts.Interfaces;

namespace ZeldaGame.GameScripts.Commands;

public class SwingSwordCommand : ICommand
{
    private readonly IPlayer player;

    public SwingSwordCommand(IPlayer player)
    {
        this.player = player;
    }

    public void Execute()
    {
        player.SwingSword();
    }
}
