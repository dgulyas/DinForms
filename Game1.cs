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
        private GraphicsDeviceManager _graphics;
        private SpriteBatch _spriteBatch;

        int screenSize = 1200;

        List<Vector2> Circles;
        Dictionary<string, Button> Buttons;
        MouseState previousMouseState;
        Vector2 Center;
        int score = 0;
        private SpriteFont _font;
        private Texture2D _circle;
        private Texture2D _square;

        public Game1()
        {
            _graphics = new GraphicsDeviceManager(this);
            Content.RootDirectory = "Content";
            IsMouseVisible = true;

            Circles = new List<Vector2>();
            Buttons = new Dictionary<string, Button>();

            Center = new Vector2(screenSize / 2, screenSize / 2);
        }

        protected override void Initialize()
        {
            SetupGraphics();

            base.Initialize();
        }

        private void SetupGraphics()
        {
            _graphics.IsFullScreen = false;
            _graphics.PreferredBackBufferWidth = screenSize;
            _graphics.PreferredBackBufferHeight = screenSize;
            _graphics.ApplyChanges();
        }

        protected override void LoadContent()
        {
            _spriteBatch = new SpriteBatch(GraphicsDevice);

            _font = Content.Load<SpriteFont>("Font1");
            _circle = Content.Load<Texture2D>("Circle");
            _square = Content.Load<Texture2D>("Square");

            var button = new Button(_square, new Rectangle(15, 80, 220, 100), default, _font, "Buy Mother\nW: 100");
            Buttons.Add("BuyMother", button);
            button.Click += AddMother;
        }

        public void AddMother(object sender, EventArgs e)
        {
            score += 1;
        }

        protected override void Update(GameTime gameTime)
        {
            var mouseState = Mouse.GetState();

            var holeRad = _circle.Height / 2;

            if (previousMouseState.LeftButton == ButtonState.Released && mouseState.LeftButton == ButtonState.Pressed)
            {
                var clickLocation = new Vector2(mouseState.X, mouseState.Y);
                foreach (var b in Buttons.Values)
                {
                    if (b.ContainsPoint(clickLocation))
                    {
                        b.ClickButton();
                    }
                }
                if (Vector2.Distance(clickLocation, Center) > holeRad)
                {
                    Circles.Add(clickLocation);
                }
            }

            score += Circles.Count(c => Vector2.Distance(c, Center) < holeRad);
            Circles.RemoveAll(c => Vector2.Distance(c, Center) < holeRad);
            for (int i = 0; i < Circles.Count; i++)
            {
                var circle = Circles[i];

                var dir = Center - circle;
                dir.Normalize();

                Circles[i] += dir * 2;
            }

            previousMouseState = mouseState;

            base.Update(gameTime);
        }

        protected override void Draw(GameTime gameTime)
        {
            GraphicsDevice.Clear(Color.Black);

            _spriteBatch.Begin();
            foreach (var p in Circles)
            {
                _spriteBatch.DrawCircle(p, 20, 20, Color.Orange);
            }
            foreach (var b in Buttons.Values)
            {
                b.Draw(_spriteBatch);
            }

            var textureCenter = new Vector2(_circle.Width / 2, _circle.Height / 2);
            _spriteBatch.Draw(_circle, Center, null, Color.Orange, 0f, textureCenter, 1f, SpriteEffects.None, 1f);
            _spriteBatch.DrawString(_font, $"Worth: {score}", new Vector2(15, 15), Color.Orange);
            _spriteBatch.End();

            base.Draw(gameTime);
        }
    }
}