using HoleGame.Common;
using HoleGame.State;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System.Collections.Generic;
using System.Linq;

namespace HoleGame.Spaces.Garden
{
    internal class Garden : ISpace
    {
        public static string SpaceTitle = "Growth";

        private Resources _resources;
        private GameState _gState;
        private HeaderBar _headerBar;

        private List<Button> _buttons;
        private List<Text> _text;

        private List<Plant> _plants;

        //The centers of the locations a plant can grow
        private List<Vector2> _pots;
        private int _potRadius = 100;
        private int _defaultPlantCost = 1;
        private int _currPlantCost = 10;
        //TODO: Add value selector user interface for plant cost
        //TODO: Ideally there should be a curve where the larger the price
        //the longer it takes to grow and the more you gain. Maybe 2x time
        //and 3x gain?

        public void Draw(SpriteBatch sb)
        {
            _pots.ForEach(p => sb.DrawCircle(p, 100, 30, _resources.DefaultColor));

            //draw plants after pots so they're on top
            _plants.ForEach(p => sb.DrawCircle(p.Position, p.Progress, 30, p.Color));

            _text.ForEach(t => t.Draw(sb));
            _buttons.ForEach(b => b.Draw(sb));

            _headerBar.Draw(sb);
        }

        public Color GetBackgroundColor()
        {
            return Color.Black;
        }

        public void Initialize(Resources r, GameState gs)
        {
            _resources = r;
            _gState = gs;

            _headerBar = new HeaderBar(_gState, _resources, SpaceTitle);
            _headerBar.Initialize();

            _plants = new List<Plant>();
            _pots = new List<Vector2>();
            for(int i = 0; i < 5; i++)
            {
                for(int j = 0; j < 4; j++)
                {
                    _pots.Add(new Vector2(250 + i * 250, 500 + j * 250));
                }
            }

            _text = new List<Text>();

            var t = new Text
            {
                Font = _resources.Font,
                Color = Color.Orange,
                FormatString = "Seed Cost: {0}W",
                Position = new Vector2(400, 200)
            };
            t.FormatUpdate(_currPlantCost.ToString());
            _text.Add(t);

            _buttons = new List<Button>();

            var b = new Button(_resources.Square, new Vector2(400, t.Position.Y + t.TextSize.Y + 20), _resources.Font, "+10");
            b.Click += (sender, args) => ChangePlantCost(10);
            _buttons.Add(b);

            b = new Button(_resources.Square, new Vector2(b.Rect.X + b.Rect.Width + 20, b.Rect.Y), _resources.Font, "+1");
            b.Click += (sender, args) => ChangePlantCost(1);
            _buttons.Add(b);

            b = new Button(_resources.Square, new Vector2(b.Rect.X + b.Rect.Width + 20, b.Rect.Y), _resources.Font, "-1");
            b.Click += (sender, args) => ChangePlantCost(-1);
            _buttons.Add(b);

            b = new Button(_resources.Square, new Vector2(b.Rect.X + b.Rect.Width + 20, b.Rect.Y), _resources.Font, "-10");
            b.Click += (sender, args) => ChangePlantCost(-10);
            _buttons.Add(b);

        }

        public ISpace Update(GameTime gameTime, Vector2? clickLocation)
        {
            if (clickLocation != null)
            {
                var cl = clickLocation.Value;

                foreach (var b in _buttons)
                {
                    if (b.ContainsPoint(cl))
                    {
                        b.ClickButton();
                    }
                }
                foreach (var pot in _pots)
                {
                    if (Vector2.Distance(pot, cl) < _potRadius) //clicked in a pot
                    {
                        var plant = _plants.FirstOrDefault(pl => pl.Position == pot);
                        if (plant == null) //pot is empty
                        {
                            if (_gState.Worth >= _currPlantCost) //there's enough money
                            {
                                _gState.Worth -= _currPlantCost;
                                _plants.Add(new Plant
                                {
                                    Position = pot,
                                    Color = Color.White,
                                    Goal = 100,
                                    Progress = 0,
                                    Worth = _currPlantCost
                                });
                            }
                        }
                        else //Pot contains plant
                        {
                            if(plant.Progress >= plant.Goal) //Plant is finished growing
                            { //TODO: This probably isn't the best return function
                                _gState.Worth += plant.Worth * 2;
                                _plants.Remove(plant);
                            }
                        }
                    }
                }
            }

            foreach (var p in _plants)
            {
                if (p.Progress < p.Goal)
                {
                    p.Progress += 0.4f;
                }
            }

            _text[0].FormatUpdate(_currPlantCost.ToString());

            return _headerBar.Update(clickLocation);
        }

        private void ChangePlantCost(int diff)
        {
            if(_currPlantCost + diff > -1)
            {
                _currPlantCost += diff;
            }
        }
    }
}
