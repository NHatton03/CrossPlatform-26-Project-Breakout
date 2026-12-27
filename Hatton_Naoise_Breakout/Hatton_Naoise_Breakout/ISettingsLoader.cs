using System;
using System.Collections.Generic;
using System.Text;

namespace Hatton_Naoise_Breakout
{
    internal interface ISettingsLoader
    {
        int LoadHighScore();
        Settings? LoadSettings();
    }
}
