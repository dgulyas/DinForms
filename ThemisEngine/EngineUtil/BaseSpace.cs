using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ThemisEngine.Interfaces;
using ThemisEngine.Extensions;

namespace ThemisEngine.EngineUtil
{
    public abstract class BaseSpace : IUpdatable, IPaintable
    {
        public abstract string SpaceTitle { get; set; }
        public abstract string ID { get; set; }


        public List<IUpdatable> Updatables = [];
        public List<IPaintable> Drawables = [];

        //Hidden determines if it's drawn or not
        public bool Hidden = true;

        //Paused determines if it's updated or not
        public bool Paused = false;

        //The area that the space covers. Used for deciding if the click was inside the space.
        public Rectangle Area = new Rectangle(0,0,(int)Resources.ScreenSize.X, (int)Resources.ScreenSize.Y);

        public LinkedList<BaseSpace> Spaces = new LinkedList<BaseSpace>();

        private readonly List<object> _toRemove = [];
        private readonly List<object> _toAdd = [];

        public void AddSpace(BaseSpace space)
        {
            Spaces.AddLast(space);
        }

        public void RemoveSpace(BaseSpace space)
        {
            Spaces.Remove(space);
        }

        public void MoveSpaceToTop(BaseSpace space)
        {
            Spaces.Remove(space);
            Spaces.AddLast(space);
        }

        public virtual void Update(GameTime gameTime, Vector2? clickLocation)
        {   
            if(Paused){
                return;
            }

            var cl = Hidden ? null : clickLocation;
            UpdateControlLists();

            Spaces.ForEach(s => {
                s.Update(gameTime, cl);
                if(s.ContainsClick(cl)){
                    cl = null;
                }
            }, true);

            Updatables.ForEach(u => u.Update(gameTime, cl)); 
            UpdateControlLists();
        }

        public virtual void Draw(SpriteBatch sb)
        {
            if(!Hidden)
            {
                Drawables.ForEach(d => d.Draw(sb));
                Spaces.ForEach(s => s.Draw(sb));
            }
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

        public bool ContainsClick(Vector2? clickLocation)
        {
            return !Hidden && clickLocation.HasValue && Area.Contains(clickLocation.Value);
        }

        private void UpdateControlLists()
        {
            foreach (var control in _toRemove)
            {
                if (control is IUpdatable)
                {
                    Updatables.Remove((IUpdatable)control);
                }

                if (control is IPaintable)
                {
                    Drawables.Remove((IPaintable)control);
                }
            }
            _toRemove.Clear();

            foreach (var control in _toAdd)
            {
                if (control is IUpdatable)
                {
                    Updatables.Add((IUpdatable)control);
                }

                if (control is IPaintable)
                {
                    Drawables.Add((IPaintable)control);
                }
            }
            _toAdd.Clear();
        }

    }
}
