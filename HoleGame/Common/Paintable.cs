using Microsoft.Xna.Framework.Graphics;
using System;

namespace HoleGame.Common
{
    internal class Paintable : IPaintable
    {
        public Action<SpriteBatch> DrawAction;

        public Paintable(Action<SpriteBatch> drawAction)
        {
            DrawAction = drawAction;
        }

        public void Draw(SpriteBatch sb)
        {
            DrawAction(sb);
        }
    }
}
