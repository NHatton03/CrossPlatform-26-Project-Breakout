using Microsoft.Maui.Controls.Shapes;
using Microsoft.Maui.Layouts;
using Plugin.Maui.Audio;
using System.Runtime.CompilerServices;


namespace Hatton_Naoise_Breakout
{
    public partial class MainPage : ContentPage
    {
        private int _paddleDirection = 0;
        private int _paddleWidth = 100;
        private int _paddleHeight = 15;
        private bool _gamePlaying;
        private IDispatcherTimer? _gameTimer;
        private IDispatcherTimer? _gameClock;
        private int _paddleSpeed = 10;
        private int _ballSpeed = 10;
        private double _ballDx;
        private double _ballDy;
        private double UpperBallBound => GameArea.Height - Ball.Height;
        private int _score;
        private int _highScore = 0;
        private int _lives = 5;
        private int _timeLeft = 60;
        private PreferencesSettingsSaveLoader PreferencesSaver;

        //The maximum angle the ball can be when it leaves the paddle (60 degrees)
        private const double MaxBounceAngle = Math.PI / 3;

        //Ball and Paddle hitboxes
        private Rect BallBounds => new(Ball.TranslationX, Ball.TranslationY, Ball.Width, Ball.Height);
        private Rect PaddleBounds => AbsoluteLayout.GetLayoutBounds(Paddle);
        private readonly List<Brick> _bricks = new();
        private BrickSpawner BrickSpawner;
        int level = 1;
        int _combo = 0;
        private readonly IAudioManager _audioManager;
        private IAudioPlayer? _audioplayer;
        private readonly IAudioManager _audioManager2;
        private IAudioPlayer? _audioplayer2;
        private string[] _levels = { "level_one.png", "level_two.png", "level_three.png", "level_four.png", "level_five.png" };
        // -1 so resetPaddleSize() is not always being called every second powerup is inactive
        private int _powerUpTimeLeft = -1;
        public MainPage()
        {
            InitializeComponent();
            InitializeGameTimers();
            PreferencesSaver = new PreferencesSettingsSaveLoader();
            BrickSpawner = new BrickSpawner(GameArea, _bricks);
            GameArea.SizeChanged += OnGameAreaSizeChanged;
            _audioManager = new AudioManager();
            _audioManager2 = new AudioManager();
        }

        protected override void OnDisappearing()
        {
            base.OnDisappearing();

            StopGame();
        }

        
        //Begins the timer that updates the games current logic every tick
        private void InitializeGameTimers() {
            _gameTimer = Dispatcher.CreateTimer();
            _gameTimer.Interval = TimeSpan.FromMilliseconds(16);
            _gameTimer.Tick += OnGameTimerTick;
            
            _gameClock = Dispatcher.CreateTimer();
            _gameClock.Interval = TimeSpan.FromSeconds(1);
            _gameClock.Tick += OnGameClockTick;
        }

       
        //GameArea.Height/Width are not populated on constructor call so assigned this function to be called on GameAreaSizeChanged.
        private void OnGameAreaSizeChanged(object? sender, EventArgs e) {
            if (GameArea.Height <= 0 || GameArea.Width <= 0) {
                return;
            }

            GameArea.SizeChanged -= OnGameAreaSizeChanged;
            SetUpLabels();
            GameArea.SizeChanged += SetUpLabels;
            StartGame();
        }


        private void OnGameTimerTick(object? sender, EventArgs e)
        {
            MovePaddle();
            MoveBall();
            HandleCollisions();
            if (!_gamePlaying) {
                _gameTimer?.Stop();
                _gameClock?.Stop();
            }

        }

        private void RightButton_Pressed(object sender, EventArgs e)
        {
            _paddleDirection = 1;
            RightButton.ScaleToAsync(0.97, 100);
        }

        private void LeftButton_Pressed(object sender, EventArgs e)
        {
            _paddleDirection = -1;
            LeftButton.ScaleToAsync(0.97, 100);
        }

        
        private void RightButton_Released(object sender, EventArgs e)
        {
            StopPaddle();
            RightButton.ScaleToAsync(1, 100);
        }

        private void LeftButton_Released(object sender, EventArgs e)
        {
            StopPaddle();
            LeftButton.ScaleToAsync(1, 100);
        }

        //Restricts the paddle in the game area and moves it along the x axis positivley or negatively depending on _paddleDirection
        //Builds a new Rect at the new position of Paddle every call
        private void MovePaddle() {
            Rect bounds = AbsoluteLayout.GetLayoutBounds(Paddle);
            double desiredPosition = bounds.X + _paddleDirection * _paddleSpeed;
            double actualPosition = Math.Clamp(desiredPosition, 0, GameArea.Width - bounds.Width);
            AbsoluteLayout.SetLayoutBounds(
                Paddle,
                new Rect(
                    actualPosition,
                    bounds.Y,
                    bounds.Width,
                    bounds.Height)
                );
        }

