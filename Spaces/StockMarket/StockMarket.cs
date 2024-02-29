using HoleGame.Common;
using HoleGame.State;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System;
using System.Collections.Generic;

namespace HoleGame.Spaces.StockMarket
{
    public class StockMarket : ISpace
    {
        public static string SpaceTitle = "Variance";

        GameState _gState;
        Resources _resources;
        HeaderBar _headerBar;

        List<Stock> _stocks;
        List<Button> _buttons;

        //All Text instances go in _texts, but the two kinds that get
        //updated differently are kept track of separately as well.
        List<Text> _text;
        List<Text> _priceTxts;
        List<Text> _numOwnedTxts;

        readonly Random _rand = new();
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

            _headerBar.Draw(sb);
        }

        public Color GetBackgroundColor()
        {
            return Color.Black;
        }

        public void Initialize(Resources r, GameState gs)
        {
            _gState = gs;
            _resources = r;

            _stocks =
            [
                new("AAAA", x => x % 20),
                new("B", x => 300 - x),
                new("CCCC", x => x / 2),
                new("DDD", x => _rand.Next(100))
            ];

            _buttons = [];
            _text = [];
            _priceTxts = [];
            _numOwnedTxts = [];

            var start = new Vector2(40, 100);
            for (int i = 0; i < _stocks.Count; i++)
            {
                MakeAStockUI(i, start);
                start.X += 300;
            }

            _stockTickTimer = _stockTickInterval;

            _headerBar = new HeaderBar(_gState, _resources, SpaceTitle);
            _headerBar.Initialize();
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
            _priceTxts.Add(stockPrice);
            _text.Add(stockPrice);
            current.Y += stockPrice.TextSize.Y + borderThickness;

            var stockAmount = MakeText(current, null, "Owned:{0}");
            stockAmount.FormatUpdate("0");
            _numOwnedTxts.Add(stockAmount);
            _text.Add(stockAmount);

            current.Y += stockAmount.TextSize.Y + borderThickness;

            var buyButton = new Button(_resources.Square, current, _resources.Font, "Buy");
            buyButton.Click += (sender, args) => BuySellStock(i, true);
            _buttons.Add(buyButton);

            current.X += buyButton.Rect.Width + borderThickness;

            var sellButton = new Button(_resources.Square, current, _resources.Font, "Sell");
            sellButton.Click += (sender, args) => BuySellStock(i, false);
            _buttons.Add(sellButton);
        }

        private Text MakeText(Vector2 pos, string tString, string fString)
        {
            return new Text
            {
                Font = _resources.Font,
                Position = pos,
                TextString = tString,
                FormatString = fString,
                Color = Color.Orange
            };
        }

        public ISpace Update(GameTime gameTime, Vector2? clickLocation)
        {
            if (clickLocation.HasValue)
            {
                var cl = clickLocation.Value;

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
                _numOwnedTxts[i].FormatUpdate(_stocks[i].Owned.ToString());
            }

            _stockTickTimer -= gameTime.ElapsedGameTime.TotalMilliseconds;
            if (_stockTickTimer < 0)
            {
                _tickNumber++;
                _tickNumber %= 50;

                for (int i = 0; i < _stocks.Count; i++)
                {
                    _priceTxts[i].FormatUpdate(GetPrice(i).ToString());
                }

                _stockTickTimer = _stockTickInterval + _stockTickTimer;
            }

            return _headerBar.Update(clickLocation);
        }

        private int GetPrice(int i)
        {
            return _stocks[i].CostFunc(_tickNumber);
        }

        private void BuySellStock(int index, bool buying)
        {
            var stock = _stocks[index];
            var price = GetPrice(index);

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
