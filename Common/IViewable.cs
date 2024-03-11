using Microsoft.Xna.Framework.Graphics;

namespace HoleGame.Common
{
    public interface IViewable
    {
        //spriteBatch.Begin() will already have been called
        //when it's passed into Draw.
        void Draw(SpriteBatch sb);
    }
}
