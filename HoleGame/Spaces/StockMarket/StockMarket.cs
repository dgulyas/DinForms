// using HoleGame.Controls;
// using Microsoft.Xna.Framework;
// using System;
// using System.Collections.Generic;
// using ThemisEngine.Controls;
// using ThemisEngine.EngineUtil;
// using ThemisEngine.StackUtil;

// namespace HoleGame.Spaces.StockMarket
// {
//     public class StockMarket : BaseSpace
//     {
//         public override string SpaceTitle { get; set; }
//         public override string ID { get; set; }

//         List<Stock> _stocks;

//         readonly Random _rand = new();
//         int _tickNumber = 1;

//         public void Initialize(Engine engine)
//         {
//             SpaceTitle = "Variance";
//             ID = SpaceIDs.StockMarket;

//             var priceTickTimer = new Timer(2800);
//             priceTickTimer.Trigger += (a, b) => _tickNumber = _tickNumber % 50 + 1;
//             AddControl(priceTickTimer);

//             _stocks =
//             [
//                 //TODO: Make better price functions
//                 new("AAAA", x => x % 20 + 1, priceTickTimer),
//                 new("B", x => 300 - x, priceTickTimer),
//                 new("CCCC", x => x / 2, priceTickTimer),
//                 new("DDD", x => 2 * x, priceTickTimer)
//             ];

//             var start = new Vector2(40, 150);
//             foreach (var stock in _stocks)
//             {
//                 MakeAStockUI(stock, start);
//                 start.X += 300;
//             }

//             AddControl(new HeaderBar(SpaceTitle, engine));
//         }

//         private void MakeAStockUI(Stock stock, Vector2 start)
//         {
//             var margin = 4;

//             var stockName = new Text(start, stock.Name);
//             AddControl(stockName);

//             var stockPrice = new Text("Price:{0}W", () => stock.GetPrice().ToString());
//             stockPrice.Stack(stockName, StackDir.goDown, 0, margin);
//             AddControl(stockPrice);

//             var stockAmount = new Text("Owned:{0}", () => stock.Owned.ToString());
//             stockAmount.Stack(stockPrice, StackDir.goDown, 0, margin);
//             AddControl(stockAmount);

//             var buyButton = new Button("Buy");
//             buyButton.Stack(stockAmount, StackDir.goDown, 0, margin);
//             buyButton.Click += (sender, args) => stock.BuySingleStock();
//             AddControl(buyButton);

//             var sellButton = new Button("Sell");
//             sellButton.Stack(buyButton, StackDir.goRight, 0, margin);
//             sellButton.Click += (sender, args) => stock.SellSingleStock();
//             AddControl(sellButton);

//             var buyAllButton = new Button("Buy All");
//             buyAllButton.Stack(buyButton, StackDir.goDown, 0, margin);
//             buyAllButton.Click += (a, b) => stock.BuyAllStock();
//             AddControl(buyAllButton);

//             var sellAllButton = new Button("Sell All");
//             sellAllButton.Stack(buyAllButton, StackDir.goDown, 0, margin);
//             sellAllButton.Click += (a, b) => stock.SellAllStock();
//             AddControl(sellAllButton);

//             var profitText = new Text("Gain: {0}W", () => stock.Profit.ToString());
//             profitText.Stack(sellAllButton, StackDir.goDown, 0, margin);
//             AddControl(profitText);
//         }


//     }
// }
