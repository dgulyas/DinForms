using System.Numerics;
using Microsoft.Xna.Framework.Input;

namespace ThemisEngine.EngineUtil
{

    public class MouseInput{
        public MouseState MS;
        public bool Clicked;
        public bool Unclicked;
        public Vector2 MouseLocation;

        public bool ClickHandled;

        public MouseInput(MouseInput prevMouseInput){
            MS = Mouse.GetState();

            Clicked = prevMouseInput.MS.LeftButton == ButtonState.Released && 
                        MS.LeftButton == ButtonState.Pressed;

            Unclicked = prevMouseInput.MS.LeftButton == ButtonState.Pressed && 
                        MS.LeftButton == ButtonState.Released;
            MouseLocation = new Vector2(MS.X, MS.Y);

            ClickHandled = false;
        }
    }
}