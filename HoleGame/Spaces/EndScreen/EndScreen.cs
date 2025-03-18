// using Microsoft.Xna.Framework;
// using ThemisEngine;
// using ThemisEngine.Controls;
// using ThemisEngine.EngineUtil;
// using ThemisEngine.StackUtil;

// namespace HoleGame.Spaces.EndScreen
// {
//     internal class EndScreen : BaseSpace
//     {
//         public override string SpaceTitle { get; set; }
//         public override string ID { get; set; }

//         private Engine _engine;

//         public void Initialize(Engine engine)
//         {
//             ID = SpaceIDs.EndScreen;
//             SpaceTitle = "The End";
//             _engine = engine;

//             var t = new Text(new Vector2(0, 500), "You Win");
//             t.CenterHorizontally((int)Resources.ScreenCenter.X);
//             AddControl(t);

//             var b = new Button("That's cool");
//             b.Stack(t, StackDir.goDown, 0.5f, 15);
//             b.Click += (a, b) => engine.EngineState.NextActiveSpace = SpaceIDs.Nexus;
//             AddControl(b);
//         }

//     }
// }
