using HoleGame.Common;
using HoleGame.State;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System;
using System.Collections.Generic;
using System.Linq;

namespace HoleGame.Spaces.BirthRoom
{
    public class BirthRoom : BaseSpace, ISpace
    {
        public string SpaceTitle => "Generation";
        public Resources.SpaceID ID => Resources.SpaceID.BirthRoom;

        HeaderBar _headerBar;

        Vector2 _screenCenter;
        //readonly List<Child> _children = [];
        readonly List<Mother> _mothers = [];

        private Button _buyMotherButton;

        private Timer _birthTimer;

        public void Initialize()
        {
            _screenCenter = Resources.ScreenSize / 2;
            CreateInterface();

            _birthTimer = new Timer(4000);
            _birthTimer.Trigger += (sender, args) => BirthChildren();
            AddControl(_birthTimer);
        }

        private void CreateInterface()
        {
            _headerBar = new HeaderBar(SpaceTitle);
            _headerBar.Initialize();
            AddControl(_headerBar);

            _buyMotherButton = new Button($"Buy Mother\n{MotherCost()}W", new Vector2(25, 150));
            _buyMotherButton.Click += AddMother;
            AddControl(_buyMotherButton);

            var button = new Button("Mother\nCollapse", new Vector2(15, _buyMotherButton.Rect.Bottom + 10));
            button.Visible = false;
            AddControl(button);
        }

        public void AddMother(object sender, EventArgs e)
        {
            var cost = MotherCost();
            if (Resources.GState.Worth < cost)
            {
                return;
            }

            Resources.GState.Worth -= cost;
            _mothers.Add(new Mother(this, _mothers.Count, _screenCenter));
            _buyMotherButton.TextString = $"Buy Mother\n{MotherCost()}W";
        }

        public int MotherCost()
        {
            return (int)(Math.Pow(1.07, _mothers.Count));
        }

        public new void Update(GameTime gameTime, Vector2? clickLocation)
        {
            base.Update(gameTime, clickLocation);
            UpdateMothers();
            UpdateHandleClick(clickLocation);

            _headerBar.Update(clickLocation);
        }

        private void UpdateMothers()
        {
            Mother.OffsetAngle += 0.1;
            if (_mothers.Count >= 8)
            {
                //_buttons["MotherCollapse"].Visible = true;
            }
        }

        private void BirthChildren()
        {
            foreach (var m in _mothers)
            {
                var child = m.Birth(_screenCenter);
                AddControl(child);
            }
        }

        private void UpdateHandleClick(Vector2? clickLocation)
        {
            if (clickLocation.HasValue)
            {
                var cl = clickLocation.Value;

                if (Vector2.Distance(cl, _screenCenter) > Resources.Circle.Bounds.Width / 2)
                {
                    AddControl(new Child(this, cl, _screenCenter));
                }
            }
        }

        public new void Draw(SpriteBatch sb)
        {
            base.Draw(sb);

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
