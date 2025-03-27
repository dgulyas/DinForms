using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace ThemisEngine.EngineUtil
{
    public class Engine : Game
    {
        private SpriteBatch _spriteBatch;
        private readonly GraphicsDeviceManager _graphics;

        private MouseInput _previousMouseInput;
        public BaseSpace TopSpace;

        public Engine(BaseSpace topSpace)
        {
            TopSpace = topSpace;
            _graphics = new GraphicsDeviceManager(this);
        }

        protected override void Initialize()
        {
            IsMouseVisible = true;
            _previousMouseInput = new MouseInput();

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
            var newMouseInput = new MouseInput(_previousMouseInput);
            TopSpace.Update(gameTime, newMouseInput);
            _previousMouseInput = newMouseInput;

            base.Update(gameTime);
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
