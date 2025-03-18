// using HoleGame.Controls;
// using Microsoft.Xna.Framework;
// using Microsoft.Xna.Framework.Graphics;
// using System.Collections.Generic;
// using ThemisEngine;
// using ThemisEngine.Controls;
// using ThemisEngine.EngineUtil;
// using ThemisEngine.StackUtil;

// namespace HoleGame.Spaces.Nexus
// {
//     public enum SpaceIDs{ Nexus, BirthRoom, EndScreen, Flip, Garden, StockMarket, Dev}
//     public class Nexus : BaseSpace
//     {

        

//         public override string SpaceTitle { get; set; }
//         public override string ID { get; set; }

//         //private MessageBox _mb;

//         public override void Draw(SpriteBatch sb)
//         {
//             base.Draw(sb);
//         }

//         public void Initialize(Engine engine)
//         {
//             SpaceTitle = "Nexus";
//             ID = SpaceTitle;

//             AddControl(new HeaderBar(SpaceTitle, engine));

//             //TODO: Move save/load buttons into Menu popup
//             //TODO: Maybe have button in Nexus button spot open up menu?
//             //var b = new Button("Save", new Vector2(20, 20));
//             //b.Click += (a, b) =>  SaveButtonClick();
//             //b.Visible = false;

//             //b = new Button("Load", new Vector2(b.Rect.Right + 20, b.Rect.Y));
//             //b.Click += (a, b) => LoadButtonClick();
//             //b.Visible = false;

//             var price = 10;
//             var approvalButton = new Button($"Father's Approval\nCost: {price}W", new Vector2(0, 1000));
//             approvalButton.CenterHorizontally((int)Resources.ScreenCenter.X);
//             approvalButton.Click += (a, b) =>
//             {
//                 if (GS.GState.Worth > price)
//                 {
//                     GS.GState.Worth -= price;
//                     //engine.TopSpace.MoveSpaceToTop()
//                     //engine.EngineState.NextActiveSpace = SpaceIDs.EndScreen;
//                 }
//             };
//             AddControl(approvalButton);

//             var spacesHeadingText = new Text
//             {
//                 TextString = "Spaces:",
//                 Position = new Vector2(25, 150)
//             };
//             AddControl(spacesHeadingText);

//             var spacesWithButtons = new List<string>
//             {
//                 SpaceIDs.BirthRoom,
//                 SpaceIDs.StockMarket,
//                 SpaceIDs.Garden,
//                 SpaceIDs.Flip,
//                 SpaceIDs.Dev
//             };

//             Button prevButton = null;
//             foreach (var spaceID in spacesWithButtons)
//             {
//                 var space = engine.TopSpace.Spaces[spaceID];

//                 var button = new Button(space.SpaceTitle);
//                 if(prevButton == null)
//                 {
//                     button.Stack(spacesHeadingText, StackDir.goDown, 0f, 20);
//                 }
//                 else
//                 {
//                     button.Stack(prevButton, StackDir.goRight, 0f, 20);
//                 }

//                 button.Click += (a, b) => engine.EngineState.NextActiveSpace = space.ID;
//                 AddControl(button);
//                 prevButton = button;
//             }

//         }

//         //private void SaveButtonClick()
//         //{
//         //    var saveManager = new SaveManager();
//         //    saveManager.Save(_gState);
//         //}

//         //private void LoadButtonClick()
//         //{
//         //    var saveManager = new SaveManager();
//         //    saveManager.Load(_gState);
//         //}

//     }
// }
