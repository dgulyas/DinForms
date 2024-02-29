using HoleGame.State;
using HoleGame.Spaces;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace HoleGame.Common
{
    // Contains the UI common to all spaces. At the top of the screen.
    public class HeaderBar(GameState gs, Resources r, string st)
    {
        private readonly GameState _gState = gs;
        private readonly Resources _resources = r;
        private readonly string _spaceTitle = st;

        private Text _worthText;
        private Button _nexusButton;
        private Text _titleText;

        public void Initialize()
        {
            _worthText = new Text
            {
                FormatString = "Worth: {0}",
                Color = Color.Orange,
                Font = _resources.Font,
                Position = new Vector2(15, 15),
            };
            _worthText.FormatUpdate(_gState.Worth.ToString());

            _titleText = new Text
            {
                TextString = _spaceTitle,
                Color = Color.Orange,
                Font = _resources.Font,
                Position = new Vector2(0, 20),
                Scale = 1.5f
            };
            _titleText.CenterHorizontally((int)_gState.ScreenSize.X / 2);

            _nexusButton = new Button(_resources.Square, new Vector2(0, 15), _resources.Font, "Nexus");
            _nexusButton.SetButtonLocation(new Vector2(_gState.ScreenSize.X - _nexusButton.Rect.Width - 15, _nexusButton.Rect.Y));
        }

        public ISpace Update(Vector2? clickLocation)
        {
            _worthText.FormatUpdate(_gState.Worth.ToString());

            if(clickLocation.HasValue)
            {
                if(_nexusButton.ContainsPoint(clickLocation.Value))
                {
                    return _gState.Spaces[SpaceNames.Nexus];
                }
            }

            return null;
        }

        public void Draw(SpriteBatch sb)
        {
            _worthText.Draw(sb);
            _titleText.Draw(sb);
            _nexusButton.Draw(sb);
        }
    }
}
