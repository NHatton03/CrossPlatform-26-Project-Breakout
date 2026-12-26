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
            Application.Current?.Resources["GamePaddle"] = ImageSource.FromFile(path);
        }
        catch (Exception ex) {
            await DisplayAlertAsync("Couldn't load image", ex.Message, "OK");
        }
    }

    private void Save_Button_Pressed(object sender, EventArgs e)
    {

    }

    private async void BgOne_Button_Pressed(object sender, EventArgs e)
    {
        string file = (string)((ImageButton)sender).CommandParameter;

        Application.Current?.Resources["MainPageBackground"] = ImageSource.FromFile(file);
        await BgOne_Button.ScaleToAsync(0.9, 100);
        await BgOne_Button.ScaleToAsync(1, 100);
    }

    private  async void BgTwo_Button_Pressed(object sender, EventArgs e)
    {
        string file = (string)((ImageButton)sender).CommandParameter;

        Application.Current?.Resources["MainPageBackground"] = ImageSource.FromFile(file);
        await BgTwo_Button.ScaleToAsync(0.9, 100);
        await BgTwo_Button.ScaleToAsync(1, 100);
    }

    private async void BgThree_Button_Pressed(object sender, EventArgs e)
    {
        string file = (string)((ImageButton)sender).CommandParameter;

        Application.Current?.Resources["MainPageBackground"] = ImageSource.FromFile(file);
        await BgThree_Button.ScaleToAsync(0.9, 100);
        await BgThree_Button.ScaleToAsync(1, 100);
    }

    private async void BgFour_Button_Pressed(object sender, EventArgs e)
    {
        string file = (string)((ImageButton)sender).CommandParameter;

        Application.Current?.Resources["MainPageBackground"] = ImageSource.FromFile(file);
        await BgFour_Button.ScaleToAsync(0.9, 100);
        await BgFour_Button.ScaleToAsync(1, 100);
    }

    private async void Paddle_Reset_Button_Pressed(object sender, EventArgs e)
    {
        await Paddle_Reset_Button.ScaleToAsync(0.9, 100);
        await Paddle_Reset_Button.ScaleToAsync(1, 100);
        Application.Current?.Resources["GamePaddle"] = ImageSource.FromFile("paddle_default.png");
    }
}