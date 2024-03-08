using HoleGame.Common;
using HoleGame.State;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System;

namespace HoleGame.Spaces.Garden
{
    internal class Flip : BaseSpace, ISpace
    {
        public string SpaceTitle => "Chance";
        public Resources.SpaceID ID => Resources.SpaceID.Flip;

        private HeaderBar _headerBar;
        private NumberPicker _costPicker;

        private Random _rand = new Random();
        private bool _flipResult = true;

        public new void Draw(SpriteBatch sb)
        {
            base.Draw(sb);

            _costPicker.Draw(sb);
            _headerBar.Draw(sb);

            var color = _flipResult ? Color.Green : Color.Red;
            var textureCenter = new Vector2(Resources.Circle.Width / 2, Resources.Circle.Height / 2);
            sb.Draw(Resources.Circle, Resources.ScreenSize / 2 + Vector2.UnitY * 150, null, color,
                0f, textureCenter, 1f, SpriteEffects.None, 1f);
        }

        public new void Initialize(GameState gs)
        {
            _gState = gs;

            _headerBar = new HeaderBar(_gState, SpaceTitle);
            _headerBar.Initialize();

            var buttonValues = new int[] { -1000, -10, 10, 1000 };
            _costPicker = new NumberPicker(new Vector2(500, 500), 10, buttonValues, "Flip Cost: {0}W", 1);

            var b = new Button("Flip Coin", new Vector2(0, Resources.ScreenSize.Y / 2));
            b.CenterHorizontally((int)Resources.ScreenSize.X / 2);
            b.Click += (a, b) => ClickFlipButton();
            _buttons.Add(b);
        }

        public void Update(GameTime gameTime, Vector2? clickLocation)
        {
            base.Update(clickLocation);
            _costPicker.Update(clickLocation);
            _headerBar.Update(clickLocation);
        }

        private void ClickFlipButton()
        {
            if (_gState.Worth >= _costPicker.Number)
            {
                _flipResult = _rand.NextDouble() >= 0.5;
                if (_flipResult)
                {
                    _gState.Worth += _costPicker.Number;
                }
                else
                {
                    _gState.Worth -= _costPicker.Number;
                }
            }
        }

    }
}
