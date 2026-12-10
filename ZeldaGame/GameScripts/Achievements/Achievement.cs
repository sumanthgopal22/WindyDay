using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ZeldaGame.GameScripts.Interfaces;

namespace ZeldaGame.GameScripts.Achievements
{
    public class Achievement : IAchievement
    {
        public const float DefaultLifetime = 3.0f;
        public const float ToastWidth = 360f;
        public const float ToastHeight = 48f;

        private const float Padding = 12f;

        public string Id { get; }
        public string DisplayText { get; }

        public float Age { get; private set; }
        public float Lifetime { get; }
        public bool IsFinished => Age >= Lifetime;

        public Achievement(string id, string displayText, float lifetime = DefaultLifetime)
        {
            Id = id;
            DisplayText = displayText;
            Lifetime = lifetime;
        }

        public void Update(float deltaSeconds)
        {
            Age += deltaSeconds;
        }

        public void Draw(SpriteBatch spriteBatch, Vector2 position, SpriteFont font, Texture2D pixel)
        {
            if (font == null || pixel == null) return;

            Rectangle rect = new Rectangle(
                (int)position.X,
                (int)position.Y,
                (int)ToastWidth,
                (int)ToastHeight
            );

            spriteBatch.Draw(pixel, rect, Color.White);

            Vector2 textPos = new Vector2(position.X + Padding, position.Y + Padding);
            spriteBatch.DrawString(font, DisplayText, textPos, Color.Black);
        }
    }
}