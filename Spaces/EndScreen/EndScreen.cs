using HoleGame.Common;
using HoleGame.State;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System;
using System.Collections.Generic;

namespace HoleGame.Spaces.EndScreen
{
    internal class EndScreen : ISpace
    {
        public string SpaceTitle => "The End";
        public Resources.SpaceID ID => Resources.SpaceID.EndScreen;

        private GameState _gState;
        private List<Text> _texts = new List<Text>();
        private List<Button> _buttons = new List<Button>();

        public void Draw(SpriteBatch sb)
        {
            _texts.ForEach(text => text.Draw(sb));
            _buttons.ForEach(button => button.Draw(sb));
        }

        public void Initialize(GameState gs)
        {
            _gState = gs;

            var t = new Text(new Vector2(0, 500), "You Win");
            t.CenterHorizontally((int)Resources.ScreenSize.X / 2);
            _texts.Add(t);

            var b = new Button("That's cool", new Vector2(0, t.Bottom + 15));
            b.CenterHorizontally((int)Resources.ScreenSize.X / 2);
            b.Click += (a, b) => SetActiveSpace(Resources.SpaceID.Nexus);
            _buttons.Add(b);
        }

        public void Update(GameTime gameTime, Vector2? clickLocation)
        {
            if (clickLocation.HasValue)
            {
                foreach (var b in _buttons)
                {
                    if (b.ContainsPoint(clickLocation.Value))
                    {
                        b.ClickButton();
                        return;
                    }
                }
            }
        }
        private void SetActiveSpace(Resources.SpaceID spaceID)
        {
            _gState.NextActiveSpace = spaceID;
        }

    }
}
