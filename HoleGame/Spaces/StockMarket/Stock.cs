using System;
using ThemisEngine.Controls;


namespace HoleGame.Spaces.StockMarket
{
    public class Stock
    {
        public string Name;
        public int Owned = 0;
        private Func<int, int> _costFunc;
        public int Profit = 0;

        private int _step = 1;

        public Stock(string name, Func<int, int> cost, Timer timer)
        {
            Name = name;
            _costFunc = cost;
            timer.Trigger += (a, b) => TickPrice();
        }

        public void TickPrice()
        {
            //Range of 1-50
            _step %= 50;
            _step++;
        }

        public int GetPrice()
        {
            return _costFunc(_step);
        }

        public void SellSingleStock()
        {
            if (Owned > 0)
            {
                var price = GetPrice();
                Resources.GState.Worth += price;
                Profit += price;
                Owned--;
            }
        }

        public void BuySingleStock()
        {
            var price = GetPrice();
            if (Resources.GState.Worth >= price)
            {
                Resources.GState.Worth -= price;
                Profit -= price;
                Owned++;
            }
        }

        public void BuyAllStock()
        {
            var price = GetPrice();
            var numCanBuy = Resources.GState.Worth / price;
            if (numCanBuy > 0)
            {
                var totalCost = numCanBuy * price;
                Resources.GState.Worth -= totalCost;
                Profit -= totalCost;
                Owned += numCanBuy;
            }
        }

        public void SellAllStock()
        {
            var totalCost = GetPrice() * Owned;
            Resources.GState.Worth += totalCost;
            Profit += totalCost;
            Owned = 0;
        }

    }
}
