using HoleGame.State;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace HoleGame.Spaces
{
    public interface ISpace
    {
        string SpaceTitle {  get; }

        Resources.SpaceID ID { get; }

        void Initialize(GameState gs);

        ISpace Update(GameTime gameTime, Vector2? clickLocation);

        void Draw(SpriteBatch sb);
    }
}
