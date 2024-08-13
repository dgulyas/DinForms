using UiEngine.Enums;

namespace UiEngine
{
    public interface ISpace : IPaintable, IUpdatable
    {
        string SpaceTitle { get; }

        SpaceID ID { get; }

        void Initialize();
    }
}
