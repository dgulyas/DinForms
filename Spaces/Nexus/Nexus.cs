using HoleGame.Common;
using HoleGame.State;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System;
using System.Collections.Generic;

namespace HoleGame.Spaces.Nexus
{
    public class Nexus : ISpace
    {
        public string SpaceTitle => "Nexus";
        public Resources.SpaceID ID => Resources.SpaceID.Nexus;

        private readonly List<Text> _text = [];
        private readonly Dictionary<Button, ISpace> _spaceButtons = [];
        private readonly List<Button> _nonSpaceButtons = [];
        private GameState _gState;

        public void Draw(SpriteBatch sb)
        {
            _nonSpaceButtons.ForEach(b => b.Draw(sb));
            _text.ForEach(t => t.Draw(sb));

            foreach (var b in _spaceButtons.Keys)
            {
                b.Draw(sb);
            }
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
            b.Click += SaveButtonClick;
            _nonSpaceButtons.Add(b);

            b = new Button("Load", new Vector2(b.Rect.Right + 20, b.Rect.Y));
            b.Click += LoadButtonClick;
            _nonSpaceButtons.Add(b);

            var text = new Text
            {
                TextString = "Spaces:",
                Position = new Vector2(25, 200)
            };
            _text.Add(text);

            b = null;
            foreach(var space in _gState.Spaces.Values)
            {
                b = b == null ?
                    new Button(space.SpaceTitle, new Vector2(text.Position.X + 25, text.Bottom + 25))
                    : new Button(space.SpaceTitle, new Vector2(b.Rect.Right + 20, b.Rect.Y));
                _spaceButtons.Add(b, space);
            }
        }

        public ISpace Update(GameTime gameTime, Vector2? clickLocation)
        {
            if (!clickLocation.HasValue)
            {
                return null;
            }

            foreach(var b in _nonSpaceButtons)
            {
                if (b.ContainsPoint(clickLocation.Value))
                {
                    b.ClickButton();
                    return null;
                }
            }

            foreach (Button b in _spaceButtons.Keys)
            {
                if (b.ContainsPoint(clickLocation.Value))
                {
                    return _spaceButtons[b];
                }
            }

            return null;
        }

        private void SaveButtonClick(object sender, EventArgs e)
        {
            var saveManager = new SaveManager();
            saveManager.Save(_gState);
        }

        private void LoadButtonClick(object sender, EventArgs e)
        {
            var saveManager = new SaveManager();
            saveManager.Load(_gState);
        }
    }
}
