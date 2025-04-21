using System.Numerics;
using Microsoft.Xna.Framework.Input;

namespace ThemisEngine.EngineUtil
{

    public class MouseInput{
        public MouseState MS;
        public bool Clicked;
        public bool Unclicked;
        public Vector2 Location;

        public bool ClickHandled;

        public MouseInput(){
            MS = Mouse.GetState();

            Clicked = false;
            Unclicked = false;
            Location = new Vector2(MS.X, MS.Y);
            ClickHandled = true;
        }

        public MouseInput(MouseInput prevMouseInput){
            MS = Mouse.GetState();

            Clicked = prevMouseInput.MS.LeftButton == ButtonState.Released && 
                        MS.LeftButton == ButtonState.Pressed;

            Unclicked = prevMouseInput.MS.LeftButton == ButtonState.Pressed && 
                        MS.LeftButton == ButtonState.Released;
            Location = new Vector2(MS.X, MS.Y);

            //TODO: Is this a good idea? It's not intuitive.
            //If there's no click, then it's never handled, which this implies it was.
            //Also, everything needs to check if it's clicked and then if it's been handled and
            //then if it's being clicked on.
            ClickHandled = !Clicked;  
        }
    }
}