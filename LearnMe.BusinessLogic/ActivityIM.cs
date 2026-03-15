using LearnMe.DefineMe;
using LearnMe.DefineMe.Data;
using LearnMe.PersistMe;
using System;
using System.Collections.Generic;
using System.Text;

namespace LearnMe.InformMe
{
    public class ActivityIM
    {

        public static ActivityItem GetActivity(ActivityItemContextIdentifier p_activityContextId)
        {
            return new ActivityPM().GetActivity(p_activityContextId);
        }

        public static ActivityItem GetActivitySwitch(ActivityItemContextIdentifier p_activityContextId)
        {
            return new ActivityPM().GetActivitySwitch(p_activityContextId);
        }

        public static List<ActivityItem> GetActivityList(int p_projectId, ActivityItemTypeEnum? p_activityItemType = null, int? p_activityPlanId = null)
        {
            return new ActivityPM().GetActivityList(p_projectId, p_activityItemType, p_activityPlanId);
        }


        public static int? SaveActivitySwitch(int p_projectId, ActivityItemContextIdentifier p_activitySwitchId, ActivitySwitch p_activitySwitch)
        {
            if (p_activitySwitchId != null)
            {
                if (p_activitySwitchId.ActivitySwitchId.HasValue)
                {
                    new ActivityPM().UpdateActivitySwitch(p_activitySwitchId, p_activitySwitch);

                    return p_activitySwitchId.ActivitySwitchId;
                }
                else
                {
                    return new ActivityPM().CreateActivitySwitch(p_projectId, p_activitySwitchId, p_activitySwitch);
                }
            }
            return null;
        }

        public static ActivityFunctionalData GetActivityFunctionalData(ActivityItemContextIdentifier p_activityLinkIdentifier)
        {
            return new ActivityPM().GetActivityFunctionalData(p_activityLinkIdentifier);
        }


        public static int? SaveActivity(int? p_projectId, ActivityItemContextIdentifier p_activityId, Activity p_activity)
        {
            if (p_activity != null)
            {
                if (p_activityId?.ActivityId == null)
                {
                    p_activityId.ActivityId = new ActivityPM().CreateActivity(p_projectId, p_activityId, p_activity);

                    return p_activityId.ActivityId;
                }
                else
                {
                    new ActivityPM().UpdateActivity(p_activityId, p_activity);

                    return p_activityId.ActivityId;
                }
            }
            return null;
        }

        public static List<ActivityItem> GetActivitySwitchList(int p_activityPlanId, PopulationSchemeEnum p_populationScheme = PopulationSchemeEnum.Shallow)
        {
            return new ActivityPM().GetActivitySwitchList(p_activityPlanId, p_populationScheme);
        }
    }
}
