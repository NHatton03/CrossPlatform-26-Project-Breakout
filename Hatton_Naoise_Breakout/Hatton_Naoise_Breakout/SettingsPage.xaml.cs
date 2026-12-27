namespace Hatton_Naoise_Breakout;

public partial class SettingsPage : ContentPage
{

    private PreferencesSettingsSaveLoader PreferencesSettingsSaveLoader;
	public SettingsPage()
	{
		InitializeComponent();
        PreferencesSettingsSaveLoader = new PreferencesSettingsSaveLoader();
	}

    private async void Menu_Button_Pressed(object sender, EventArgs e)
    {
        await Shell.Current.GoToAsync("..");
    }

    private async void Easy_Button_Pressed(object sender, EventArgs e)
    {
        Updatedifficulty(DifficultySetting.EASY);
        await Easy_Button.ScaleToAsync(0.9, 100);
        await Easy_Button.ScaleToAsync(1, 100);
    }

    private async void Medium_Button_Pressed(object sender, EventArgs e)
    {
        Updatedifficulty(DifficultySetting.NORMAL);
        await Medium_Button.ScaleToAsync(0.9, 100);
        await Medium_Button.ScaleToAsync(1, 100);
    }

    private async void Hard_Button_Pressed(object sender, EventArgs e)
    {
        Updatedifficulty(DifficultySetting.HARD);
        await Hard_Button.ScaleToAsync(0.9, 100);
        await Hard_Button.ScaleToAsync(1, 100);
    }

    private async void Paddle_Button_Pressed(object sender, EventArgs e)
    {
        await Paddle_Button.ScaleToAsync(0.9, 100);
        await Paddle_Button.ScaleToAsync(1, 100);
        try {
            var picked = await FilePicker.Default.PickAsync(new PickOptions {
                FileTypes = FilePickerFileType.Images
            });
            if (picked == null) {
                return;
            }
            string fileName = picked.FileName;
            string path = Path.Combine(FileSystem.AppDataDirectory, fileName);

            using (var source = await picked.OpenReadAsync())
            using (var destination = File.Create(path))
            { 
                await source.CopyToAsync(destination);
            }
            UpdatePaddle(path);
        }
        catch (Exception ex) {
            await DisplayAlertAsync("Couldn't load image", ex.Message, "OK");
        }
    }

    private async void Save_Button_Pressed(object sender, EventArgs e)
    {
        await Save_Button.ScaleToAsync(0.9, 100);
        await Save_Button.ScaleToAsync(1, 100);
        //PreferencesSettingsSaveLoader.SaveSettings();
    }

    private async void BgOne_Button_Pressed(object sender, EventArgs e)
    {
        string file = (string)((ImageButton)sender).CommandParameter;

        UpdateBackground(file);
        await BgOne_Button.ScaleToAsync(0.9, 100);
        await BgOne_Button.ScaleToAsync(1, 100);
    }

    private  async void BgTwo_Button_Pressed(object sender, EventArgs e)
    {
        string file = (string)((ImageButton)sender).CommandParameter;

        UpdateBackground(file);
        await BgTwo_Button.ScaleToAsync(0.9, 100);
        await BgTwo_Button.ScaleToAsync(1, 100);
    }

    private async void BgThree_Button_Pressed(object sender, EventArgs e)
    {
        string file = (string)((ImageButton)sender).CommandParameter;

        UpdateBackground(file);
        await BgThree_Button.ScaleToAsync(0.9, 100);
        await BgThree_Button.ScaleToAsync(1, 100);
    }

    private async void BgFour_Button_Pressed(object sender, EventArgs e)
    {
        string file = (string)((ImageButton)sender).CommandParameter;

        UpdateBackground(file);
        await BgFour_Button.ScaleToAsync(0.9, 100);
        await BgFour_Button.ScaleToAsync(1, 100);
    }

    private async void Paddle_Reset_Button_Pressed(object sender, EventArgs e)
    {
        await Paddle_Reset_Button.ScaleToAsync(0.9, 100);
        await Paddle_Reset_Button.ScaleToAsync(1, 100);
        UpdatePaddle("paddle_default.png");
    }

    private void Updatedifficulty(DifficultySetting difficulty) {
        Settings settings = PreferencesSettingsSaveLoader.LoadSettings();
        settings.Difficulty = difficulty;
        PreferencesSettingsSaveLoader.SaveSettings(settings);
    }

    private void UpdateBackground(string file) {
        Settings settings = PreferencesSettingsSaveLoader.LoadSettings();
        settings.BackgroundFileName = file;
        PreferencesSettingsSaveLoader?.SaveSettings(settings);
    }

    private void UpdatePaddle(string file) {
        Settings settings = PreferencesSettingsSaveLoader.LoadSettings();
        settings.CustomPaddleFilePath = file;
        PreferencesSettingsSaveLoader.SaveSettings(settings);
    }
}