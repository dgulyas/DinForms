using HoleGame.Common;

namespace HoleGame.Spaces
{
    public interface ISpace : IViewable, IUpdatable
    {
        string SpaceTitle { get; }

        Resources.SpaceID ID { get; }

        void Initialize();
    }
}
