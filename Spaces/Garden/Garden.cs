using HoleGame.Common;
using HoleGame.State;
using Microsoft.VisualBasic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System.Collections.Generic;
using System.Linq;

namespace HoleGame.Spaces.Garden
{
    internal class Garden : ISpace
    {
        public string SpaceTitle => "Growth";

        private GameState _gState;
        private HeaderBar _headerBar;

        private List<Button> _buttons;
        private readonly List<Text> _text = [];

        private readonly List<Plant> _plants = [];

        //The centers of the locations a plant can grow
        private readonly List<Vector2> _pots = [];
        private int _potRadius = 100;
        private int _currPlantCost = 10;
        //TODO: Ideally there should be a curve where the larger the price
        //the longer it takes to grow and the more you gain. Maybe 2x time
        //and 3x gain?

        public void Draw(SpriteBatch sb)
        {
            _pots.ForEach(p => sb.DrawCircle(p, 100, 30, Resources.DefaultColor));

            //draw plants after pots so they're on top
            _plants.ForEach(p => sb.DrawCircle(p.Position, p.Progress, 30, p.Color));

            _text.ForEach(t => t.Draw(sb));
            _buttons.ForEach(b => b.Draw(sb));

            _headerBar.Draw(sb);
        }

        public void Initialize(GameState gs)
        {
            _gState = gs;

            _headerBar = new HeaderBar(_gState, SpaceTitle);
            _headerBar.Initialize();

            for(int i = 0; i < 5; i++)
            {
                for(int j = 0; j < 4; j++)
                {
                    _pots.Add(new Vector2(250 + i * 250, 500 + j * 250));
                }
            }

            //TODO: Extract this number selector into it's own class for reuse
            var t = new Text
            {
                FormatString = "Seed Cost: {0}W",
                Position = new Vector2(400, 200)
            };
            t.FormatUpdate(_currPlantCost.ToString());
            _text.Add(t);

            _buttons = new List<Button>();

            var buttonValues = new int[] {-1000, -10, 10, 1000};
            var position = new Vector2(400, t.Bottom + 20);
            foreach (int buttonValue in buttonValues)
            {
                var rect = AddPriceChangeButton(buttonValue, position);
                position = new Vector2(rect.Right + 20, rect.Y);
            }
        }

        private Rectangle AddPriceChangeButton(int amount, Vector2 position)
        {
            var text = amount.ToString();
            if(amount > 0)
            {
                text.Prepend('+');
            }
            var b = new Button(text, position);
            b.Click += (sender, args) => ChangePlantCost(amount);
            _buttons.Add(b);
            return b.Rect;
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
                            {
                                _gState.Worth += (int)(plant.Worth * 2.5);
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
                    p.Progress += 4f / p.Worth;
                }
            }
            //The above code makes the plant take longer to grow the more it costs but makes
            //the grown plant worth more. If you double the cost of the plant it takes
            //2x to grow but returns 2.5x the cost. The Worth/second is better the more
            //expensive the plant was.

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
