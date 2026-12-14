using MonoGameLibrary;
using ZeldaGame.GameScripts.Interfaces;

namespace ZeldaGame.GameScripts.Commands;

public class QuitGameCommand : ICommand
{
    public void Execute()
    {
        Core.Instance.Exit();
    }
}