using ZeldaGame.GameScripts.Interfaces;

namespace ZeldaGame.GameScripts.Commands;

public class UseEquippedItemCommand : ICommand
{
    private readonly IPlayer player;

    public UseEquippedItemCommand(IPlayer player)
    {
        this.player = player;
    }

    public void Execute()
    {
        player.UseEquippedItem();
    }
}