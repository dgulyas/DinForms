using HoleGame.Common;
using HoleGame.Shared;
using HoleGame.Spaces;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using System;
using System.Collections.Generic;
using System.Linq;

namespace HoleGame.Spaces.BirthRoom
{
    public class BirthRoom : ISpace
    {
        public static string SpaceTitle = "Generation";

        Assets _assets;
        GameState _gState;

        Vector2 _screenCenter;
        readonly List<Child> _children;
        readonly List<Mother> _mothers;
        readonly Dictionary<string, Button> _buttons;
        Button _nexusButton;
        double _birthTimer;
        readonly double _birthInterval = 4000; //milliseconds

        public BirthRoom()
        {
            _children = [];
            _mothers = [];
            _buttons = [];

            _birthTimer = _birthInterval;
        }

        public void Initialize(Assets assets, GameState gs)
        {
            _assets = assets;
            _gState = gs;

            _screenCenter = _gState.ScreenSize / 2;
            CreateInterface();
        }

        private void CreateInterface()
        {
            var button = new Button(_assets.Square, new Vector2(15, 80), _assets.Font, $"Buy Mother\n{MotherCost()}W");
            _buttons.Add("BuyMother", button);
            button.Click += AddMother;
            //TODO: Give each room a title, top center. Make it use a string defined by each space.
            //TODO: Move nexus button to top right corner so there's a header.
            _nexusButton = new Button(_assets.Square, new Vector2(15, 0), _assets.Font, "Nexus");
            _nexusButton.SetButtonLocation(new Vector2(_nexusButton.Rect.X,
                _gState.ScreenSize.Y - _nexusButton.Rect.Height - 15));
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
            _buttons["BuyMother"].Text = $"Buy Mother\n{MotherCost()}W";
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

                if (_nexusButton.ContainsPoint(cl))
                {
                    return _gState.Spaces[SpaceNames.Nexus];
                }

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
            _gState.Worth += _children.Count(c => c.IsDead);
            _children.RemoveAll(c => c.IsDead);

            return null;
        }

        public Color GetBackgroundColor()
        {
            return Color.Black;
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

            _nexusButton.Draw(sb);

            var textureCenter = new Vector2(_assets.Circle.Width / 2, _assets.Circle.Height / 2);
            sb.Draw(_assets.Circle, _screenCenter, null, Color.Orange, 0f, textureCenter, 1f, SpriteEffects.None, 1f);
            sb.DrawString(_assets.Font, $"Worth: {_gState.Worth}", new Vector2(15, 15), Color.Orange);
        }

    }
}
