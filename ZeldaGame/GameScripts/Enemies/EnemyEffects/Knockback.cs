using System;
using Microsoft.Xna.Framework;

namespace ZeldaGame.GameScripts.Enemies.EnemyEffects;

public class Knockback
{
    private const int KnockbackFrames = 8;   
    private const float PixelsPerFrame = 8f; 

    private Vector2 pushPerFrame = Vector2.Zero;
    private int framesLeft = 0;

    public bool IsActive
    {
        get { return framesLeft > 0; }
    }

    public void Start(Vector2 enemyCenter, Vector2 hitFromCenter)
    {
        Vector2 awayFromHit = enemyCenter - hitFromCenter;

        if (awayFromHit == Vector2.Zero)
        {
            return;
        }

        bool hitWasMostlySideways = Math.Abs(awayFromHit.X) >= Math.Abs(awayFromHit.Y);
        if (hitWasMostlySideways)
        {
            pushPerFrame = new Vector2(Math.Sign(awayFromHit.X) * PixelsPerFrame, 0);
        }
        else
        {
            pushPerFrame = new Vector2(0, Math.Sign(awayFromHit.Y) * PixelsPerFrame);
        }

        framesLeft = KnockbackFrames;
    }

    public void Stop()
    {
        framesLeft = 0;
    }

    public Vector2 Update()
    {
        if (framesLeft <= 0)
        {
            return Vector2.Zero;
        }

        framesLeft--;
        return pushPerFrame;
    }
}
