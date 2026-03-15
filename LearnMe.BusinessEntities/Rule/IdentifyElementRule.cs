using System;
using System.Collections.Generic;
using System.Text;

namespace LearnMe.DefineMe
{
    public class IdentifyElementRule
    {
        public long? ElementIdentifyRuleId { get; set; }

        public string Title { get; set; }

        public int? ProjectId { get; set; }
        public InteractWithElement IdentifyingProcedure { get; set; }

        public bool IsUseFindRule { get; set; }

        public string ConstantIdentifier { get; set; }



    }
}
