using HoleGame.Common;
using HoleGame.State;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace HoleGame.Spaces.EndScreen
{
    internal class EndScreen : BaseSpace, ISpace
    {
        public string SpaceTitle => "The End";
        public Resources.SpaceID ID => Resources.SpaceID.EndScreen;

        public new void Draw(SpriteBatch sb)
        {
            base.Draw(sb);
        }

        public void Initialize()
        {
            var t = new Text(new Vector2(0, 500), "You Win");
            t.CenterHorizontally((int)Resources.ScreenSize.X / 2);
            AddControl(t);

            var b = new Button("That's cool", new Vector2(0, t.Bottom + 15));
            b.CenterHorizontally((int)Resources.ScreenSize.X / 2);
            b.Click += (a, b) => SetActiveSpace(Resources.SpaceID.Nexus);
            AddControl(b);
        }

        public new void Update(GameTime gameTime, Vector2? clickLocation)
        {
            base.Update(gameTime, clickLocation);
        }

        private void SetActiveSpace(Resources.SpaceID spaceID)
        {
            Resources.GState.NextActiveSpace = spaceID;
        }

    }
}
