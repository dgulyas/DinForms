using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ThemisEngine.EngineUtil;
using ThemisEngine.Interfaces;

namespace ThemisEngine.Drawing
{
    // A ball bouncing between the start and end points
    // Only supports the start point having smaller
    // coordinates than the end point
    // TODO: implement this for every start/end point case
    public class BouncingBall : IUpdatable, IPaintable
    {
        private Vector2 _start;
        private Vector2 _end;

        private Color _color = Colors.DefaultColor;

        private Vector2 _step;

        // +1: going from start to end
        // -1: going from end to start
        private int _direction = 1;

        private Vector2 _location;

        public void Initialize(Vector2 start, Vector2 end){
            _start = start;
            _end = end;
            _location = start;

            _step = new Vector2((end.X - start.X) / 40, (end.Y - start.Y) / 40); 
        }

        public void Draw(SpriteBatch sb)
        {
            var textureCenter = new Vector2(Resources.Circle.Width / 2, Resources.Circle.Height / 2);
            sb.Draw(Resources.Circle, _location, null, _color, 0f, textureCenter, 1f, SpriteEffects.None, 1f);
        }

        public void Update(GameTime gameTime, MouseInput mouse)
        {
            _location += _step * _direction;

            // TODO: This isn't a great implementation of it
            if(_direction > 0 && Vector2.Distance(_location, _end) < 1)
            {
                _direction = -1;
            }

            if(_direction < 0 && Vector2.Distance(_location, _start) < 1)
            {
                _direction = 1;
            }

            if(mouse.Clicked && !mouse.ClickHandled && Vector2.Distance(_location, mouse.Location) < 100){
                mouse.ClickHandled = true;

                _color = _color == Colors.DefaultColor ? Colors.C1 : Colors.DefaultColor;
            }

        }

    }
}

