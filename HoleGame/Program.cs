using HoleGame;
using HoleGame.Spaces.BirthRoom;
using HoleGame.Spaces.Dev;
using HoleGame.Spaces.EndScreen;
using HoleGame.Spaces.Garden;
using HoleGame.Spaces.Nexus;
using HoleGame.Spaces.StockMarket;
using HoleGame.State;
using System;
using System.Collections.Generic;

namespace MonoTest
{
    public class Program
    {
        private static void Main()
        {
            var spaces = new List<Type>
            {
                typeof(BirthRoom),
                typeof(StockMarket),
                typeof(Garden),
                typeof(Flip),
                typeof(Dev),
                typeof(Nexus),
                typeof(EndScreen),
            };


            var gs = new GameState();
            var game = new GameTopLevel(gs, spaces);
            game.Run();
        }

    }
}