namespace ZeldaGame;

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