using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Messaging;
using Microsoft.UI.Dispatching;
using Microsoft.UI.Xaml;
using System;

namespace App.Services;

public partial class TimeService : ObservableObject, IDisposable, ITimeService
{
    private readonly DispatcherTimer _clockTimer;

    private DateTime _currentDateTime;

    public TimeService()
    {
        _clockTimer = new DispatcherTimer
        {
            Interval = TimeSpan.FromMilliseconds(50)
        };

        _clockTimer.Tick += ClockTimer_Tick;

        UpdateElapsedTime();
        _clockTimer.Start();
    }

    private void ClockTimer_Tick(object? sender, object e)
    {
        UpdateElapsedTime();
    }

    private void UpdateElapsedTime()
    {
        _currentDateTime = DateTime.Now;
        var timeNow = _currentDateTime.ToString("HH:mm:ss.ff");

        var second = _currentDateTime.Second +
                 _currentDateTime.Millisecond / 1000.0;

        var minute = _currentDateTime.Minute +
                 second / 60.0;

        var hour = _currentDateTime.Hour % 12 +
               minute / 60.0;

        ITimeServiceData timeService = new TimeServiceData
        {
            CurrentDateTime = timeNow,
            HourAngle = hour * 30.0,
            MinutesAngle = minute * 6.0,
            SecondsAngle = second * 6.0
        };
        WeakReferenceMessenger.Default.Send(new TimeServiceDataMessage(timeService));
    }

    public void Start()
    {
        if (!_clockTimer.IsEnabled)
        {
            UpdateElapsedTime();
            _clockTimer.Start();
        }
    }

    public void Stop()
    {
        _clockTimer.Stop();
    }

    public void Dispose()
    {
        _clockTimer.Stop();
        _clockTimer.Tick -= ClockTimer_Tick;
    }
}