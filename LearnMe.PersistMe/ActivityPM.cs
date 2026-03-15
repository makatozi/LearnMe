using LearnMe.DefineMe;
using LearnMe.DefineMe.Data;
using LearnMe.HepMe;
using LearnMe.HepMe.Enumerations;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;

namespace LearnMe.PersistMe
{
    public class ActivityPM
    {
        public int? CreateActivity(int? p_projectId, ActivityItemContextIdentifier p_contextId, Activity p_activity)
        {
            int? r_ActivityId = null;

            if (p_activity != null)
            {
                List<SqlParameter> myParameters = new List<SqlParameter>();

                myParameters.Add(new SqlParameter("ActivityName", p_activity.ActivityName));
                myParameters.Add(new SqlParameter("ProjectId", p_projectId));
                myParameters.Add(new SqlParameter("VersionId", p_activity.EffectiveVersion?.VersionId));
                myParameters.Add(new SqlParameter("ActivityRuleId", p_activity.EffectiveRule.RuleId));
                myParameters.Add(new SqlParameter("FunctionId", p_activity.MyFunctionUsage?.MyFunction?.FunctionId));

                var identityResult = DatabaseHelper.PerformProcedureQuery("DE_Create_Activity", myParameters, DataSourceEnum.LearnThis);
                if (identityResult.Rows.Count > 0 && !DBNull.Value.Equals(identityResult.Rows[0][0]))
                {
                    r_ActivityId = ConversionHelper.ObjToInteger(identityResult.Rows[0][0]);

                    p_contextId.ActivityId = r_ActivityId;
                    if (p_contextId.ActivityPlanId.HasValue)
                    {
                        p_contextId.ActivityPlanSequenceNumber = GetNextActivityPlanSequenceNumber(p_contextId.ActivityPlanId);
                    }

                    UpdateActivityContextData(p_contextId, p_activity.FunctionalData, p_activity.OperationalData);

                    //UpdateActivityFunctionUsage(new ActivityItemContextIdentifier()
                    //{
                    //    ActivityId = r_ActivityId,
                    //}, p_activity.EffectiveFunction?.FunctionId, p_activity.EffectiveFunction?.InputParameters);
                }
            }
            return r_ActivityId;
        }


        private int? GetNextActivityPlanSequenceNumber(int? activityPlanId)
        {
            int? r_nextSequenceNumber = null;

            if (activityPlanId.HasValue)
            {
                List<SqlParameter> myParameters = new List<SqlParameter>();

                myParameters.Add(new SqlParameter("ActivityPlanId", activityPlanId));

                var myTableResult = DatabaseHelper.PerformProcedureQuery("DE_Read_ActivityPlan_NextSequenceNumber", myParameters, DataSourceEnum.LearnThis);

                if (myTableResult != null && myTableResult.Rows.Count > 0)
                {
                    r_nextSequenceNumber = ConversionHelper.ObjToInteger(myTableResult.Rows[0][0]);
                }
            }
            return r_nextSequenceNumber;
        }


        public int? CreateActivitySwitch(int p_projectId, ActivityItemContextIdentifier p_contextId, ActivitySwitch p_activitySwitch)
        {
            int? r_ActivitySwitchId = null;

            if (p_activitySwitch != null)
            {
                List<SqlParameter> myParameters = new List<SqlParameter>();

                myParameters.Add(new SqlParameter("ProjectId", p_projectId));
                myParameters.Add(new SqlParameter("Title", p_activitySwitch.Title));
                myParameters.Add(new SqlParameter("ValidatingActivityId", p_activitySwitch.ValidatingActivity.ActivityId));

                var identityResult = DatabaseHelper.PerformProcedureQuery("DE_Create_ActivitySwitch", myParameters, DataSourceEnum.LearnThis);
                if (identityResult.Rows.Count > 0 && !DBNull.Value.Equals(identityResult.Rows[0][0]))
                {
                    r_ActivitySwitchId = ConversionHelper.ObjToInteger(identityResult.Rows[0][0]);
                    p_contextId.ActivitySwitchId = r_ActivitySwitchId;
                    UpdateActivitySwitchContextData(p_contextId);
                    UpdateActivitySwitchTruePath(p_contextId, p_activitySwitch.TruePath);
                    UpdateActivitySwitchFalsePath(p_contextId, p_activitySwitch.FalsePath);
                    UpdateActivitySwitchUnconditionalPath(p_contextId, p_activitySwitch.UnconditionalPath);
                }
            }
            return r_ActivitySwitchId;
        }

        public List<ActivityItem> GetActivitySwitchList(int p_activityPlanId, PopulationSchemeEnum p_populationScheme)
        {
            List<ActivityItem> r_activtySwitchList = null;

            List<SqlParameter> myParameters = new List<SqlParameter>();

            myParameters.Add(new SqlParameter("ActivityPlanId", p_activityPlanId));

            var myTableResult = DatabaseHelper.PerformProcedureQuery("DE_Read_ActivitySwitch_List", myParameters, DataSourceEnum.LearnThis);

            if (myTableResult != null && myTableResult.Rows.Count > 0)
            {
                r_activtySwitchList = new List<ActivityItem>();
                foreach (DataRow myRow in myTableResult.Rows)
                {
                    var myActivitySwitch = new ActivityItem
                    {
                        ActivityItemContextId = new ActivityItemContextIdentifier()
                        {
                            ActivityPlanId = p_activityPlanId,
                            ActivitySwitchId = ConversionHelper.ObjToIntegerNullable(myRow["ActivitySwitchId"]),
                            ParentActivityId = ConversionHelper.ObjToIntegerNullable(myRow["ParentActivityId"]),
                            ParentActivitySwitchId = ConversionHelper.ObjToIntegerNullable(myRow["ParentActivitySwitchId"]),
                            NestingSequenceNumber = ConversionHelper.ObjToIntegerNullable(myRow["NestingSequenceNumber"]),
                            ActivityPlanSequenceNumber = ConversionHelper.ObjToIntegerNullable(myRow["ActivityPlanSequenceNumber"])
                        },
                        EffectiveActivitySwitch = new ActivitySwitch()
                        {
                            Title = ConversionHelper.ObjToString(myRow["Title"]),
                            Id = ConversionHelper.ObjToIntegerNullable(myRow["ActivitySwitchId"])
                        }

                    };
                    if (p_populationScheme == PopulationSchemeEnum.Deep)
                    {
                        //TODO: deep copy
                    }
                    r_activtySwitchList.Add(myActivitySwitch);
                }
            }
            return r_activtySwitchList;
        }

        public int? UpdateActivitySwitch(ActivityItemContextIdentifier p_contextId, ActivitySwitch p_activitySwitch)
        {
            int? r_ActivitySwitchId = null;

            if (p_activitySwitch != null)
            {
                List<SqlParameter> myParameters = new List<SqlParameter>();

                myParameters.Add(new SqlParameter("ActivitySwitchId", p_contextId.ActivitySwitchId));
                myParameters.Add(new SqlParameter("Title", p_activitySwitch.Title));
                myParameters.Add(new SqlParameter("ValidatingActivityId", p_activitySwitch?.ValidatingActivity?.ActivityId));

                var identityResult = DatabaseHelper.PerformProcedureQuery("DE_Update_ActivitySwitch", myParameters, DataSourceEnum.LearnThis);
                if (identityResult.Rows.Count > 0 && !DBNull.Value.Equals(identityResult.Rows[0][0]))
                {
                    r_ActivitySwitchId = ConversionHelper.ObjToInteger(identityResult.Rows[0][0]);
                    p_contextId.ActivitySwitchId = r_ActivitySwitchId;
                    UpdateActivitySwitchContextData(p_contextId);
                    UpdateActivitySwitchTruePath(p_contextId, p_activitySwitch.TruePath);
                    UpdateActivitySwitchFalsePath(p_contextId, p_activitySwitch.FalsePath);
                    UpdateActivitySwitchUnconditionalPath(p_contextId, p_activitySwitch.UnconditionalPath);
                }
            }
            return r_ActivitySwitchId;
        }


