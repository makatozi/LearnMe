using System;
using System.Collections.Generic;
using System.Text;

namespace LearnMe.DefineMe.Capture
{
    public class CaptureDetail
    {
        public string CaptureId { get; set; }

        public CaptureEventTypeEnum EventType { get; set; }

        public string Detail { get; set; }

        public DateTime? Timestamp { get; set; }
    }

    public enum CaptureEventTypeEnum
    {
        MouseClick = 1,
        Keypress
    }
}
