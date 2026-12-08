using Microsoft.Xna.Framework;

namespace ZeldaGame;

// Keeps an enemy from taking damage again right after it was hit.
// Without this, a weapon that overlaps an enemy for several frames
// (like the sword during a swing) would deal damage every single frame.
public class InvincibilityTimer
{
    // Must be longer than one sword swing (0.25 seconds) so a single swing only hits once
    private const double InvincibleSeconds = 0.5;

    // How fast the enemy flickers while invincible (times per second it turns on/off)
    private const double FlickersPerSecond = 20;

    private double secondsLeft = 0;

    public bool IsInvincible
    {
        get { return secondsLeft > 0; }
    }

    public void Start()
    {
        secondsLeft = InvincibleSeconds;
    }

    public void Update(GameTime gameTime)
    {
        if (secondsLeft > 0)
        {
            secondsLeft = secondsLeft - gameTime.ElapsedGameTime.TotalSeconds;
        }
    }

    public bool ShouldDraw()
    {
        if (!IsInvincible)
        {
            return true;
        }

        int flickerCount = (int)(secondsLeft * FlickersPerSecond);
        bool isEvenFlicker = flickerCount % 2 == 0;
        return isEvenFlicker;
    }
}