        private void UpdateActivitySwitchTruePath(ActivityItemContextIdentifier p_activitySwitchContextId, Dictionary<long, ActivityItem> p_truePath)
        {
            if (p_activitySwitchContextId != null && p_truePath != null)
            {
                foreach (var pathItem in p_truePath)
                {
                    pathItem.Value.ActivityItemContextId = new ActivityItemContextIdentifier
                    {
                        ActivityPlanId = p_activitySwitchContextId.ActivityPlanId,
                        ActivitySwitchConditional = true,
                        ActivityPlanSequenceNumber = p_activitySwitchContextId.ActivityPlanSequenceNumber,
                        NestingSequenceNumber = pathItem.Key,
                        ParentActivitySwitchId = p_activitySwitchContextId.ActivitySwitchId,
                        ActivityId = pathItem.Value.ActivityId,
                        ActivitySwitchId = pathItem.Value.ActivitySwitchId
                    };
                    if (pathItem.Value.ActivityItemType == ActivityItemTypeEnum.ActivitySwitch)
                    {
                        UpdateActivitySwitch(pathItem.Value.ActivityItemContextId, pathItem.Value.EffectiveActivitySwitch);
                    }
                    else
                    {
                        UpdateActivity(pathItem.Value.ActivityItemContextId, pathItem.Value.EffectiveActivity);
                    }
                }
            }

        }

        private void UpdateActivitySwitchFalsePath(ActivityItemContextIdentifier p_activitySwitchContextId, Dictionary<long, ActivityItem> p_falsePath)
        {
            if (p_activitySwitchContextId != null && p_falsePath != null)
            {
                foreach (var pathItem in p_falsePath)
                {
                    pathItem.Value.ActivityItemContextId = new ActivityItemContextIdentifier
                    {
                        ActivityPlanId = p_activitySwitchContextId.ActivityPlanId,
                        ActivitySwitchConditional = false,
                        ActivityPlanSequenceNumber = p_activitySwitchContextId.ActivityPlanSequenceNumber,
                        NestingSequenceNumber = pathItem.Key,
                        ParentActivitySwitchId = p_activitySwitchContextId.ActivitySwitchId,
                        ActivityId = pathItem.Value.ActivityId,
                        ActivitySwitchId = pathItem.Value.ActivitySwitchId
                    };
                    if (pathItem.Value.ActivityItemType == ActivityItemTypeEnum.ActivitySwitch)
                    {
                        UpdateActivitySwitch(pathItem.Value.ActivityItemContextId, pathItem.Value.EffectiveActivitySwitch);
                    }
                    else
                    {
                        UpdateActivity(pathItem.Value.ActivityItemContextId, pathItem.Value.EffectiveActivity);
                    }
                }
            }

        }

        private void UpdateActivitySwitchUnconditionalPath(ActivityItemContextIdentifier p_activitySwitchContextId, Dictionary<long, ActivityItem> p_unconditionalPath)
        {
            if (p_activitySwitchContextId != null && p_unconditionalPath != null)
            {
                foreach (var pathItem in p_unconditionalPath)
                {
                    pathItem.Value.ActivityItemContextId = new ActivityItemContextIdentifier
                    {
                        ActivityPlanId = p_activitySwitchContextId.ActivityPlanId,
                        ActivitySwitchConditional = null,
                        ActivityPlanSequenceNumber = p_activitySwitchContextId.ActivityPlanSequenceNumber,
                        NestingSequenceNumber = pathItem.Key,
                        ParentActivitySwitchId = p_activitySwitchContextId.ActivitySwitchId,
                        ActivityId = pathItem.Value.ActivityId,
                        ActivitySwitchId = pathItem.Value.ActivitySwitchId
                    };
                    if (pathItem.Value.ActivityItemType == ActivityItemTypeEnum.ActivitySwitch)
                    {
                        UpdateActivitySwitch(pathItem.Value.ActivityItemContextId, pathItem.Value.EffectiveActivitySwitch);
                    }
                    else
                    {
                        UpdateActivity(pathItem.Value.ActivityItemContextId, pathItem.Value.EffectiveActivity);
                    }
                }
            }

        }

        //private void UpdateActivityFunctionUsage(ActivityItemContextIdentifier p_activityContextId, int? p_functionId, List<FunctionParameterMapping> p_inputParameters)
        //{

        //    //if (p_activityContextId != null && p_inputParameters != null && p_functionId.HasValue)
        //    //{
        //    //    ClearActivityFunctionUsage(p_activityContextId, p_functionId.Value);
        //    //    List<SqlParameter> myParameters = null;
        //    //    foreach (var myParameter in p_inputParameters)
        //    //    {
        //    //        myParameters = new List<SqlParameter>();

        //    //        myParameters.Add(new SqlParameter("ActivityId", p_activityContextId.ActivityId));
        //    //        myParameters.Add(new SqlParameter("ParentActivityId", p_activityContextId.ParentActivityId));
        //    //        myParameters.Add(new SqlParameter("ParentActivitySwitchId", p_activityContextId.ParentActivitySwitchId));
        //    //        myParameters.Add(new SqlParameter("ActivitySwitchConditional", p_activityContextId.ActivitySwitchConditional));
        //    //        myParameters.Add(new SqlParameter("NestingSequenceNumber", p_activityContextId.NestingSequenceNumber));
        //    //        myParameters.Add(new SqlParameter("ActivityPlanId", p_activityContextId.ActivityPlanId));
        //    //        myParameters.Add(new SqlParameter("ExecutionSequenceNumber", p_activityContextId.ExecutionSequenceNumber));
        //    //        myParameters.Add(new SqlParameter("FunctionId", p_functionId));
        //    //        myParameters.Add(new SqlParameter("ParameterName", myParameter.ParameterValue.ElementIdentifier));
        //    //        myParameters.Add(new SqlParameter("TargetElementIdentifier", myParameter.TargetElementIdentifier));

        //    //        DatabaseHelper.PerformProcedureCommand("DE_Create_ActivityFunctionUsage_ScalarItem", myParameters, DataSourceEnum.LearnThis);
        //    //    }

        //    //}
        //}


        //public List<FunctionParameterMapping> GetActivityFunctionUsage(ActivityItemContextIdentifier p_activityContextId, int? p_functionId)
        //{
        //    List<FunctionParameterMapping> r_parameterMappingList = null;
        //    if (p_activityContextId != null && p_functionId.HasValue)
        //    {
        //        List<SqlParameter> myParameters = new List<SqlParameter>();

        //        myParameters.Add(new SqlParameter("ActivityId", p_activityContextId.ActivityId));
        //        myParameters.Add(new SqlParameter("ParentActivityId", p_activityContextId.ParentActivityId));
        //        myParameters.Add(new SqlParameter("ParentActivitySwitchId", p_activityContextId.ParentActivitySwitchId));
        //        myParameters.Add(new SqlParameter("ActivitySwitchConditional", p_activityContextId.ActivitySwitchConditional));
        //        myParameters.Add(new SqlParameter("NestingSequenceNumber", p_activityContextId.NestingSequenceNumber));
        //        myParameters.Add(new SqlParameter("ActivityPlanId", p_activityContextId.ActivityPlanId));
        //        myParameters.Add(new SqlParameter("ExecutionSequenceNumber", p_activityContextId.ExecutionSequenceNumber));
        //        myParameters.Add(new SqlParameter("FunctionId", p_functionId));

        //        var myTableResult = DatabaseHelper.PerformProcedureQuery("DE_Read_ActivityFunctionUsage", myParameters, DataSourceEnum.LearnThis);

        //        if (myTableResult != null && myTableResult.Rows.Count > 0)
        //        {
        //            r_parameterMappingList = new List<FunctionParameterMapping>();
        //            foreach (DataRow parameterRow in myTableResult.Rows)
        //            {
        //                var myParameterData = new FunctionParameterMapping()
        //                {
        //                    ParameterValue = new DataItem()
        //                    {
        //                        ElementIdentifier = new ElementIdentifierKey() { ElementIdentifier = ConversionHelper.ObjToString(parameterRow["ParameterName"]) },
        //                        DataType = (DataTypeEnum)Enum.Parse(typeof(DataTypeEnum), ConversionHelper.ObjToString(parameterRow["DataTypeId"])),
        //                    },
        //                    TargetElementIdentifier = ConversionHelper.ObjToString(parameterRow["TargetElementIdentifier"])
        //                };
        //                r_parameterMappingList.Add(myParameterData);
        //            }
        //        }
        //    }
        //    return r_parameterMappingList;
        //}

