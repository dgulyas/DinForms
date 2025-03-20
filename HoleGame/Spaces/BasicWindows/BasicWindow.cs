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

        public override string ID { get => id; set => id = value; }

        public override void Initialize()
        {
            var box = new Box(Area,BackgroundColor);
            AddControl(box);
            MakeBorder();

            var button = new Button("x");
            button.StackPointInt(new Vector2(Area.Right, Area.Top), right: 8, top: 8);
            button.Click  += (sender, args) => DeleteSpace();
            AddControl(button);
        }

        private void MakeBorder(int borderSize = 8)
        {
            var box = new Box(new Rectangle(Area.Left, Area.Top, Area.Width, borderSize + 30), BorderColor);
            AddControl(box);
            box = new Box(new Rectangle(Area.Left, Area.Top, borderSize, Area.Height), BorderColor);
            AddControl(box);
            box = new Box(new Rectangle(Area.Left, Area.Bottom - borderSize, Area.Width, borderSize), BorderColor);
            AddControl(box);
            box = new Box(new Rectangle(Area.Right - borderSize, Area.Top, borderSize, Area.Height), BorderColor);
            AddControl(box);
        }

        private string id;
        
    }
}