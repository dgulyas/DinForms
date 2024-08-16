using ThemisEngine.Enums;

namespace ThemisEngine
{
    public interface ISpace : IPaintable, IUpdatable
    {
        string SpaceTitle { get; }

        SpaceID ID { get; }

        void Initialize();
    }
}