        public ActivityItem GetActivitySwitch(ActivityItemContextIdentifier p_contextId)
        {
            ActivityItem r_switch = null;

            if (p_contextId != null)
            {
                List<SqlParameter> myParameters = new List<SqlParameter>();

                myParameters.Add(new SqlParameter("ActivitySwitchId", p_contextId.ActivitySwitchId));
                myParameters.Add(new SqlParameter("ActivityPlanId", p_contextId.ActivityPlanId));
                myParameters.Add(new SqlParameter("ActivityPlanSequenceNumber", p_contextId.ActivityPlanSequenceNumber));

                var myTableResultSet = DatabaseHelper.PerformProcedureMultipleQuery("DE_Read_ActivitySwitch", myParameters, DataSourceEnum.LearnThis);

                if (myTableResultSet != null && myTableResultSet.Tables.Count > 0)
                {
                    var validatingActivityId = ConversionHelper.ObjToIntegerNullable(myTableResultSet.Tables[0].Rows[0]["ValidatingActivityId"]);
                    r_switch = new ActivityItem()
                    {
                        ActivityItemContextId = p_contextId,
                        EffectiveActivitySwitch = new ActivitySwitch()
                        {
                            Title = ConversionHelper.ObjToString(myTableResultSet.Tables[0].Rows[0]["Title"]),
                            ValidatingActivity = validatingActivityId.HasValue ? new ActivityItem()
                            {
                                ActivityItemContextId = new ActivityItemContextIdentifier()
                                {
                                    ActivityId = validatingActivityId
                                }
                            } : null
                        }
                    };
                    if (myTableResultSet.Tables.Count > 1)
                    {
                        r_switch.EffectiveActivitySwitch.TruePath = new Dictionary<long, ActivityItem>();
                        foreach (var myRow in myTableResultSet.Tables[1].Select
                            (string.Format("ParentActivitySwitchId = {0} and ActivityPlanId = {1} and ExecutionSequenceNumber = {2} and ActivitySwitchConditional = 1",
                            p_contextId.ActivitySwitchId, p_contextId.ActivityPlanId, p_contextId.ActivityPlanSequenceNumber)))
                        {
                            r_switch.EffectiveActivitySwitch.TruePath.Add(ConversionHelper.ObjToInteger(myRow["NestingSequenceNumber"]), new ActivityItem()
                            {
                                ActivityItemContextId = new ActivityItemContextIdentifier()
                                {
                                    ActivityId = ConversionHelper.ObjToIntegerNullable(myRow["ActivityId"]),
                                    ActivityPlanId = ConversionHelper.ObjToIntegerNullable(myRow["ActivityPlanId"]),
                                    ActivitySwitchConditional = true,
                                    ActivitySwitchId = ConversionHelper.ObjToIntegerNullable(myRow["ActivitySwitchId"]),
                                    ActivityPlanSequenceNumber = ConversionHelper.ObjToIntegerNullable(myRow["ActivityPlanSequenceNumber"]),
                                    NestingSequenceNumber = ConversionHelper.ObjToIntegerNullable(myRow["NestingSequenceNumber"]),
                                    ParentActivitySwitchId = ConversionHelper.ObjToIntegerNullable(myRow["ParentActivitySwitchId"]),
                                }
                            });
                        }

                        r_switch.EffectiveActivitySwitch.FalsePath = new Dictionary<long, ActivityItem>();
                        foreach (var myRow in myTableResultSet.Tables[1].Select
                            (string.Format("ParentActivitySwitchId = {0} and ActivityPlanId = {1} and ExecutionSequenceNumber = {2} and ActivitySwitchConditional = 0",
                            p_contextId.ActivitySwitchId, p_contextId.ActivityPlanId, p_contextId.ActivityPlanSequenceNumber)))
                        {
                            r_switch.EffectiveActivitySwitch.TruePath.Add(ConversionHelper.ObjToInteger(myRow["NestingSequenceNumber"]), new ActivityItem()
                            {
                                ActivityItemContextId = new ActivityItemContextIdentifier()
                                {
                                    ActivityId = ConversionHelper.ObjToIntegerNullable(myRow["ActivityId"]),
                                    ActivityPlanId = ConversionHelper.ObjToIntegerNullable(myRow["ActivityPlanId"]),
                                    ActivitySwitchConditional = false,
                                    ActivitySwitchId = ConversionHelper.ObjToIntegerNullable(myRow["ActivitySwitchId"]),
                                    ActivityPlanSequenceNumber = ConversionHelper.ObjToIntegerNullable(myRow["ActivityPlanSequenceNumber"]),
                                    NestingSequenceNumber = ConversionHelper.ObjToIntegerNullable(myRow["NestingSequenceNumber"]),
                                    ParentActivitySwitchId = ConversionHelper.ObjToIntegerNullable(myRow["ParentActivitySwitchId"]),
                                }
                            });
                        }
                        r_switch.EffectiveActivitySwitch.UnconditionalPath = new Dictionary<long, ActivityItem>();
                        foreach (var myRow in myTableResultSet.Tables[1].Select
                            (string.Format("ParentActivitySwitchId = {0} and ActivityPlanId = {1} and ExecutionSequenceNumber = {2} and ActivitySwitchConditional is null",
                            p_contextId.ActivitySwitchId, p_contextId.ActivityPlanId, p_contextId.ActivityPlanSequenceNumber)))
                        {
                            r_switch.EffectiveActivitySwitch.TruePath.Add(ConversionHelper.ObjToInteger(myRow["NestingSequenceNumber"]), new ActivityItem()
                            {
                                ActivityItemContextId = new ActivityItemContextIdentifier()
                                {
                                    ActivityId = ConversionHelper.ObjToIntegerNullable(myRow["ActivityId"]),
                                    ActivityPlanId = ConversionHelper.ObjToIntegerNullable(myRow["ActivityPlanId"]),
                                    ActivitySwitchConditional = null,
                                    ActivitySwitchId = ConversionHelper.ObjToIntegerNullable(myRow["ActivitySwitchId"]),
                                    ActivityPlanSequenceNumber = ConversionHelper.ObjToIntegerNullable(myRow["ActivityPlanSequenceNumber"]),
                                    NestingSequenceNumber = ConversionHelper.ObjToIntegerNullable(myRow["NestingSequenceNumber"]),
                                    ParentActivitySwitchId = ConversionHelper.ObjToIntegerNullable(myRow["ParentActivitySwitchId"]),
                                }
                            });
                        }
                    }
                }
            }
            return r_switch;
        }


        private void ClearActivityFunctionUsage(ActivityItemContextIdentifier p_activityContextId, int p_functionId)
        {
            if (p_activityContextId != null)
            {
                List<SqlParameter> myParameters = new List<SqlParameter>();

                myParameters.Add(new SqlParameter("ActivityId", p_activityContextId.ActivityId));
                myParameters.Add(new SqlParameter("ParentActivityId", p_activityContextId.ParentActivityId));
                myParameters.Add(new SqlParameter("ParentActivitySwitchId", p_activityContextId.ParentActivitySwitchId));
                myParameters.Add(new SqlParameter("ActivitySwitchConditional", p_activityContextId.ActivitySwitchConditional));
                myParameters.Add(new SqlParameter("NestingSequenceNumber", p_activityContextId.NestingSequenceNumber));
                myParameters.Add(new SqlParameter("ActivityPlanId", p_activityContextId.ActivityPlanId));
                myParameters.Add(new SqlParameter("ActivityPlanSequenceNumber", p_activityContextId.ActivityPlanSequenceNumber));
                myParameters.Add(new SqlParameter("ActionSequenceNumber", p_activityContextId.ActionSequenceNumber));
                myParameters.Add(new SqlParameter("ParentActionSequenceNumber", p_activityContextId.ParentActionSequenceNumber));
                myParameters.Add(new SqlParameter("ParentNestingSequenceNumber", p_activityContextId.ParentNestingSequenceNumber));
                myParameters.Add(new SqlParameter("BranchLevel", p_activityContextId.BranchLevel));
                myParameters.Add(new SqlParameter("UserId", p_activityContextId.UserId));
                myParameters.Add(new SqlParameter("FunctionId", p_functionId));

                DatabaseHelper.PerformProcedureCommand("DE_Delete_ActivityFunctionUsage", myParameters, DataSourceEnum.LearnThis);
            }

        }


        //public List<ActivityTrigger> GetActivityTriggerList(ActivityItemContextIdentifier p_activityContextId)
        //{
        //    List<ActivityTrigger> r_triggerList = null;
        //    if (p_activityContextId != null)
        //    {
        //        List<SqlParameter> myParameters = new List<SqlParameter>();

        //        myParameters.Add(new SqlParameter("ActivityId", p_activityContextId.ActivityId));
        //        myParameters.Add(new SqlParameter("ActivityPlanId", p_activityContextId.ActivityPlanId));
        //        myParameters.Add(new SqlParameter("ExecutionSequenceNumber", p_activityContextId.ExecutionSequenceNumber));

