using HoleGame.Spaces;
using HoleGame.State;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace HoleGame.Common
{
    // Contains the UI common to all spaces. At the top of the screen.
    public class HeaderBar(GameState gs, string spaceTitle)
    {
        private readonly GameState _gState = gs;
        private readonly string _spaceTitle = spaceTitle;

        private Text _worthText;
        private Button _nexusButton;
        private Text _titleText;

        public void Initialize()
        {
            _worthText = new Text
            {
                FormatString = "Worth: {0}",
                Position = new Vector2(15, 15),
            };
            _worthText.FormatUpdate(_gState.Worth.ToString());
            _worthText.CenterVertically(50);

            _titleText = new Text
            {
                TextString = _spaceTitle,
                Position = new Vector2(0, 20),
                Scale = 1.5f
            };
            _titleText.CenterHorizontally((int)Resources.ScreenSize.X / 2);

            _nexusButton = new Button("Nexus", new Vector2(0, 15), Resources.Square, Resources.Font);
            _nexusButton.SetButtonLocation(new Vector2(Resources.ScreenSize.X - _nexusButton.Rect.Width - 15, _nexusButton.Rect.Y));
            _nexusButton.CenterVertically(50);
        }

        public ISpace Update(Vector2? clickLocation)
        {
            _worthText.FormatUpdate(_gState.Worth.ToString());

            if (clickLocation.HasValue)
            {
                if (_nexusButton.ContainsPoint(clickLocation.Value))
                {
                    _gState.NextActiveSpace = Resources.SpaceID.Nexus;
                }
            }

            return null;
        }

        public void Draw(SpriteBatch sb)
        {
            _worthText.Draw(sb);
            _titleText.Draw(sb);
            _nexusButton.Draw(sb);

            sb.DrawLine(0, 100, Resources.ScreenSize.X, 100, Resources.DefaultColor);
        }
    }
}
