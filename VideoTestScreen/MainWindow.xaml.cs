using CommunityToolkit.Mvvm.Messaging;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Dispatching;
using System;
using Windows.Media.Playback;
using App.Services;

namespace VideoTestScreen
{
    public sealed partial class MainWindow : Window
    {

        public MainWindow()
        {
            this.ExtendsContentIntoTitleBar = true;
            InitializeComponent();

            // Register messenger after XAML is initialized so UI elements are available.
            WeakReferenceMessenger.Default.Register<MainWindow, TimeServiceDataMessage>(this, (r, m) =>
            {
                // Always marshal to the window's dispatcher to update UI safely.
                var dq = r.DispatcherQueue;
                if (dq is not null)
                {
                    dq.TryEnqueue(() =>
                    {
                        var data = m.Value;
                        RefreshClock(data);
                    });
                }
            });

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

        private TimeSpan _stopwatchTime = TimeSpan.Zero;
        
        private void RefreshClock(ITimeServiceData data)
        {
            // Handle the message
            DigitalClock.Text = data.CurrentDateTime;
            HourHand.Angle = data.HourAngle;
            MinuteHand.Angle = data.MinutesAngle;
            SecondHand.Angle = data.SecondsAngle;

            _stopwatchTime += TimeSpan.FromMilliseconds(20);
            ElapsedTimeStopWatch.Text = _stopwatchTime.ToString(@"hh\:mm\:ss\.ff");
        }
        private void StartStopButton_Click(object sender, RoutedEventArgs e)
        {
            _stopwatchTime = TimeSpan.Zero;
            ElapsedTimeStopWatch.Text = _stopwatchTime.ToString(@"hh\:mm\:ss\.ff");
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
