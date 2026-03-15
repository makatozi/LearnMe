using LearnMe.DefineMe;
using LearnMe.HepMe;
using LearnMe.HepMe.Enumerations;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;

namespace LearnMe.PersistMe
{
    public class ActivityPlanPM
    {
        public int? CreateActivityPlan(ActivityPlan p_activityPlan, int? p_projectId)
        {
            int? r_ActivityPlanId = null;

            if (p_activityPlan != null)
            {
                List<SqlParameter> myParameters = new List<SqlParameter>();

                myParameters.Add(new SqlParameter("Title", p_activityPlan.Title));
                myParameters.Add(new SqlParameter("CloseWhenDone", p_activityPlan.CloseWhenDone));
                myParameters.Add(new SqlParameter("VersionId", p_activityPlan.EffectiveVersion == null ? null : p_activityPlan.EffectiveVersion.VersionId));
                myParameters.Add(new SqlParameter("ProjectId", p_projectId));
                myParameters.Add(new SqlParameter("ExecutionConfigId", CreateActivityPlanConfig(p_activityPlan.ExecutionConfig)));

                var identityResult = DatabaseHelper.PerformProcedureQuery("DE_Create_ActivityPlan", myParameters, DataSourceEnum.LearnThis);
                if (identityResult.Rows.Count > 0 && !DBNull.Value.Equals(identityResult.Rows[0][0]))
                {
                    r_ActivityPlanId = ConversionHelper.ObjToInteger(identityResult.Rows[0][0]);

                    UpdateActivityPlanActivityItemXRef(r_ActivityPlanId, p_activityPlan.ActivityList);
                }
            }
            return r_ActivityPlanId;
        }


        public int? UpdateActivityPlan(ActivityPlan p_activityPlan)
        {
            int? r_ActivityPlanId = p_activityPlan.Id;

            List<SqlParameter> myParameters = new List<SqlParameter>();

            myParameters.Add(new SqlParameter("ActivityPlanId", p_activityPlan.Id));
            myParameters.Add(new SqlParameter("Title", p_activityPlan.Title));
            myParameters.Add(new SqlParameter("CloseWhenDone", p_activityPlan.CloseWhenDone));
            myParameters.Add(new SqlParameter("VersionId", p_activityPlan.EffectiveVersion == null ? null : p_activityPlan.EffectiveVersion.VersionId));

            DatabaseHelper.PerformProcedureCommand("DE_Update_ActivityPlan", myParameters, DataSourceEnum.LearnThis);

            UpdateActivityPlanConfig(p_activityPlan.ExecutionConfig);

            UpdateActivityPlanActivityItemXRef(r_ActivityPlanId, p_activityPlan.ActivityList);

            return r_ActivityPlanId;
        }


        private void UpdateActivityPlanConfig(ActivityPlanConfig p_executionConfig)
        {
            if (p_executionConfig != null)
            {
                UpdateAutomation(p_executionConfig.AutomationDetails);

            }
        }


        private int? CreateActivityPlanConfig(ActivityPlanConfig p_executionConfig)
        {
            int? r_ActivityPlanConfigId = null;

            if (p_executionConfig != null)
            {
                List<SqlParameter> myParameters = new List<SqlParameter>();

                myParameters.Add(new SqlParameter("AutomationDetailId", CreateAutomationDetail(p_executionConfig.AutomationDetails)));

                var identityResult = DatabaseHelper.PerformProcedureQuery("DE_Create_ActivityPlanConfig", myParameters, DataSourceEnum.LearnThis);
                if (identityResult.Rows.Count > 0 && !DBNull.Value.Equals(identityResult.Rows[0][0]))
                {
                    r_ActivityPlanConfigId = ConversionHelper.ObjToInteger(identityResult.Rows[0][0]);
                }
            }
            return r_ActivityPlanConfigId;
        }

        private int? CreateAutomationDetail(Automation p_automationDetails)
        {
            int? r_AutomationId = null;

            if (p_automationDetails != null)
            {
                List<SqlParameter> myParameters = new List<SqlParameter>();

                myParameters.Add(new SqlParameter("WebBrowserId", p_automationDetails.BrowserSettings.WebBrowserId));
                myParameters.Add(new SqlParameter("EnvironmentId", p_automationDetails.EffectiveEnvironment.EnvironmentId));

                var identityResult = DatabaseHelper.PerformProcedureQuery("DE_Create_Automation", myParameters, DataSourceEnum.LearnThis);
                if (identityResult.Rows.Count > 0 && !DBNull.Value.Equals(identityResult.Rows[0][0]))
                {
                    r_AutomationId = ConversionHelper.ObjToInteger(identityResult.Rows[0][0]);
                }
            }
            return r_AutomationId;
        }