        private void StopPaddle() {
            _paddleDirection = 0;
        }

        //Sets up the ball/paddle/audioplayers, spawns bricks and starts the game timers
        private async void StartGame() {
            _highScore = PreferencesSaver.LoadHighScore();
            HighScoreLabel.Text = $"Best: {_highScore}";
            ResetPaddle();
            ResetBall();
            InitializeAudio();
            BrickSpawner.SpawnBricks(level, PreferencesSaver.LoadSettings().Difficulty);
            await LevelLabel.FadeToAsync(1,1000);
            await Task.Delay(1000);
            await LevelLabel.FadeToAsync(0, 2000);
            _gamePlaying = true;
            _gameTimer?.Start();
            _gameClock?.Start();
            
        }

        //Gets the x/y coordinates of the reset position and sets a new rect for Paddle at those coordinates
        private void ResetPaddle() {
            
            double x = GameArea.Width / 2 - _paddleWidth / 2;
            double y = GameArea.Height - _paddleHeight - 30;

            AbsoluteLayout.SetLayoutBounds(Paddle,
                new Rect(
                    x,
                    y,
                    _paddleWidth,
                    _paddleHeight)
                );

        }

        private void ResetBall() {
            //Ball.height+50 to ensure that the ball moves from it's start position and doesn't reverse as soon as the game loads.
            Ball.TranslationX = GameArea.Width / 2 - Ball.Width / 2;
            Ball.TranslationY = GameArea.Height - PaddleBounds.Height - (Ball.Height+50);
            LaunchBall();
        }

        //Getting a number from -0.5 to 0.5 to account for left or right movement then multiplying that number by the MaxBounceAngle to get a random angle from 30 to -30 degrees
        private void LaunchBall() {
            double angle = (Random.Shared.NextDouble() - 0.5) * (MaxBounceAngle);
            GetBallAngle(angle);
        }
        //Assigning the direction the ball is moving on the x and y axis
        private void GetBallAngle(double angle) {
            _ballDx = _ballSpeed * Math.Sin(angle);
            _ballDy = -_ballSpeed * Math.Cos(angle);
        }

        
        //Assigning the directions to the translation controls of the ball
        private void MoveBall() {
            Ball.TranslationX += _ballDx;
            Ball.TranslationY += _ballDy;
        }

     

        private void HandleCollisions() {
            HandleWalls();
            HandleBricks();
            HandlePaddle();
        }


        private async void HandleWalls() {
            double MaxX = GameArea.Width - Ball.Width;
            //Checking that the ball has touched the left most wall and reversing its direction
            if (Ball.TranslationX <= 0) {
                _audioplayer?.Stop();
                _audioplayer?.Play();
                Ball.TranslationX = 0;
                _ballDx = Math.Abs(_ballDx);
                await ShowBallImpactAsync();
                //Checking that the ball has touched the right most wall and reversing its direction
            } else if (Ball.TranslationX >= MaxX) {
                _audioplayer?.Stop();
                _audioplayer?.Play();
                Ball.TranslationX = MaxX;
                _ballDx = -Math.Abs(_ballDx);
                await ShowBallImpactAsync();
                
            }
            //Checking that the ball has touched the ceiling and reversing its direction
            if (Ball.TranslationY <= 0) {
                _audioplayer?.Stop();
                _audioplayer?.Play();
                Ball.TranslationY = 0;
                _ballDy = Math.Abs(_ballDy);
                await ShowBallImpactAsync();
                
            }
            //Checking if the ball has passed the paddle and hit the floor and calling OnBallLost() and ResetBall();
            if (Ball.TranslationY >= UpperBallBound) {
                _audioplayer2?.Stop();
                _audioplayer2?.Play();
                OnBallLost();
                ResetBall();
            }
            
            
        }

        private async void HandlePaddle() {
            //Checking if the ball is moving down
            if (_ballDy <= 0) {
                return;
            }

            Rect ball = BallBounds;
            Rect paddle = PaddleBounds;
            //Ensuring the method only runs if ball and paddle are touching
            if (!ball.IntersectsWith(paddle)) {
                return;
            }
            _audioplayer?.Stop();
            _audioplayer?.Play();
            double ballCentre = ball.X + ball.Width / 2;
            double paddleCentre = paddle.X + paddle.Width / 2;
            //Checking to if the ball hit the left, centre or right hand side of the paddle
            //dividing the difference in position of the ball and paddle centres by the middle of the paddle width puting the hit somewhere in the range from -1(left) to 1(right)
            double hitPos = (ballCentre - paddleCentre) / (paddle.Width / 2);
            double hit = Math.Clamp(hitPos, -1, 1);
            //Getting an angle from 60 to -60 to move the ball in based on the direction of the hit
            double angle = hit * MaxBounceAngle;
            
            GetBallAngle(angle);
            
            Ball.TranslationY = paddle.Y - Ball.Height;
            await Task.WhenAll(
                ShowPaddleImpactAsync(),
                ShowBallImpactAsync()
                );
            
            
        }

