namespace Hatton_Naoise_Breakout;

public partial class SettingsPage : ContentPage
{
	public SettingsPage()
	{
		InitializeComponent();
	}

    private async void Menu_Button_Pressed(object sender, EventArgs e)
    {
        await Shell.Current.GoToAsync("..");
    }

    private async void Easy_Button_Pressed(object sender, EventArgs e)
    {
        MainPage.difficulty = DifficultySetting.EASY;
        await Easy_Button.ScaleToAsync(0.9, 100);
        await Easy_Button.ScaleToAsync(1, 100);
    }

    private async void Medium_Button_Pressed(object sender, EventArgs e)
    {
        MainPage.difficulty = DifficultySetting.NORMAL;
        await Medium_Button.ScaleToAsync(0.9, 100);
        await Medium_Button.ScaleToAsync(1, 100);
    }

    private async void Hard_Button_Pressed(object sender, EventArgs e)
    {
        MainPage.difficulty = DifficultySetting.HARD;
        await Hard_Button.ScaleToAsync(0.9, 100);
        await Hard_Button.ScaleToAsync(1, 100);
    }

    private void Paddle_Button_Pressed(object sender, EventArgs e)
    {

    }

    private void Save_Button_Pressed(object sender, EventArgs e)
    {

    }
}