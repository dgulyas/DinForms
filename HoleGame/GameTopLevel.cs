// using HoleGame.Spaces.BirthRoom;
// using HoleGame.Spaces.Dev;
// using HoleGame.Spaces.EndScreen;
// using HoleGame.Spaces.Garden;
// using HoleGame.Spaces.Nexus;
// using HoleGame.Spaces.StockMarket;
using HoleGame.Spaces.BasicWindows;
using HoleGame.Spaces.TopLevel;
using HoleGame.State;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
// using Microsoft.Xna.Framework.Input;
// using System.Collections.Generic;
using ThemisEngine;
using ThemisEngine.EngineUtil;

namespace HoleGame
{
    public class GameTopLevel : Game
    {
        private SpriteBatch _spriteBatch;
        private readonly GraphicsDeviceManager _graphics;
        private Engine _engine;

        public GameTopLevel()
        {
            var space = new TopSpace();
            _engine = new Engine(space);

            _graphics = new GraphicsDeviceManager(this);

            // GS.GState = new GameState();
            // GS.GState.Worth += 100;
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

            _engine.TopSpace.Initialize();
            _engine.TopSpace.ID = "TopSpace";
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

        // private void CreateSpaces()
        // {
        //     var x = new BasicWindow();
        //     // _engine.TopSpace.AddSpace(new BirthRoom());
        //     // _engine.TopSpace.AddSpace(new StockMarket());
        //     // _engine.TopSpace.AddSpace(new Garden());
        //     // _engine.TopSpace.AddSpace(new Flip());
        //     // _engine.TopSpace.AddSpace(new Dev());

        //     // //All spaces with buttons leading to them must come before Nexus.
        //     // _engine.TopSpace.AddSpace(new Nexus());
        //     // _engine.TopSpace.AddSpace(new EndScreen());
        // }

    }
}