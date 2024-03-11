using HoleGame.Common;
using HoleGame.State;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System.Collections.Generic;

namespace HoleGame.Spaces
{
    public class BaseSpace
    {
        protected List<IUpdatable> _updatables = [];
        protected List<IViewable> _drawables = [];

        private List<object> _toRemove = [];
        private List<object> _toAdd = [];

        public void Update(GameTime gameTime, Vector2? clickLocation)
        {
            UpdateLists();
            _updatables.ForEach(u => u.Update(gameTime, clickLocation));
            UpdateLists();
        }

        public void Draw(SpriteBatch sb)
        {
            _drawables.ForEach(d => d.Draw(sb));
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
            foreach(var control in _toRemove)
            {
                if (control is IUpdatable)
                {
                    _updatables.Remove(control as IUpdatable);
                }

                if (control is IViewable)
                {
                    _drawables.Remove(control as IViewable);
                }
            }
            _toRemove.Clear();

            foreach (var control in _toAdd)
            {
                if (control is IUpdatable)
                {
                    _updatables.Add(control as IUpdatable);
                }

                if (control is IViewable)
                {
                    _drawables.Add(control as IViewable);
                }
            }
            _toAdd.Clear();
        }

    }
}
