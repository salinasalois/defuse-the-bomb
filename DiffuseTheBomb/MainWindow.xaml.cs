using System;
using System.Collections.Generic;
using System.Media;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media.Imaging;

namespace DiffuseTheBomb
{
    public partial class MainWindow : Window
    {
        // ==================== GAME VARIABLES ====================
        private int Score = 50;
        private int Level = 1;
        private int MovesInRound;
        private int FirstSelection = -1;
        private int Testing = 2;
        private int DiffuseKit = 2;
        private readonly List<int> DiffuseMaterials = new();
        private readonly List<int> BombMaterials = new();
        private bool GameOver;
        private bool GameStarted = false;
        private bool IsGameOver = false;

        // ==================== SOUND PLAYERS ====================
        private SoundPlayer CorrectSound = new();
        private SoundPlayer WrongSound = new();
        private SoundPlayer ClickSound = new();
        private SoundPlayer BackgroundMusic = new();

        // ==================== CONSTRUCTOR ====================
        public MainWindow()
        {
            InitializeComponent();

            try
            {
                CorrectSound.SoundLocation = "Assets/Sounds/correct.wav";
                WrongSound.SoundLocation = "Assets/Sounds/wrong.wav";
                ClickSound.SoundLocation = "Assets/Sounds/click.wav";
                BackgroundMusic.SoundLocation = "Assets/Sounds/background.wav";
            }
            catch { }

            InitializeGameUI();
        }

        // ==================== INITIALIZE GAME UI ====================
        private void InitializeGameUI()
        {
            btnStartGame.Visibility = Visibility.Visible;
            btnRestart.Visibility = Visibility.Collapsed;
            btnSkip.Visibility = Visibility.Collapsed;
            btnQuit.Visibility = Visibility.Visible;

            btnWire1.Visibility = Visibility.Collapsed;
            btnWire2.Visibility = Visibility.Collapsed;
            btnWire3.Visibility = Visibility.Collapsed;
            btnWire4.Visibility = Visibility.Collapsed;
            btnWire5.Visibility = Visibility.Collapsed;

            UpdateUI();
        }

        // ==================== WINDOW LOADED ====================
        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
        }

        // ==================== WINDOW STATE CHANGED ====================
        private void Window_StateChanged(object sender, EventArgs e)
        {
            if (this.WindowState == WindowState.Minimized)
            {
            }
            else if (this.WindowState == WindowState.Normal)
            {
                GameUIGrid.Margin = new Thickness(30);
            }
            else if (this.WindowState == WindowState.Maximized)
            {
                GameUIGrid.Margin = new Thickness(30, 60, 30, 30);
            }
        }

