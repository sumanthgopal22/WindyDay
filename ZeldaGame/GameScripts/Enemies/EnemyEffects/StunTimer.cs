using Microsoft.Xna.Framework;

namespace ZeldaGame.GameScripts.Enemies.EnemyEffects;

// Freezes an enemy in place for a moment after Link's boomerang hits it.
public class StunTimer
{
    private const double StunSeconds = 1.5;

    private double secondsLeft = 0;

    public bool IsStunned
    {
        get { return secondsLeft > 0; }
    }

    public void Start()
    {
        secondsLeft = StunSeconds;
    }

    public void Update(GameTime gameTime)
    {
        if (secondsLeft > 0)
        {
            secondsLeft = secondsLeft - gameTime.ElapsedGameTime.TotalSeconds;
        }
    }
}
