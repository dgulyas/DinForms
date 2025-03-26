using HoleGame.Spaces.TopLevel;
using ThemisEngine.EngineUtil;

namespace MonoTest
{
    public class Program
    {
        private static void Main()
        {
            var engine = new Engine(new TopSpace());
            engine.Run();
        }

    }
}