using HoleGame.Common;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System;

namespace HoleGame.Spaces.BirthRoom
{
    public class Mother
    {
        //private int _level; //Used for crunching
        private double _initialAngle;
        public static double OffsetAngle = 0; //Used for rotation
        private Vector2 _screenCenter;

        public Mother(int count, Vector2 screenCenter)
        {
            _screenCenter = screenCenter;
            _initialAngle = 193 * count;
        }

        public void Draw(SpriteBatch sb)
        {
            sb.DrawCircle(CalcPosition(), 20, 20, Color.OrangeRed);
        }

        public Child Birth(Vector2 destination)
        {
            return new Child(CalcPosition(), destination);
        }

        private Vector2 CalcPosition()
        {
            var angle = DegreesToRadians(_initialAngle + OffsetAngle);
            return _screenCenter + new Vector2((float)Math.Cos(angle), (float)Math.Sin(angle)) * 500;
        }

        private double DegreesToRadians(double degrees)
        {
            return degrees * Math.PI / 180.0;
        }
    }
}
