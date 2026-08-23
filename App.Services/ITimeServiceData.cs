using CommunityToolkit.Mvvm.Messaging;
using System;

namespace App.Services
{
    public interface ITimeServiceData
    {

        string CurrentDateTime { get; set; }
        double HourAngle { get; set; }
        double MinutesAngle { get; set; }
        double SecondsAngle { get; set; }
        int Elapsed { get; set; }


    }
}