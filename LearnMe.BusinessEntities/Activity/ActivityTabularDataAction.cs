using LearnMe.DefineMe.Data;
using System;
using System.Collections.Generic;
using System.Text;

namespace LearnMe.DefineMe
{
    public  class ActivityTabularDataAction : ActivityAction
    {
        public DataItemTag ActionDataTag
        {
            get;
            set;
        }

        public string NominatedElementRuleUsageRuleAlias { get; set; }
        public Verification VerificationDetail { get; set; }

        public ElementRule ActionElementRule { get; set; }

        public TabularActionConfig TabularActionConfigInfo { get; set; }    
    }

    public class TabularActionConfig
    {
        public string TableIdentifier { get; set; }

        public int? SelectByColumnNumber { get; set; }

        public string SelectByColumnName { get; set; }

        public string RowColumnValue { get; set; }

        public string TargetColumn { get; set; }

        public string TargetValue { get; set; }

        public TabularData TargetTable { get; set; }

    }
}
