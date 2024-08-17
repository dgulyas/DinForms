using ThemisEngine.Enums;

namespace ThemisEngine
{
    public class GameEngineState
    {
        public Dictionary<SpaceID, ISpace> Spaces = [];
        public SpaceID ActiveSpace = SpaceID.Nexus;
        public SpaceID? NextActiveSpace = null;
    }
}
