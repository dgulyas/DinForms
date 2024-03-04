using HoleGame.Common;
using HoleGame.State;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System;
using System.Collections.Generic;
using System.Linq;

namespace HoleGame.Spaces.BirthRoom
{
    public class BirthRoom : ISpace
    {
        public string SpaceTitle => "Generation";
        public Resources.SpaceID ID => Resources.SpaceID.BirthRoom;

        GameState _gState;
        HeaderBar _headerBar;

        Vector2 _screenCenter;
        readonly List<Child> _children = [];
        readonly List<Mother> _mothers = [];
        readonly Dictionary<string, Button> _buttons = [];

        private Timer _birthTimer;

        public void Initialize(GameState gs)
        {
            _gState = gs;

            _screenCenter = Resources.ScreenSize / 2;
            CreateInterface();

            _birthTimer = new Timer(4000);
            _birthTimer.Trigger += (sender, args) => BirthChildren();
        }

        private void CreateInterface()
        {
            _headerBar = new HeaderBar(_gState, SpaceTitle);
            _headerBar.Initialize();

            var button = new Button($"Buy Mother\n{MotherCost()}W", new Vector2(15, 300));
            _buttons.Add("BuyMother", button);
            button.Click += AddMother;

            button = new Button("Mother\nCollapse", new Vector2(15, button.Rect.Bottom + 10));
            _buttons.Add("MotherCollapse", button);
            button.Visible = false;
        }

        public void AddMother(object sender, EventArgs e)
        {
            var cost = MotherCost();
            if (_gState.Worth < cost)
            {
                return;
            }

            _gState.Worth -= cost;
            _mothers.Add(new Mother(_mothers.Count, _screenCenter));
            _buttons["BuyMother"].TextString = $"Buy Mother\n{MotherCost()}W";
        }

        public int MotherCost()
        {
            return (int)(Math.Pow(1.07, _mothers.Count));
        }

        public ISpace Update(GameTime gameTime, Vector2? clickLocation)
        {

            UpdateMothers();
            _birthTimer.Update(gameTime);
            UpdateHandleClick(clickLocation);
            UpdateChildren();

            return _headerBar.Update(clickLocation);
        }

        private void UpdateMothers()
        {
            Mother.OffsetAngle += 0.1;
            if(_mothers.Count >= 8)
            {
                _buttons["MotherCollapse"].Visible = true;
            }
        }

        private void BirthChildren()
        {
            foreach (var m in _mothers)
            {
                _children.Add(m.Birth(_screenCenter));
            }
        }

        private void UpdateHandleClick(Vector2? clickLocation)
        {
            if (clickLocation.HasValue)
            {
                var cl = clickLocation.Value;

                foreach (var b in _buttons.Values)
                {
                    if (b.ContainsPoint(cl))
                    {
                        b.ClickButton();
                    }
                }

                if (Vector2.Distance(cl, _screenCenter) > Resources.Circle.Bounds.Width/2)
                {
                    _children.Add(new Child(cl, _screenCenter));
                }
            }
        }

        private void UpdateChildren()
        {
            foreach (var c in _children)
            {
                c.Tick(null);
            }
            _gState.Worth += _children.Count(c => c.HasReachedDestination);
            _children.RemoveAll(c => c.HasReachedDestination);
        }

        public void Draw(SpriteBatch sb)
        {
            foreach (var c in _children)
            {
                c.Draw(sb);
            }
            foreach (var b in _buttons.Values)
            {
                b.Draw(sb);
            }
            foreach (var m in _mothers)
            {
                m.Draw(sb);
            }

            var textureCenter = new Vector2(Resources.Circle.Width / 2, Resources.Circle.Height / 2);
            sb.Draw(Resources.Circle, _screenCenter, null, Color.Orange, 0f, textureCenter, 1f, SpriteEffects.None, 1f);

            _headerBar.Draw(sb);
        }

    }
}
