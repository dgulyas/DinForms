using HoleGame.Common;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System;
using System.Reflection.Metadata;

namespace HoleGame.Spaces.BirthRoom
{
    public class Mother
    {
        public Vector2 Position;
        //private int _level; //Used for crunching
        private int _initialAngle;
        private int _offsetAngle = 0; //Used for rotation
        private Vector2 _screenCenter;

        public Mother(int count, Vector2 screenCenter)
        {
            _screenCenter = screenCenter;
            _initialAngle = 29 * count;
            var angle = _initialAngle + _offsetAngle;

            Position = _screenCenter +
                new Vector2((float)Math.Cos(angle), (float)Math.Sin(angle)) * 500;
        }

        public void Draw(SpriteBatch sb)
        {
            _offsetAngle = (_offsetAngle + 1) % 360;
            var angle = _initialAngle + _offsetAngle;
            var pos = _screenCenter +
            new Vector2((float)Math.Cos(angle), (float)Math.Sin(angle)) * 500;

            sb.DrawCircle(pos, 20, 20, Color.OrangeRed);
        }

        public Child Birth(Vector2 destination)
        {
            var angle = _initialAngle + _offsetAngle;
            var pos = _screenCenter +
            new Vector2((float)Math.Cos(angle), (float)Math.Sin(angle)) * 500;

            return new Child(new Vector2(pos.X, pos.Y), destination);
        }
    }
}
