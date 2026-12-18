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

    private async void Play_Button_Pressed(object sender, EventArgs e)
    {
        await Shell.Current.GoToAsync(nameof(MainPage));
    }

    private void Settings_Button_Pressed(object sender, EventArgs e)
    {

    }

    private void InitializeTimer() {
        _timer = Dispatcher.CreateTimer();
        _timer.Interval = TimeSpan.FromMilliseconds(16);
        _timer.Tick += OnTimerTick;
        _timer.Start();
    }

    private async void OnTimerTick(object? sender, EventArgs e) {
       await Task.WhenAll(
            Logo.RotateToAsync(12, 1000),
            Logo.RotateToAsync(0, 1000)    
            );
        
    }
}