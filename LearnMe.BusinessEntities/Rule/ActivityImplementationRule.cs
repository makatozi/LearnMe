using System;
using System.Collections.Generic;
using System.Text;

namespace LearnMe.DefineMe
{
    public class ActivityImplementationRule
    {
        public SortedDictionary<int, ElementRule> ElementRuleList { get; set; }
        public InteractWithElement HowToCommence { get; set; }
        public InteractWithElement HowToComplete { get; set; }

        public InteractWithElement HowToCancel { get; set; } 
    }
}