        private void UpdateAutomation(Automation p_automationDetails)
        {
            if (p_automationDetails != null)
            {
                List<SqlParameter> myParameters = new List<SqlParameter>();

                myParameters.Add(new SqlParameter("AutomationId", p_automationDetails.AutomationId));
                myParameters.Add(new SqlParameter("WebBrowserId", p_automationDetails.BrowserSettings.WebBrowserId));
                myParameters.Add(new SqlParameter("EnvironmentId", p_automationDetails.EffectiveEnvironment.EnvironmentId));

                DatabaseHelper.PerformProcedureQuery("DE_Update_Automation", myParameters, DataSourceEnum.LearnThis);

            }
        }

        private void UpdateActivityPlanActivityItemXRef(int? p_activityPlanId, List<ActivityItem> p_activityList)
        {
            if (p_activityList != null)
            {
                foreach (var activityItem in p_activityList)
                {
                    if (activityItem.IsMarkedForDeletion)
                    {
                        new ActivityPM().DeleteActivityContextData(activityItem.OriginalActivityItemContextId ?? activityItem.ActivityItemContextId);
                    }
                    else
                    {
                        if (activityItem.OriginalActivityItemContextId != null)
                        {
                            new ActivityPM().DeleteActivityContextData(activityItem.OriginalActivityItemContextId);
                        }
                        var contextId = activityItem.ActivityItemContextId.Copy();
                        contextId.ActivityPlanId = p_activityPlanId;

                        if (activityItem.ActivityItemType == ActivityItemTypeEnum.ActivitySwitch)
                        {
                            new ActivityPM().UpdateActivitySwitch(contextId, activityItem.EffectiveActivitySwitch);
                        }
                        else
                        {
                            new ActivityPM().UpdateActivityContextData(contextId, activityItem.EffectiveActivity.FunctionalData,
                                activityItem.EffectiveActivity.OperationalData);
                        }
                    }
                }
            }
        }


        public ActivityPlan GetActivityPlan(int? p_activityPlanId)
        {
            ActivityPlan r_activityPlan = null;

            if (p_activityPlanId.HasValue)
            {
                List<SqlParameter> myParameters = new List<SqlParameter>();

                myParameters.Add(new SqlParameter("ActivityPlanId", p_activityPlanId));

                var myTableResult = DatabaseHelper.PerformProcedureQuery("DE_Read_ActivityPlan", myParameters, DataSourceEnum.LearnThis);

                if (myTableResult != null && myTableResult.Rows.Count > 0)
                {
                    r_activityPlan = new ActivityPlan()
                    {
                        Id = ConversionHelper.ObjToIntegerNullable(myTableResult.Rows[0]["ActivityPlanId"]),
                        Title = ConversionHelper.ObjToString(myTableResult.Rows[0]["Title"]),
                        ActivityList = GetActivityPlanActivityXRef(p_activityPlanId),
                        CloseWhenDone = ConversionHelper.ObjToBool(myTableResult.Rows[0]["CloseWhenDone"]),
                        EffectiveVersion = new ElementRulePM().GetVersion(ConversionHelper.ObjToIntegerNullable(myTableResult.Rows[0]["VersionId"])),
                        ExecutionConfig = GetActivityPlanConfig(ConversionHelper.ObjToInteger(myTableResult.Rows[0]["ExecutionConfigId"]))
                    };                    
                }
            }
            return r_activityPlan;
        }

        private List<ActivityItem> GetActivityPlanActivityXRef(int? p_activityPlanId)
        {
            List<ActivityItem> r_activityList = new List<ActivityItem>();

            List<SqlParameter> myParameters = new List<SqlParameter>();

            myParameters.Add(new SqlParameter("ActivityPlanId", p_activityPlanId));

            var myTableResult = DatabaseHelper.PerformProcedureQuery("DE_Read_ActivityPlanActivityXRef", myParameters, DataSourceEnum.LearnThis);

            if (myTableResult != null && myTableResult.Rows.Count > 0)
            {
                var itemContextList = new List<ActivityItemContextIdentifier>();

                foreach (DataRow dataItemRow in myTableResult.Rows)
                {
                    itemContextList.Add(new ActivityItemContextIdentifier()
                    {
                        ActivityPlanId = p_activityPlanId,
                        ActivityId = ConversionHelper.ObjToIntegerNullable(dataItemRow["ActivityId"]),
                        ParentActivityId = ConversionHelper.ObjToIntegerNullable(dataItemRow["ParentActivityId"]),
                        ActivitySwitchId = ConversionHelper.ObjToIntegerNullable(dataItemRow["ActivitySwitchId"]),
                        ParentActivitySwitchId = ConversionHelper.ObjToIntegerNullable(dataItemRow["ParentActivitySwitchId"]),
                        NestingSequenceNumber = ConversionHelper.ObjToIntegerNullable(dataItemRow["NestingSequenceNumber"]),
                        ActivityPlanSequenceNumber = ConversionHelper.ObjToIntegerNullable(dataItemRow["ActivityPlanSequenceNumber"])
                    });
                }
                r_activityList = BuildActivityItemListFromContextIdList(itemContextList);
            }
            return r_activityList;
        }