        private async void HandleBricks() {
            Rect ball = BallBounds;

            for (int i = 0; i < _bricks.Count; i++) {
                Rect brick = _bricks[i].Bounds;
                //Checks if the ball is touching the current brick in the loop iteration
                if (!ball.IntersectsWith(brick)) {
                    continue;
                }
                //Checks if the ball hit the top/bottom or either side of the brick and flips the appropirate axis
                double overlapX = Math.Min(ball.Right, brick.Right) - Math.Max(ball.Left, brick.Left);
                double overlapY = Math.Min(ball.Bottom, brick.Bottom) - Math.Max(ball.Top, brick.Top);
                
                _audioplayer?.Stop();
                _audioplayer?.Play();
                
                if (overlapX < overlapY)
                {
                    _ballDx *= -1;
                }
                else { 
                    _ballDy *= -1;
                }
                if (_combo % 10 == 0 && _combo != 0) {
                    ComboLabel.TranslationX = _bricks[i].Bounds.X;
                    ComboLabel.TranslationY = _bricks[i].Bounds.Y;
                    ComboLabel.Text = $"x{_combo}";
                    ComboLabel.Opacity = 1;
                    ComboLabel.FadeToAsync(0,200);
                }
                
                if (_combo % 5 == 0 && _combo != 0 && _paddleWidth < 300) {
                    _powerUpTimeLeft = 10;
                    doublePaddleSize();
                    await PowerUpLabel.FadeToAsync(1,100);
                    PowerUpLabel.FadeToAsync(0, 800);
                    
                }
                //Removes hit brick from view and list of Brick objects
                try {
                    GameArea.Children.Remove(_bricks[i].View);
                }
                catch (Exception e) {
                    continue;
                }
                _bricks.RemoveAt(i);
                await ShowBallImpactAsync();
                OnBrickDestroyed();
                break;
               
            }
        }

        //Decrements lives and resets all the speed and combo build up
        private void OnBallLost() {
            _lives--;
            _ballSpeed = 10;
            _paddleSpeed = 10;
            _combo = 0;
            LivesLabel.Text = $"Lives: {_lives}";
            if (_lives <= 0) {
                LivesLabel.Text = "Lives: 0";
                StopGame();
                GameOver();
            }
        }
        //Increments score and adds to the speed and combo
        private void OnBrickDestroyed() {
            _score++;
            _combo++;
            if (_ballSpeed < 22) {
                _ballSpeed++;
                _paddleSpeed++;
            }
            ScoreLabel.Text = $"Score: {_score}";
            if (_score > _highScore) {
                _highScore = _score;
                HighScoreLabel.Text = $"Best: {_highScore}";
            }
            //Checking that the current brick destroyed was the last brick
            if (_bricks.Count == 0) {
                Task.Delay(500);
                LevelUp();
            }
        }

        private void OnGameClockTick(Object? sender, EventArgs e) {
            _timeLeft--;
            TimeLabel.Text = $"Time: {_timeLeft}";
            if (_timeLeft <= 0) {
                StopGame();
                GameOver();
            }
            if (_powerUpTimeLeft > 0) {
                _powerUpTimeLeft--;
            }
            if (_powerUpTimeLeft == 0) {
                resetPaddleSize();
                _powerUpTimeLeft = -1;
            }
        }

        private async void StopGame() {
            PreferencesSaver.SaveHighScore(_highScore);
            _gamePlaying = false;
        }
        //Resets all the game assets and respawns the bricks and increments the level label
        private async void LevelUp() {
            if (level >= 5) {
                StopGame();
                GameOver();
                return;
            }
            level++;
            _timeLeft += 15;
            _lives++;
            LivesLabel.Text = $"Lives: {_lives}";
            BrickSpawner.SpawnBricks(level, PreferencesSaver.LoadSettings().Difficulty);
            LevelLabel.Source = _levels[level-1];
            ResetBall();
            ResetPaddle();
            PauseGame();
            await LevelLabel.FadeToAsync(1, 1000);
            await Task.Delay(1000);
            await LevelLabel.FadeToAsync(0, 2000);
            ResumeGame();
        }

        
        private async Task ShowPaddleImpactAsync()
        {
            //Creating a new visual clone of the paddle to show the impact
           
            Border impact = new Border
            {
                StrokeShape = new RoundRectangle { CornerRadius = 8},
                Opacity = 0.9,
                InputTransparent = true,
                ZIndex = 5
            };

            AbsoluteLayout.SetLayoutBounds(
                impact,
                PaddleBounds);


            GameArea.Add(impact);

            //Animating the impact
            await Task.WhenAll(
                impact.ScaleXToAsync(1.1, 300, Easing.CubicOut),
                impact.ScaleYToAsync(1.3, 300, Easing.CubicOut),
                impact.FadeToAsync(0, 400, Easing.CubicOut)
            );

            //Removing the temporary border
            GameArea.Remove(impact);
        }





