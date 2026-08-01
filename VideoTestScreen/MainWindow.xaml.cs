using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using System;
using Windows.Media.Playback;

namespace VideoTestScreen
{
    public sealed partial class MainWindow : Window
    {
        private readonly DispatcherTimer _clockTimer;

        public MainWindow()
        {
            this.ExtendsContentIntoTitleBar = true;
            InitializeComponent();

            _clockTimer = new DispatcherTimer { Interval = TimeSpan.FromSeconds(0.05) };
            _clockTimer.Tick += (s, e) => UpdateClock();
            _clockTimer.Start();
            UpdateClock();

            mediaPlayer.Loaded += (s, e) =>
            {
                if (mediaPlayer.MediaPlayer is MediaPlayer player)
                {
                    player.IsLoopingEnabled = true;
                    player.MediaEnded += (p, a) =>
                    {
                        p.PlaybackSession.Position = TimeSpan.Zero;
                        p.Play();
                    };
                }
            };
        }

        private void UpdateClock()
        {
            var now = DateTime.Now;
            DigitalClock.Text = now.ToString("HH:mm:ss.ff");

            double second = now.Second + now.Millisecond / 1000.0;
            double minute = now.Minute + second / 60.0;
            double hour = now.Hour % 12 + minute / 60.0;

            SecondHand.Angle = second * 6.0;
            MinuteHand.Angle = minute * 6.0;
            HourHand.Angle = hour * 30.0;
        }

        private async void OpenVideoButton_Click(object sender, RoutedEventArgs e)
        {
            var picker = new Windows.Storage.Pickers.FileOpenPicker
            {
                ViewMode = Windows.Storage.Pickers.PickerViewMode.Thumbnail,
                SuggestedStartLocation = Windows.Storage.Pickers.PickerLocationId.VideosLibrary
            };
            picker.FileTypeFilter.Add(".mp4");
            picker.FileTypeFilter.Add(".avi");
            picker.FileTypeFilter.Add(".mkv");
            picker.FileTypeFilter.Add(".mov");
            picker.FileTypeFilter.Add(".wmv");

            var hwnd = WinRT.Interop.WindowNative.GetWindowHandle(this);
            WinRT.Interop.InitializeWithWindow.Initialize(picker, hwnd);

            var file = await picker.PickSingleFileAsync();
            if (file is not null)
            {
                mediaPlayer.Source = Windows.Media.Core.MediaSource.CreateFromStorageFile(file);
            }
        }
    }
}
