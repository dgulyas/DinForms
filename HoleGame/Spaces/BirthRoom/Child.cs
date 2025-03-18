// using Microsoft.Xna.Framework;
// using Microsoft.Xna.Framework.Graphics;
// using ThemisEngine.Drawing;
// using ThemisEngine.Interfaces;

// namespace HoleGame.Spaces.BirthRoom
// {
//     public class Child : IUpdatable, IPaintable
//     {
//         public Vector2 Position;
//         public Vector2 Destination;
//         public int KillDistance = 25;
//         public bool HasReachedDestination = false;
//         public int Level = 0;
//         public int Speed = 2;
//         public int Value => Level * 2 + 1;

//         private BirthRoom _parentRoom;

//         public Child(BirthRoom birthRoom, Vector2 position, Vector2 destination)
//         {
//             _parentRoom = birthRoom;
//             Position = position;
//             Destination = destination;
//         }

//         public void Draw(SpriteBatch sb)
//         {
//             sb.DrawCircle(Position, 12, 14, Color.Orange);
//         }

//         public void Update(GameTime gameTime, Vector2? clickLocation)
//         {
//             //Check if it's dead first, before moving it forward.
//             //So it will reach it's destination (and maybe overshoot), and be drawn.
//             //Then the next frame it's marked as dead and removed.
//             //So loop looks like: Move, draw, die
//             if (Vector2.Distance(Position, Destination) < KillDistance)
//             {
//                 HasReachedDestination = true;
//                 GS.GState.Worth += 1;
//                 _parentRoom.RemoveControl(this);
//             }

//             var x = Destination - Position;
//             x.Normalize();

//             Position += x * Speed;// * (int)gt.ElapsedGameTime.TotalMilliseconds;
//         }
//     }
// }
