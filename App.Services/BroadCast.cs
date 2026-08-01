using CommunityToolkit.Mvvm.Messaging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using App.Services;
using CommunityToolkit.Mvvm.Messaging.Messages;

    public sealed class TimeServiceDataMessage   : ValueChangedMessage<ITimeServiceData>
    {
        public TimeServiceDataMessage(ITimeServiceData value) : base(value)
        {
        }
    }
  



