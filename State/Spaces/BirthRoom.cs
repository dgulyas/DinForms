using HoleGame.Common;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using System;
using System.Collections.Generic;
using System.Linq;

namespace HoleGame.State.Spaces
{
    public class BirthRoom : ISpace
    {
        Vector2 _screenCenter;
        List<Child> _children;
        List<Mother> _mothers;
        Dictionary<string, Button> _buttons;
        int _worth = 0;
        double _birthTimer;
        readonly double _birthInterval = 8500; //milliseconds
        Assets _assets;

        public BirthRoom() {
            _children = new List<Child>();
            _mothers = new List<Mother>();
            _buttons = new Dictionary<string, Button>();

            _birthTimer = _birthInterval;
        }

        public void Initialize(Assets assets, Vector2 screensize)
        {
            _assets = assets;
            _screenCenter = screensize / 2;
            CreateInterface();
        }

        private void CreateInterface()
        {
            var button = new Button(_assets.Square, new Vector2(15, 80), _assets.Font, $"Buy Mother\n{MotherCost()}W");
            _buttons.Add("BuyMother", button);
            button.Click += AddMother;
        }

        public void AddMother(object sender, EventArgs e)
        {
            var cost = MotherCost();
            if (_worth < cost)
            {
                return;
            }

            _worth -= cost;
            _mothers.Add(new Mother(_mothers.Count, _screenCenter));
            _buttons["BuyMother"].SetText($"Buy Mother\n{MotherCost()}W");
        }

        public int MotherCost()
        {
            return _mothers.Count * _mothers.Count;
        }

        public ISpace Update(GameTime gameTime, Vector2? clickLocation)
        {
            _birthTimer -= gameTime.ElapsedGameTime.TotalMilliseconds;
            if (_birthTimer < 0)
            {
                foreach (var m in _mothers)
                {
                    _children.Add(m.Birth(_screenCenter));
                }
                _birthTimer = _birthInterval + _birthTimer;
            }

            var mouseState = Mouse.GetState();

            var holeRad = 50;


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
                if (Vector2.Distance(cl, _screenCenter) > holeRad)
                {
                    _children.Add(new Child(cl, _screenCenter));
                }
            }

            foreach (var c in _children)
            {
                c.Tick(null);
            }
            _worth += _children.Count(c => c.IsDead);
            _children.RemoveAll(c => c.IsDead);

            return null;
        }

        public Color GetBackgroundColor()
        {
            return Color.Black;
        }

        public void Draw(SpriteBatch sb)
        {
            sb.Begin();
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

            var textureCenter = new Vector2(_assets.Circle.Width / 2, _assets.Circle.Height / 2);
            sb.Draw(_assets.Circle, _screenCenter, null, Color.Orange, 0f, textureCenter, 1f, SpriteEffects.None, 1f);
            sb.DrawString(_assets.Font, $"Worth: {_worth}", new Vector2(15, 15), Color.Orange);
            sb.End();
        }
    }
}
