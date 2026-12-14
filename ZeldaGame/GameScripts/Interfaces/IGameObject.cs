using Microsoft.Xna.Framework;

namespace ZeldaGame.GameScripts.Interfaces;

public interface IGameObject
{
    void Draw(GameTime gameTime);

    void Update(GameTime gameTime);
}