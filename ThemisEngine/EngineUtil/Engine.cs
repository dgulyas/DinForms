using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using ThemisEngine.Interfaces;

namespace ThemisEngine.EngineUtil
{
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

        //TODO: I think the space needs to get the engine reference??
        // public void AddSpace(ISpace space, string? ID = null)
        // {
        //     space.Initialize(this);
        //     space.ID = ID ?? space.ID;
        //     EngineState.Spaces.Add(space.ID, space);
        // }
    }
}
