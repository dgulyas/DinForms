using HoleGame.Common;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System;
using System.Collections.Generic;

namespace HoleGame.Spaces.StockMarket
{
    public class StockMarket : BaseSpace, ISpace
    {
        public string SpaceTitle => "Variance";
        public Resources.SpaceID ID => Resources.SpaceID.StockMarket;

        List<Stock> _stocks;

        readonly Random _rand = new();
        int _tickNumber = 1;

        public new void Draw(SpriteBatch sb)
        {
            base.Draw(sb);
        }

        public void Initialize()
        {
            var priceTickTimer = new Timer(2800);
            priceTickTimer.Trigger += (a, b) => _tickNumber = _tickNumber % 50 + 1;
            AddControl(priceTickTimer);

            _stocks =
            [
                //TODO: Make better price functions
                new("AAAA", x => x % 20 + 1, priceTickTimer),
                new("B", x => 300 - x, priceTickTimer),
                new("CCCC", x => x / 2, priceTickTimer),
                new("DDD", x => 2*x, priceTickTimer)
            ];

            var start = new Vector2(40, 150);
            foreach ( var stock in _stocks)
            {
                MakeAStockUI(stock, start);
                start.X += 300;
            }

            AddControl(new HeaderBar(SpaceTitle));
        }

        private void MakeAStockUI(Stock stock, Vector2 start)
        {
            var borderThickness = 4;
            var current = new Vector2(start.X, start.Y);

            var stockName = new Text(current, stock.Name);
            AddControl(stockName);
            current.Y += stockName.TextSize.Y + borderThickness;

            var stockPrice = new Text(current, null, "Price:{0}W", stock.GetPrice().ToString());
            stockPrice.FormatValue = () => stock.GetPrice().ToString();
            AddControl(stockPrice);
            current.Y += stockPrice.TextSize.Y + borderThickness;

            var stockAmount = new Text(current, null, "Owned:{0}", stock.Owned.ToString());
            stockAmount.FormatValue = () => stock.Owned.ToString();
            AddControl(stockAmount);
            current.Y += stockAmount.TextSize.Y + borderThickness;

            var buyButton = new Button("Buy", current);
            buyButton.Click += (sender, args) => stock.BuySingleStock();
            AddControl(buyButton);
            current.X += buyButton.Rect.Width + borderThickness;

            var sellButton = new Button("Sell", current);
            sellButton.Click += (sender, args) => stock.SellSingleStock();
            AddControl(sellButton);

            var buyAllButton = new Button("Buy All", new Vector2(buyButton.Rect.X, buyButton.Rect.Bottom + borderThickness));
            buyAllButton.Click += (a, b) => stock.BuyAllStock();
            AddControl(buyAllButton);

            var sellAllButton = new Button("Sell All", new Vector2(buyAllButton.Rect.X, buyAllButton.Rect.Bottom + borderThickness));
            sellAllButton.Click += (a, b) => stock.SellAllStock();
            AddControl(sellAllButton);

            var profitText = new Text(new Vector2(sellAllButton.Rect.X, sellAllButton.Rect.Bottom + borderThickness), null);
            profitText.FormatString = "Gain: {0}W";
            profitText.FormatValue = () => stock.Profit.ToString();
            AddControl(profitText);
        }

        public new void Update(GameTime gameTime, Vector2? clickLocation)
        {
            base.Update(gameTime, clickLocation);
        }

    }
}
