using ThemisEngine;
using ThemisEngine.Controls;

//Space for development and testing things

namespace HoleGame.Spaces.Dev
{
    internal class Dev : BaseSpace, ISpace
    {
        public string SpaceTitle => "Dev";

        public string ID { get; private set; }

        public Dev(string id = null)
        {
            ID = id == null ? SpaceTitle : id;
        }

        public void Initialize()
        {
            var x = new MessageBox("TestingTesting");
            AddControl(x);
        }
    }
}
