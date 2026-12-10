using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace ZeldaGame.GameScripts.Interfaces
{

    public interface IAchievement
    {
        string Id { get; }

        string DisplayText { get; }

        bool IsFinished { get; }

        void Update(float deltaSeconds);

        void Draw(SpriteBatch spriteBatch, Vector2 position, SpriteFont font, Texture2D pixel);
    }
}