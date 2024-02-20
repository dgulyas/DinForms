using HoleGame.Common;
using HoleGame.Shared;
using HoleGame.Spaces;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System.Collections.Generic;

namespace HoleGame.Spaces.Nexus
{
    public class Nexus : ISpace
    {
        public static string SpaceTitle = "Nexus";

        private readonly List<Text> _text = [];
        private readonly Dictionary<Button, SpaceNames> _buttons = [];
        private Assets _assets;
        private GameState _gState;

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

        public void Initialize(Assets assets, GameState gs)
        { //TODO: The layout here looks pretty bad
            _assets = assets;
            _gState = gs;

            _text.Add(new Text
            {
                TextString = SpaceTitle,
                Color = Color.Orange,
                Font = _assets.Font,
                Position = new Vector2(_gState.ScreenSize.X / 2 - _assets.Font.MeasureString(SpaceTitle).X / 2, 20),
                Scale = 1.5f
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

            foreach (Button b in _buttons.Keys)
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
