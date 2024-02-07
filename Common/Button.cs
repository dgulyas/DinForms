using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System;

namespace HoleGame.Common
{
    internal class Button
    {
        private Texture2D _texture;
        private Rectangle _rectangle;
        private Color _color;

        private SpriteFont _font;
        private string _text;
        private Color _textColor;
        private Vector2 _textPosition;
        public event EventHandler Click;

        public Button(Texture2D texture, Rectangle rectangle, Color buttonColor = default, SpriteFont font = null, string text = null, Color txtColor = default)
        {
            _texture = texture;
            _rectangle = rectangle;
            _color = buttonColor == default ? Color.Orange : buttonColor;

            _font = font;
            _text = text;
            _textColor = txtColor == default ? Color.Red : buttonColor;
            if(_text != null)
            {
                _textPosition = new Vector2(_rectangle.X + 10, _rectangle.Y + 5);
            }
        }

        public void ClickButton()
        {
            Click?.Invoke(null, null);
        }

        public bool ContainsPoint(Vector2 point)
        {
            return _rectangle.Contains(point);
        }

        public void SetText(string text)
        {
            _text = text;
        }

        public void Draw(SpriteBatch sb)
        {
            sb.Draw(_texture, _rectangle, _color);
            if(_text != null && _font != null)
            {
                sb.DrawString(_font, _text, _textPosition, _textColor);
            }
        }

    }
}
