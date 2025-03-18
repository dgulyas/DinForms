// using HoleGame.Controls;
// using Microsoft.Xna.Framework;
// using Microsoft.Xna.Framework.Graphics;
// using System;
// using ThemisEngine;
// using ThemisEngine.Controls;
// using ThemisEngine.Drawing;
// using ThemisEngine.EngineUtil;

// namespace HoleGame.Spaces.BirthRoom
// {
//     public class BirthRoom : BaseSpace
//     {
//         public override string SpaceTitle { get; set; }
//         public override string ID { get; set; }

//         private Button _buyMotherButton;

//         private int _numMothers = 0;
//         private Vector2 _screenCenter = Resources.ScreenCenter;

//         public void Initialize(Engine engine)
//         {
//             ID = SpaceIDs.BirthRoom;
//             SpaceTitle = "Generation";

//             AddControl(new HeaderBar(SpaceTitle, engine));

//             var birthTimer = new Timer(4000);
//             AddControl(birthTimer);

//             _buyMotherButton = new Button($"Buy Mother\n{MotherCost()}W", new Vector2(25, 150));
//             _buyMotherButton.Click += (a, b) => AddMother(birthTimer);
//             AddControl(_buyMotherButton);

//             var button = new Button("Mother\nCollapse", new Vector2(15, _buyMotherButton.Rect.Bottom + 10));
//             button.Visible = false;
//             AddControl(button);

//             var centerHole = new Paintable(DrawCenterCircle);
//             AddControl(centerHole);
//         }

//         public void AddMother(Timer timer)
//         {
//             var cost = MotherCost();
//             if (GS.GState.Worth < cost)
//             {
//                 return;
//             }

//             GS.GState.Worth -= cost;

//             var m = new Mother(this, _screenCenter);
//             AddControl(m);
//             timer.Trigger += (a, b) => m.Birth();
//             _numMothers++;
//             _buyMotherButton.TextString = $"Buy Mother\n{MotherCost()}W";
//         }

//         public int MotherCost()
//         {
//             return (int)(Math.Pow(1.09, _numMothers));
//         }

//         public new void Update(GameTime gameTime, Vector2? clickLocation)
//         {
//             base.Update(gameTime, clickLocation);
//             UpdateHandleClick(clickLocation);
//             Mother.OffsetAngle += 0.1;
//         }

//         private void UpdateHandleClick(Vector2? clickLocation)
//         {
//             if (clickLocation.HasValue)
//             {
//                 var cl = clickLocation.Value;

//                 if (Vector2.Distance(cl, _screenCenter) > Resources.Circle.Bounds.Width / 2)
//                 {
//                     AddControl(new Child(this, cl, _screenCenter));
//                 }
//             }
//         }

//         public void DrawCenterCircle(SpriteBatch sb)
//         {
//             var textureCenter = new Vector2(Resources.Circle.Width / 2, Resources.Circle.Height / 2);
//             sb.Draw(Resources.Circle, _screenCenter, null, Color.Orange, 0f, textureCenter, 1f, SpriteEffects.None, 1f);
//         }

//     }
// }
