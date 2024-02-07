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
        List<Vector2> _mothers;
        Dictionary<string, Button> _buttons;
        MouseState previousMouseState;
        Vector2 _screenCenter;
        int _score = 0;
        double _birthTimer;
        readonly double _birthInterval = 8500; //milliseconds

        Assets _assets;

        public Game1()
        {
            _assets = new Assets();
            _graphics = new GraphicsDeviceManager(this);

            _circles = new List<Vector2>();
            _mothers = new List<Vector2>();
            _buttons = new Dictionary<string, Button>();
            _screenCenter = new Vector2(screenSize / 2, screenSize / 2);
            _birthTimer = _birthInterval;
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
            var button = new Button(_assets.Square, new Vector2(15, 80), _assets.Font, $"Buy Mother\n{MotherCost()}W");
            _buttons.Add("BuyMother", button);
            button.Click += AddMother;
        }

        public void AddMother(object sender, EventArgs e)
        {
            var cost = MotherCost();
            if(_score < cost)
            {
                return;
            }

            _score -= cost;
            var angle = 29 * _mothers.Count;
            _mothers.Add(_screenCenter + new Vector2((float)Math.Cos(angle), (float)Math.Sin(angle)) * (screenSize / 3));
            _buttons["BuyMother"].SetText($"Buy Mother\n{MotherCost()}W");
        }

        public int MotherCost()
        {
            return _mothers.Count * _mothers.Count;
        }

        protected override void Update(GameTime gameTime)
        {
            _birthTimer -= gameTime.ElapsedGameTime.TotalMilliseconds;
            if( _birthTimer < 0)
            {
                foreach (var m in _mothers)
                {
                    _circles.Add(new Vector2(m.X, m.Y));
                }
                _birthTimer = _birthInterval + _birthTimer;
            }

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

            _score += _circles.Count(c => Vector2.Distance(c, _screenCenter) < holeRad);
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
            foreach (var m in _mothers)
            {
                _spriteBatch.DrawCircle(m, 20, 20, Color.OrangeRed);
            }

            var textureCenter = new Vector2(_assets.Circle.Width / 2, _assets.Circle.Height / 2);
            _spriteBatch.Draw(_assets.Circle, _screenCenter, null, Color.Orange, 0f, textureCenter, 1f, SpriteEffects.None, 1f);
            _spriteBatch.DrawString(_assets.Font, $"Worth: {_score}", new Vector2(15, 15), Color.Orange);
            _spriteBatch.End();

            base.Draw(gameTime);
        }
    }
}