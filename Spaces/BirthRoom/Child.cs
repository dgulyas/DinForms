using HoleGame.Common;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace HoleGame.Spaces.BirthRoom
{
    public class Child
    {
        public Vector2 Position;
        public Vector2 Destination;
        public int KillDistance = 25;
        public bool HasReachedDestination = false;
        public int Level = 0;
        public int Speed = 2;
        public int Value => Level * 2 + 1;

        public Child(Vector2 position, Vector2 destination)
        {
            Position = position;
            Destination = destination;
        }

        public void Tick(GameTime gt)
        {
            //Check if it's dead first, before moving it forward.
            //So it will reach it's destination (and maybe overshoot), and be drawn.
            //Then the next frame it's marked as dead and removed.
            //So loop looks like: Move, draw, die
            if (Vector2.Distance(Position, Destination) < KillDistance)
            {
                HasReachedDestination = true;
            }

            var x = Destination - Position;
            x.Normalize();

            Position += x * Speed;// * (int)gt.ElapsedGameTime.TotalMilliseconds;
        }

        public void Draw(SpriteBatch sb)
        {
            sb.DrawCircle(Position, 20, 20, Color.Orange);
        }
    }
}
