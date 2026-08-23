using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace App.Services
{
    public class TimeServiceData : ITimeServiceData
    {
        public string CurrentDateTime { get; set; } = "00:00:00.00";
        public double SecondsAngle { get; set; } = 0;
        public double MinutesAngle { get; set; } = 0;
        public double HourAngle { get; set; } = 0;
        public int Elapsed { get; set; } = 0;
    }
}
