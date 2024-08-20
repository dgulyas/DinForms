using ThemisEngine.Enums;

namespace ThemisEngine
{
    public interface ISpace : IPaintable, IUpdatable
    {
        string SpaceTitle { get; }

        string ID { get; set; }

        void Initialize(Engine engine);
    }
}
