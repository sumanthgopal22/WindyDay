using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using MonoGameLibrary;
using ZeldaGame.GameScripts.Common;
using ZeldaGame.GameScripts.Interfaces;

namespace ZeldaGame.GameScripts.Sprites;

public class EnemySpriteFactory
{
    private Texture2D dungeonEnemies;
    private Texture2D bossEnemies;
    private Texture2D enemyDeathEffect;
    public static EnemySpriteFactory Instance { get; } = new EnemySpriteFactory();

    private EnemySpriteFactory() { }

    public void LoadTextures()
    {
        // Load enemy spritesheets
        dungeonEnemies = Core.Content.Load<Texture2D>("spritesheets/Dungeon_Enemies");
        bossEnemies = Core.Content.Load<Texture2D>("spritesheets/Boss_Enemies");
        enemyDeathEffect = Core.Content.Load<Texture2D>("spritesheets/EnemyDeathEffect");
    }

    // Enemy Effects //

    public ISprite CreateEnemyDeathEffectSprite()
    {
        Rectangle[] deathSourceRectangles =
        [
            new Rectangle(0, 0, 15, 16),
            new Rectangle(16, 0, 15, 16),
            new Rectangle(32, 0, 15, 16),
            new Rectangle(48, 0, 15, 16)
        ];
        double deathFrameDuration = 0.075;

        return new AnimatedSprite(enemyDeathEffect, deathSourceRectangles, deathFrameDuration);
    }

    // Dungeon Enemies //
    
    public ISprite CreateGelSprite()
    {
        // Extract gel frames from spritesheet and set a frame duration
        Rectangle[] gelSourceRectangles = [new Rectangle(1, 11, 8, 16), new Rectangle(10, 11, 8, 16)];
        double gelFrameDuration = 0.1;

        // Return the animated gel sprite
        return new AnimatedSprite(dungeonEnemies, gelSourceRectangles, gelFrameDuration);
    }

    public ISprite CreateKeeseSprite()
    {
        // Extract keese frames from spritesheet and set a frame duration
        Rectangle[] keeseSourceRectangles = [new Rectangle(183, 11, 16, 16), new Rectangle(200, 11, 16, 16)];
        double keeseFrameDuration = 0.1;

        // Return the animated keese sprite
        return new AnimatedSprite(dungeonEnemies, keeseSourceRectangles, keeseFrameDuration);
    }

    public ISprite CreateGoriyaSprite(SpriteDirection direction)
    {
        // Extract goriya frames from spritesheet and set a frame duration
        // Up and down only have one frame each, so animate by alternating between the original and a flipped copy
        Rectangle[] goriyaDownSourceRectangles = [new Rectangle(224, 11, 13, 16), new Rectangle(224, 11, 13, 16)];
        Rectangle[] goriyaUpSourceRectangles = [new Rectangle(241, 11, 13, 16), new Rectangle(241, 11, 13, 16)];
        SpriteEffects[] goriyaFlipEffects = [SpriteEffects.None, SpriteEffects.FlipHorizontally];
        Rectangle[] goriyaSideSourceRectangles = [new Rectangle(257, 11, 13, 16), new Rectangle(275, 12, 14, 16)];
        double goriyaFrameDuration = 0.1;

        // Return the animated goriya sprite for the direction it is facing
        if (direction == SpriteDirection.Down)
        {
            return new AnimatedSprite(dungeonEnemies, goriyaDownSourceRectangles, goriyaFrameDuration, goriyaFlipEffects);
        }
        else if (direction == SpriteDirection.Up)
        {
            return new AnimatedSprite(dungeonEnemies, goriyaUpSourceRectangles, goriyaFrameDuration, goriyaFlipEffects);
        }
        else if (direction == SpriteDirection.Left)
        {
            // The spritesheet only has right-facing frames, so flip them to face left
            return new AnimatedSprite(dungeonEnemies, goriyaSideSourceRectangles, goriyaFrameDuration, SpriteEffects.FlipHorizontally);
        }
        else
        {
            return new AnimatedSprite(dungeonEnemies, goriyaSideSourceRectangles, goriyaFrameDuration);
        }
    }

    public ISprite CreateWallMasterSprite()
    {
        // Extract wall master frames from spritesheet and set a frame duration
        Rectangle[] wallMasterSourceRectangles = [new Rectangle(393, 11, 16, 16), new Rectangle(410, 12, 14, 15)];
        double wallMasterFrameDuration = 0.1;

        // Return the animated wall master sprite
        return new AnimatedSprite(dungeonEnemies, wallMasterSourceRectangles, wallMasterFrameDuration);
    }

