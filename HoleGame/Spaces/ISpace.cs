using HoleGame.Common;
using HoleGame.Common.Enums;

namespace HoleGame.Spaces
{
    public interface ISpace : IPaintable, IUpdatable
    {
        string SpaceTitle { get; }

        SpaceID ID { get; }

        void Initialize();
    }
}
