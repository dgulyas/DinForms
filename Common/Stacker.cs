using HoleGame.Common.Enums;
using Microsoft.Xna.Framework;

namespace HoleGame.Common
{
    public static class Stacker
    {
        /// <summary>
        ///
        /// </summary>
        /// <param name="A">The already positioned control</param>
        /// <param name="dir">The direction the new control B should be placed in relation to A</param>
        /// <param name="B">The new control to position</param>
        /// <param name="relation">0 - 1.0 inclusive. Look at this function's code for diagram.</param>
        /// relation = 0
        /// AAAAAAA
        /// B
        ///
        /// relation = 0.5
        /// AAAAAAA
        ///    B
        ///
        /// relation = 1
        /// AAAAAAA
        ///       B
        public static void Stack(this IStackable B, IStackable A, stackDir dir, float relation, int margin)
        {
            var aRect = A.GetRect();
            var bRect = B.GetRect();

            if (dir == stackDir.goDown)
            {
                var newY = aRect.Bottom + margin;
                var newX = aRect.X + (relation * aRect.Width) - relation * bRect.Width;
                B.SetLocation(new Vector2(newX, newY));
            }
            else if (dir == stackDir.goUp)
            {
                var newY = aRect.Top + margin + bRect.Height;
                var newX = aRect.X + (relation * aRect.Width) - relation * bRect.Width;
                B.SetLocation(new Vector2(newX, newY));
            }
            else if (dir == stackDir.goRight)
            {
                var newX = aRect.Right + margin;
                var newY = aRect.Y + (relation * aRect.Height) - relation * bRect.Height;
                B.SetLocation(new Vector2(newX, newY));
            }
            else if (dir == stackDir.goLeft)
            {
                var newX = aRect.Left + margin + bRect.Width;
                var newY = aRect.Y + (relation * aRect.Height) - relation * bRect.Height;
                B.SetLocation(new Vector2(newX, newY));
            }
        }

        //TODO: Add stacker method of stacking in realrion to points

    }
}
