using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace HoleGame.State.Spaces
{
    public interface ISpace
    {
        void Initialize(Assets assets, Vector2 screensize);

        ISpace Update(GameTime gameTime, Vector2? clickLocation);

        Color GetBackgroundColor();

        void Draw(SpriteBatch sb);
    }
}