        //        var myTableResult = DatabaseHelper.PerformProcedureQuery("DE_Read_Activity_TriggerList", myParameters, DataSourceEnum.LearnThis);

        //        if (myTableResult != null && myTableResult.Rows.Count > 0)
        //        {
        //            r_triggerList = new List<ActivityTrigger>();
        //            foreach (DataRow myRow in myTableResult.Rows)
        //            {
        //                var myActivityTrigger = new ActivityTrigger()
        //                {
        //                    MyActivityItem = GetActivity(new ActivityItemContextIdentifier()
        //                    {
        //                        ActivityPlanId = p_activityContextId.ActivityPlanId,
        //                        ActivityId = ConversionHelper.ObjToIntegerNullable(myRow["ActivityId"]),
        //                        ExecutionSequenceNumber = p_activityContextId.ExecutionSequenceNumber,
        //                        NestingSequenceNumber = ConversionHelper.ObjToIntegerNullable(myRow["NestingSequenceNumber"]),
        //                        ParentActivityId = p_activityContextId.ActivityId
        //                    }),
        //                    LaunchElementIdentifier = ConversionHelper.ObjToString(myRow["LaunchElementIdentifier"]),
        //                };
        //                r_triggerList.Add(myActivityTrigger);
        //            }
        //        }
        //    }

        //    return r_triggerList;
        //}


        public void UpdateActivity(ActivityItemContextIdentifier p_ActivityId, Activity p_activity)
        {
            if (p_activity != null)
            {
                List<SqlParameter> myParameters = new List<SqlParameter>();

                myParameters.Add(new SqlParameter("ActivityId", p_ActivityId.ActivityId));
                myParameters.Add(new SqlParameter("ActivityName", p_activity.ActivityName));
                myParameters.Add(new SqlParameter("VersionId", p_activity.EffectiveVersion?.VersionId));
                myParameters.Add(new SqlParameter("ActivityRuleId", p_activity.EffectiveRule.RuleId));
                myParameters.Add(new SqlParameter("FunctionId", p_activity.MyFunctionUsage?.MyFunction?.FunctionId));

                DatabaseHelper.PerformProcedureCommand("DE_Update_Activity", myParameters, DataSourceEnum.LearnThis);

                UpdateActivityContextData(p_ActivityId, p_activity.FunctionalData, p_activity.OperationalData);
                if (p_activity.MyFunctionUsage != null)
                {
                    CreateActivityFunctionParameterUsageList(p_activity.MyFunctionUsage.MyFunction.FunctionId.Value, p_ActivityId, p_activity.MyFunctionUsage.ParameterMapping);
                }

            }
        }


        private void CreateActivityFunctionParameterUsageList(int p_FunctionId, ActivityItemContextIdentifier p_ActivityId, Dictionary<string, string> p_paramterMapping)
        {
            if (p_paramterMapping != null)
            {
                foreach (var param in p_paramterMapping)
                {
                    CreateActivityFunctionParameterUsage(p_FunctionId, p_ActivityId, param.Key, param.Value);
                }
            }
        }


        private void CreateActivityFunctionParameterUsage(int p_FunctionId, ActivityItemContextIdentifier p_ActivityId, string p_paramName, string p_paramValue)
        {
            if (!string.IsNullOrEmpty(p_paramName))
            {
                List<SqlParameter> myParameters = new List<SqlParameter>();

                myParameters.Add(new SqlParameter("FunctionId", p_FunctionId));
                myParameters.Add(new SqlParameter("ActivityId", p_ActivityId.ActivityId));
                myParameters.Add(new SqlParameter("ParameterName", p_paramName));
                myParameters.Add(new SqlParameter("MappedValue", p_paramValue));

                DatabaseHelper.PerformProcedureCommand("DE_Create_FunctionParameter_Usage", myParameters, DataSourceEnum.LearnThis);
            }
        }


        public void UpdateActivityContextData(ActivityItemContextIdentifier p_activityItemContextIdentifier,
            ActivityFunctionalData p_functionalData, ActivityOperationalData p_operationalData)
        {
            UpdateActivityFunctionalData(p_activityItemContextIdentifier, p_functionalData);
            UpdateActivityOperationalData(p_activityItemContextIdentifier, p_operationalData);
        }


        public void UpdateActivitySwitchContextData(ActivityItemContextIdentifier p_activityItemContextIdentifier)
        {
            UpdateActivityOperationalData(p_activityItemContextIdentifier);
        }


        private void UpdateActivityOperationalData(ActivityItemContextIdentifier p_activityLinkIdentifier, ActivityOperationalData p_operationalData = null)
        {
            ClearActivityOperationalData(p_activityLinkIdentifier);
            if (p_activityLinkIdentifier != null)
            {
                List<SqlParameter> myParameters = new List<SqlParameter>();

                myParameters.Add(new SqlParameter("ActivityPlanId", p_activityLinkIdentifier.ActivityPlanId));
                myParameters.Add(new SqlParameter("ActivityPlanSequenceNumber", p_activityLinkIdentifier.ActivityPlanSequenceNumber));
                myParameters.Add(new SqlParameter("ActivityId", p_activityLinkIdentifier.ActivityId));
                myParameters.Add(new SqlParameter("ActivitySwitchId", p_activityLinkIdentifier.ActivitySwitchId));
                myParameters.Add(new SqlParameter("ParentActivityId", p_activityLinkIdentifier.ParentActivityId));
                myParameters.Add(new SqlParameter("ParentActivitySwitchId", p_activityLinkIdentifier.ParentActivitySwitchId));
                myParameters.Add(new SqlParameter("NestingSequenceNumber", p_activityLinkIdentifier.NestingSequenceNumber));
                myParameters.Add(new SqlParameter("ActivitySwitchConditional", p_activityLinkIdentifier.ActivitySwitchConditional));
                myParameters.Add(new SqlParameter("ParentActionSequenceNumber", p_activityLinkIdentifier.ParentActionSequenceNumber));
                myParameters.Add(new SqlParameter("ParentNestingSequenceNumber", p_activityLinkIdentifier.ParentNestingSequenceNumber));
                myParameters.Add(new SqlParameter("BranchLevel", p_activityLinkIdentifier.BranchLevel));
                myParameters.Add(new SqlParameter("UserId", p_activityLinkIdentifier.UserId));
                myParameters.Add(new SqlParameter("ActivityRuleIdentifier", p_operationalData?.ActivityRuleIdentifier));

                DatabaseHelper.PerformProcedureCommand("DE_Update_ActivityOperationalData", myParameters, DataSourceEnum.LearnThis);
            }
        }


        private void UpdateActivityFunctionalData(ActivityItemContextIdentifier p_activityLinkIdentifier, ActivityFunctionalData p_functionalData)
        {
            ClearActivityFunctionalData(p_activityLinkIdentifier);

            if (p_activityLinkIdentifier != null && p_functionalData?.ActionList != null)
            {
                foreach (var myActionItem in p_functionalData.ActionList)
                {
                    List<SqlParameter> myParameters = new List<SqlParameter>();

                    myParameters.Add(new SqlParameter("ActivityId", p_activityLinkIdentifier.ActivityId));
                    myParameters.Add(new SqlParameter("ParentActivityId", p_activityLinkIdentifier.ParentActivityId));
                    myParameters.Add(new SqlParameter("ParentActivitySwitchId", p_activityLinkIdentifier.ParentActivitySwitchId));
                    myParameters.Add(new SqlParameter("NestingSequenceNumber", p_activityLinkIdentifier.NestingSequenceNumber));
                    myParameters.Add(new SqlParameter("ActivitySwitchConditional", p_activityLinkIdentifier.ActivitySwitchConditional));
                    myParameters.Add(new SqlParameter("ActivityPlanId", p_activityLinkIdentifier.ActivityPlanId));
                    myParameters.Add(new SqlParameter("ActivityPlanSequenceNumber", p_activityLinkIdentifier.ActivityPlanSequenceNumber));
                    myParameters.Add(new SqlParameter("ActionSequenceNumber", myActionItem.Key));
                    myParameters.Add(new SqlParameter("ParentActionSequenceNumber", p_activityLinkIdentifier.ParentActionSequenceNumber));
                    myParameters.Add(new SqlParameter("ParentNestingSequenceNumber", p_activityLinkIdentifier.ParentNestingSequenceNumber));
                    myParameters.Add(new SqlParameter("BranchLevel", p_activityLinkIdentifier.BranchLevel));
                    myParameters.Add(new SqlParameter("UserId", p_activityLinkIdentifier.UserId));
                    myParameters.Add(new SqlParameter("IsEnabled", myActionItem.Value.IsEnabled));

                    switch (myActionItem.Value.ActionType)
                    {
                        case ActivityActionTypeEnum.ScalarData:
                            {
                                myParameters.Add(new SqlParameter("ScalarDataActivityActionId", CreateScalarDataActivityAction((ActivityScalarDataAction)myActionItem.Value)));

                            }
                            break;
                        case ActivityActionTypeEnum.TabularData:
                            {
                                myParameters.Add(new SqlParameter("TabularDataActivityActionId", CreateTabularDataActivityAction((ActivityTabularDataAction)myActionItem.Value)));

                            }
                            break;
                        case ActivityActionTypeEnum.SubActivity:
                            {
                                ActivityActionItem myActivityActionItem = ((ActivityActionItem)myActionItem.Value);
                                myParameters.Add(new SqlParameter("SubActivityActivityId", myActivityActionItem.ActionActivity.ActivityId));
                                UpdateActivityContextData(myActivityActionItem.ActionActivity.ActivityItemContextId,
                                    myActivityActionItem.ActionActivity.EffectiveActivity.FunctionalData,
                                    myActivityActionItem.ActionActivity.EffectiveActivity.OperationalData);
                            }
                            break;
                    }

                    DatabaseHelper.PerformProcedureCommand("DE_Create_ActivityAction", myParameters, DataSourceEnum.LearnThis);

                }
            }
        }