        private List<ActivityItem> BuildActivityItemListFromContextIdList(List<ActivityItemContextIdentifier> p_itemContextList,
            ActivityItemTypeEnum? p_parentItemType = null, int? p_parentId = null, int? p_executionSequenceNumber = null)
        {
            List<ActivityItem> r_activityItemList = null;

            if (p_itemContextList != null)
            {
                r_activityItemList = new List<ActivityItem>();
                List<int> processedSwitches = new List<int>();

                foreach (var contextItem in p_itemContextList.Where(x => (p_parentId == null && x.ParentActivityId == null && x.ParentActivitySwitchId == null)
                 || (p_parentItemType == ActivityItemTypeEnum.Activity && x.ParentActivityId == p_parentId && x.ActivityPlanSequenceNumber == p_executionSequenceNumber)
                 || (p_parentItemType == ActivityItemTypeEnum.ActivitySwitch && x.ParentActivitySwitchId == p_parentId 
                 && x.ActivityPlanSequenceNumber == p_executionSequenceNumber)))
                {
                    if (contextItem.ActivitySwitchId != null && processedSwitches.IndexOf(contextItem.ActivitySwitchId.Value) < 0)
                    {
                        r_activityItemList.Add(new ActivityPM().GetActivitySwitch(contextItem));
                        processedSwitches.Add(contextItem.ActivitySwitchId.Value);
                    }
                    else if (contextItem.ParentActivitySwitchId.HasValue && processedSwitches.Contains(contextItem.ParentActivitySwitchId.Value))
                    {

                    }
                    else if (contextItem.ActivityId != null)
                    {
                        r_activityItemList.Add(new ActivityPM().GetActivity(contextItem));
                        var childList = BuildActivityItemListFromContextIdList(p_itemContextList, ActivityItemTypeEnum.Activity,
                            contextItem.ActivityId, contextItem.ActivityPlanSequenceNumber);
                        if (childList != null)
                        {
                            r_activityItemList.AddRange(childList);
                        }
                    }
                }
            }

            return r_activityItemList;
        }

        private ActivityPlanConfig GetActivityPlanConfig(int? p_activityPlanConfigId)
        {
            ActivityPlanConfig r_activityPlanConfig = null;

            if (p_activityPlanConfigId.HasValue)
            {
                List<SqlParameter> myParameters = new List<SqlParameter>();

                myParameters.Add(new SqlParameter("ActivityPlanConfigId", p_activityPlanConfigId));

                var myTableResult = DatabaseHelper.PerformProcedureQuery("DE_Read_ActivityPlanConfig", myParameters, DataSourceEnum.LearnThis);

                if (myTableResult != null && myTableResult.Rows.Count > 0)
                {
                    r_activityPlanConfig = new ActivityPlanConfig()
                    {
                        AutomationDetails = GetAutomation(ConversionHelper.ObjToIntegerNullable(myTableResult.Rows[0]["AutomationDetailId"])),
                    };
                }
            }
            return r_activityPlanConfig;
        }

        private Automation GetAutomation(int? p_automationId)
        {
            Automation r_automation = null;

            if (p_automationId.HasValue)
            {
                List<SqlParameter> myParameters = new List<SqlParameter>();

                myParameters.Add(new SqlParameter("AutomationId", p_automationId));

                var myTableResult = DatabaseHelper.PerformProcedureQuery("DE_Read_Automation", myParameters, DataSourceEnum.LearnThis);

                if (myTableResult != null && myTableResult.Rows.Count > 0)
                {
                    r_automation = new Automation()
                    {
                        AutomationId = p_automationId,
                        BrowserSettings = new BrowserPM().GetBrowser(ConversionHelper.ObjToIntegerNullable(myTableResult.Rows[0]["WebBrowserId"])),
                        EffectiveEnvironment = new EnvironmentPM().GetEnvironment(ConversionHelper.ObjToIntegerNullable(myTableResult.Rows[0]["EnvironmentId"])),
                    };
                }
            }
            return r_automation;
        }


        public List<ActivityPlan> GetActivityPlanList(int? p_projectId, PopulationSchemeEnum p_populationScheme)
        {
            List<ActivityPlan> r_executionList = null;

            List<SqlParameter> myParameters = new List<SqlParameter>();

            myParameters.Add(new SqlParameter("ProjectId", p_projectId));

            var myTableResult = DatabaseHelper.PerformProcedureQuery("DE_Read_ActivityPlan_List", myParameters, DataSourceEnum.LearnThis);

            if (myTableResult != null && myTableResult.Rows.Count > 0)
            {
                r_executionList = new List<ActivityPlan>();
                foreach (DataRow myRow in myTableResult.Rows)
                {
                    var myActivityPlan = new ActivityPlan
                    {
                        Id = ConversionHelper.ObjToInteger(myRow["ActivityPlanId"]),
                        Title = ConversionHelper.ObjToString(myRow["Title"])
                    };
                    if (p_populationScheme == PopulationSchemeEnum.Deep)
                    {
                        //TODO: deep copy
                    }
                    r_executionList.Add(myActivityPlan);
                }
            }
            return r_executionList;
        }
    }
}
