using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ThemisEngine.Interfaces;
using ThemisEngine.Extensions;

namespace ThemisEngine.EngineUtil
{
    public abstract class BaseSpace : IUpdatable, IPaintable
    {
        public abstract string ID { get; set; }


        public abstract void Initialize();

        // Will be assigned the actual parent when it's added to that parent's
        // child space collection.
        protected BaseSpace _parent;

        public List<IUpdatable> Updatables = [];
        public List<IPaintable> Drawables = [];

        // Hidden determines if it's drawn or not
        public bool Hidden = false;

        // Paused determines if it's updated or not
        public bool Paused = false;

        // The area that the space covers. Used for deciding if the click was inside the space
        // and defining control layout
        public Rectangle Area = new Rectangle(0,0,(int)Resources.ScreenSize.X, (int)Resources.ScreenSize.Y);

        // The spaces contained within this space
        public LinkedList<BaseSpace> ChildSpaces = new LinkedList<BaseSpace>();

        // Controls can add and remove controls during their update call
        // so to avoid modifying the list of controls while we're iterating through
        // it, we keep a list of the changes and add/remove controls afterwards
        private readonly List<object> _removedControls = [];
        private readonly List<object> _addedControls = [];

        //Not sure if we need a _addedSpaces
        private readonly List<BaseSpace> _removedSpaces = [];

        public void AddChildSpace(BaseSpace space)
        {
            space._parent = this;
            ChildSpaces.AddLast(space);
        }

        public void RemoveChildSpace(BaseSpace space)
        {
           _removedSpaces.Add(space);
        }

        public void MoveChildSpaceToTop(BaseSpace space)
        {
            ChildSpaces.Remove(space);
            ChildSpaces.AddLast(space);
        }

        public BaseSpace GetSpaceByID(string ID){
            return ChildSpaces.First(s => s.ID == ID);
        }

        public void DeleteSpace(){
            _parent.RemoveChildSpace(this);
        }

        public virtual void Update(GameTime gameTime, Vector2? clickLocation)
        {   
            if(Paused){
                return;
            }

            var cl = Hidden ? null : clickLocation;
            UpdateControlLists();

            // Iterate backwards, checking from the top of the pile to the bottom
            ChildSpaces.ForEach(s => {
                s.Update(gameTime, cl);
                if(s.ContainsClick(cl)){
                    MoveChildSpaceToTop(s);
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

                // Iterate forwards, drawing from the bottom of the pile to the top
                ChildSpaces.ForEach(s => s.Draw(sb));
            }
        }

        public void AddControl(object control)
        {
            _addedControls.Add(control);
        }

        public void AddControls(List<object> controls)
        {
            _addedControls.AddRange(controls);
        }

        public void RemoveControl(object control)
        {
            _removedControls.Add(control);
        }

        public void RemoveControls(List<object> controls)
        {
            _removedControls.AddRange(controls);
        }

        public bool ContainsClick(Vector2? clickLocation)
        {
            return !Hidden && clickLocation.HasValue && Area.Contains(clickLocation.Value);
        }

        private void UpdateControlLists()
        {
            foreach (var control in _removedControls)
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
            _removedControls.Clear();

            foreach (var control in _addedControls)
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
            _addedControls.Clear();

            foreach(var space in _removedSpaces){
                ChildSpaces.Remove(space);
            }
            _removedSpaces.Clear();
        }

        // public void NavFunction(string ID)
        // {
        //     var space = GetSpaceByID(ID);
        //     space.Hidden = false;
        //     MoveSpaceToTop(GetSpaceByID(ID));
        // }

    }
}
