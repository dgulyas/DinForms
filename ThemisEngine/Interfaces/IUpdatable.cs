using Microsoft.Xna.Framework;
using ThemisEngine.EngineUtil;

namespace ThemisEngine.Interfaces
{
    public interface IUpdatable
    {
        //Yes Updatable is spelled wrong, so that it doesn't conflict with IUpdateable in XNA
        void Update(GameTime gameTime, MouseInput mouse);
    }
}
