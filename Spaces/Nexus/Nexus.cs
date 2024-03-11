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

        private HeaderBar _headerBar;

        private readonly List<Text> _text = [];
        private readonly List<Button> _buttons = [];

        private MessageBox _mb;

        public void Draw(SpriteBatch sb)
        {
            _buttons.ForEach(b => b.Draw(sb));
            _text.ForEach(t => t.Draw(sb));
            _headerBar.Draw(sb);

            //_mb.Draw(sb);
        }

        public void Initialize()
        {
            _headerBar = new HeaderBar(SpaceTitle);
            _headerBar.Initialize();

            //TODO: Move save/load buttons into Menu popup
            //TODO: Maybe have button in Nexus button spot open up menu?
            //var b = new Button("Save", new Vector2(20, 20));
            //b.Click += (a, b) =>  SaveButtonClick();
            //b.Visible = false;
            //_buttons.Add(b);

            //b = new Button("Load", new Vector2(b.Rect.Right + 20, b.Rect.Y));
            //b.Click += (a, b) => LoadButtonClick();
            //b.Visible = false;
            //_buttons.Add(b);

            var price = 10;
            var b = new Button($"Father's Approval\nCost: {price}W", new Vector2(0, 1000));
            b.CenterHorizontally((int)Resources.ScreenSize.X / 2);
            b.Click += (a, b) =>
            {
                if (Resources.GState.Worth > price) {
                    Resources.GState.Worth -= price;
                    SetActiveSpace(Resources.SpaceID.EndScreen);
                }
            };
            _buttons.Add(b);

            var text = new Text
            {
                TextString = "Spaces:",
                Position = new Vector2(25, 150)
            };
            _text.Add(text);

            var spacesWithButtons = new List<Resources.SpaceID>
            {
                Resources.SpaceID.BirthRoom,
                Resources.SpaceID.StockMarket,
                Resources.SpaceID.Garden,
                Resources.SpaceID.Flip
            };

            b = null;
            foreach (var spaceID in spacesWithButtons)
            {
                var space = Resources.GState.Spaces[spaceID];
                b = b == null ?
                    new Button(space.SpaceTitle, new Vector2(text.Position.X + 25, text.Bottom + 25))
                    : new Button(space.SpaceTitle, new Vector2(b.Rect.Right + 20, b.Rect.Y));
                b.Click += (a, b) => SetActiveSpace(space.ID);
                _buttons.Add(b);
            }

            _mb = new MessageBox("This is a message");
        }

        public void Update(GameTime gameTime, Vector2? clickLocation)
        {
            _headerBar.Update(clickLocation);

            foreach (var b in _buttons)
            {
                b.Update(null, clickLocation);
            }
        }

        //private void SaveButtonClick()
        //{
        //    var saveManager = new SaveManager();
        //    saveManager.Save(_gState);
        //}

        //private void LoadButtonClick()
        //{
        //    var saveManager = new SaveManager();
        //    saveManager.Load(_gState);
        //}

        private void SetActiveSpace(Resources.SpaceID spaceID)
        {
            Resources.GState.NextActiveSpace = spaceID;
        }
    }
}
