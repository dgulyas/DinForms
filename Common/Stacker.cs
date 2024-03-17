using Microsoft.Xna.Framework;

namespace HoleGame.Common
{
    public static class Stacker
    {
        //private Vector2 _currentAnchor;
        //private Vector2 _offset;
        //private int _margin;


        //public Stacker(Vector2 currentAnchor, Vector2 offset, int margin)
        //{
        //    _currentAnchor = currentAnchor;
        //    _offset = offset;
        //    _margin = margin;
        //}


        /// <summary>
        ///
        /// </summary>
        /// <param name="A">The already positioned control</param>
        /// <param name="dir">The direction the new control B should be placed in relation to A</param>
        /// <param name="B">The new control to position</param>
        /// <param name="relation">0 - 1.0 inclusive. Look at this functions code for explination.</param>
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
        public static void Stack(IStackable A, stackDir dir, IStackable B, float relation, int margin)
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

        }

        public enum stackDir
        {
            goUp,
            goDown,
            goLeft,
            goRight
        }

    }
}