        private async Task ShowBallImpactAsync()
        {
            //Creating a new visual clone of the ball to show the impact
            Border impact = new Border
            {
                Content = new Image { Source = "ball_default.png", Aspect = Aspect.AspectFill},
                StrokeShape = new RoundRectangle { CornerRadius = 8 },
                Opacity = 0.9,
                InputTransparent = true,
                ZIndex = 5
            };

            AbsoluteLayout.SetLayoutBounds(
                impact,
                BallBounds);


            GameArea.Add(impact);

            //Animating the impact
            await Task.WhenAll(
                impact.ScaleXToAsync(1.05, 300, Easing.CubicOut),
                impact.ScaleYToAsync(1.05, 300, Easing.CubicOut),
                impact.FadeToAsync(0, 200, Easing.CubicOut)
            );

            //Removing the temporary border
            GameArea.Remove(impact);
        }

        private async void Menu_Button_Pressed(object sender, EventArgs e)
        {
            await Shell.Current.GoToAsync("..");
        }

        private void Pause_Button_Clicked(object sender, EventArgs e)
        {
            PauseGame();
            PauseGameLabel.IsVisible = true;
        }

        private void Play_Button_Clicked(object sender, EventArgs e)
        {
            PauseGameLabel.IsVisible = false;
            ResumeGame();
        }

        private void PauseGame() {
            _gamePlaying = false;
        }

        private void ResumeGame() {
            _gamePlaying = true;
            _gameClock?.Start();
            _gameTimer?.Start();
        }
        //Checks the different endgame conditions and displays the appropriate label before going back to the main menu
        private async void GameOver() {
            if (_lives <= 0) {
                GameOverLabel.Source = "lives.png";
            }
            if (level >= 5 && _lives > 0 && _timeLeft > 0) {
                GameOverLabel.Source = "win.png";
            }
            await GameOverLabel.FadeToAsync(1, 250);
            await Task.Delay(2000);
            await GameOverLabel.FadeToAsync(0, 250);
            await Shell.Current.GoToAsync("..");
        }

        private void SetUpLabels(object? sender, EventArgs e) {
            SetUpLabels();
        }
        //Poaitions the labels in the centre of the screen relative to the current window size
        private void SetUpLabels()
        {
            PauseGameLabel.TranslationX = (GameArea.Width / 2) - 200;
            PauseGameLabel.TranslationY = GameArea.Height / 2 - 100;
            LevelLabel.TranslationX = (GameArea.Width / 2) - 200;
            LevelLabel.TranslationY = GameArea.Height / 2 - 100;
            GameOverLabel.TranslationX = (GameArea.Width / 2) - 200;
            GameOverLabel.TranslationY = GameArea.Height / 2 - 100;
            PowerUpLabel.TranslationX = (GameArea.Width / 2) - 200;
            PowerUpLabel.TranslationY = GameArea.Height / 2 - 100;
        }
        //Points the audioplayers towards the sound files
        private async void InitializeAudio() {
            _audioplayer?.Dispose();
            _audioplayer = _audioManager.CreatePlayer(
                await FileSystem.OpenAppPackageFileAsync("sound_one.mp3"));
            _audioplayer2?.Dispose();
            _audioplayer2 = _audioManager2.CreatePlayer(
                await FileSystem.OpenAppPackageFileAsync("sound_two.mp3"));
        }
        //Methods that double and reset the _paddleWidth value before making a new rect using the new values
        private void doublePaddleSize() {
            _paddleWidth *= 2;
            AbsoluteLayout.SetLayoutBounds(Paddle,
                new Rect(
                    Paddle.X,
                    Paddle.Y,
                    _paddleWidth,
                    _paddleHeight)
                );
            Paddle_IMG.WidthRequest = _paddleWidth;
            Paddle.WidthRequest = _paddleWidth;
        }

        private void resetPaddleSize() {
            _paddleWidth = 100;
            AbsoluteLayout.SetLayoutBounds(Paddle,
                new Rect(
                    Paddle.X,
                    Paddle.Y,
                    _paddleWidth,
                    _paddleHeight)
                );
            Paddle_IMG.WidthRequest = _paddleWidth;
            Paddle.WidthRequest = _paddleWidth;
        }
    }
}
