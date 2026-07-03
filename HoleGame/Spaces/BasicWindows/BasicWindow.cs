using ThemisEngine.EngineUtil;
using ThemisEngine.Drawing;
using Microsoft.Xna.Framework;
using ThemisEngine.Controls;
using ThemisEngine.StackUtil;

namespace HoleGame.Spaces.BasicWindows
{
    public class  BasicWindow : BaseSpace
    {
        public Color BackgroundColor;
        public Color BorderColor;

        public BaseSpace ContainedSpace;

        public override string ID { get => id; set => id = value; }

        private int _borderSize = 8;

        public override void Initialize()
        {
            var box = new Box(Area,BackgroundColor);
            AddControl(box);
            MakeBorder();

            var button = new Button("x");
            button.StackPointInt(new Vector2(Area.Right, Area.Top), right: 8, top: 8);
            button.Click  += (sender, args) => DeleteSpace();
            AddControl(button);

            var bb = new BouncingBall();
            bb.Initialize(new Vector2(-80,0) + Area.Center.ToVector2(), new Vector2(80,0) + Area.Center.ToVector2());
            AddControl(bb);
        }

        private void MakeBorder(int borderSize = -1)
        {
            if(borderSize > 0){
                _borderSize = borderSize;
            }

            var box = new Box(new Rectangle(Area.Left, Area.Top, Area.Width, _borderSize + 62), BorderColor);
            AddControl(box);
            box = new Box(new Rectangle(Area.Left, Area.Top, _borderSize, Area.Height), BorderColor);
            AddControl(box);
            box = new Box(new Rectangle(Area.Left, Area.Bottom - _borderSize, Area.Width, _borderSize), BorderColor);
            AddControl(box);
            box = new Box(new Rectangle(Area.Right - _borderSize, Area.Top, _borderSize, Area.Height), BorderColor);
            AddControl(box);
        }

        //TODO: test this
        private Rectangle GetInnerWindowRect(){
            return new Rectangle(Area.Left + _borderSize, Area.Top + _borderSize + 62, Area.Width - (2 * _borderSize), Area.Height - _borderSize - _borderSize - 62);
        }

        private string id;

    }
}