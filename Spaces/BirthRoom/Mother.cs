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
        private BirthRoom _parentSpace;

        public Mother(BirthRoom birthRoom, int count, Vector2 screenCenter)
        {
            _parentSpace = birthRoom;
            _screenCenter = screenCenter;
            _initialAngle = 227 * count;
        }

        public void Draw(SpriteBatch sb)
        {
            sb.DrawCircle(CalcPosition(), 25, 20, Color.OrangeRed);
        }

        public Child Birth(Vector2 destination)
        {
            return new Child(_parentSpace, CalcPosition(), destination);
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
