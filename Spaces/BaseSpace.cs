using HoleGame.Common;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System.Collections.Generic;

namespace HoleGame.Spaces
{
    public class BaseSpace : IUpdatable, IPaintable
    {
        public List<IUpdatable> Updatables = [];
        public List<IPaintable> Drawables = [];

        private List<object> _toRemove = [];
        private List<object> _toAdd = [];

        public virtual void Update(GameTime gameTime, Vector2? clickLocation)
        {
            UpdateLists();
            Updatables.ForEach(u => u.Update(gameTime, clickLocation));
            UpdateLists();
        }

        public virtual void Draw(SpriteBatch sb)
        {
            Drawables.ForEach(d => d.Draw(sb));
        }

        public void AddControl(object control)
        {
            _toAdd.Add(control);
        }

        public void AddControls(List<object> controls)
        {
            _toAdd.AddRange(controls);
        }

        public void RemoveControl(object control)
        {
            _toRemove.Add(control);
        }

        public void RemoveControls(List<object> controls)
        {
            _toRemove.AddRange(controls);
        }

        private void UpdateLists()
        {
            foreach (var control in _toRemove)
            {
                if (control is IUpdatable)
                {
                    Updatables.Remove(control as IUpdatable);
                }

                if (control is IPaintable)
                {
                    Drawables.Remove(control as IPaintable);
                }
            }
            _toRemove.Clear();

            foreach (var control in _toAdd)
            {
                if (control is IUpdatable)
                {
                    Updatables.Add(control as IUpdatable);
                }

                if (control is IPaintable)
                {
                    Drawables.Add(control as IPaintable);
                }
            }
            _toAdd.Clear();
        }

    }
}
