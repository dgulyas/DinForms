using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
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

        private Vector2 _step;

        // +1: going from start to end
        // -1: going from end to start
        private int _direction = 1;

        private Vector2 _currentLocation;

        public void Initialize(Vector2 start, Vector2 end){
            _start = start;
            _end = end;
            _currentLocation = start;

            _step = new Vector2((end.X - start.X) / 40, (end.Y - start.Y) / 40); 
        }

        public void Draw(SpriteBatch sb)
        {
            //sb.DrawCircle(_currentLocation, 5, 10, Color.Azure);
            var textureCenter = new Vector2(Resources.Circle.Width / 2, Resources.Circle.Height / 2);
            sb.Draw(Resources.Circle, _currentLocation, null, Color.Orange, 0f, textureCenter, 1f, SpriteEffects.None, 1f);
        }

        public void Update(GameTime gameTime, Vector2? clickLocation)
        {
            _currentLocation += _step * _direction;

            // TODO: This isn't a great implementation of it
            if(_direction > 0 && Vector2.Distance(_currentLocation, _end) < 1)
            {
                _direction = -1;
            }

            if(_direction < 0 && Vector2.Distance(_currentLocation, _start) < 1)
            {
                _direction = 1;
            }
        }

    }
}

