using HoleGame.Spaces;
using HoleGame.Spaces.BirthRoom;
using HoleGame.Spaces.Garden;
using HoleGame.Spaces.Nexus;
using HoleGame.Spaces.StockMarket;
using HoleGame.State;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;

namespace HoleGame
{ //TODO: Maybe I want to have a menu implemented here, where it's drawn over the current space?
    public class GameTopLevel : Game
    {
        private SpriteBatch _spriteBatch;
        private readonly GraphicsDeviceManager _graphics;
        private readonly Resources _resources;

        private readonly int screenSize = 1500;
        private ISpace _activeSpace;
        private readonly GameState _gState;

        private MouseState _previousMouseState;

        public GameTopLevel()
        {
            _resources = new Resources();
            _graphics = new GraphicsDeviceManager(this);
            _gState = new GameState(new Vector2(screenSize, screenSize))
            {
                Spaces = []
            };

            _gState.Worth += 100;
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
            _resources.LoadAssets(Content);

            ISpace space = new Nexus();
            space.Initialize(_resources, _gState);
            _gState.Spaces.Add(SpaceNames.Nexus, space);

            space = new BirthRoom();
            space.Initialize(_resources, _gState);
            _gState.Spaces.Add(SpaceNames.BirthRoom, space);

            space = new StockMarket();
            space.Initialize(_resources, _gState);
            _gState.Spaces.Add(SpaceNames.StockMarket, space);

            space = new Garden();
            space.Initialize(_resources, _gState);
            _gState.Spaces.Add(SpaceNames.Garden, space);

            _activeSpace = _gState.Spaces[SpaceNames.Nexus];
        }

        protected override void Update(GameTime gameTime)
        {
            var newSpace = _activeSpace.Update(gameTime, GetClickLocation());
            if (newSpace != null)
            {
                _activeSpace = newSpace;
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
            GraphicsDevice.Clear(_activeSpace.GetBackgroundColor());

            _spriteBatch.Begin();
            _activeSpace.Draw(_spriteBatch);
            _spriteBatch.End();

            base.Draw(gameTime);
        }
    }
}