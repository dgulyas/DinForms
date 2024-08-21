using ThemisEngine.Controls;
using ThemisEngine.EngineUtil;
using ThemisEngine.Interfaces;

//Space for development and testing things

namespace HoleGame.Spaces.Dev
{
    internal class Dev : BaseSpace, ISpace
    {
        public string SpaceTitle { get; set; }
        public string ID { get; set; }

        public Dev(string id = null)
        {
            ID = id == null ? SpaceTitle : id;
        }

        public void Initialize(Engine engine)
        {
            SpaceTitle = "Dev";
            ID = SpaceIDs.Dev;

            var x = new MessageBox("TestingTesting");
            AddControl(x);
        }
    }
}
