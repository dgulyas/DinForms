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
            var game = new GameTopLevel();
            game.Run();
        }

    }
}