        // ==================== BACKGROUND MUSIC ====================
        private void StartBackgroundMusic()
        {
            try
            {
                if (System.IO.File.Exists("Assets/Sounds/background.wav"))
                {
                    BackgroundMusic.SoundLocation = "Assets/Sounds/background.wav";
                    BackgroundMusic.PlayLooping();
                }
                else if (System.IO.File.Exists("Assets/Sounds/background.mp3"))
                {
                    bgMusic.Source = new Uri(System.IO.Path.GetFullPath("Assets/Sounds/background.mp3"));
                    bgMusic.Volume = 0.4;
                    bgMusic.Play();
                    bgMusic.MediaEnded += (s, args) => bgMusic.Position = TimeSpan.Zero;
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("Music error: " + ex.Message);
            }
        }

        private void StopBackgroundMusic()
        {
            try { BackgroundMusic.Stop(); } catch { }
            try { bgMusic.Stop(); } catch { }
        }

        // ==================== SOUND EFFECTS ====================
        private void PlayCorrectSound()
        {
            try { CorrectSound.Play(); } catch { }
        }

        private void PlayWrongSound()
        {
            try { WrongSound.Play(); } catch { }
        }

        private void PlayClickSound()
        {
            try { ClickSound.Play(); } catch { }
        }

        // ==================== START GAME BUTTON ====================
        private void StartGame_Click(object sender, RoutedEventArgs e)
        {
            PlayClickSound();

            Score = 50;
            Level = 1;
            Testing = 2;
            DiffuseKit = 2;

            GameStarted = true;
            StartBackgroundMusic();

            btnStartGame.Visibility = Visibility.Collapsed;
            btnRestart.Visibility = Visibility.Visible;
            btnSkip.Visibility = Visibility.Visible;

            btnWire1.Visibility = Visibility.Visible;
            btnWire2.Visibility = Visibility.Visible;
            btnWire3.Visibility = Visibility.Visible;
            btnWire4.Visibility = Visibility.Visible;
            btnWire5.Visibility = Visibility.Visible;

            UpdateUI();
            GenerateNewRound();
        }

        // ==================== ROUND GENERATION ====================
        private void GenerateNewRound()
        {
            MovesInRound = 0;
            FirstSelection = -1;
            DiffuseMaterials.Clear();
            BombMaterials.Clear();
            DiffuseKit = 2;
            EnableAllWires();

            Random random = new();
            HashSet<int> selectedNumbers = new();

            while (DiffuseMaterials.Count < 2)
            {
                int num = random.Next(1, 6);
                if (selectedNumbers.Add(num))
                {
                    DiffuseMaterials.Add(num);
                }
            }

            for (int i = 1; i <= 5; i++)
            {
                if (!selectedNumbers.Contains(i))
                {
                    BombMaterials.Add(i);
                }
            }

        }

        // ==================== WIRE BUTTON CLICK ====================
        private void Wire_Click(object sender, RoutedEventArgs e)
        {
            if (GameOver || !GameStarted) return;

            if (sender is not Button clickedButton) return;
            if (clickedButton.Tag is not string tagValue) return;
            if (!int.TryParse(tagValue, out int selectedNumber)) return;

            PlayClickSound();
            clickedButton.IsEnabled = false;
            clickedButton.Opacity = 0.5;
            MovesInRound++;

            bool isDiffuse = DiffuseMaterials.Contains(selectedNumber);

            if (isDiffuse)
            {
                if (MovesInRound == 1)
                {
                    FirstSelection = selectedNumber;
                    DiffuseKit -= 1;
                    UpdateUI();
                    PlayCorrectSound();
                }
                else if (MovesInRound == 2)
                {
                    PlayCorrectSound();
                    WinRound();
                }
            }
            else
            {
                PlayWrongSound();
                LoseRound("BOOM! You hit a bomb wire!");
            }
        }

        // ==================== WIN ROUND ====================
        private void WinRound()
        {
            Score += 10;
            Level++;
            Testing = 2;
            DiffuseKit = 0;
            UpdateUI();
            ShowResultImage("win");
            MessageBox.Show("+10 Points\nLevel " + Level, "Round Won!", MessageBoxButton.OK);
        }

        // ==================== LOSE ROUND ====================
        private void LoseRound(string reason)
        {
            Score -= 20;
            Testing -= 1;

            if (Score <= 0 || Testing <= 0)
            {
                Score = 0;
                Testing = 0;
                UpdateUI();
                GameOverMethod();
            }
            else
            {
                UpdateUI();
                ShowResultImage("lose");
                btnContinue.Content = "CONTINUE";
                IsGameOver = false;
                string revealMsg = reason + "\n\n" + "BOMB Materials: " + string.Join(", ", BombMaterials) + "\n" + "DIFFUSE Materials: " + string.Join(", ", DiffuseMaterials) + "\n\nTesting remaining: " + Testing;
                MessageBox.Show(revealMsg, "Round Lost!", MessageBoxButton.OK);
            }
        }

        // ==================== GAME OVER ====================
        private void GameOverMethod()
        {
            GameOver = true;
            StopBackgroundMusic();
            ShowResultImage("lose");
            btnContinue.Content = "BACK";
            IsGameOver = true;
            MessageBox.Show("\n\nRan out of points or chances!\n\nFinal Score: " + Score + "\nFinal Level: " + Level + "\nFinal Testing: " + Testing, "Game Over", MessageBoxButton.OK);
            DisableAllWires();
        }

        // ==================== SHOW RESULT IMAGE ====================
        private void ShowResultImage(string result)
        {
            OverlayPanel.Visibility = Visibility.Visible;
            string imagePath = result == "win" ? "Assets/Images/win.png" : "Assets/Images/lose.png";
            imgResult.Source = new BitmapImage(new Uri(imagePath, UriKind.Relative));
        }

        // ==================== CONTINUE/BACK BUTTON ====================
        private void Continue_Click(object sender, RoutedEventArgs e)
        {
            PlayClickSound();
            OverlayPanel.Visibility = Visibility.Collapsed;

            if (IsGameOver)
            {
                GameOver = false;
                GameStarted = false;

                Score = 50;
                Level = 1;
                Testing = 2;
                DiffuseKit = 2;

                InitializeGameUI();
            }
            else
            {
                GenerateNewRound();
            }
        }

        // ==================== RESTART BUTTON ====================
        private void Restart_Click(object sender, RoutedEventArgs e)
        {
            PlayClickSound();
            MessageBoxResult result = MessageBox.Show("Are you sure you want to RESTART?\n\nThis will reset your score to 50, level to 1, and testing to 2.", "Confirm Restart", MessageBoxButton.YesNo, MessageBoxImage.Question);
            if (result == MessageBoxResult.Yes) RestartGame();
        }

        private void RestartGame()
        {
            Score = 50;
            Level = 1;
            Testing = 2;
            DiffuseKit = 2;
            GameOver = false;
            GameStarted = true;
            UpdateUI();
            OverlayPanel.Visibility = Visibility.Collapsed;
            StartBackgroundMusic();
            GenerateNewRound();
        }

        // ==================== SKIP BUTTON ====================
        private void Skip_Click(object sender, RoutedEventArgs e)
        {
            PlayClickSound();
            MessageBoxResult result = MessageBox.Show("Are you sure you want to SKIP this round?\n\nCost: -30 Points and -1 Testing", "Confirm Skip", MessageBoxButton.YesNo, MessageBoxImage.Question);
            if (result == MessageBoxResult.Yes)
            {
                Score -= 30;
                Testing -= 1;

                if (Score < 0 || Testing < 0)
                {
                    Score = 0;
                    Testing = 0;
                    UpdateUI();
                    GameOverMethod();
                }
                else
                {
                    UpdateUI();
                    MessageBox.Show("Round Skipped!\n\n-30 Points\n-1 Testing\nCurrent Score: " + Score + "\nTesting: " + Testing, "Skipped", MessageBoxButton.OK);
                    GenerateNewRound();
                }
            }
        }

        // ==================== QUIT BUTTON ====================
        private void Quit_Click(object sender, RoutedEventArgs e)
        {
            PlayClickSound();
            MessageBoxResult result = MessageBox.Show("Are you sure you want to QUIT the game?", "Confirm Quit", MessageBoxButton.YesNo, MessageBoxImage.Question);
            if (result == MessageBoxResult.Yes)
            {
                StopBackgroundMusic();
                Application.Current.Shutdown();
            }
        }

        // ==================== UI HELPER METHODS ====================
        private void UpdateUI()
        {
            txtScore.Text = "SCORE: " + Score;
            txtLevel.Text = "LEVEL: " + Level;
            txtDefuseKit.Text = "DEFUSE KIT: " + DiffuseKit;
            txtTesting.Text = "TESTING: " + Testing;
        }

        private void EnableAllWires()
        {
            btnWire1.IsEnabled = true;
            btnWire2.IsEnabled = true;
            btnWire3.IsEnabled = true;
            btnWire4.IsEnabled = true;
            btnWire5.IsEnabled = true;
            btnWire1.Opacity = 1.0;
            btnWire2.Opacity = 1.0;
            btnWire3.Opacity = 1.0;
            btnWire4.Opacity = 1.0;
            btnWire5.Opacity = 1.0;
        }

        private void DisableAllWires()
        {
            btnWire1.IsEnabled = false;
            btnWire2.IsEnabled = false;
            btnWire3.IsEnabled = false;
            btnWire4.IsEnabled = false;
            btnWire5.IsEnabled = false;
        }
    }
}