using LearnMe.DefineMe;
using LearnMe.HepMe;
using LearnMe.HepMe.Enumerations;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LearnMe.PersistMe
{
    public class ActivityRulePM
    {
        public int? CreateRule(int? p_projectId, ActivityRule p_activityRule)
        {
            int? r_RuleId = null;

            if (p_activityRule != null)
            {
                List<SqlParameter> myParameters = new List<SqlParameter>();

                myParameters.Add(new SqlParameter("Title", p_activityRule.Title));
                myParameters.Add(new SqlParameter("VersionId", p_activityRule.EffectiveVersion == null ? null : p_activityRule.EffectiveVersion.VersionId));
                myParameters.Add(new SqlParameter("ProjectId", p_projectId));
                myParameters.Add(new SqlParameter("ScopingRuleId", new ElementRulePM().CreateFindFule(p_activityRule.HowToScope)));
                myParameters.Add(new SqlParameter("IdentifyRuleId", new ElementRulePM().CreateIdentifyRule(p_activityRule.HowToIdentify)));
                myParameters.Add(new SqlParameter("ImplementationRuleId", CreateImplementationRule(p_activityRule.HowToImplement)));

                var identityResult = DatabaseHelper.PerformProcedureQuery("Rule_Create_ActivityRule", myParameters, DataSourceEnum.LearnThis);
                if (identityResult.Rows.Count > 0 && !DBNull.Value.Equals(identityResult.Rows[0][0]))
                {
                    r_RuleId = ConversionHelper.ObjToInteger(identityResult.Rows[0][0]);
                }
            }
            return r_RuleId;
        }

        public void ToggleElementRuleExclusion(int? p_activityRuleId, int p_elementRuleId, bool isExclusion)
        {
            List<SqlParameter> myParameters = new List<SqlParameter>();

            myParameters.Add(new SqlParameter("ActivityRuleId", p_activityRuleId));
            myParameters.Add(new SqlParameter("ElementRuleId", p_elementRuleId));
            myParameters.Add(new SqlParameter("IsExclusion", isExclusion));

            DatabaseHelper.PerformProcedureCommand("XRef_Update_ActivityRuleElementRule", myParameters, DataSourceEnum.LearnThis);
        }


        public void UpdateRule(ActivityRule p_sourceRule)
        {
            if (p_sourceRule != null)
            {
                ClearActivityRuleForeignData(p_sourceRule.RuleId);

                List<SqlParameter> myParameters = new List<SqlParameter>();

                myParameters.Add(new SqlParameter("ActivityRuleId", p_sourceRule.RuleId));
                myParameters.Add(new SqlParameter("Title", p_sourceRule.Title));
                myParameters.Add(new SqlParameter("VersionId", p_sourceRule.EffectiveVersion == null ? null : p_sourceRule.EffectiveVersion.VersionId));
                myParameters.Add(new SqlParameter("ScopingRuleId", new ElementRulePM().CreateFindFule(p_sourceRule.HowToScope)));
                myParameters.Add(new SqlParameter("IdentifyRuleId", new ElementRulePM().CreateIdentifyRule(p_sourceRule.HowToIdentify)));
                myParameters.Add(new SqlParameter("ImplementationRuleId", CreateImplementationRule(p_sourceRule.HowToImplement)));

                var identityResult = DatabaseHelper.PerformProcedureQuery("Rule_Update_ActivityRule", myParameters, DataSourceEnum.LearnThis);
             }

        }


        public void ClearActivityRuleForeignData(int? p_activityRuleId)
        {
            List<SqlParameter> myParameters = new List<SqlParameter>();

            myParameters.Add(new SqlParameter("ActivityRuleId", p_activityRuleId));

            DatabaseHelper.PerformProcedureCommand("Rule_Delete_ActivityRule_ForeignData", myParameters, DataSourceEnum.LearnThis);
        }


        public void DetachElementRule(int? p_activityRuleId, int p_elementRuleId)
        {
            List<SqlParameter> myParameters = new List<SqlParameter>();

            myParameters.Add(new SqlParameter("ActivityRuleId", p_activityRuleId));
            myParameters.Add(new SqlParameter("ElementRuleId", p_elementRuleId));

            DatabaseHelper.PerformProcedureCommand("Rule_Detach_ActivityRuleElementRule", myParameters, DataSourceEnum.LearnThis);
        }

        public void AttachElementRule(int? p_activityRuleId, int? p_elementRuleId)
        {
            List<SqlParameter> myParameters = new List<SqlParameter>();

            myParameters.Add(new SqlParameter("ActivityRuleId", p_activityRuleId));
            myParameters.Add(new SqlParameter("ElementRuleId", p_elementRuleId));

            DatabaseHelper.PerformProcedureCommand("Rule_Attach_ActivityRuleElementRule", myParameters, DataSourceEnum.LearnThis);
        }



        public List<ActivityRule> GetRuleList(int p_projectId, bool p_insertBlank)
        {
            List<ActivityRule> r_activityRuleList = null;

            List<SqlParameter> myParameters = new List<SqlParameter>();

            myParameters.Add(new SqlParameter("ProjectId", p_projectId));

            var myTableResult = DatabaseHelper.PerformProcedureQuery("Rule_Read_ActivityRule_List", myParameters, DataSourceEnum.LearnThis);

            if (myTableResult != null && myTableResult.Rows.Count > 0)
            {
                r_activityRuleList = new List<ActivityRule>();
                if(p_insertBlank)
                {
                    r_activityRuleList.Add(new ActivityRule()
                    {
                        Title = string.Empty,
                    });
                }
                foreach (DataRow myRow in myTableResult.Rows)
                {
                    var myRule = new ActivityRule()
                    {
                        Title = ConversionHelper.ObjToString(myRow["Title"]),
                        RuleId = ConversionHelper.ObjToInteger(myRow["ActivityRuleId"])
                    };
                    r_activityRuleList.Add(myRule);
                }
            }
            return r_activityRuleList;
        }

        private int? CreateImplementationRule(ActivityImplementationRule p_implementationRule)
        {
            int? r_RuleId = null;

            if (p_implementationRule != null)
            {

                List<SqlParameter> myParameters = new List<SqlParameter>();

                myParameters.Add(new SqlParameter("CommencementProcedureId", new ElementRulePM().UpsertElementInteraction(p_implementationRule.HowToCommence)));
                myParameters.Add(new SqlParameter("CompletionProcedureId", new ElementRulePM().UpsertElementInteraction(p_implementationRule.HowToComplete)));
                myParameters.Add(new SqlParameter("CancellationProcedureId", new ElementRulePM().UpsertElementInteraction(p_implementationRule.HowToCancel)));

                var identityResult = DatabaseHelper.PerformProcedureQuery("Rule_Create_ActivityImplementationRule", myParameters, DataSourceEnum.LearnThis);
                if (identityResult.Rows.Count > 0 && !DBNull.Value.Equals(identityResult.Rows[0][0]))
                {
                    r_RuleId = ConversionHelper.ObjToInteger(identityResult.Rows[0][0]);
                    CreateImplementationRuleElementRuleXRefList(r_RuleId, p_implementationRule.ElementRuleList);
                }
            }
            return r_RuleId;
        }

        private void CreateImplementationRuleElementRuleXRefList(int? p_RuleId, SortedDictionary<int, ElementRule> p_elementRuleList)
        {
            if (p_elementRuleList != null)
            {
                foreach (ElementRule myElementRule in p_elementRuleList.Values)
                {
                    List<SqlParameter> myParameters = new List<SqlParameter>();

                    myParameters.Add(new SqlParameter("ActivityImplementationRuleId", p_RuleId));
                    myParameters.Add(new SqlParameter("ElementRuleId", myElementRule.RuleId));

                    DatabaseHelper.PerformProcedureCommand("XRef_Create_ActivityImplementationRuleElementRule", myParameters, DataSourceEnum.LearnThis);

                }
            }
        }


        public ActivityRule GetActivityRule(int? p_ruleId, PopulationSchemeEnum p_populationScheme)
        {
            ActivityRule r_activityRule = null;
            if (p_ruleId.HasValue)
            {
                List<SqlParameter> myParameters = new List<SqlParameter>();

                myParameters.Add(new SqlParameter("ActivityRuleId", p_ruleId));

                var myTableResult = DatabaseHelper.PerformProcedureQuery("Rule_Read_ActivityRule", myParameters, DataSourceEnum.LearnThis);

                if (myTableResult != null && myTableResult.Rows.Count > 0)
                {
                    if (p_populationScheme == PopulationSchemeEnum.Shallow)
                    {
                        r_activityRule = new ActivityRule()
                        {
                            Title = ConversionHelper.ObjToString(myTableResult.Rows[0]["Title"]),
                            RuleId = ConversionHelper.ObjToInteger(myTableResult.Rows[0]["ActivityRuleId"])
                        };
                    }
                    else
                    {
                        r_activityRule = new ActivityRule()
                        {
                            EffectiveVersion = new ElementRulePM().GetVersion(ConversionHelper.ObjToIntegerNullable(myTableResult.Rows[0]["VersionId"])),
                            HowToScope = new ElementRulePM().GetFindElementRule(ConversionHelper.ObjToIntegerNullable(myTableResult.Rows[0]["ScopingRuleId"])),
                            HowToIdentify = new ElementRulePM().GetIdentifyElementRule(ConversionHelper.ObjToIntegerNullable(myTableResult.Rows[0]["IdentifyingRuleId"])),
                            HowToImplement = GetActivityImplementationRule(ConversionHelper.ObjToIntegerNullable(myTableResult.Rows[0]["ImplementationRuleId"])),
                            Title = ConversionHelper.ObjToString(myTableResult.Rows[0]["Title"]),
                            RuleId = ConversionHelper.ObjToInteger(myTableResult.Rows[0]["ActivityRuleId"])
                        };
                    }
                }
            }
            return r_activityRule;
        }



        private ActivityImplementationRule GetActivityImplementationRule(int? p_activityImplementationRuleId)
        {
            ActivityImplementationRule r_activityImplementationRule = null;

            if (p_activityImplementationRuleId.HasValue)
            {
                List<SqlParameter> myParameters = new List<SqlParameter>();

                myParameters.Add(new SqlParameter("ActivityImplementationRuleId", p_activityImplementationRuleId));

                var myTableResult = DatabaseHelper.PerformProcedureQuery("Rule_Read_ActivityImplementationRule", myParameters, DataSourceEnum.LearnThis);

                if (myTableResult != null && myTableResult.Rows.Count > 0)
                {
                    r_activityImplementationRule = new ActivityImplementationRule()
                    {
                        HowToCommence = new ElementRulePM().GetElementInteraction(ConversionHelper.ObjToIntegerNullable(myTableResult.Rows[0]["CommencementProcedureId"])),
                        HowToComplete = new ElementRulePM().GetElementInteraction(ConversionHelper.ObjToIntegerNullable(myTableResult.Rows[0]["CompletionProcedureId"])),
                        HowToCancel = new ElementRulePM().GetElementInteraction(ConversionHelper.ObjToIntegerNullable(myTableResult.Rows[0]["CancellationProcedureId"])),
                        ElementRuleList = GetActivityImplementationRuleElementRuleXRefList(p_activityImplementationRuleId)
                    };
                }
            }
            return r_activityImplementationRule;
        }

        private SortedDictionary<int, ElementRule> GetActivityImplementationRuleElementRuleXRefList(int? p_activityImplementationRuleId)
        {
            SortedDictionary<int, ElementRule> r_elementRuleList = null;

            List<SqlParameter> myParameters = new List<SqlParameter>();

            myParameters.Add(new SqlParameter("ActivityImplementationRuleId", p_activityImplementationRuleId));

            var myTableResult = DatabaseHelper.PerformProcedureQuery("XRef_Read_ActivityImplementationRuleElementRule", myParameters, DataSourceEnum.LearnThis);

            if (myTableResult != null && myTableResult.Rows.Count > 0)
            {
                r_elementRuleList = new SortedDictionary<int, ElementRule>();
                int cnt = 1;
                foreach (DataRow myRow in myTableResult.Rows)
                {
                    var myElementRule = new ElementRulePM().GetElementRule(ConversionHelper.ObjToInteger(myRow["ElementRuleId"]));
                    if (myElementRule != null)
                    {
                        myElementRule.IsExclusion = ConversionHelper.ObjToBool(myRow["IsExclusion"]);
                        r_elementRuleList.Add(cnt++, myElementRule);
                    }
                }
            }
            return r_elementRuleList;
        }
    }
}
