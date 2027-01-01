using System;
using System.Collections.Generic;
using System.Text;

namespace Hatton_Naoise_Breakout
{
    internal class BrickSpawner(AbsoluteLayout gameArea, List<Brick> bricks)
    {

        //Map of key value pairing with difficulty settings and numbers
        private readonly Dictionary<DifficultySetting, int> difficultyMapping = new Dictionary<DifficultySetting, int>
        {
            [DifficultySetting.EASY] = 4,
            [DifficultySetting.NORMAL] = 8,
            [DifficultySetting.HARD] = 12
        };
        
        /*Iterates through rows and columns based on level and difficulty and spawns a rect and view in each space before adding a new brick
         * object with those parameters to the list of Bricks provided in the constructor */
          
        public void SpawnBricks(int level, DifficultySetting difficulty)
        {
            ClearBricks();
            int rows = level, cols = difficultyMapping[difficulty];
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
        //Removes every brick in the layout and empties the list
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
