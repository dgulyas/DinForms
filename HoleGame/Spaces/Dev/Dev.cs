using HoleGame.Common;
using HoleGame.Common.Enums;
using Microsoft.Xna.Framework;

//Space for development and testing things

namespace HoleGame.Spaces.Dev
{
    internal class Dev : BaseSpace, ISpace
    {
        public string SpaceTitle => "Dev";

        public SpaceID ID => SpaceID.Dev;

        public void Initialize()
        {
            var x = new MessageBox("TestingTesting");
            AddControl(x);
        }
    }
}