        private int? CreateTabularDataActivityAction(ActivityTabularDataAction p_actionItem)
        {
            int? r_actionId = null;

            if (p_actionItem.TabularActionConfigInfo != null)
            {
                List<SqlParameter> myParameters = new List<SqlParameter>();

                myParameters.Add(new SqlParameter("TabularElementIdentifier", p_actionItem.TabularActionConfigInfo.TableIdentifier));
                myParameters.Add(new SqlParameter("ColumnIdentifier", p_actionItem.TabularActionConfigInfo.SelectByColumnName));
                myParameters.Add(new SqlParameter("ColumnNumber", p_actionItem.TabularActionConfigInfo.SelectByColumnNumber));
                myParameters.Add(new SqlParameter("IdentifyingRowColumnValue", p_actionItem.TabularActionConfigInfo.RowColumnValue));
                myParameters.Add(new SqlParameter("TargetColumnName", p_actionItem.TabularActionConfigInfo.TargetColumn));
                myParameters.Add(new SqlParameter("ScalarDataId", CreateScalarValue(p_actionItem.ActionDataTag?.MyDataItem?.ScalarValue)));

                var identityResult = DatabaseHelper.PerformProcedureQuery("DE_Create_TabularDataActivityAction", myParameters, DataSourceEnum.LearnThis);
                if (identityResult.Rows.Count > 0 && !DBNull.Value.Equals(identityResult.Rows[0][0]))
                {
                    r_actionId = ConversionHelper.ObjToInteger(identityResult.Rows[0][0]);
                }
            }
            return r_actionId;

        }

        private int? CreateScalarDataActivityAction(ActivityScalarDataAction p_actionItem)
        {
            int? r_actionId = null;

            if (p_actionItem?.ActionDataTag?.MyDataItem != null)
            {
                List<SqlParameter> myParameters = new List<SqlParameter>();

                myParameters.Add(new SqlParameter("ElementIdentifier", p_actionItem.ActionDataTag.MyDataItem.ElementIdentifierDetail?.ElementIdentifier));
                myParameters.Add(new SqlParameter("ScalarDataId", CreateScalarValue(p_actionItem.ActionDataTag.MyDataItem.ScalarValue)));
                myParameters.Add(new SqlParameter("ControlTypeId", (short)p_actionItem.ActionDataTag.MyDataItem.ControlType));
                myParameters.Add(new SqlParameter("ElementTag", p_actionItem.ActionDataTag.TagName));
                myParameters.Add(new SqlParameter("VerificationId", CreateVerification(p_actionItem.VerificationDetail)));
                myParameters.Add(new SqlParameter("ElementRuleIdentifyRuleAlias", p_actionItem.NominatedElementRuleUsageRuleAlias));

                var identityResult = DatabaseHelper.PerformProcedureQuery("DE_Create_ScalarDataActivityAction", myParameters, DataSourceEnum.LearnThis);
                if (identityResult.Rows.Count > 0 && !DBNull.Value.Equals(identityResult.Rows[0][0]))
                {
                    r_actionId = ConversionHelper.ObjToInteger(identityResult.Rows[0][0]);
                }
            }
            return r_actionId;
        }



        private int? CreateVerification(Verification p_verificationDetail)
        {
            int? r_verificationId = null;

            if (p_verificationDetail != null)
            {
                List<SqlParameter> myParameters = new List<SqlParameter>();

                myParameters.Add(new SqlParameter("VerificationTypeId", p_verificationDetail.VerificationTypeDetail.VerificationTypeId));
                myParameters.Add(new SqlParameter("Title", p_verificationDetail.Title));
                myParameters.Add(new SqlParameter("VerifyAgainstDataId", CreateScalarValue(p_verificationDetail.ValueAgainst)));

                var identityResult = DatabaseHelper.PerformProcedureQuery("DE_Create_Verification", myParameters, DataSourceEnum.LearnThis);
                if (identityResult.Rows.Count > 0 && !DBNull.Value.Equals(identityResult.Rows[0][0]))
                {
                    r_verificationId = ConversionHelper.ObjToInteger(identityResult.Rows[0][0]);
                }
            }
            return r_verificationId;
        }


        //private int? CreateTabularDataActivityAction(TabularDataActivityAction p_actionItem)
        //{
        //    int? r_actionId = null;

        //    if (p_actionItem?.ActionDataItem?.MyDataItem != null)
        //    {
        //        List<SqlParameter> myParameters = new List<SqlParameter>();

        //        myParameters.Add(new SqlParameter("ElementIdentifier", p_actionItem.ActionDataItem.MyDataItem.ElementIdentifierDetail?.ElementIdentifier));
        //        myParameters.Add(new SqlParameter("ScalarDataId", CreateScalarValue(p_actionItem.ActionDataItem.MyDataItem.ScalarValue)));
        //        myParameters.Add(new SqlParameter("ControlTypeId", (short)p_actionItem.ActionDataItem.MyDataItem.ControlType));
        //        myParameters.Add(new SqlParameter("ElementTag", p_actionItem.ActionDataItem.TagName));
        //        myParameters.Add(new SqlParameter("VerificationId", CreateVerification(p_actionItem.VerificationDetail)));

        //        var identityResult = DatabaseHelper.PerformProcedureQuery("DE_Create_ScalarDataActivityAction", myParameters, DataSourceEnum.LearnThis);
        //        if (identityResult.Rows.Count > 0 && !DBNull.Value.Equals(identityResult.Rows[0][0]))
        //        {
        //            r_actionId = ConversionHelper.ObjToInteger(identityResult.Rows[0][0]);
        //        }
        //    }
        //    return r_actionId;
        //}


        //private int? CreateSubActivityActivityAction(ActivityAction myActionItem)
        //{
        //    throw new NotImplementedException();
        //}



        internal void DeleteActivityContextData(ActivityItemContextIdentifier p_activityContextIdentifier)
        {
            if (p_activityContextIdentifier != null)
            {
                List<SqlParameter> myParameters = new List<SqlParameter>();

                myParameters.Add(new SqlParameter("_ActivityId", p_activityContextIdentifier.ActivityId));
                myParameters.Add(new SqlParameter("_ParentActivityId", p_activityContextIdentifier.ParentActivityId));
                myParameters.Add(new SqlParameter("_NestingSequenceNumber", p_activityContextIdentifier.NestingSequenceNumber));
                myParameters.Add(new SqlParameter("_ActivityPlanId", p_activityContextIdentifier.ActivityPlanId));
                myParameters.Add(new SqlParameter("_ActivityPlanSequenceNumber", p_activityContextIdentifier.ActivityPlanSequenceNumber));
                myParameters.Add(new SqlParameter("_ParentActivitySwitchId", p_activityContextIdentifier.ParentActivitySwitchId));
                myParameters.Add(new SqlParameter("_ActivitySwitchConditional", p_activityContextIdentifier.ActivitySwitchConditional));
                myParameters.Add(new SqlParameter("_ParentActionSequenceNumber", p_activityContextIdentifier.ParentActionSequenceNumber));
                myParameters.Add(new SqlParameter("_ParentNestingSequenceNumber", p_activityContextIdentifier.ParentNestingSequenceNumber));
                myParameters.Add(new SqlParameter("_BranchLevel", p_activityContextIdentifier.BranchLevel));
                myParameters.Add(new SqlParameter("_UserId", p_activityContextIdentifier.UserId));


                DatabaseHelper.PerformProcedureCommand("DE_Delete_ActivityContextId", myParameters, DataSourceEnum.LearnThis);
            }
        }

