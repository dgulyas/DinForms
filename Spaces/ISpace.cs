using HoleGame.Common;

namespace HoleGame.Spaces
{
    public interface ISpace : IPaintable, IUpdatable
    {
        string SpaceTitle { get; }

        Resources.SpaceID ID { get; }

        void Initialize();
    }
}
