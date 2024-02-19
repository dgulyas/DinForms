using HoleGame.Common;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System;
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
        Button _nexusButton;

        //All texts go in _texts, but the two kinds that get
        //updated are kept track of separately as well.
        List<Text> _text;
        List<Text> _prices;
        List<Text> _numOwned;

        Random _rand = new Random();
        byte _tickNumber = 0;
        double _stockTickTimer;
        readonly double _stockTickInterval = 2800; //milliseconds

        public void Draw(SpriteBatch sb)
        {
            foreach (var b in _buttons)
            {
                b.Draw(sb);
            }
            foreach (var t in _text)
            {
                t.Draw(sb);
            }

            sb.DrawString(_assets.Font, $"Worth: {_gState.Worth}", new Vector2(15, 15), Color.Orange);
            _nexusButton.Draw(sb);
        }

        public Color GetBackgroundColor()
        {
            return Color.Black;
        }

        public void Initialize(Assets assets, GlobalState gs)
        {
            _gState = gs;
            _assets = assets;

            _stocks = new List<Stock>
            {
                new Stock("AAAA", x => x % 20),
                new Stock("B", x => 300 - x),
                new Stock("CCCC", x => x / 2),
                new Stock("DDD", x => _rand.Next(100))
            };

            _buttons = new List<Button>();
            _text = new List<Text>();
            _prices = new List<Text>();
            _numOwned = new List<Text>();

            var start = new Vector2(40, 100);
            for(int i = 0; i < _stocks.Count; i++)
            {
                MakeAStockUI(i, start);
                start.X += 300;
            }

            _stockTickTimer = _stockTickInterval;

            _nexusButton = new Button(_assets.Square, new Vector2(15, 0), _assets.Font, "Nexus");
            _nexusButton.SetButtonLocation(new Vector2(_nexusButton.Rect.X,
                _gState.ScreenSize.Y - _nexusButton.Rect.Height - 15));
        }

        private void MakeAStockUI(int i, Vector2 start)
        {
            var borderThickness = 4;
            var stock = _stocks[i];
            var current = new Vector2(start.X, start.Y);

            var stockName = MakeText(current, stock.Name, null);
            _text.Add(stockName);
            current.Y += stockName.TextSize.Y + borderThickness;

            var stockPrice = MakeText(current, null, "Price:{0}W");
            stockPrice.FormatUpdate("0");
            _prices.Add(stockPrice);
            _text.Add(stockPrice);
            current.Y += stockPrice.TextSize.Y + borderThickness;

            var stockAmount = MakeText(current, null, "Owned:{0}");
            stockAmount.FormatUpdate("0");
            _numOwned.Add(stockAmount);
            _text.Add(stockAmount);

            current.Y += stockAmount.TextSize.Y + borderThickness;

            var buyButton = new Button(_assets.Square, current, _assets.Font, "Buy");
            buyButton.Click += (sender, args) => BuySellStock(i, true);
            _buttons.Add(buyButton);

            current.X += buyButton.Rect.Width + borderThickness;

            var sellButton = new Button(_assets.Square, current, _assets.Font, "Sell");
            sellButton.Click += (sender, args) => BuySellStock(i, false);
            _buttons.Add(sellButton);
        }

        private Text MakeText(Vector2 pos, string tString, string fString)
        {
            return new Text
            {
                Font = _assets.Font,
                Position = pos,
                TextString = tString,
                FormatString = fString,
                Color = Color.Orange
            };
        }

        public ISpace Update(GameTime gameTime, Vector2? clickLocation)
        {
            if(clickLocation.HasValue)
            {
                var cl = clickLocation.Value;
                if (_nexusButton.ContainsPoint(cl))
                {
                    return _gState.Spaces[SpaceNames.Nexus];
                }

                for (int i = 0; i < _buttons.Count; i++)
                {
                    Button b = _buttons[i];
                    if (b.ContainsPoint(cl))
                    {
                        b.ClickButton();
                        break;
                    }
                }
            }

            for (int i = 0; i < _stocks.Count; i++)
            {
                _numOwned[i].FormatUpdate(_stocks[i].Owned.ToString());
            }

            _stockTickTimer -= gameTime.ElapsedGameTime.TotalMilliseconds;
            if( _stockTickTimer < 0 )
            {
                _tickNumber++;
                _tickNumber %= 50;

                for (int i = 0; i < _stocks.Count; i++)
                {
                    _prices[i].FormatUpdate(GetPrice(i).ToString());
                    _numOwned[i].FormatUpdate(_stocks[i].Owned.ToString());
                }

                _stockTickTimer = _stockTickInterval + _stockTickTimer;
            }

            return null;
        }

        private int GetPrice(int i)
        {
            return _stocks[i].CostFunc(_tickNumber);
        }

        private void BuySellStock(int index, bool buying)
        {
            var price = GetPrice(index);
            var stock = _stocks[index];

            if (buying)
            {
                if (_gState.Worth >= price)
                {
                    _gState.Worth -= price;
                    stock.Owned++;
                }
            }
            else
            {
                if (stock.Owned > 0)
                {
                    _gState.Worth += price;
                    stock.Owned--;
                }
            }
        }

    }
}