        private void ClearActivityFunctionalData(ActivityItemContextIdentifier p_activityLinkIdentifier)
        {
            if (p_activityLinkIdentifier != null)
            {
                List<SqlParameter> myParameters = new List<SqlParameter>();

                myParameters.Add(new SqlParameter("ActivityId", p_activityLinkIdentifier.ActivityId));
                myParameters.Add(new SqlParameter("ParentActivityId", p_activityLinkIdentifier.ParentActivityId));
                myParameters.Add(new SqlParameter("ParentActivitySwitchId", p_activityLinkIdentifier.ParentActivitySwitchId));
                myParameters.Add(new SqlParameter("ActivitySwitchConditional", p_activityLinkIdentifier.ActivitySwitchConditional));
                myParameters.Add(new SqlParameter("NestingSequenceNumber", p_activityLinkIdentifier.NestingSequenceNumber));
                myParameters.Add(new SqlParameter("ActivityPlanId", p_activityLinkIdentifier.ActivityPlanId));
                myParameters.Add(new SqlParameter("ActivityPlanSequenceNumber", p_activityLinkIdentifier.ActivityPlanSequenceNumber));
                myParameters.Add(new SqlParameter("ParentActionSequenceNumber", p_activityLinkIdentifier.ParentActionSequenceNumber));
                myParameters.Add(new SqlParameter("ParentNestingSequenceNumber", p_activityLinkIdentifier.ParentNestingSequenceNumber));
                myParameters.Add(new SqlParameter("BranchLevel", p_activityLinkIdentifier.BranchLevel));
                myParameters.Add(new SqlParameter("UserId", p_activityLinkIdentifier.UserId));


                DatabaseHelper.PerformProcedureCommand("DE_Delete_ActivityActionData", myParameters, DataSourceEnum.LearnThis);
            }
        }

        private void ClearActivityOperationalData(ActivityItemContextIdentifier p_activityLinkIdentifier)
        {
            if (p_activityLinkIdentifier != null)
            {
                List<SqlParameter> myParameters = new List<SqlParameter>();

                myParameters.Add(new SqlParameter("ActivityId", p_activityLinkIdentifier.ActivityId));
                myParameters.Add(new SqlParameter("ActivitySwitchId", p_activityLinkIdentifier.ActivitySwitchId));
                myParameters.Add(new SqlParameter("ParentActivityId", p_activityLinkIdentifier.ParentActivityId));
                myParameters.Add(new SqlParameter("ParentActivitySwitchId", p_activityLinkIdentifier.ParentActivitySwitchId));
                myParameters.Add(new SqlParameter("ActivitySwitchConditional", p_activityLinkIdentifier.ActivitySwitchConditional));
                myParameters.Add(new SqlParameter("NestingSequenceNumber", p_activityLinkIdentifier.NestingSequenceNumber));
                myParameters.Add(new SqlParameter("ActivityPlanId", p_activityLinkIdentifier.ActivityPlanId));
                myParameters.Add(new SqlParameter("ActivityPlanSequenceNumber", p_activityLinkIdentifier.ActivityPlanSequenceNumber));
                myParameters.Add(new SqlParameter("ParentActionSequenceNumber", p_activityLinkIdentifier.ParentActionSequenceNumber));
                myParameters.Add(new SqlParameter("ParentNestingSequenceNumber", p_activityLinkIdentifier.ParentNestingSequenceNumber));
                myParameters.Add(new SqlParameter("BranchLevel", p_activityLinkIdentifier.BranchLevel));
                myParameters.Add(new SqlParameter("UserId", p_activityLinkIdentifier.UserId));


                DatabaseHelper.PerformProcedureCommand("DE_Delete_ActivityOperationalData", myParameters, DataSourceEnum.LearnThis);
            }
        }

        //private int? CreateActivityTrigger(ActivityTrigger p_activityTrigger)
        //{
        //    int? r_activityTriggerId = null;

        //    if (p_activityTrigger != null)
        //    {
        //        List<SqlParameter> myParameters = new List<SqlParameter>();

        //        myParameters.Add(new SqlParameter("LaunchElementIdentifier", p_activityTrigger.LaunchElementIdentifier));

        //        var identityResult = DatabaseHelper.PerformProcedureQuery("DE_Create_ActivityTrigger", myParameters, DataSourceEnum.LearnThis);
        //        if (identityResult.Rows.Count > 0 && !DBNull.Value.Equals(identityResult.Rows[0][0]))
        //        {
        //            r_activityTriggerId = ConversionHelper.ObjToInteger(identityResult.Rows[0][0]);
        //        }
        //    }
        //    return r_activityTriggerId;
        //}

        public int? CreateScalarValue(ScalarData p_scalarValue)
        {
            int? r_ScalarDataId = null;

            if (p_scalarValue != null)
            {
                List<SqlParameter> myParameters = new List<SqlParameter>();

                myParameters.Add(new SqlParameter("BooleanValue", p_scalarValue.BooleanValue));
                myParameters.Add(new SqlParameter("DateValue", p_scalarValue.DateValue));
                myParameters.Add(new SqlParameter("NumericValue", p_scalarValue.NumericValue));
                myParameters.Add(new SqlParameter("TextValue", p_scalarValue.TextValue));

                var identityResult = DatabaseHelper.PerformProcedureQuery("DE_Create_ScalarValue", myParameters, DataSourceEnum.LearnThis);
                if (identityResult.Rows.Count > 0 && !DBNull.Value.Equals(identityResult.Rows[0][0]))
                {
                    r_ScalarDataId = ConversionHelper.ObjToInteger(identityResult.Rows[0][0]);
                }
            }
            return r_ScalarDataId;
        }

        private int? CreateTablularValue(TabularData p_tabularValue)
        {
            int? r_tabularDataId = null;

            if (p_tabularValue != null)
            {

            }
            return r_tabularDataId;
        }

        public ActivityItem GetActivity(ActivityItemContextIdentifier p_activityLinkIdentifier)
        {
            ActivityItem r_activity = null;

            if (p_activityLinkIdentifier != null && p_activityLinkIdentifier.ActivityId.HasValue)
            {
                List<SqlParameter> myParameters = new List<SqlParameter>();

                myParameters.Add(new SqlParameter("ActivityId", p_activityLinkIdentifier.ActivityId));

                var myTableResult = DatabaseHelper.PerformProcedureQuery("DE_Read_Activity", myParameters, DataSourceEnum.LearnThis);

                if (myTableResult != null && myTableResult.Rows.Count > 0)
                {
                    ActivityContextData contextData = GetActivityContextData(p_activityLinkIdentifier);
                    r_activity = new ActivityItem()
                    {
                        ActivityItemContextId = p_activityLinkIdentifier,
                        EffectiveActivity = new Activity()
                        {
                            ActivityName = ConversionHelper.ObjToString(myTableResult.Rows[0]["ActivityName"]),
                            EffectiveRule = new ActivityRulePM().GetActivityRule(ConversionHelper.ObjToInteger(myTableResult.Rows[0]["ActivityRuleId"]), PopulationSchemeEnum.Shallow),
                            EffectiveVersion = new ElementRulePM().GetVersion(ConversionHelper.ObjToIntegerNullable(myTableResult.Rows[0]["VersionId"])),
                            //    MyFunctionUsage = new InbuiltFunctionPM().GetFunction(ConversionHelper.ObjToIntegerNullable(myTableResult.Rows[0]["FunctionId"])),
                            OperationalData = contextData?.OperationalData,
                            FunctionalData = contextData?.FunctionalData
                        }
                    };
                    int? functionId = ConversionHelper.ObjToIntegerNullable(myTableResult.Rows[0]["FunctionId"]);
                    if (functionId.HasValue)
                    {
                        r_activity.EffectiveActivity.MyFunctionUsage = new InbuiltFunctionUsage()
                        {
                            MyFunction = new InbuiltFunctionPM().GetFunction(functionId),
                            ParameterMapping = GetActivityFunctionParameterMappingList(p_activityLinkIdentifier.ActivityId, functionId)
                        };
                    }
                }
            }
            return r_activity;
        }

