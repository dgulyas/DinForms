using HoleGame.Common;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System;

namespace HoleGame.Spaces.BirthRoom
{
    public class Mother
    {
        public Vector2 Position;

        public Mother(int count, Vector2 screenCenter)
        {
            var angle = 29 * count;
            Position = screenCenter + new Vector2((float)Math.Cos(angle), (float)Math.Sin(angle)) * (int)(screenCenter.X / 1.5);
        }

        public void Draw(SpriteBatch sb)
        {
            sb.DrawCircle(Position, 20, 20, Color.OrangeRed);
        }

        public Child Birth(Vector2 destination)
        {
            return new Child(new Vector2(Position.X, Position.Y), destination);
        }
    }
}
