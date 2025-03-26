using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;

namespace ThemisEngine.EngineUtil
{
    public class Engine : Game
    {
        private SpriteBatch _spriteBatch;
        private readonly GraphicsDeviceManager _graphics;

        private MouseState _previousMouseState;
        public BaseSpace TopSpace;

        public Engine(BaseSpace topSpace)
        {
            TopSpace = topSpace;
            _graphics = new GraphicsDeviceManager(this);
        }

        protected override void Initialize()
        {
            IsMouseVisible = true;

            _graphics.IsFullScreen = false;
            _graphics.PreferredBackBufferWidth = (int)Resources.ScreenSize.X;
            _graphics.PreferredBackBufferHeight = (int)Resources.ScreenSize.Y;
            _graphics.ApplyChanges();

            base.Initialize();
        }

        protected override void LoadContent()
        {
            _spriteBatch = new SpriteBatch(GraphicsDevice);

            Content.RootDirectory = "GameAssets";
            Resources.LoadAssets(Content);

            TopSpace.Initialize();
        }

        protected override void Update(GameTime gameTime)
        {
            TopSpace.Update(gameTime, GetClickLocation());

            base.Update(gameTime);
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

        protected override void Draw(GameTime gameTime)
        {
            //TODO: Move color to color scheme class
            GraphicsDevice.Clear(Colors.DefaultBackgroundColor);

            _spriteBatch.Begin();
            TopSpace.Draw(_spriteBatch);
            _spriteBatch.End();

            base.Draw(gameTime);
        }

    }
}
