using HoleGame.Common;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System.Collections.Generic;

namespace HoleGame.State.Spaces
{
    public class Nexus : ISpace
    {
        private List<Text> _text = new List<Text>();
        private Dictionary<Button, SpaceNames> _buttons = new Dictionary<Button, SpaceNames>();
        private Assets _assets;
        private GlobalState _gState;

        public void Draw(SpriteBatch sb)
        {
            foreach (Button b in _buttons.Keys)
            {
                b.Draw(sb);
            }
            foreach (var t in _text)
            {
                t.Draw(sb);
            }
        }

        public Color GetBackgroundColor()
        {
            return Color.Black;
        }

        public void Initialize(Assets assets, GlobalState gs)
        { //TODO: The layout here looks pretty bad
            _assets = assets;
            _gState = gs;

            _text.Add(new Text
                { TextString = "Nexus",
                    Color = Color.Orange,
                    Font = _assets.Font,
                    Position = new Vector2(100, 20)
                });

            var b = new Button(_assets.Square, new Vector2(50, 200), _assets.Font, "Generation");
            _buttons.Add(b, SpaceNames.BirthRoom);

            b = new Button(_assets.Square, new Vector2(b.Rect.X + b.Rect.Width + 20, 200), _assets.Font, "Variance");
            _buttons.Add(b, SpaceNames.StockMarket);
        }

        public ISpace Update(GameTime gameTime, Vector2? clickLocation)
        {
            if (!clickLocation.HasValue)
            {
                return null;
            }

            foreach(Button b in _buttons.Keys)
            {
                if (b.ContainsPoint(clickLocation.Value))
                {
                    return _gState.Spaces[_buttons[b]];
                }
            }

            return null;
        }
    }
}
