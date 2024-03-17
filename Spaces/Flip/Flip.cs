using HoleGame.Common;
using HoleGame.Common.Enums;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System;

namespace HoleGame.Spaces.Garden
{
    internal class Flip : BaseSpace, ISpace
    {
        public string SpaceTitle => "Chance";
        public SpaceID ID => SpaceID.Flip;

        private Random _rand = new Random();
        private bool _flipResult = true;

        public new void Draw(SpriteBatch sb)
        {
            base.Draw(sb);

            var color = _flipResult ? Color.Green : Color.Red;
            var textureCenter = new Vector2(Resources.Circle.Width / 2, Resources.Circle.Height / 2);
            sb.Draw(Resources.Circle, Resources.ScreenSize / 2 + Vector2.UnitY * 150, null, color,
                0f, textureCenter, 1f, SpriteEffects.None, 1f);
        }

        public void Initialize()
        {
            var hBar = new HeaderBar(SpaceTitle);
            AddControl(hBar);

            var buttonValues = new int[] { -1000, -10, 10, 1000 };
            var costPicker = new NumberPicker(new Vector2(500, 500), 10, buttonValues, "Flip Cost: {0}W", 1);
            AddControl(costPicker);

            var b = new Button("Flip Coin", new Vector2(0, Resources.ScreenSize.Y / 2));
            b.CenterHorizontally((int)Resources.ScreenSize.X / 2);
            b.Click += (a, b) => ClickFlipButton(costPicker);
            AddControl(b);
        }

        private void ClickFlipButton(NumberPicker np)
        {
            if (Resources.GState.Worth >= np.Number)
            {
                _flipResult = _rand.NextDouble() >= 0.5;
                if (_flipResult)
                {
                    Resources.GState.Worth += np.Number;
                }
                else
                {
                    Resources.GState.Worth -= np.Number;
                }
            }
        }

    }
}
