using ThemisEngine;
using ThemisEngine.Enums;

namespace HoleGame.Spaces
{
    public interface ISpace : IPaintable, IUpdatable
    {
        string SpaceTitle { get; }

        SpaceID ID { get; }

        void Initialize();
    }
}
