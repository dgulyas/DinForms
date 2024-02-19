using HoleGame.Common;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System.Collections.Generic;

namespace HoleGame.State.Spaces
{
    public class Nexus : ISpace
    {
        private Dictionary<Button, SpaceNames> _buttons = new Dictionary<Button, SpaceNames>();
        private Assets _assets;
        private GlobalState _gState;

        public void Draw(SpriteBatch sb)
        {
            foreach (Button b in _buttons.Keys)
            {
                b.Draw(sb);
            }
        }

        public Color GetBackgroundColor()
        {
            return Color.Black;
        }

        public void Initialize(Assets assets, GlobalState gs)
        {
            _assets = assets;
            _gState = gs;

            var b = new Button(_assets.Square, new Vector2(50, 50), _assets.Font, "Generation");
            _buttons.Add(b, SpaceNames.BirthRoom);

            b = new Button(_assets.Square, new Vector2(b.Rect.X + b.Rect.Width + 20, 50), _assets.Font, "Variance");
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
