using HoleGame.Common;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System.Collections.Generic;

namespace HoleGame.Spaces
{
    public class BaseSpace
    {
        public List<IUpdatable> Updatables = [];
        public List<IViewable> Drawables = [];

        private List<object> _toRemove = [];
        private List<object> _toAdd = [];

        public void Update(GameTime gameTime, Vector2? clickLocation)
        {
            UpdateLists();
            Updatables.ForEach(u => u.Update(gameTime, clickLocation));
            UpdateLists();
        }

        public void Draw(SpriteBatch sb)
        {
            Drawables.ForEach(d => d.Draw(sb));
        }

        public void AddControl(object control)
        {
            _toAdd.Add(control);
        }

        public void RemoveControl(object control)
        {
            _toRemove.Add(control);
        }

        private void UpdateLists()
        {
            foreach (var control in _toRemove)
            {
                if (control is IUpdatable)
                {
                    Updatables.Remove(control as IUpdatable);
                }

                if (control is IViewable)
                {
                    Drawables.Remove(control as IViewable);
                }
            }
            _toRemove.Clear();

            foreach (var control in _toAdd)
            {
                if (control is IUpdatable)
                {
                    Updatables.Add(control as IUpdatable);
                }

                if (control is IViewable)
                {
                    Drawables.Add(control as IViewable);
                }
            }
            _toAdd.Clear();
        }

    }
}
