using LearnMe.DefineMe.AlgorithmBuilder;
using System;
using System.Collections.Generic;
using System.Text;

namespace LearnMe.DefineMe
{
    public  class ActivityActionSwitchingAction : ActivityAction
    {
        public string Title { get; set; }
        public int? Id { get; set; }

        public SortedDictionary<int, ActivityAction> TruePath { get; set; }
        public SortedDictionary<int, ActivityAction> FalsePath { get; set; }

        public Condition ValidatingCriteria { get; set; }

        public Iteration EffectiveIteration { get; set; }
    }
}