        private Dictionary<string, string> GetActivityFunctionParameterMappingList(int? p_activityId, int? p_functionId)
        {
            Dictionary<string, string> r_ParamterList = null;

            if (p_activityId.HasValue && p_functionId.HasValue)
            {
                List<SqlParameter> myParameters = new List<SqlParameter>();

                myParameters.Add(new SqlParameter("ActivityId", p_activityId));
                myParameters.Add(new SqlParameter("FunctionId", p_functionId));

                var myTableResult = DatabaseHelper.PerformProcedureQuery("DE_Read_FunctionParameter_Usage_Activity", myParameters, DataSourceEnum.LearnThis);

                if (myTableResult != null && myTableResult.Rows.Count > 0)
                {
                    r_ParamterList = new Dictionary<string, string>();
                    foreach (DataRow myRow in myTableResult.Rows)
                    {
                        r_ParamterList.Add(ConversionHelper.ObjToString(myRow["ParamterName"]), ConversionHelper.ObjToString(myRow["MappedValue"]));
                    }
                };
            }
            return r_ParamterList;
        }


        private ActivityContextData GetActivityContextData(ActivityItemContextIdentifier p_activityLinkIdentifier)
        {
            ActivityContextData r_contextData = new ActivityContextData()
            {
                FunctionalData = GetActivityFunctionalData(p_activityLinkIdentifier),
                OperationalData = GetActivityOperationalData(p_activityLinkIdentifier),

            };
            return r_contextData;
        }

        private ActivityOperationalData GetActivityOperationalData(ActivityItemContextIdentifier p_activityLinkIdentifier)
        {
            ActivityOperationalData r_operationalData = null;
            if (p_activityLinkIdentifier != null && p_activityLinkIdentifier.ActivityId.HasValue)
            {
                List<SqlParameter> myParameters = new List<SqlParameter>();

                myParameters.Add(new SqlParameter("ActivityId", p_activityLinkIdentifier.ActivityId));
                myParameters.Add(new SqlParameter("ParentActivityId", p_activityLinkIdentifier.ParentActivityId));
                myParameters.Add(new SqlParameter("ParentActivitySwitchId", p_activityLinkIdentifier.ParentActivitySwitchId));
                myParameters.Add(new SqlParameter("ActivitySwitchConditional", p_activityLinkIdentifier.ActivitySwitchConditional));
                myParameters.Add(new SqlParameter("NestingSequenceNumber", p_activityLinkIdentifier.NestingSequenceNumber));
                myParameters.Add(new SqlParameter("ActivityPlanId", p_activityLinkIdentifier.ActivityPlanId));
                myParameters.Add(new SqlParameter("ActivityPlanSequenceNumber", p_activityLinkIdentifier.ActivityPlanSequenceNumber));
                myParameters.Add(new SqlParameter("ParentActionSequenceNumber", p_activityLinkIdentifier.ParentActionSequenceNumber));
                myParameters.Add(new SqlParameter("ParentNestingSequenceNumber", p_activityLinkIdentifier.ParentNestingSequenceNumber));
                myParameters.Add(new SqlParameter("BranchLevel", p_activityLinkIdentifier.BranchLevel));
                myParameters.Add(new SqlParameter("UserId", p_activityLinkIdentifier.UserId));


                var myTableResult = DatabaseHelper.PerformProcedureQuery("DE_Read_ActivityOperationalData", myParameters, DataSourceEnum.LearnThis);

                if (myTableResult != null && myTableResult.Rows.Count > 0)
                {
                    r_operationalData = new ActivityOperationalData()
                    {
                        ActivityRuleIdentifier = ConversionHelper.ObjToString(myTableResult.Rows[0]["ActivityRuleIdentifier"])
                    };
                }
            }
            return r_operationalData;
        }

        public ActivityFunctionalData GetActivityFunctionalData(ActivityItemContextIdentifier p_activityLinkIdentifier)
        {
            ActivityFunctionalData r_functionalyData = null;

            if (p_activityLinkIdentifier != null && p_activityLinkIdentifier.ActivityId.HasValue)
            {
                List<SqlParameter> myParameters = new List<SqlParameter>();

                myParameters.Add(new SqlParameter("ActivityId", p_activityLinkIdentifier.ActivityId));
                myParameters.Add(new SqlParameter("ParentActivityId", p_activityLinkIdentifier.ParentActivityId));
                myParameters.Add(new SqlParameter("ParentActivitySwitchId", p_activityLinkIdentifier.ParentActivitySwitchId));
                myParameters.Add(new SqlParameter("ActivitySwitchConditional", p_activityLinkIdentifier.ActivitySwitchConditional));
                myParameters.Add(new SqlParameter("NestingSequenceNumber", p_activityLinkIdentifier.NestingSequenceNumber));
                myParameters.Add(new SqlParameter("ActivityPlanId", p_activityLinkIdentifier.ActivityPlanId));
                myParameters.Add(new SqlParameter("ActivityPlanSequenceNumber", p_activityLinkIdentifier.ActivityPlanSequenceNumber));
                myParameters.Add(new SqlParameter("ParentActionSequenceNumber", p_activityLinkIdentifier.ParentActionSequenceNumber));
                myParameters.Add(new SqlParameter("ParentNestingSequenceNumber", p_activityLinkIdentifier.ParentNestingSequenceNumber));
                myParameters.Add(new SqlParameter("BranchLevel", p_activityLinkIdentifier.BranchLevel));
                myParameters.Add(new SqlParameter("UserId", p_activityLinkIdentifier.UserId));

                var myTableResult = DatabaseHelper.PerformProcedureQuery("DE_Read_ActivityActionList", myParameters, DataSourceEnum.LearnThis);

                if (myTableResult != null && myTableResult.Rows.Count > 0)
                {
                    r_functionalyData = new ActivityFunctionalData() { ActionList = new SortedDictionary<long, ActivityAction>() };
                    foreach (DataRow actionItemRow in myTableResult.Rows)
                    {
                        int? scalarDataActivityActionId = ConversionHelper.ObjToIntegerNullable(actionItemRow["ScalarDataActivityActionId"]);
                        int? tabularDataActivityActionId = ConversionHelper.ObjToIntegerNullable(actionItemRow["TabularDataActivityActionId"]);
                        int? subActivityActivityId = ConversionHelper.ObjToIntegerNullable(actionItemRow["SubActivityActivityId"]);
                        int actionSequenceNumber = ConversionHelper.ObjToInteger(actionItemRow["ActionSequenceNumber"]);

                        ActivityAction myActivityAction = null;
                        if (scalarDataActivityActionId != null)
                        {
                            myActivityAction = GetScalarDataActivityAction(scalarDataActivityActionId);
                        }
                        else if (tabularDataActivityActionId != null)
                        {
                            myActivityAction = GetTabularDataActivityAction(tabularDataActivityActionId);
                        }
                        else
                        {
                            myActivityAction = new ActivityActionItem()
                            {
                                ActionActivity = new ActivityItem()
                                {
                                    ActivityItemContextId = new ActivityItemContextIdentifier()
                                    {
                                        ActivityId = subActivityActivityId,
                                        ActivityPlanId = p_activityLinkIdentifier.ActivityPlanId,
                                        ActivityPlanSequenceNumber = p_activityLinkIdentifier.ActivityPlanSequenceNumber,
                                        BranchLevel = p_activityLinkIdentifier.BranchLevel.HasValue
                                               ? p_activityLinkIdentifier.BranchLevel + 1
                                               : 1,
                                        ParentActionSequenceNumber = actionSequenceNumber,
                                        ParentActivityId = p_activityLinkIdentifier.ActivityId,
                                        UserId = p_activityLinkIdentifier.UserId
                                    }
                                },
                                ActionType = ActivityActionTypeEnum.SubActivity
                            };
                        }

                        if (myActivityAction == null)
                        {
                            myActivityAction = new ActivityAction();
                        }
                        myActivityAction.IsBreakpoint = ConversionHelper.ObjToBool(actionItemRow["IsBreakpoint"]);
                        myActivityAction.IsEnabled = ConversionHelper.ObjToBool(actionItemRow["IsEnabled"]);
                        myActivityAction.SequenceNumber = actionSequenceNumber;

                        r_functionalyData.ActionList.Add(actionSequenceNumber, myActivityAction);
                    }
                }
            }
            return r_functionalyData;
        }



