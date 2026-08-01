using System;

namespace App.Services
{
    public interface ITimeService
    {
        void Dispose();
        void Start();
        void Stop();
    }
}