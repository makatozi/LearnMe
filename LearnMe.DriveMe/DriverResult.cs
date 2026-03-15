using LearnMe.DefineMe;
using System;
using System.Collections.Generic;
using System.Text;
using System.Xml;

namespace LearnMe.DriveMe
{
 
    public delegate void ThreadProcessingCompleteHandler(object sender, CustomThreadProcessingEventArgs e);

    public class CustomThreadProcessingEventArgs
    {
        public DriverResult ExecutionResult { get; set; }
        public AutomationHandler CustomEventHandler { get; set; }
    }
}
