using Microsoft.VisualBasic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Input;
using ThemisEngine.EngineUtil;
using ThemisEngine.Interfaces;

namespace ThemisEngine.Controls
{
    public class Dragger : IUpdatable
    {
        public Rectangle Rect;
        public bool CurrentlyDragging = false; //Mouse has clicked-and-held on the dragger and is moving it.

        public Vector2 DragStartLocation;
        public Vector2 ParentStartLocation;
        public Rectangle ParentArea;

        public Dragger(Rectangle parentArea){
            ParentArea = parentArea;
        }


        public void Update(GameTime gameTime, MouseInput mouse)
        {
            if(mouse.Clicked && !mouse.ClickHandled && Rect.Contains(mouse.Location))
            {
                CurrentlyDragging = true;
                ParentStartLocation = ParentArea.Location.ToVector2();
                DragStartLocation = mouse.Location;
                return;
            }

            var totalChange = mouse.Location - DragStartLocation;
            var newParentLocation = ParentStartLocation + totalChange;
            ParentArea.Location = newParentLocation.ToPoint();

            if(CurrentlyDragging && mouse.MS.LeftButton == ButtonState.Released)
            {
                CurrentlyDragging = false;
            }
        }
    }




}