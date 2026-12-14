using ZeldaGame.GameScripts.Audio;
using ZeldaGame.GameScripts.Interfaces;

namespace ZeldaGame.GameScripts.Commands
{
    public class ToggleMuteCommand : ICommand
    {
        public void Execute()
        {
            SoundManager.Instance.ToggleMute();
        }
    }
}