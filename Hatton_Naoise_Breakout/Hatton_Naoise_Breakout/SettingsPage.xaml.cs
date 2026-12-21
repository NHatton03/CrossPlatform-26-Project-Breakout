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

    private void Easy_Button_Pressed(object sender, EventArgs e)
    {

    }

    private void Medium_Button_Pressed(object sender, EventArgs e)
    {

    }

    private void Hard_Button_Pressed(object sender, EventArgs e)
    {

    }

    private void Paddle_Button_Pressed(object sender, EventArgs e)
    {

    }

    private void Save_Button_Pressed(object sender, EventArgs e)
    {

    }
}