using HoleGame.Spaces.BirthRoom;
using HoleGame.Spaces.Dev;
using HoleGame.Spaces.EndScreen;
using HoleGame.Spaces.Garden;
using HoleGame.Spaces.Nexus;
using HoleGame.Spaces.StockMarket;
using HoleGame.State;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using ThemisEngine;

namespace HoleGame
{ //TODO: Maybe I want to have a menu implemented here, where it's drawn over the current space?
    public class GameTopLevel : Game
    {
        private SpriteBatch _spriteBatch;
        private readonly GraphicsDeviceManager _graphics;

        private MouseState _previousMouseState;

        public GameTopLevel()
        {
            _graphics = new GraphicsDeviceManager(this);
            GS.GState = new GameState();

            GS.GState.Worth += 100;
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
            foreach (var space in GS.GState.Spaces.Values)
            {
                if (space.ID == GS.GState.ActiveSpace)
                {
                    space.Update(gameTime, GetClickLocation());
                }
                else
                {
                    space.Update(gameTime, null);
                }
            }
            if (GS.GState.NextActiveSpace.HasValue)
            {
                GS.GState.ActiveSpace = GS.GState.NextActiveSpace.Value;
                GS.GState.NextActiveSpace = null;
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
            GS.GState.Spaces[GS.GState.ActiveSpace].Draw(_spriteBatch);
            _spriteBatch.End();

            base.Draw(gameTime);
        }

        private void CreateSpaces()
        {
            CreateSpace(new BirthRoom());
            CreateSpace(new StockMarket());
            CreateSpace(new Garden());
            CreateSpace(new Flip());
            CreateSpace(new Dev());

            //All spaces with buttons leading to them must come before Nexus.
            CreateSpace(new Nexus());
            CreateSpace(new EndScreen());
        }

        public void CreateSpace(ISpace space)
        {
            space.Initialize();
            GS.GState.Spaces.Add(space.ID, space);
        }
    }
}