using Microsoft.Xna.Framework;
using ThemisEngine;
using ThemisEngine.Controls;
using ThemisEngine.Enums;

namespace HoleGame.Spaces.EndScreen
{
    internal class EndScreen : BaseSpace, ISpace
    {
        public string SpaceTitle => "The End";
        public SpaceID ID => SpaceID.EndScreen;

        public void Initialize()
        {
            var t = new Text(new Vector2(0, 500), "You Win");
            t.CenterHorizontally((int)Resources.ScreenCenter.X);
            AddControl(t);

            var b = new Button("That's cool");
            b.Stack(t, stackDir.goDown, 0.5f, 15);
            b.Click += (a, b) => Resources.GState.NextActiveSpace = SpaceID.Nexus;
            AddControl(b);
        }

    }
}
