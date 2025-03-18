using System;
using HoleGame;
using ThemisEngine.EngineUtil;
using ThemisEngine.Drawing;
using Microsoft.Xna.Framework;

namespace HoleGame.Spaces.BasicWindow
{
    public class BasicWindow : BaseSpace
    {
        public Color BackgroundColor;

        public override string SpaceTitle { get => id; set => id = value; }
        public override string ID { get => spaceTitle; set => spaceTitle = value; }

        public override void Initialize(Action<string> navAction)
        {
            NavAction = navAction;

            var box = new Box(Area,BackgroundColor);
            AddControl(box);
        }

        private string spaceTitle;
        private string id;

        private Action<string> NavAction;



        
    }
}