using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json;

namespace Hatton_Naoise_Breakout
{
    internal class PreferencesSettingsSaveLoader : ISettingsSaver, ISettingsLoader
    {
        public int LoadHighScore()
        {
            return Preferences.Get("Highscore", 0);
        }

        public Settings? LoadSettings()
        {
            string json = Preferences.Get("CurrentSettings", "");
            if (json.IsWhiteSpace()) {
                return null;
            }
            Settings? settings = JsonSerializer.Deserialize<Settings>(json);
            return settings;
        }

        public void SaveHighScore(int highScore)
        {
            Preferences.Set("Highscore", highScore);
        }

        public void SaveSettings(Settings settings)
        {
            string json = JsonSerializer.Serialize(settings);
            Preferences.Set("CurrentSettings", json);
        }
    }
}
