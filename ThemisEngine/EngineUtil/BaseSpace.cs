using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ThemisEngine.Interfaces;
using ThemisEngine.Extensions;

namespace ThemisEngine.EngineUtil
{
    // TODO: I think the controls in a space are still relative to the overall screen
    // not the space they're in. So moving a space won't move the controls?
    // Need to add spaceOffset to the Draw function?
    // Yes, I think that works. Then spaces in spaces will work.
    public abstract class BaseSpace : IUpdatable, IPaintable
    {
        public abstract string ID { get; set; }


        public abstract void Initialize();

        // Will be assigned the actual parent when it's added to that parent's
        // child space collection.
        protected BaseSpace _parent = default!;

        // Hidden determines if it's drawn or not
        public bool Hidden = false;

        // Paused determines if it's updated or not
        public bool Paused = false;

        // The area that the space covers. Used for deciding if the click was inside the space
        // and defining control layout
        //TODO: Should this default to a size 0 rectangle, instead of the max size? Probably yes.
        // Is the X,Y of this the offset within the parent space????
        public Rectangle Area = new Rectangle(0,0,(int)Resources.ScreenSize.X, (int)Resources.ScreenSize.Y);

        // The spaces contained within this space
        // The space at [0] is on the bottom.
        private LinkedList<BaseSpace> _childSpaces = new LinkedList<BaseSpace>();

        // A control can be in both of the following lists.
        private List<IUpdatable> _updatables = [];
        private List<IPaintable> _drawables = [];

        // Controls can add and remove controls during their update call
        // so to avoid modifying the list of controls while we're iterating through
        // it, we keep a list of the changes and add/remove controls after updates
        // are done.
        private readonly List<object> _removedControls = [];
        private readonly List<object> _addedControls = [];

        // Not sure if we need an _addedSpaces
        private readonly List<BaseSpace> _removedSpaces = [];

        public void AddChildSpace(BaseSpace space)
        {
            space._parent = this;
            _childSpaces.AddLast(space);
        }

        public void RemoveChildSpace(BaseSpace space)
        {
           _removedSpaces.Add(space);
        }

        public void MoveChildSpaceToTop(BaseSpace space)
        {
            _childSpaces.Remove(space);
            _childSpaces.AddLast(space);
        }

        public BaseSpace GetChildSpaceByID(string ID){
            return _childSpaces.First(s => s.ID == ID);
        }

        public void DeleteSpace(){
            _parent.RemoveChildSpace(this);
        }

        public virtual void Update(GameTime gameTime, MouseInput mouse)
        {
            if(Paused){
                return;
            }

            //TODO: Why call this before and after? After should be sufficient?
            UpdateControlLists();

            // Iterate backwards, checking from the top of the pile to the bottom
            _childSpaces.ForEach(s => {
                if(mouse.Clicked && !mouse.ClickHandled && s.ContainsClick(mouse.Location)){
                    MoveChildSpaceToTop(s);
                }
                s.Update(gameTime, mouse);
            }, true);

            _updatables.ForEach(u => u.Update(gameTime, mouse));
            UpdateControlLists();
        }

        public virtual void Draw(SpriteBatch sb, Vector2 parentOffset)
        {
            if(Hidden)
            {
                return;
            }

            //This is the offset for this space.
            var ourOffset = parentOffset + Area.Location.ToVector2();

            _drawables.ForEach(d => d.Draw(sb, ourOffset));

            // Iterate from 0 to n, drawing from the bottom of the pile to the top
            _childSpaces.ForEach(s => s.Draw(sb, ourOffset));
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
                    _updatables.Remove((IUpdatable)control);
                }

                if (control is IPaintable)
                {
                    _drawables.Remove((IPaintable)control);
                }
            }
            _removedControls.Clear();

            foreach (var control in _addedControls)
            {
                if (control is IUpdatable)
                {
                    _updatables.Add((IUpdatable)control);
                }

                if (control is IPaintable)
                {
                    _drawables.Add((IPaintable)control);
                }
            }
            _addedControls.Clear();

            foreach(var space in _removedSpaces){
                _childSpaces.Remove(space);
            }
            _removedSpaces.Clear();
        }

    }
}
