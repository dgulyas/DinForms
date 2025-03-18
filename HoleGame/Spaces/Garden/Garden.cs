// using HoleGame.Controls;
// using Microsoft.Xna.Framework;
// using ThemisEngine.Controls;
// using ThemisEngine.EngineUtil;

// namespace HoleGame.Spaces.Garden
// {
//     internal class Garden : BaseSpace
//     {
//         public override string SpaceTitle { get; set; }
//         public override string ID { get; set; }

//         public void Initialize(Engine engine)
//         {
//             SpaceTitle = "Growth";
//             ID = SpaceIDs.Garden;

//             AddControl(new HeaderBar(SpaceTitle, engine));

//             var buttonValues = new int[] { -1000, -10, 10, 1000 };
//             var costPicker = new NumberPicker(new Vector2(500, 200), 10, buttonValues, "Seed Cost: {0}W", 1);
//             AddControl(costPicker);

//             for (int i = 0; i < 5; i++)
//             {
//                 for (int j = 0; j < 4; j++)
//                 {
//                     AddControl(new PlantPot(new Vector2(250 + i * 250, 500 + j * 250), costPicker));
//                 }
//             }
//         }

//     }
// }
