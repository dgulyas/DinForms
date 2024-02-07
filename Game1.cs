using HoleGame.Common;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using MonoTest.Common;
using System;
using System.Collections.Generic;
using System.Linq;

namespace HoleGame
{
    public class Game1 : Game
    {
        private SpriteBatch _spriteBatch;
        private GraphicsDeviceManager _graphics;

        int screenSize = 1200;

        List<Vector2> _circles;
        Dictionary<string, Button> _buttons;
        MouseState previousMouseState;
        Vector2 _screenCenter;
        int score = 0;

        Assets _assets;

        public Game1()
        {
            _assets = new Assets();
            _graphics = new GraphicsDeviceManager(this);

            _circles = new List<Vector2>();
            _buttons = new Dictionary<string, Button>();
            _screenCenter = new Vector2(screenSize / 2, screenSize / 2);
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
            CreateInterface();
        }

        private void CreateInterface()
        {
            var button = new Button(_assets.Square, new Rectangle(15, 80, 220, 100), default, _assets.Font, "Buy Mother\n100W");
            _buttons.Add("BuyMother", button);
            button.Click += AddMother;
        }

        public void AddMother(object sender, EventArgs e)
        {
            score += 1;
            //TODO: Add mother logic
        }

        protected override void Update(GameTime gameTime)
        {
            var mouseState = Mouse.GetState();

            var holeRad = _assets.Circle.Height / 2;

            if (previousMouseState.LeftButton == ButtonState.Released && mouseState.LeftButton == ButtonState.Pressed)
            {
                var clickLocation = new Vector2(mouseState.X, mouseState.Y);
                foreach (var b in _buttons.Values)
                {
                    if (b.ContainsPoint(clickLocation))
                    {
                        b.ClickButton();
                    }
                }
                if (Vector2.Distance(clickLocation, _screenCenter) > holeRad)
                {
                    _circles.Add(clickLocation);
                }
            }

            score += _circles.Count(c => Vector2.Distance(c, _screenCenter) < holeRad);
            _circles.RemoveAll(c => Vector2.Distance(c, _screenCenter) < holeRad);
            for (int i = 0; i < _circles.Count; i++)
            {
                var circle = _circles[i];

                var dir = _screenCenter - circle;
                dir.Normalize();

                _circles[i] += dir * 2;
            }

            previousMouseState = mouseState;

            base.Update(gameTime);
        }

        protected override void Draw(GameTime gameTime)
        {
            GraphicsDevice.Clear(Color.Black);

            _spriteBatch.Begin();
            foreach (var p in _circles)
            {
                _spriteBatch.DrawCircle(p, 20, 20, Color.Orange);
            }
            foreach (var b in _buttons.Values)
            {
                b.Draw(_spriteBatch);
            }

            var textureCenter = new Vector2(_assets.Circle.Width / 2, _assets.Circle.Height / 2);
            _spriteBatch.Draw(_assets.Circle, _screenCenter, null, Color.Orange, 0f, textureCenter, 1f, SpriteEffects.None, 1f);
            _spriteBatch.DrawString(_assets.Font, $"Worth: {score}", new Vector2(15, 15), Color.Orange);
            _spriteBatch.End();

            base.Draw(gameTime);
        }
    }
}