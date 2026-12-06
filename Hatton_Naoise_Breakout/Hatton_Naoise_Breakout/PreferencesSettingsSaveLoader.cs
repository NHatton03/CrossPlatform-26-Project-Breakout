using System;
using System.Collections.Generic;
using System.Text;

namespace Hatton_Naoise_Breakout
{
    internal class PreferencesSettingsSaveLoader : ISettingsSaver, ISettingsLoader
    {
        public int LoadHighScore()
        {
            return Preferences.Get("Highscore", 0);
        }

        public void SaveHighScore(int highScore)
        {
            Preferences.Set("Highscore", highScore);
        }
    }
}
