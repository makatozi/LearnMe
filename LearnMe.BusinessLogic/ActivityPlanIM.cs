using LearnMe.DefineMe;
using LearnMe.PersistMe;
using System;
using System.Collections.Generic;
using System.Text;

namespace LearnMe.InformMe
{
    public class ActivityPlanIM
    {
        public static int? UpdateActivityPlan(ActivityPlan p_activityPlan, int p_projectId)
        {
            int? r_executionId = p_activityPlan.Id;

            if (r_executionId.HasValue)
            {
                r_executionId = new ActivityPlanPM().UpdateActivityPlan(p_activityPlan);
            }
            else
            {
                r_executionId = new ActivityPlanPM().CreateActivityPlan(p_activityPlan, p_projectId);
            }
            return r_executionId;
        }


        public static ActivityPlan GetActivityPlan(int p_activityPlanId)
        {
            return new ActivityPlanPM().GetActivityPlan(p_activityPlanId);
        }


        public static List<ActivityPlan> GetActivityPlanList(int? p_projectId, PopulationSchemeEnum p_populationScheme = PopulationSchemeEnum.Shallow)
        {
            return new ActivityPlanPM().GetActivityPlanList(p_projectId, p_populationScheme);
        }

    }
}
