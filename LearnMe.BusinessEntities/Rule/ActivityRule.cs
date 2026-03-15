using System;
using System.Collections.Generic;
using System.Text;

namespace LearnMe.DefineMe
{
    public class ActivityRule
    {
        public int? RuleId { get; set; }
        public string Title { get; set; }
        public Version EffectiveVersion { get; set; }
        public FindElementRule HowToScope { get; set; }

        public IdentifyElementRule HowToIdentify { get; set; }

        public ActivityImplementationRule HowToImplement { get; set; }
    }
}
