using HoleGame.State;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace HoleGame.Common
{
    internal class MessageBox
    {
        //private GameState _gState;
        private Button _okButton;
        private Text _text;
        private Rectangle _box;

        private static readonly int xBorder = 10;
        private static readonly int yBorder = 6;

        public MessageBox(string message)
        {
            var horCenter = (int)Resources.ScreenSize.X / 2;
            _text = new Text(new Vector2(), message);
            _text.CenterHorizontally(horCenter);

            _okButton = new Button("Ok", new Vector2(0, _text.Bottom + 10));
            _okButton.CenterHorizontally(horCenter);

            //TODO: Make both text and buttons have the same interface for getting size.
            var maxWidth = _text.TextSize.X > _okButton.Rect.Width ? _text.TextSize.X : _okButton.Rect.Width;
            var boxWidth = (int)maxWidth + xBorder * 2;
            var boxHeight = (int)(_okButton.Rect.Bottom - _text.Position.Y) + 2 * yBorder;
            var boxX = horCenter - boxWidth / 2;
            var boxY = (int)(Resources.ScreenSize.Y / 2) - (boxHeight / 2);

            _box = new Rectangle(boxX, boxY, boxWidth, boxHeight);


        }

        public bool Update(Vector2? clickLocation)
        {
            if (clickLocation.HasValue)
            {
                if (_okButton.ContainsPoint(clickLocation.Value))
                {
                    return true;
                }
            }
            return false;
        }

        public void Draw(SpriteBatch sb)
        {
            sb.Draw(Resources.Square, _box, Color.OrangeRed);

            _okButton.Draw(sb);
            _text.Draw(sb);
        }

    }
}
