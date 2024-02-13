using HoleGame.Common;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System;
using System.Collections;
using System.Collections.Generic;

namespace HoleGame.State.Spaces
{
    public class StockMarket : ISpace
    {
        public static string ID = "StockMarket";

        GlobalState _gState;
        Assets _assets;

        List<Stock> _stocks;
        List<Button> _buttons;

        Random _rand = new Random();
        byte _tickNumber = 0;
        double _stockTickTimer;
        readonly double _stockTickInterval = 4000; //milliseconds

        public void Draw(SpriteBatch sb)
        {
            foreach (var b in _buttons)
            {
                b.Draw(sb);
            }
        }

        public Color GetBackgroundColor()
        {
            return Color.Black;
        }

        public void Initialize(Assets assets, GlobalState gs)
        {
            _gState = gs;
            _assets = assets;

            _stocks = new List<Stock>();
            _stocks.Add(new Stock("AAAA", x => x % 20));
            _stocks.Add(new Stock("B", x => 300 - x));
            _stocks.Add(new Stock("CCCC", x => x / 2));
            _stocks.Add(new Stock("DDD", x => _rand.Next(100)));

            _buttons = new List<Button>();

            var nextHeight = 80;
            for(int i = 0; i < _stocks.Count; i++)
            {
                var stock = _stocks[i];
                var button = new Button(_assets.Square, new Vector2(15, nextHeight), _assets.Font, $"Buy {stock.Name}\n{GetPrice(i)}W");
                _buttons.Add(button);

                nextHeight += button.GetHeight() + 10;
            }

            _stockTickTimer = _stockTickInterval;
        }

        public ISpace Update(GameTime gameTime, Vector2? clickLocation)
        {
            _stockTickTimer -= gameTime.ElapsedGameTime.TotalMilliseconds;
            if( _stockTickTimer < 0 )
            {
                _tickNumber++;
                _tickNumber %= 4;

                for(int i = 0; i < _stocks.Count; i++)
                {
                    _buttons[i].SetText(GetBuyString(i));
                }

                _stockTickTimer = _stockTickInterval + _stockTickTimer;
            }

            return null;
        }

        private string GetBuyString(int i)
        {
            return $"Buy {_stocks[i].Name}\n{GetPrice(i)}W";
        }

        private int GetPrice(int i)
        {
            return _stocks[i].Cost(_tickNumber);
        }
    }
}
