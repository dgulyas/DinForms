using HoleGame.State;
using HoleGame.State.Spaces;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;

namespace HoleGame
{
    public class Game1 : Game
    {
        private SpriteBatch _spriteBatch;
        private GraphicsDeviceManager _graphics;
        private Assets _assets;

        private int screenSize = 1500;
        private ISpace _space;
        private GlobalState _gState;

        private MouseState _previousMouseState;

        public Game1()
        {
            _assets = new Assets();
            _graphics = new GraphicsDeviceManager(this);
            _gState = new GlobalState(new Vector2(screenSize, screenSize));
        }

        protected override void Initialize()
        {
            SetupGraphics();

            base.Initialize();
        }

        private void SetupGraphics()
        {
            IsMouseVisible = true;

            _graphics.IsFullScreen = false;
            _graphics.PreferredBackBufferWidth = screenSize;
            _graphics.PreferredBackBufferHeight = screenSize;
            _graphics.ApplyChanges();
        }

        protected override void LoadContent()
        {
            _spriteBatch = new SpriteBatch(GraphicsDevice);

            Content.RootDirectory = "Content";
            _assets.LoadAssets(Content);

            _space = new BirthRoom();
            _space.Initialize(_assets, _gState);
        }

        protected override void Update(GameTime gameTime)
        {
            var newSpace = _space.Update(gameTime, GetClickLocation());
            if (newSpace != null)
            {
                _space = newSpace;
            }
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
            GraphicsDevice.Clear(_space.GetBackgroundColor());

            _space.Draw(_spriteBatch);
            base.Draw(gameTime);
        }
    }
}