using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;

namespace ThemisEngine.EngineUtil
{
    //TODO: Can the engine inherit from Game, instead of a class in the user made game project?
    public class Engine
    {
        private MouseState _previousMouseState;
        public BaseSpace TopSpace;

        public Engine(BaseSpace topSpace)
        {
            TopSpace = topSpace;
        }

        public void Update(GameTime gameTime)
        {
            TopSpace.Update(gameTime, GetClickLocation());
        }

        private Vector2? GetClickLocation()
        {
            Vector2? clickLocation = null;

            var mouseState = Mouse.GetState();
            if (_previousMouseState.LeftButton == ButtonState.Released && mouseState.LeftButton == ButtonState.Pressed)
            {
                clickLocation = new Vector2(mouseState.X, mouseState.Y);
            }
            _previousMouseState = mouseState;
            return clickLocation;
        }

        public void Draw(SpriteBatch spriteBatch)
        {
            spriteBatch.Begin();
            TopSpace.Draw(spriteBatch);
            spriteBatch.End();
        }

    }
}
