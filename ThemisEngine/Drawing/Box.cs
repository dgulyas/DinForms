using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ThemisEngine.EngineUtil;
using ThemisEngine.Interfaces;

namespace ThemisEngine.Drawing
{
    public class Box : IPaintable
    {
        private Rectangle _rect;
        private Color _color;

        public Box(Vector2 size)
        {
            _rect = new Rectangle(0, 0, (int)size.X, (int)size.Y);
        }

        public Box(Rectangle rect, Color? color = null)
        {
            _rect = new Rectangle(rect.X, rect.Y, rect.Width, rect.Height);
            if(color.HasValue){
                _color = color.Value;
            }else{
                _color = Colors.DefaultColor;
            }
        }

        public void Draw(SpriteBatch sb, Vector2 offset)
        {
            sb.Draw(Resources.Square, _rect, _color);
        }

        public void SetOffset(Vector2 anchor, float xOffset, float yOffset)
        {
            _rect.X = (int)(anchor.X - _rect.Width * xOffset);
            _rect.Y = (int)(anchor.Y - _rect.Height * yOffset);
        }
    }
}