        private ActivityScalarDataAction GetScalarDataActivityAction(int? p_scalarDataActivityActionId)
        {
            ActivityScalarDataAction r_action = null;
            if (p_scalarDataActivityActionId.HasValue)
            {
                List<SqlParameter> myParameters = new List<SqlParameter>();

                myParameters.Add(new SqlParameter("ScalarDataActivityActionId", p_scalarDataActivityActionId));

                var myTableResult = DatabaseHelper.PerformProcedureQuery("DE_Read_ScalarDataActivityAction", myParameters, DataSourceEnum.LearnThis);

                if (myTableResult != null && myTableResult.Rows.Count > 0)
                {
                    r_action = new ActivityScalarDataAction()
                    {
                        ActionDataTag = new DataItemTag()
                        {
                            TagName = ConversionHelper.ObjToString(myTableResult.Rows[0]["ElementTag"]),
                            MyDataItem = new DataItem()
                            {
                                ElementIdentifierDetail = new ElementIdentifierKey() { ElementIdentifier = ConversionHelper.ObjToString(myTableResult.Rows[0]["ElementIdentifier"]) },
                                ControlType = (InputGroupTypeEnum)Enum.Parse(typeof(InputGroupTypeEnum), ConversionHelper.ObjToString(myTableResult.Rows[0]["ControlTypeId"])),
                                ScalarValue = GetScalarValue(ConversionHelper.ObjToIntegerNullable(myTableResult.Rows[0]["ScalarDataId"])),
                            },
                        },
                        VerificationDetail = GetVerification(ConversionHelper.ObjToIntegerNullable(myTableResult.Rows[0]["ScalarDataId"])),
                        NominatedElementRuleUsageRuleAlias = ConversionHelper.ObjToString(myTableResult.Rows[0]["ElementRuleIdentifyRuleAlias"]),
                        ActionType = ActivityActionTypeEnum.ScalarData
                    };
                }
            }
            return r_action;
        }


        private ActivityTabularDataAction GetTabularDataActivityAction(int? p_tabularDataActivityActionId)
        {
            ActivityTabularDataAction r_action = null;
            if (p_tabularDataActivityActionId.HasValue)
            {
                List<SqlParameter> myParameters = new List<SqlParameter>();

                myParameters.Add(new SqlParameter("TabularDataActivityActionId", p_tabularDataActivityActionId));

                var myTableResult = DatabaseHelper.PerformProcedureQuery("DE_Read_TabularDataActivityAction", myParameters, DataSourceEnum.LearnThis);

                if (myTableResult != null && myTableResult.Rows.Count > 0)
                {
                    r_action = new ActivityTabularDataAction()
                    {
                        ActionDataTag = new DataItemTag()
                        {
                            MyDataItem = new DataItem()
                            {
                                ScalarValue = GetScalarValue(ConversionHelper.ObjToIntegerNullable(myTableResult.Rows[0]["ScalarDataId"])),
                            },
                        },
                        TabularActionConfigInfo = new TabularActionConfig()
                        {
                            TableIdentifier = ConversionHelper.ObjToString(myTableResult.Rows[0]["TabularElementIdentifier"]),
                            SelectByColumnName = ConversionHelper.ObjToString(myTableResult.Rows[0]["ColumnIdentifier"]),
                            SelectByColumnNumber = ConversionHelper.ObjToIntegerNullable(myTableResult.Rows[0]["ColumnNumber"]),
                            RowColumnValue = ConversionHelper.ObjToString(myTableResult.Rows[0]["IdentifyingRowColumnValue"]),
                            TargetColumn = ConversionHelper.ObjToString(myTableResult.Rows[0]["TargetColumnName"]),
                        },
                        ActionType = ActivityActionTypeEnum.TabularData
                    };
                }
            }
            return r_action;
        }



        private Verification GetVerification(int? p_verificationId)
        {
            Verification r_verification = null;
            if (p_verificationId.HasValue)
            {
                List<SqlParameter> myParameters = new List<SqlParameter>();

                myParameters.Add(new SqlParameter("VerificationId", p_verificationId));

                var myTableResult = DatabaseHelper.PerformProcedureQuery("DE_Read_Verification", myParameters, DataSourceEnum.LearnThis);

                if (myTableResult != null && myTableResult.Rows.Count > 0)
                {
                    r_verification = new Verification()
                    {
                        Title = ConversionHelper.ObjToString(myTableResult.Rows[0]["Title"]),
                        VerificationTypeDetail = new ConfigPM().GetVerificationType(ConversionHelper.ObjToIntegerNullable(myTableResult.Rows[0]["VerificationTypeId"])),
                        ValueAgainst = GetScalarValue(ConversionHelper.ObjToIntegerNullable(myTableResult.Rows[0]["VerifyAgainstDataId"]))
                    };
                }
            }
            return r_verification;
        }


        public ScalarData GetScalarValue(int? p_scalarValueId)
        {
            ScalarData r_ScalarData = null;
            if (p_scalarValueId.HasValue)
            {
                List<SqlParameter> myParameters = new List<SqlParameter>();

                myParameters.Add(new SqlParameter("ScalarDataId", p_scalarValueId));

                var myTableResult = DatabaseHelper.PerformProcedureQuery("DE_Read_ScalarData", myParameters, DataSourceEnum.LearnThis);

                if (myTableResult != null && myTableResult.Rows.Count > 0)
                {
                    r_ScalarData = new ScalarData()
                    {
                        BooleanValue = ConversionHelper.ObjToBool(myTableResult.Rows[0]["BooleanValue"]),
                        DateValue = ConversionHelper.ObjToDate(myTableResult.Rows[0]["DateValue"]),
                        NumericValue = ConversionHelper.ObjToDouble(myTableResult.Rows[0]["NumericValue"]),
                        TextValue = ConversionHelper.ObjToString(myTableResult.Rows[0]["TextValue"]),
                    };
                }
            }
            return r_ScalarData;
        }

        private TabularData GetTabularValue(int? p_tabularValueId)
        {
            TabularData r_TabularData = null;
            if (p_tabularValueId.HasValue)
            {

            }
            return r_TabularData;
        }


        public List<ActivityItem> GetActivityList(int p_projectId, ActivityItemTypeEnum? p_activityItemType, int? p_activityPlanId)
        {
            List<ActivityItem> r_activityList = null;
            List<SqlParameter> myParameters = new List<SqlParameter>();

            myParameters.Add(new SqlParameter("ProjectId", p_projectId));
            myParameters.Add(new SqlParameter("ActivityTypeId", p_activityItemType));
            myParameters.Add(new SqlParameter("ActivityPlanId", p_activityPlanId));

            var myTableResult = DatabaseHelper.PerformProcedureQuery("DE_Read_Activity_List", myParameters, DataSourceEnum.LearnThis);

            if (myTableResult != null && myTableResult.Rows.Count > 0)
            {
                r_activityList = new List<ActivityItem>();
                foreach (DataRow myRow in myTableResult.Rows)
                {
                    var myActivity = new ActivityItem()
                    {
                        ActivityItemContextId = new ActivityItemContextIdentifier()
                        {
                            ActivityPlanId = p_activityPlanId,
                            ActivityId = ConversionHelper.ObjToIntegerNullable(myRow["ActivityId"]),
                            ParentActivityId = ConversionHelper.ObjToIntegerNullable(myRow["ParentActivityId"]),
                            ParentActivitySwitchId = ConversionHelper.ObjToIntegerNullable(myRow["ParentActivitySwitchId"]),
                            NestingSequenceNumber = ConversionHelper.ObjToIntegerNullable(myRow["NestingSequenceNumber"]),
                            ActivityPlanSequenceNumber = ConversionHelper.ObjToIntegerNullable(myRow["ActivityPlanSequenceNumber"])
                        },
                        EffectiveActivity = new Activity()
                        {
                            Id = ConversionHelper.ObjToInteger(myRow["ActivityId"]),
                            ActivityName = ConversionHelper.ObjToString(myRow["ActivityName"]),
                            EffectiveRule = new ActivityRulePM().GetActivityRule(ConversionHelper.ObjToIntegerNullable(myRow["ActivityRuleId"]), PopulationSchemeEnum.Shallow),
                            //   MyFunctionUsage = new InbuiltFunctionPM().GetFunction(ConversionHelper.ObjToIntegerNullable(myRow["FunctionId"]))
                        }
                    };
                    r_activityList.Add(myActivity);
                }
            }
            return r_activityList;
        }
    }
}
