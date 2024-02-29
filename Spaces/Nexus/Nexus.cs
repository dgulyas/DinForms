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
        public static string SpaceTitle = "Nexus";

        private readonly List<Text> _text = [];
        private readonly Dictionary<Button, SpaceNames> _spaceButtons = [];
        private readonly List<Button> _nonSpaceButtons = [];
        private Resources _resources;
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

        public Color GetBackgroundColor()
        {
            return Color.Black;
        }

        public void Initialize(Resources r, GameState gs)
        { //TODO: The layout here looks pretty bad
            _resources = r;
            _gState = gs;

            var t = new Text
            {
                TextString = SpaceTitle,
                Color = Color.Orange,
                Font = _resources.Font,
                Position = new Vector2(0, 20),
                Scale = 1.5f
            };
            t.CenterHorizontally((int)_gState.ScreenSize.X / 2);
            _text.Add(t);

            var b = new Button(_resources.Square, new Vector2(20, 20), _resources.Font, "Save");
            b.Click += SaveButtonClick;
            _nonSpaceButtons.Add(b);

            b = new Button(_resources.Square, new Vector2(b.Rect.X + b.Rect.Width + 20, b.Rect.Y), _resources.Font, "Load");
            b.Click += LoadButtonClick;
            _nonSpaceButtons.Add(b);

            _text.Add(new Text
            {
                TextString = "Spaces:",
                Color = Color.Orange,
                Font = _resources.Font,
                Position = new Vector2(25, 200)
            });

            //TODO: Find some way to use the location of the text to position the Space buttons.
            b = new Button(_resources.Square, new Vector2(50, 250), _resources.Font, BirthRoom.BirthRoom.SpaceTitle);
            _spaceButtons.Add(b, SpaceNames.BirthRoom);

            b = new Button(_resources.Square, new Vector2(b.Rect.X + b.Rect.Width + 20, b.Rect.Y), _resources.Font, StockMarket.StockMarket.SpaceTitle);
            _spaceButtons.Add(b, SpaceNames.StockMarket);

            b = new Button(_resources.Square, new Vector2(b.Rect.X + b.Rect.Width + 20, b.Rect.Y), _resources.Font, Garden.Garden.SpaceTitle);
            _spaceButtons.Add(b, SpaceNames.Garden);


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
                    return _gState.Spaces[_spaceButtons[b]];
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
