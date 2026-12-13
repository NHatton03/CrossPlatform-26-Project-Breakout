using System;
using System.Collections.Generic;
using System.Text;

namespace Hatton_Naoise_Breakout
{
    internal class BrickSpawner(AbsoluteLayout gameArea, List<Brick> bricks)
    {

        public void SpawnBricks()
        {
            ClearBricks();
            int rows = 5, cols = 8;
            const double gap = 4, brickHeight = 20, topOffset = 40;
            double brickWidth = (gameArea.Width - gap * (cols + 1)) / cols;
            Color[] rowColors = { Colors.Aqua, Colors.Red, Colors.Orange, Colors.Green, Colors.Purple };

            for (int r = 0; r < rows; r++)
            {

                for (int c = 0; c < cols; c++)
                {
                    Rect bounds = new Rect(gap + c * (brickWidth + gap), topOffset + r * (brickHeight + gap), brickWidth, brickHeight);
                    BoxView view = new BoxView { Color = rowColors[r], CornerRadius = 3 };
                    AbsoluteLayout.SetLayoutBounds(view, bounds);
                    gameArea.Children.Add(view);
                    bricks.Add(new Brick { View = view, Bounds = bounds });
                }
            }
        }
        private void ClearBricks()
        {
            foreach (Brick b in bricks)
            {
                gameArea.Children.Remove(b.View);
            }
            bricks.Clear();
        }


    }
}
