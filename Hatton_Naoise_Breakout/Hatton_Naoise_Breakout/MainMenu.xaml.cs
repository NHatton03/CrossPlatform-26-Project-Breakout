namespace Hatton_Naoise_Breakout;

public partial class MainMenu : ContentPage
{
    IDispatcherTimer? _timer;
    PreferencesSettingsSaveLoader PreferencesSaver;
	public MainMenu()
	{
		InitializeComponent();
        InitializeTimer();
        PreferencesSaver = new PreferencesSettingsSaveLoader();
        Loaded += OnPageLoaded;
        
	}

    protected override void OnDisappearing() {
        base.OnDisappearing();
        _timer?.Stop();
        
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();
        _timer?.Start();
    }

    private void OnPageLoaded(object? sender, EventArgs e)
    {
        var settings = PreferencesSaver.LoadSettings();
        if (settings == null)
        {
            Settings defaultSettings = new Settings
            {
                Difficulty = DifficultySetting.NORMAL,
                CustomPaddleFilePath = "paddle_default.png",
                BackgroundFileName = "background_two.jpg"
            };
            settings = defaultSettings;
            PreferencesSaver.SaveSettings(defaultSettings);
        }

        Application.Current?.Resources["MainPageBackground"] = ImageSource.FromFile(settings.BackgroundFileName);
        Application.Current?.Resources["GamePaddle"] = ImageSource.FromFile(settings.CustomPaddleFilePath);
    }

    private async void Play_Button_Pressed(object sender, EventArgs e)
    {
        await Play_Button.ScaleToAsync(0.9, 100);
        await Play_Button.ScaleToAsync(1, 100);
        await Shell.Current.GoToAsync(nameof(MainPage));

    }

    private async void Settings_Button_Pressed(object sender, EventArgs e)
    {
        await Settings_Button.ScaleToAsync(0.9, 100);
        await Settings_Button.ScaleToAsync(1, 100);
        await Shell.Current.GoToAsync(nameof(SettingsPage));
    }

    private void InitializeTimer() {
        _timer = Dispatcher.CreateTimer();
        _timer.Interval = TimeSpan.FromMilliseconds(2000);
        _timer.Tick += OnTimerTick;
    }

    private async void OnTimerTick(object? sender, EventArgs e) {
        await Logo.RotateToAsync(12, 1000);
        await Logo.RotateToAsync(0, 1000);    
            
        
    }
}