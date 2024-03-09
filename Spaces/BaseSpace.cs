using HoleGame.Common;
using HoleGame.State;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System.Collections.Generic;

namespace HoleGame.Spaces
{
    internal class BaseSpace
    {
        protected List<Text> _texts = [];
        protected List<Button> _buttons = [];

        protected GameState _gState;

        public void Initialize(GameState gs)
        {
            _gState = gs;
        }

        public void Update(Vector2? clickLocation)
        {
            _buttons.ForEach(button => button.TestAndClickButton(clickLocation));
        }

        public void Draw(SpriteBatch sb)
        {
            _texts.ForEach(t => t.Draw(sb));
            _buttons.ForEach(b => b.Draw(sb));
        }
    }
}
