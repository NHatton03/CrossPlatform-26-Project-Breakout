using System;
using System.Collections.Generic;
using System.Text;

namespace Hatton_Naoise_Breakout
{
    internal interface ISettingsSaver
    {
        abstract void SaveHighScore(int highScore);
        abstract void SaveSettings(Settings settings);
    }
}
