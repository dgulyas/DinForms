using HoleGame.State;
using HoleGame.State.Spaces;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace HoleGame.Common
{
    // Contains the UI common to all spaces. At the top of the screen
    public class HeaderBar(GlobalState gs, Assets a, string st)
    {
        private readonly GlobalState _gState = gs;
        private readonly Assets _assets = a;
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
                Font = _assets.Font,
                Position = new Vector2(15, 15),
            };
            _worthText.FormatUpdate(_gState.Worth.ToString());

            _titleText = new Text
            {
                TextString = _spaceTitle,
                Color = Color.Orange,
                Font = _assets.Font,
                Position = new Vector2(_gState.ScreenSize.X / 2 - _assets.Font.MeasureString(_spaceTitle).X / 2, 20),
                Scale = 1.5f
            };

            _nexusButton = new Button(_assets.Square, new Vector2(15, 0), _assets.Font, "Nexus");
            _nexusButton.SetButtonLocation(new Vector2(_nexusButton.Rect.X,
                _gState.ScreenSize.Y - _nexusButton.Rect.Height - 15));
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
