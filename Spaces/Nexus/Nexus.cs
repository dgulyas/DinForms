using HoleGame.Common;
using HoleGame.State;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System.Collections.Generic;

namespace HoleGame.Spaces.Nexus
{
    public class Nexus : ISpace
    {
        public string SpaceTitle => "Nexus";
        public Resources.SpaceID ID => Resources.SpaceID.Nexus;

        private readonly List<Text> _text = [];
        private readonly List<Button> _buttons = [];
        private GameState _gState;

        public void Draw(SpriteBatch sb)
        {
            _buttons.ForEach(b => b.Draw(sb));
            _text.ForEach(t => t.Draw(sb));
        }

        public void Initialize(GameState gs)
        { //TODO: The layout here looks pretty bad
            _gState = gs;

            var t = new Text
            {
                TextString = SpaceTitle,
                Position = new Vector2(0, 20),
                Scale = 1.5f
            };
            t.CenterHorizontally((int)Resources.ScreenSize.X / 2);
            _text.Add(t);

            //TODO: Move save/load button and display worth like other spaces.
            //TODO: Maybe have button in Nexus button spot open up menu?
            var b = new Button("Save", new Vector2(20, 20));
            b.Click += (a, b) =>  SaveButtonClick();
            b.Visible = false;
            _buttons.Add(b);

            b = new Button("Load", new Vector2(b.Rect.Right + 20, b.Rect.Y));
            b.Click += (a, b) => LoadButtonClick();
            b.Visible = false;
            _buttons.Add(b);

            var text = new Text
            {
                TextString = "Spaces:",
                Position = new Vector2(25, 200)
            };
            _text.Add(text);

            b = null;
            foreach (var space in _gState.Spaces.Values)
            {
                b = b == null ?
                    new Button(space.SpaceTitle, new Vector2(text.Position.X + 25, text.Bottom + 25))
                    : new Button(space.SpaceTitle, new Vector2(b.Rect.Right + 20, b.Rect.Y));
                b.Click += (a, b) => SetActiveSpace(space.ID);
                _buttons.Add(b);
            }
        }

        public void Update(GameTime gameTime, Vector2? clickLocation)
        {
            if (!clickLocation.HasValue)
            {
                return;
            }

            foreach (var b in _buttons)
            {
                if (b.ContainsPoint(clickLocation.Value))
                {
                    b.ClickButton();
                    return;
                }
            }
        }

        private void SaveButtonClick()
        {
            var saveManager = new SaveManager();
            saveManager.Save(_gState);
        }

        private void LoadButtonClick()
        {
            var saveManager = new SaveManager();
            saveManager.Load(_gState);
        }

        private void SetActiveSpace(Resources.SpaceID spaceID)
        {
            _gState.NextActiveSpace = spaceID;
        }
    }
}
