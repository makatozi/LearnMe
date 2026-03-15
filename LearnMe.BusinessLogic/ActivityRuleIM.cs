using LearnMe.DefineMe;
using LearnMe.PersistMe;
using System;
using System.Collections.Generic;
using System.Text;

namespace LearnMe.InformMe
{
    public class ActivityRuleIM
    {
        public static ActivityRule ReadRule(int? p_activityRuleId)
        {
            return new ActivityRulePM().GetActivityRule(p_activityRuleId, PopulationSchemeEnum.Deep);
        }

        public static List<ActivityRule> GetRuleList(int p_projectId, bool p_insertBlank = false)
        {
            return new ActivityRulePM().GetRuleList(p_projectId, p_insertBlank);
        }

        public static void DetachElementRule(int? p_activityRuleId, int p_elementRuleId)
        {
            new ActivityRulePM().DetachElementRule(p_activityRuleId, p_elementRuleId);
        }

        public static void AttachElementRule(int? p_activityRuleId, int? p_elementRuleId)
        {
            new ActivityRulePM().AttachElementRule(p_activityRuleId, p_elementRuleId);
        }


        public static int? SaveRule(int? p_projectId, ActivityRule p_sourceRule)
        {
            if(p_sourceRule != null)
            {
                if(p_sourceRule.RuleId.HasValue)
                {
                    new ActivityRulePM().UpdateRule(p_sourceRule);

                    return p_sourceRule.RuleId;
                }
                else
                {
                    return new ActivityRulePM().CreateRule(p_projectId, p_sourceRule);
                }
            }
            return null;
        }

        public static void ToggleElementRuleExclusion(int? p_activityRuleId, int p_elementRuleId, bool isExclusion)
        {
            new ActivityRulePM().ToggleElementRuleExclusion(p_activityRuleId, p_elementRuleId, isExclusion);
        }

    }
}