    public ISprite CreateStalfosSprite()
    {
        // Extract stalfos frames from spritesheet and set a frame duration
        // Stalfos only has one frame, so animate by alternating between the original and a flipped copy
        Rectangle[] stalfosSourceRectangles = [new Rectangle(2, 59, 15, 16), new Rectangle(2, 59, 15, 16)];
        SpriteEffects[] stalfosFlipEffects = [SpriteEffects.None, SpriteEffects.FlipHorizontally];
        double stalfosFrameDuration = 0.2;

        // Return the animated stalfos sprite
        return new AnimatedSprite(dungeonEnemies, stalfosSourceRectangles, stalfosFrameDuration, stalfosFlipEffects);
    }

    public ISprite CreateZolSprite()
    {
        // Extract zol frames from spritesheet and set a frame duration
        Rectangle[] zolSourceRectangles = [new Rectangle(77, 11, 16, 16), new Rectangle(94, 11, 16, 16)];
        double zolFrameDuration = 0.1;

        // Return the animated zol sprite
        return new AnimatedSprite(dungeonEnemies, zolSourceRectangles, zolFrameDuration);
    }

    // Boss Enemies //

    public ISprite CreateAquamentusSprite()
    {
        // Extract aquamentus frames from spritesheet and set a frame duration
        Rectangle[] aquamentusSourceRectangles = [new Rectangle(1, 11, 24, 32), new Rectangle(26, 11, 24, 32)];
        double aquamentusFrameDuration = 0.1;

        // Return the animated aquamentus sprite
        return new AnimatedSprite(bossEnemies, aquamentusSourceRectangles, aquamentusFrameDuration);
    }

    public ISprite CreateFireballSprite()
    {
        // Extract fireball frames from spritesheet and set a frame duration
        Rectangle[] fireballSourceRectangles = [new Rectangle(101, 14, 8, 10), new Rectangle(110, 14, 8, 10), new Rectangle(119, 14, 8, 10), new Rectangle(128, 14, 8, 10)];
        double fireballFrameDuration = 0.05;

        // Return the animated fireball sprite
        return new AnimatedSprite(bossEnemies, fireballSourceRectangles, fireballFrameDuration);
    }

    public ISprite CreateDodongoSprite(SpriteDirection direction)
    {
        // Extract dodongo frames from spritesheet and set a frame duration
        // Up and down only have one walking frame each, so animate by alternating between the original and a flipped copy
        Rectangle[] dodongoDownSourceRectangles = [new Rectangle(1, 58, 15, 16), new Rectangle(1, 58, 15, 16)];
        Rectangle[] dodongoUpSourceRectangles = [new Rectangle(35, 58, 16, 16), new Rectangle(35, 58, 16, 16)];
        SpriteEffects[] dodongoFlipEffects = [SpriteEffects.None, SpriteEffects.FlipHorizontally];
        Rectangle[] dodongoSideSourceRectangles = [new Rectangle(69, 58, 28, 16), new Rectangle(102, 58, 28, 16)];
        double dodongoFrameDuration = 0.2;

        if (direction == SpriteDirection.Down)
        {
            return new AnimatedSprite(bossEnemies, dodongoDownSourceRectangles, dodongoFrameDuration, dodongoFlipEffects);
        }
        else if (direction == SpriteDirection.Up)
        {
            return new AnimatedSprite(bossEnemies, dodongoUpSourceRectangles, dodongoFrameDuration, dodongoFlipEffects);
        }
        else if (direction == SpriteDirection.Left)
        {
            return new AnimatedSprite(bossEnemies, dodongoSideSourceRectangles, dodongoFrameDuration, SpriteEffects.FlipHorizontally);
        }
        else
        {
            return new AnimatedSprite(bossEnemies, dodongoSideSourceRectangles, dodongoFrameDuration);
        }
    }

    public ISprite CreateDodongoBloatedSprite(SpriteDirection direction)
    {
        if (direction == SpriteDirection.Down)
        {
            return new AnimatedSprite(bossEnemies, [new Rectangle(18, 58, 16, 16)], 1.0);
        }
        else if (direction == SpriteDirection.Up)
        {
            return new AnimatedSprite(bossEnemies, [new Rectangle(52, 58, 16, 16)], 1.0);
        }
        else if (direction == SpriteDirection.Left)
        {
            return new AnimatedSprite(bossEnemies, [new Rectangle(135, 58, 32, 16)], 1.0, SpriteEffects.FlipHorizontally);
        }
        else
        {
            return new AnimatedSprite(bossEnemies, [new Rectangle(135, 58, 32, 16)], 1.0);
        }
    }
}
