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
        //Getting saved json or returning null if the default is found
        public Settings? LoadSettings()
        {
            string json = Preferences.Get("CurrentSettings", "");
            if (json.IsWhiteSpace()) {
                return null;
            }
            Settings? settings = JsonSerializer.Deserialize<Settings>(json);
            return settings;
        }
        //Using preferences to save the highscore value
        public void SaveHighScore(int highScore)
        {
            Preferences.Set("Highscore", highScore);
        }
        //Using preferences to save a string of json of a settings object
        public void SaveSettings(Settings settings)
        {
            string json = JsonSerializer.Serialize(settings);
            Preferences.Set("CurrentSettings", json);
        }
    }
}
