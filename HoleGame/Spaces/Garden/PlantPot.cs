using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ThemisEngine.Controls;
using ThemisEngine.Drawing;
using ThemisEngine.EngineUtil;
using ThemisEngine.Interfaces;

namespace HoleGame.Spaces.Garden
{
    internal class PlantPot : IPaintable, IUpdatable
    {
        //Players can plant a plant for a certain amount of worth.
        //After a while it'll be grown and they get more than they spent.
        //Like a GIC!

        //If there's a plant in the pot.
        private bool _planted;

        private float _progress; //How much it has grown
        private int _goal; //How much it needs to grow
        private int _worth; //How much was spent

        private Vector2 _position;
        private Color _plantColor = Color.White;

        private int _potRadius = 100;
        private NumberPicker _priceInput;

        public PlantPot(Vector2 position, NumberPicker priceInput)
        {
            _position = position;
            _priceInput = priceInput;
        }

        public void Draw(SpriteBatch sb, Vector2 offset)
        {
            sb.DrawCircle(_position + offset, 100, 30, Colors.DefaultColor);

            if (_planted)
            {
                sb.DrawCircle(_position + offset, _progress, 30, _plantColor);
            }
        }

        public void Update(GameTime gameTime, MouseInput mouse)
        {
            //Note the difference between the growth rate and the amount
            //the plant is worth when harvested. A more expensive plant
            //should give a higher worth/sec return.
            if (_planted && _progress < _goal)
            {
                _progress += 4f / _worth;
            }

            if (mouse.Clicked && !mouse.ClickHandled && Vector2.Distance(_position, mouse.Location) < _potRadius) //clicked in a pot
            {
                mouse.ClickHandled = true;

                if (!_planted) //pot is empty
                {
                    var currPlantCost = _priceInput.Number;
                    if (GS.GState.Worth >= currPlantCost) //there's enough money
                    {
                        GS.GState.Worth -= currPlantCost;

                        _planted = true;
                        _progress = 0;
                        _goal = 100;
                        _worth = currPlantCost;
                    }
                }
                else //Pot contains plant
                {
                    if (_progress >= _goal) //Plant is finished growing
                    {
                        GS.GState.Worth += (int)(_worth * 2.5);
                        _planted = false;
                    }
                }
            }
        }

    }
}
