using HoleGame.State;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace HoleGame.Spaces
{
    public interface ISpace
    {
        string SpaceTitle { get; }

        Resources.SpaceID ID { get; }

        void Initialize(GameState gs);

        void Update(GameTime gameTime, Vector2? clickLocation);

        //spriteBatch.Begin() will already have been called
        //when it's passed into Draw.
        void Draw(SpriteBatch sb);
    }
}
