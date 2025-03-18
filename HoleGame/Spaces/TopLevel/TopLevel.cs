using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using ThemisEngine.Drawing;
using ThemisEngine.EngineUtil;

namespace HoleGame.Spaces.TopLevel
{
    public class TopLevel : BaseSpace
    {
        public override string SpaceTitle { get => id; set => id = value; }
        public override string ID { get => spaceTitle; set => spaceTitle = value; }

        private string spaceTitle;
        private string id;

        public override void Initialize(Action<string> navAction)
        {
            Hidden = false;

            CreateWindow(Color.AliceBlue,1);
            CreateWindow(Color.Gray,2);
            CreateWindow(Color.Green,3);
            CreateWindow(Color.Red,4);
            CreateWindow(Color.Orange,5);
            CreateWindow(Color.OrangeRed,6);

        }

        private void CreateWindow(Color color, int offset){
            
            var win = new HoleGame.Spaces.BasicWindow.BasicWindow{
                BackgroundColor = color,
                Area = new Rectangle(offset*30,offset*30,200,200)
            };

            win.Initialize(NavFunction);

            AddSpace(win);
        }
    }
}