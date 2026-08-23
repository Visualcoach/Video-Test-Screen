using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Messaging;
using System;
using System.Diagnostics;
using System.Threading;
using System.Threading.Tasks;

namespace App.Services;

public partial class TimeService : ObservableObject, IDisposable, ITimeService
{
    private readonly CancellationTokenSource _cts = new();

    private Task? _timerTask;
    internal Stopwatch _stopwatch;
    public TimeService()
    {
        Start();
    }

    public void Start()
    {
        if (_timerTask is { IsCompleted: false })
            return;

        _timerTask = RunTimerAsync(_cts.Token);
    }

    private async Task RunTimerAsync(CancellationToken cancellationToken)
    {
        const double intervalMs = 20.0;

        _stopwatch = Stopwatch.StartNew();
        double nextTick = 0;

        while (!cancellationToken.IsCancellationRequested)
        {
            nextTick += intervalMs;

            UpdateElapsedTime();

            double remaining =
                nextTick - _stopwatch.Elapsed.TotalMilliseconds;

            if (remaining > 1)
            {
                await Task.Delay(
                    TimeSpan.FromMilliseconds(remaining),
                    cancellationToken);
            }
            else
            {
                await Task.Yield();
            }
        }
    }

    private void UpdateElapsedTime()
    {
        DateTime now = DateTime.Now;

        string timeNow = now.ToString("HH:mm:ss.ff");

        double second =
            now.Second +
            now.Millisecond / 1000.0;

        double minute =
            now.Minute +
            second / 60.0;

        double hour =
            now.Hour % 12 +
            minute / 60.0;

        ITimeServiceData data = new TimeServiceData
        {
            CurrentDateTime = timeNow,
            HourAngle = hour * 30.0,
            MinutesAngle = minute * 6.0,
            SecondsAngle = second * 6.0,
            Elapsed =(int)_stopwatch.Elapsed.TotalMilliseconds //todo get the interval time in milliseconds from the stopwatch. 
            
        };

        WeakReferenceMessenger.Default.Send(
            new TimeServiceDataMessage(data));
    }

    public void Stop()
    {
        _cts.Cancel();
    }

    public void Dispose()
    {
        _cts.Cancel();
        _cts.Dispose();
    }
}