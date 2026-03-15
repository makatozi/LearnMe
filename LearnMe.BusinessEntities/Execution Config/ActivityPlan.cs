using LearnMe.DefineMe;
using System;
using System.Collections.Generic;
using System.Text;

namespace LearnMe.DefineMe
{
    public class ActivityPlan
    {
        public int? Id { get; set; }

        public string Title { get; set; }

        public Version EffectiveVersion { get; set; }

        public ActivityPlanConfig ExecutionConfig {get; set;}

        public List<ActivityItem> ActivityList { get; set; }

        public bool CloseWhenDone { get; set; }

    }
}
