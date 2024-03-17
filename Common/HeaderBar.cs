using HoleGame.Common.Enums;
using HoleGame.Spaces;
using Microsoft.Xna.Framework;

namespace HoleGame.Common
{
    // Contains the UI common to all spaces. At the top of the screen.
    public class HeaderBar : BaseSpace
    {
        public HeaderBar(string spaceTitle)
        {
            var worthText = new Text("Worth: {0}", () => Resources.GState.Worth.ToString(), new Vector2(15, 15));
            worthText.CenterVertically(50);
            AddControl(worthText);

            var titleText = new Text
            {
                TextString = spaceTitle,
                Position = new Vector2(0, 20),
                Scale = 1.5f
            };
            titleText.CenterHorizontally((int)Resources.ScreenSize.X / 2);
            AddControl(titleText);

            var nexusButton = new Button("Nexus", new Vector2(0, 15));
            nexusButton.SetLocation(new Vector2(Resources.ScreenSize.X - nexusButton.Rect.Width - 15, nexusButton.Rect.Y));
            nexusButton.CenterVertically(50);
            nexusButton.Click += (a, b) => Resources.GState.NextActiveSpace = SpaceID.Nexus;
            AddControl(nexusButton);

            var bottomLine = new Paintable((sb) => sb.DrawLine(0, 100, Resources.ScreenSize.X, 100, Resources.DefaultColor));
            AddControl(bottomLine);
        }

    }
}
