// using HoleGame.Controls;
// using Microsoft.Xna.Framework;
// using Microsoft.Xna.Framework.Graphics;
// using System;
// using ThemisEngine;
// using ThemisEngine.Controls;
// using ThemisEngine.EngineUtil;

// namespace HoleGame.Spaces.Garden
// {
//     internal class Flip : BaseSpace
//     {
//         public override string SpaceTitle { get; set; }
//         public override string ID { get; set; }

//         private Random _rand = new Random();
//         private bool _flipResult = true;

//         public new void Draw(SpriteBatch sb)
//         {
//             base.Draw(sb);

//             var color = _flipResult ? Color.Green : Color.Red;
//             var textureCenter = new Vector2(Resources.Circle.Width / 2, Resources.Circle.Height / 2);
//             sb.Draw(Resources.Circle, Resources.ScreenCenter + Vector2.UnitY * 150, null, color,
//                 0f, textureCenter, 1f, SpriteEffects.None, 1f);
//         }

//         public void Initialize(Engine engine)
//         {
//             ID = SpaceIDs.Flip;
//             SpaceTitle = "Chance";

//             var hBar = new HeaderBar(SpaceTitle, engine);
//             AddControl(hBar);

//             var buttonValues = new int[] { -1000, -10, 10, 1000 };
//             var costPicker = new NumberPicker(new Vector2(500, 500), 10, buttonValues, "Flip Cost: {0}W", 1);
//             AddControl(costPicker);

//             var b = new Button("Flip Coin", new Vector2(0, Resources.ScreenCenter.Y));
//             b.CenterHorizontally((int)Resources.ScreenCenter.X);
//             b.Click += (a, b) => ClickFlipButton(costPicker);
//             AddControl(b);
//         }

//         private void ClickFlipButton(NumberPicker np)
//         {
//             if (GS.GState.Worth >= np.Number)
//             {
//                 _flipResult = _rand.NextDouble() >= 0.5;
//                 if (_flipResult)
//                 {
//                     GS.GState.Worth += np.Number;
//                 }
//                 else
//                 {
//                     GS.GState.Worth -= np.Number;
//                 }
//             }
//         }

//     }
// }
