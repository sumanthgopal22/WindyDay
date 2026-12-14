using Microsoft.Xna.Framework;

namespace ZeldaGame.GameScripts.Enemies.EnemyEffects;

// Keeps an enemy from taking damage again right after it was hit.
public class InvincibilityTimer
{
    private const double InvincibleSeconds = 0.5;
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
