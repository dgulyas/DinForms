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

        private readonly GameState _gState;

        private MouseState _previousMouseState;

        public GameTopLevel()
        {
            _graphics = new GraphicsDeviceManager(this);
            _gState = new GameState();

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
            _graphics.PreferredBackBufferWidth = (int)Resources.ScreenSize.X;
            _graphics.PreferredBackBufferHeight = (int)Resources.ScreenSize.Y;
            _graphics.ApplyChanges();
        }

        protected override void LoadContent()
        {
            _spriteBatch = new SpriteBatch(GraphicsDevice);

            Content.RootDirectory = "GameAssets";
            Resources.LoadAssets(Content);

            CreateSpaces();
        }

        protected override void Update(GameTime gameTime)
        {
            //TODO: have the individual spaces set the active space if
            //they want to navigate to a different one.
            foreach(var space in _gState.Spaces.Values)
            {
                if(space.ID == _gState.ActiveSpace)
                {
                    var newSpaceID = space.Update(gameTime, GetClickLocation());
                    if (newSpaceID != null)
                    {
                        _gState.ActiveSpace = newSpaceID.ID;
                    }
                }
                else
                {
                    space.Update(gameTime, null);
                }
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
            GraphicsDevice.Clear(Resources.DefaultBackgroundColor);

            _spriteBatch.Begin();
            _gState.Spaces[_gState.ActiveSpace].Draw(_spriteBatch);
            _spriteBatch.End();

            base.Draw(gameTime);
        }

        private void CreateSpaces()
        {
            CreateSpace(new BirthRoom());
            CreateSpace(new StockMarket());
            CreateSpace(new Garden());
            CreateSpace(new Flip());

            //Must be last, or else nexus won't have all the space buttons
            CreateSpace(new Nexus());
        }

        private void CreateSpace(ISpace space)
        {
            space.Initialize(_gState);
            _gState.Spaces.Add(space.ID, space);
        }
    }
}