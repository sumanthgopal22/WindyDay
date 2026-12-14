using Microsoft.Xna.Framework.Audio;
using Microsoft.Xna.Framework.Content;
using Microsoft.Xna.Framework.Media;

namespace ZeldaGame.GameScripts.Audio;

public class SoundManager
{
    private SoundEffect bombBlow;
    private SoundEffect getHeart;
    private SoundEffect getItem;
    private SoundEffect fanfare;
    private SoundEffect boomerangThrow;
    private SoundEffect hurt;
    private SoundEffect shieldDeflect;
    private SoundEffect menuNavigate;

    private Song mainMenuMusic;
    private bool isMuted;
    private float previousMasterVolume = 1f;

    // Singleton
    public static SoundManager Instance { get; } = new SoundManager();

    private SoundManager() { }

    public bool IsMuted
    {
        get => isMuted;
        set
        {
            if (isMuted == value) return;

            isMuted = value;
            MediaPlayer.IsMuted = isMuted;

            if (isMuted)
            {
                previousMasterVolume = SoundEffect.MasterVolume;
                SoundEffect.MasterVolume = 0f;
            }
            else
            {
                SoundEffect.MasterVolume = previousMasterVolume > 0f ? previousMasterVolume : 1f;
            }
        }
    }

    public void LoadContent(ContentManager content)
    {
        bombBlow = content.Load<SoundEffect>("sounds/The Legend of Zelda Cartoon Sound Effects Bomb Apearance and Selfdrestruction");
        getHeart = content.Load<SoundEffect>("sounds/The Legend of Zelda Cartoon Sound Effects Health Heart");
        getItem = content.Load<SoundEffect>("sounds/The Legend of Zelda Cartoon Sound Effects Item Obtained");
        fanfare = content.Load<SoundEffect>("sounds/The Legend of Zelda Cartoon Sound Effects Item Received");
        boomerangThrow = content.Load<SoundEffect>("sounds/The Legend of Zelda Cartoon Sound Effects Magical Boomerang Thrown");
        hurt = content.Load<SoundEffect>("sounds/The Legend of Zelda Cartoon Sound Effects Player Hurt");
        shieldDeflect = content.Load<SoundEffect>("sounds/The Legend of Zelda Cartoon Sound Effects Shield Deflecting");
        menuNavigate = content.Load<SoundEffect>("sounds/Blip7");

        mainMenuMusic = content.Load<Song>("sounds/MainMenuMusic");
    }

    public void PlayMainMenuMusic(float volume = 0.4f, bool isRepeating = true)
    {
        if (mainMenuMusic == null) return;

        MediaPlayer.IsRepeating = isRepeating;
        MediaPlayer.Volume = volume;
        MediaPlayer.IsMuted = isMuted;
        MediaPlayer.Play(mainMenuMusic);
    }

    public void ToggleMute()
    {
        IsMuted = !IsMuted;
    }

    public void Play(Sfx sfx)
    {
        if (isMuted) return;

        switch (sfx)
        {
            case Sfx.BombBlow:
                bombBlow?.Play();
                break;

            case Sfx.GetHeart:
                getHeart?.Play();
                break;

            case Sfx.GetItem:
                getItem?.Play();
                break;

            case Sfx.OverHeadItem:
                fanfare?.Play();
                break;

            case Sfx.BoomerangThrow:
                boomerangThrow?.Play();
                break;

            case Sfx.Hurt:
                hurt?.Play();
                break;

            case Sfx.ShieldDeflect:
                shieldDeflect?.Play();
                break;

            case Sfx.MenuNavigate:
                menuNavigate?.Play();
                break;

            default:
                break;
        }
    }
}