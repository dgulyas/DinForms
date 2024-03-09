using HoleGame.Common;
using HoleGame.State;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System.Collections.Generic;
using System.Linq;

namespace HoleGame.Spaces.Garden
{
    internal class Garden : BaseSpace, ISpace
    {
        public string SpaceTitle => "Growth";
        public Resources.SpaceID ID => Resources.SpaceID.Garden;

        private HeaderBar _headerBar;

        private NumberPicker _costPicker;

        private readonly List<Plant> _plants = [];

        //The centers of the locations a plant can grow
        private readonly List<Vector2> _pots = [];
        private int _potRadius = 100;

        public new void Draw(SpriteBatch sb)
        {
            base.Draw(sb);

            _pots.ForEach(p => sb.DrawCircle(p, 100, 30, Resources.DefaultColor));

            //draw plants after pots so they're on top
            _plants.ForEach(p => sb.DrawCircle(p.Position, p.Progress, 30, p.Color));

            _costPicker.Draw(sb);
            _headerBar.Draw(sb);
        }

        public new void Initialize(GameState gs)
        {
            base.Initialize(gs);

            _gState = gs;

            _headerBar = new HeaderBar(_gState, SpaceTitle);
            _headerBar.Initialize();

            for (int i = 0; i < 5; i++)
            {
                for (int j = 0; j < 4; j++)
                {
                    _pots.Add(new Vector2(250 + i * 250, 500 + j * 250));
                }
            }

            var buttonValues = new int[] { -1000, -10, 10, 1000 };
            _costPicker = new NumberPicker(new Vector2(500, 200), 10, buttonValues, "Seed Cost: {0}W", 1);
        }

        public void Update(GameTime gameTime, Vector2? clickLocation)
        {
            base.Update(clickLocation);

            if (clickLocation != null)
            {
                var cl = clickLocation.Value;

                //TODO: There's no way to indicate that this control handles the click.
                _costPicker.Update(cl);

                foreach (var pot in _pots)
                {
                    if (Vector2.Distance(pot, cl) < _potRadius) //clicked in a pot
                    {
                        var plant = _plants.FirstOrDefault(pl => pl.Position == pot);
                        if (plant == null) //pot is empty
                        {
                            var currPlantCost = _costPicker.Number;
                            if (_gState.Worth >= currPlantCost) //there's enough money
                            {
                                _gState.Worth -= currPlantCost;
                                _plants.Add(new Plant
                                {
                                    Position = pot,
                                    Color = Color.White,
                                    Goal = 100,
                                    Progress = 0,
                                    Worth = currPlantCost
                                });
                            }
                        }
                        else //Pot contains plant
                        {
                            if (plant.Progress >= plant.Goal) //Plant is finished growing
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

            _headerBar.Update(clickLocation);
        }

    }
}
