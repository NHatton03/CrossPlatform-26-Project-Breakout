namespace Hatton_Naoise_Breakout;

public partial class MainMenu : ContentPage
{
    IDispatcherTimer? _timer;
	public MainMenu()
	{
		InitializeComponent();
        InitializeTimer();
        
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