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

        public override void Initialize()
        {
            //Colors.Frame = Color.White;
            //Colors.Background = Color.White;

            Hidden = false;

            for(int i = 1; i < 8; i++){
                CreateWindow(i);
            }

        }

        private void CreateWindow(int offset)
        {
            //var bBallSpace =

            var win = new BasicWindow
            {
                BorderColor = Colors.Frame,
                BackgroundColor = Colors.Background,
                Area = new Rectangle(offset*80,offset*80,600,600),
                ID = offset.ToString()
            };

            win.Initialize();

            AddChildSpace(win);
        }
    }
}