using HoleGame.Shared;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace HoleGame.Spaces
{
    public interface ISpace
    {
        void Initialize(Assets assets, GameState gs);

        ISpace Update(GameTime gameTime, Vector2? clickLocation);

        Color GetBackgroundColor();

        void Draw(SpriteBatch sb);
    }
}
