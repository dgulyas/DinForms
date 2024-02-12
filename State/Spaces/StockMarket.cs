using HoleGame.Common;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System;
using System.Collections.Generic;

namespace HoleGame.State.Spaces
{
    public class StockMarket : ISpace
    {
        List<Func<int, int>> _stocks;
        List<Button> _buttons;
        List<String> _stockNames;

        double _stockTickTimer;
        readonly double _stockTickInterval = 4000; //milliseconds

        public void Draw(SpriteBatch sb)
        {
            _stocks = new List<Func<int, int>>();
            _stocks.Add(x => x % 20);

            _stockTickTimer = _stockTickInterval;
        }

        public Color GetBackgroundColor()
        {
            return Color.Black;
        }

        public void Initialize(Assets assets, GlobalState gs)
        {

        }

        public ISpace Update(GameTime gameTime, Vector2? clickLocation)
        {
            _stockTickTimer =- gameTime.ElapsedGameTime.TotalMilliseconds;
            if( _stockTickTimer < 0 )
            {

                _stockTickTimer = _stockTickInterval + _stockTickTimer;
            }

            return null;
        }
    }
}
