using LearnMe.DefineMe.Data;
using System;
using System.Collections.Generic;
using System.Text;

namespace LearnMe.DefineMe
{
    public class ActivityScalarDataAction : ActivityAction
    {
        public DataItemTag ActionDataTag 
        { 
            get; 
            set; 
        }

        public string NominatedElementRuleUsageRuleAlias { get; set; }
        public Verification VerificationDetail { get; set; }


    }

   
}
