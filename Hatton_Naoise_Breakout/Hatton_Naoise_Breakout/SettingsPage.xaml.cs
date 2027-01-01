namespace Hatton_Naoise_Breakout;

public partial class SettingsPage : ContentPage
{

    private PreferencesSettingsSaveLoader PreferencesSettingsSaveLoader;
    private Button? _selectedButton;
    private ImageButton? _selectedImageButton;
    public SettingsPage()
    {
        InitializeComponent();
        PreferencesSettingsSaveLoader = new PreferencesSettingsSaveLoader();
    }

    private async void Menu_Button_Pressed(object sender, EventArgs e)
    {
        await Shell.Current.GoToAsync("//MainMenu");
    }

    private async void Easy_Button_Pressed(object sender, EventArgs e)
    {
        Updatedifficulty(DifficultySetting.EASY);
        ButtonHighLight(sender);
        await Easy_Button.ScaleToAsync(0.9, 100);
        await Easy_Button.ScaleToAsync(1, 100);

    }

    private async void Medium_Button_Pressed(object sender, EventArgs e)
    {
        Updatedifficulty(DifficultySetting.NORMAL);
        ButtonHighLight(sender);
        await Medium_Button.ScaleToAsync(0.9, 100);
        await Medium_Button.ScaleToAsync(1, 100);
    }

    private async void Hard_Button_Pressed(object sender, EventArgs e)
    {
        Updatedifficulty(DifficultySetting.HARD);
        ButtonHighLight(sender);
        await Hard_Button.ScaleToAsync(0.9, 100);
        await Hard_Button.ScaleToAsync(1, 100);


    }

    private async void Paddle_Button_Pressed(object sender, EventArgs e)
    {
        await Paddle_Button.ScaleToAsync(0.9, 100);
        await Paddle_Button.ScaleToAsync(1, 100);
        try
        {
            FileResult? picked = await FilePicker.Default.PickAsync(new PickOptions
            {
                //Using .Images so the user can only pick out image files
                FileTypes = FilePickerFileType.Images
            });
            if (picked == null)
            {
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
            Preview.Source = ImageSource.FromFile(path);
        }
        catch (Exception ex)
        {
            await DisplayAlertAsync("Couldn't load image", ex.Message, "OK");
        }
        finally {

        }
    }

    private async void BgOne_Button_Pressed(object sender, EventArgs e)
    {
        //Getting the file name from the command parameter in the button in the xaml page
        string file = (string)((ImageButton)sender).CommandParameter;

        UpdateBackground(file);
        ImageButtonHighLight(sender);
        await BgOne_Button.ScaleToAsync(0.9, 100);
        await BgOne_Button.ScaleToAsync(1, 100);
    }

    private async void BgTwo_Button_Pressed(object sender, EventArgs e)
    {
        string file = (string)((ImageButton)sender).CommandParameter;

        UpdateBackground(file);
        ImageButtonHighLight(sender);
        await BgTwo_Button.ScaleToAsync(0.9, 100);
        await BgTwo_Button.ScaleToAsync(1, 100);
    }

    private async void BgThree_Button_Pressed(object sender, EventArgs e)
    {
        string file = (string)((ImageButton)sender).CommandParameter;

        UpdateBackground(file);
        ImageButtonHighLight(sender);
        await BgThree_Button.ScaleToAsync(0.9, 100);
        await BgThree_Button.ScaleToAsync(1, 100);
    }

    private async void BgFour_Button_Pressed(object sender, EventArgs e)
    {
        string file = (string)((ImageButton)sender).CommandParameter;

        UpdateBackground(file);
        ImageButtonHighLight(sender);
        await BgFour_Button.ScaleToAsync(0.9, 100);
        await BgFour_Button.ScaleToAsync(1, 100);
    }

    private async void Paddle_Reset_Button_Pressed(object sender, EventArgs e)
    {
        await Paddle_Reset_Button.ScaleToAsync(0.9, 100);
        await Paddle_Reset_Button.ScaleToAsync(1, 100);
        UpdatePaddle("paddle_default.png");
        Preview.Source = ImageSource.FromFile("paddle_default.png");
    }
    //Using json serialization to load the previous settings into a settings object, update the value then re-serializing it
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


    //The previously selected button border is set to transparent, the current button pressed is set to a colored border and 
    //_selectedButton is reassigned to the button that was just pressed
    private void ButtonHighLight(object sender) {
        _selectedButton?.BorderColor = Colors.Transparent;
        Button btn = (Button)sender;
        btn.BorderColor = Colors.White;
        _selectedButton = btn;
    }

    private void ImageButtonHighLight(object sender) {
        _selectedImageButton?.BorderColor = Colors.Transparent;
        ImageButton btn = (ImageButton)sender;
        btn.BorderColor = Colors.White;
        _selectedImageButton = btn;

    }
}