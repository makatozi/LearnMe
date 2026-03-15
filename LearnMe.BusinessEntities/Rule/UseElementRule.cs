using System;
using System.Collections.Generic;
using System.Text;

namespace LearnMe.DefineMe
{
    public class UseElementRule
    {
        // if all rules are null, default is read rule, using the find element rule definition -> target attribute for the read value
        public long? ElementUsageRuleId { get; set; }

        public string Title { get; set; } 
        
        public int? ProjectId { get; set; } 

        public ElementInputRule InputRule { get; set; }

        public ElementReadRule ReadRule { get; set; }

        public UseTabularElementRule TabularRule { get; set; }

    }
}
