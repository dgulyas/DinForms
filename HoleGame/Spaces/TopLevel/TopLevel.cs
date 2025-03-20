using System;
using HoleGame.Content;
using HoleGame.Spaces.BasicWindows;
using Microsoft.Xna.Framework;
using ThemisEngine.EngineUtil;

namespace HoleGame.Spaces.TopLevel
{
    public class TopSpace : BaseSpace
    {
        //public override string SpaceTitle { get => id; set => id = value; }
        public override string ID { get => spaceTitle; set => spaceTitle = value; }

        private string spaceTitle;
        private string id;

        public override void Initialize()
        {
            Hidden = false;

            for(int i = 1; i < 7; i++){
                CreateWindow(i);
            }

        } 

        private void CreateWindow(int offset){
            
            var win = new BasicWindow
            {
                BorderColor = ColorScheme.Frame,
                BackgroundColor = ColorScheme.Background,
                Area = new Rectangle(offset*80,offset*80,600,600),
                ID = offset.ToString()
            };

            win.Initialize();

            AddChildSpace(win);
        }
    }
}