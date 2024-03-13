using HoleGame.Common;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace HoleGame.Spaces.Garden
{
    internal class Garden : BaseSpace, ISpace
    {
        public string SpaceTitle => "Growth";
        public Resources.SpaceID ID => Resources.SpaceID.Garden;

        public new void Draw(SpriteBatch sb)
        {
            base.Draw(sb);
        }

        public void Initialize()
        {
            AddControl(new HeaderBar(SpaceTitle));

            var buttonValues = new int[] { -1000, -10, 10, 1000 };
            var costPicker = new NumberPicker(new Vector2(500, 200), 10, buttonValues, "Seed Cost: {0}W", 1);
            AddControl(costPicker);

            for (int i = 0; i < 5; i++)
            {
                for (int j = 0; j < 4; j++)
                {
                    AddControl(new PlantPot(new Vector2(250 + i * 250, 500 + j * 250), costPicker));
                }
            }

        }

        public new void Update(GameTime gameTime, Vector2? clickLocation)
        {
            base.Update(gameTime, clickLocation);
        }

    }
}
