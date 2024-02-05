using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using MonoTest.Common;
using System.Collections.Generic;
using System.Linq;
using static System.Net.Mime.MediaTypeNames;

namespace HoleGame
{
    public class Game1 : Game
    {
        private GraphicsDeviceManager _graphics;
        private SpriteBatch _spriteBatch;

        int screenSize = 1200;

        List<Vector2> circles;
        MouseState previousMouseState;
        Vector2 Center;
        int score = 0;
        private SpriteFont _font;
        private Texture2D _circle;

        public Game1()
        {
            _graphics = new GraphicsDeviceManager(this);
            Content.RootDirectory = "Content";
            IsMouseVisible = true;

            circles = new List<Vector2>();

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
        }

        protected override void Update(GameTime gameTime)
        {
            var mouseState = Mouse.GetState();

            var holeRad = _circle.Height / 2;

            if (previousMouseState.LeftButton == ButtonState.Released && mouseState.LeftButton == ButtonState.Pressed)
            {
                if (Vector2.Distance(new Vector2(mouseState.X, mouseState.Y), Center) > holeRad)
                {
                    circles.Add(new Vector2(mouseState.X, mouseState.Y));
                }
            }

            score += circles.Count(c => Vector2.Distance(c, Center) < holeRad);
            circles.RemoveAll(c => Vector2.Distance(c, Center) < holeRad);
            for (int i = 0; i < circles.Count; i++)
            {
                var circle = circles[i];

                var dir = Center - circle;
                dir.Normalize();

                circles[i] += dir * 2;
            }

            previousMouseState = mouseState;

            base.Update(gameTime);
        }

        protected override void Draw(GameTime gameTime)
        {
            GraphicsDevice.Clear(Color.Black);

            _spriteBatch.Begin();
            foreach (var p in circles)
            {
                _spriteBatch.DrawCircle(p, 20, 20, Color.Orange);
            }

            var textureCenter = new Vector2(_circle.Width / 2, _circle.Height / 2);
            _spriteBatch.Draw(_circle, Center, null, Color.Orange, 0f, textureCenter, 1f, SpriteEffects.None, 1f);
            _spriteBatch.DrawString(_font, $"Score: {score}", new Vector2(15, 15), Color.Orange);
            _spriteBatch.End();

            base.Draw(gameTime);
        }
    }
}