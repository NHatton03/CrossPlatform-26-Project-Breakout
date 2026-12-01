using System;
using System.Collections.Generic;
using System.Text;

namespace Hatton_Naoise_Breakout
{
    public class Brick
    {
        public required BoxView View { get; init; }
        public Rect Bounds { get; init; }
    }
}
