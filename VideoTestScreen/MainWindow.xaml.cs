using CommunityToolkit.Mvvm.Messaging;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using System;
using Windows.Media.Playback;
using App.Services;

namespace VideoTestScreen
{
    public sealed partial class MainWindow : Window
    { 

        public MainWindow()
        {
            WeakReferenceMessenger.Default.Register<MainWindow, TimeServiceDataMessage>(this, (r, m) =>
            {
                DispatcherQueue.TryEnqueue(() =>
                {
                    // Update the UI with the new data
                    var data = m.Value;
                    RefreshClock(data);
                });
                
            });
            this.ExtendsContentIntoTitleBar = true;
            InitializeComponent();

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

        private void RefreshClock(ITimeServiceData data)
        {
            // Handle the message
            DigitalClock.Text = data.CurrentDateTime;
            HourHand.Angle = data.HourAngle;
            MinuteHand.Angle = data.MinutesAngle;
            SecondHand.Angle = data.SecondsAngle;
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
