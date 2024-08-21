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
using System.Collections.Generic;
using ThemisEngine;
using ThemisEngine.EngineUtil;

namespace HoleGame
{ //TODO: Maybe I want to have a menu implemented here, where it's drawn over the current space?
    public class GameTopLevel : Game
    {
        private SpriteBatch _spriteBatch;
        private readonly GraphicsDeviceManager _graphics;
        private Engine _engine;

        private MouseState _previousMouseState;

        public GameTopLevel()
        {
            _engine = new Engine("Nexus");

            _graphics = new GraphicsDeviceManager(this);


            GS.GState = new GameState();
            GS.GState.Worth += 100;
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

            CreateSpaces();
        }

        protected override void Update(GameTime gameTime)
        {
            _engine.Update(gameTime);

            base.Update(gameTime);
        }

        protected override void Draw(GameTime gameTime)
        {
            GraphicsDevice.Clear(Resources.DefaultBackgroundColor);

            _engine.Draw(_spriteBatch);

            base.Draw(gameTime);
        }

        private void CreateSpaces()
        {
            _engine.AddSpace(new BirthRoom());
            _engine.AddSpace(new StockMarket());
            _engine.AddSpace(new Garden());
            _engine.AddSpace(new Flip());
            _engine.AddSpace(new Dev());

            //All spaces with buttons leading to them must come before Nexus.
            _engine.AddSpace(new Nexus());
            _engine.AddSpace(new EndScreen());
        }

    }
}