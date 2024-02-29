using HoleGame.Common;
using HoleGame.State;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System.Collections.Generic;

namespace HoleGame.Spaces.Garden
{
    internal class Garden : ISpace
    {
        public static string SpaceTitle = "Growth";

        private Assets _assets;
        private GameState _gState;
        private HeaderBar _headerBar;

        private List<Button> _buttons;
        private List<Text> _text;

        public void Draw(SpriteBatch sb)
        {
            _headerBar.Draw(sb);
        }

        public Color GetBackgroundColor()
        {
            return Color.Black;
        }

        public void Initialize(Assets assets, GameState gs)
        {
            _assets = assets;
            _gState = gs;

            _headerBar = new HeaderBar(_gState, _assets, SpaceTitle);
            _headerBar.Initialize();
        }

        public ISpace Update(GameTime gameTime, Vector2? clickLocation)
        {

            return _headerBar.Update(clickLocation);
        }
    }
}
