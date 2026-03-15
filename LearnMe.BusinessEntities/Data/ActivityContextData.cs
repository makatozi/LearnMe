using LearnMe.DefineMe;
using System;
using System.Collections.Generic;
using System.Text;

namespace LearnMe.DefineMe.Data
{

    public class ActivityContextData
    {
        public ActivityFunctionalData FunctionalData;
        public ActivityOperationalData OperationalData;
    }

    public class ActivityFunctionalData
    {
        public SortedDictionary<long, ActivityAction> ActionList { get; set; }

        public List<DataItemTag> DataItemTagList { get; set; }
    }


    public class ActivityOperationalData
    {
        public string ActivityRuleIdentifier { get; set; }

    }
}
