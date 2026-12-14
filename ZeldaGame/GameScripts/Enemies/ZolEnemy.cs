using Microsoft.Xna.Framework;
using ZeldaGame.GameScripts.Interfaces;
using ZeldaGame.GameScripts.Sprites;

namespace ZeldaGame.GameScripts.Enemies;

public class ZolEnemy : BaseEnemy
{
    private const int StepsBeforeTurning = 64;
    private const int StepsBetweenPauses = 32;
    private const double PauseSeconds = 0.5;

    private ISprite zolSprite;
    private int stepsSinceLastPause = 0;
    private double pauseSecondsLeft = 0;

    protected override ISprite Sprite
    {
        get { return zolSprite; }
    }

    public ZolEnemy(Vector2 startPosition) : base(startPosition, health: 1.0)
    {
    }

    public override void LoadContent()
    {
        zolSprite = EnemySpriteFactory.Instance.CreateZolSprite();
    }

    protected override void UpdateBehavior(GameTime gameTime)
    {
        // Sit still while pausing between hops
        if (pauseSecondsLeft > 0)
        {
            pauseSecondsLeft = pauseSecondsLeft - gameTime.ElapsedGameTime.TotalSeconds;
            return;
        }

        WalkAndTurnRandomly(StepsBeforeTurning);

        stepsSinceLastPause++;
        if (stepsSinceLastPause >= StepsBetweenPauses)
        {
            stepsSinceLastPause = 0;
            pauseSecondsLeft = PauseSeconds;
        }
    }
}
