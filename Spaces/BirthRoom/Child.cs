using HoleGame.Common;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace HoleGame.Spaces.BirthRoom
{
    public class Child
    {
        public Vector2 Position;
        public Vector2 Destination;
        public int KillDistance = 50;
        public bool IsDead = false;
        public int Level = 1;
        public int Speed = 2;
        public int Value => (int)(Level * 2.5);

        public Child(Vector2 position, Vector2 destination)
        {
            Position = position;
            Destination = destination;
        }

        public void Tick(GameTime gt)
        {
            //Check if is dead first, becuase it should be drawn in it's dead state.
            //So loop looks like: Move, draw, die
            if (Vector2.Distance(Position, Destination) < KillDistance)
            {
                IsDead = true;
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
