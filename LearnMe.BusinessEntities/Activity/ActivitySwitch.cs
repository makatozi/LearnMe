using System;
using System.Collections.Generic;
using System.Text;

namespace LearnMe.DefineMe
{
    public class ActivitySwitch
    {
        public string Title { get; set; }
        public int? Id { get; set; }

        public Dictionary<long, ActivityItem> TruePath { get; set; }
        public Dictionary<long, ActivityItem> FalsePath { get; set; }

        public Dictionary<long, ActivityItem> UnconditionalPath { get; set; }

        public ActivityItem ValidatingActivity { get; set; }

        public Iteration EffectiveIteration { get; set; }
    }


}
