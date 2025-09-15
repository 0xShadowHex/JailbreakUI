using System;
using System.Windows;
using System.Windows.Media.Animation;
using System.Windows.Threading;

namespace JailbreakUI
{
    public partial class LoadingWindow : Window
    {
        private DispatcherTimer _timer;
        private int _progress = 0;
        private string[] _loadingMessages = {
            "Initializing...",
            "Loading components...",
            "Preparing interface...",
            "Almost ready...",
            "Starting application..."
        };

        public LoadingWindow()
        {
            InitializeComponent();
            StartLoadingAnimation();
        }

        private void StartLoadingAnimation()
        {
            _timer = new DispatcherTimer();
            _timer.Interval = TimeSpan.FromMilliseconds(1000); // 1 second intervals
            _timer.Tick += Timer_Tick;
            _timer.Start();

            // Animate the loading bar
            var animation = new DoubleAnimation
            {
                From = 0,
                To = 200, // Full width
                Duration = TimeSpan.FromSeconds(5),
                EasingFunction = new QuadraticEase { EasingMode = EasingMode.EaseInOut }
            };

            LoadingBar.BeginAnimation(FrameworkElement.WidthProperty, animation);
        }

        private void Timer_Tick(object sender, EventArgs e)
        {
            if (_progress < _loadingMessages.Length)
            {
                LoadingText.Text = _loadingMessages[_progress];
                _progress++;
            }
            else
            {
                _timer.Stop();
                
                // Open main window and close loading window
                var mainWindow = new MainWindow();
                mainWindow.Show();
                this.Close();
            }
        }
    }
}

