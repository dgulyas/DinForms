// using Microsoft.Xna.Framework;
// using Microsoft.Xna.Framework.Graphics;
// using System;
// using System.Linq;
// using ThemisEngine.Drawing;
// using ThemisEngine.Interfaces;

// namespace HoleGame.Spaces.BirthRoom
// {
//     public class Mother : IPaintable, IUpdatable
//     {
//         //private int _level; //Used for crunching
//         private double _initialAngle;
//         public static double OffsetAngle = 0; //Used for rotation
//         private Vector2 _screenCenter;
//         private BirthRoom _parentSpace;

//         public Mother(BirthRoom birthRoom, Vector2 screenCenter)
//         {
//             _parentSpace = birthRoom;
//             _screenCenter = screenCenter;

//             var numMothers = _parentSpace.Updatables.Count(u => u is Mother);
//             _initialAngle = 227 * numMothers;
//         }

//         public void Draw(SpriteBatch sb)
//         {
//             sb.DrawCircle(CalcPosition(), 25, 20, Color.OrangeRed);
//         }

//         public void Birth()
//         {
//             _parentSpace.AddControl(new Child(_parentSpace, CalcPosition(), _screenCenter));
//         }

//         private Vector2 CalcPosition()
//         {
//             var angle = DegreesToRadians(_initialAngle + OffsetAngle);
//             return _screenCenter + new Vector2((float)Math.Cos(angle), (float)Math.Sin(angle)) * 500;
//         }

//         private double DegreesToRadians(double degrees)
//         {
//             return degrees * Math.PI / 180.0;
//         }

//         public void Update(GameTime gameTime, Vector2? clickLocation)
//         {

//         }
//     }
// }
