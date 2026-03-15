using System;
using System.Collections.Generic;
using System.Data;

using LearnMe.DefineMe;
using LearnMe.HepMe;
using LearnMe.HepMe.Enumerations;
using System.Data.SqlClient;

namespace LearnMe.PersistMe
{
    public class ElementRulePM
    {
        public int? CreateRule(int? p_projectId, ElementRule p_elementRule)
        {
            int? r_RuleId = null;

            if (p_elementRule != null)
            {

                List<SqlParameter> myParameters = new List<SqlParameter>();

                myParameters.Add(new SqlParameter("RuleName", p_elementRule.RuleName));
                myParameters.Add(new SqlParameter("ProjectId", p_projectId));
                myParameters.Add(new SqlParameter("VersionId", p_elementRule.EffectiveVersion == null ? null : p_elementRule.EffectiveVersion.VersionId));
                myParameters.Add(new SqlParameter("FindRuleId", CreateFindFule(p_elementRule.HowToFindElement)));

                var identityResult = DatabaseHelper.PerformProcedureQuery("Rule_Create_ElementRule", myParameters, DataSourceEnum.LearnThis);
                if (identityResult.Rows.Count > 0 && !DBNull.Value.Equals(identityResult.Rows[0][0]))
                {
                    r_RuleId = ConversionHelper.ObjToInteger(identityResult.Rows[0][0]);

                    if (p_elementRule.HowToIdentifyElementList != null && p_elementRule.HowToIdentifyElementList.Count > 0)
                    {
                        foreach (var myIdentifyRule in p_elementRule.HowToIdentifyElementList)
                        {
                            myParameters = new List<SqlParameter>();

                            myParameters.Add(new SqlParameter("ElementRuleId", r_RuleId));
                            myParameters.Add(new SqlParameter("Alias", myIdentifyRule.Alias));
                            myParameters.Add(new SqlParameter("IdentifyRuleId", CreateIdentifyRule(myIdentifyRule.HowToIdentifyElement)));

                            DatabaseHelper.PerformProcedureCommand("Rule_Create_ElementRuleIdentifyRule", myParameters, DataSourceEnum.LearnThis);
                        }
                    }

                    if (p_elementRule.HowToUseElementList != null && p_elementRule.HowToUseElementList.Count > 0)
                    {
                        foreach (var myUsageRule in p_elementRule.HowToUseElementList)
                        {
                            myParameters = new List<SqlParameter>();

                            myParameters.Add(new SqlParameter("ElementRuleId", r_RuleId));
                            myParameters.Add(new SqlParameter("Alias", myUsageRule.Alias));
                            myParameters.Add(new SqlParameter("UsageRuleId", CreateUsageRule(myUsageRule.HowToUseElement)));

                            DatabaseHelper.PerformProcedureCommand("Rule_Create_ElementRuleUsageRule", myParameters, DataSourceEnum.LearnThis);
                        }
                    }
                }
            }
            return r_RuleId;
        }

        public List<ElementRule> GetRuleList(int p_projectId, bool p_insertBlank)
        {
            List<ElementRule> r_elementRuleList = null;

            List<SqlParameter> myParameters = new List<SqlParameter>();

            myParameters.Add(new SqlParameter("ProjectId", p_projectId));

            var myTableResult = DatabaseHelper.PerformProcedureQuery("Rule_Read_ElementRule_List", myParameters, DataSourceEnum.LearnThis);

            if (myTableResult != null && myTableResult.Rows.Count > 0)
            {
                r_elementRuleList = new List<ElementRule>();
                if (p_insertBlank)
                {
                    r_elementRuleList.Add(new ElementRule()
                    {
                        RuleName = string.Empty,
                    });
                }
                foreach (DataRow myRow in myTableResult.Rows)
                {
                    var myRule = new ElementRule()
                    {
                        RuleName = ConversionHelper.ObjToString(myRow["RuleName"]),
                        RuleId = ConversionHelper.ObjToInteger(myRow["ElementRuleId"])
                    };
                    r_elementRuleList.Add(myRule);
                }
            }
            return r_elementRuleList;
        }

        public List<ElementRule> GetActivityRuleElementRuleExclusionList(int p_projectId, int? p_activityRuleId)
        {
            List<ElementRule> r_elementRuleList = null;

            if (p_activityRuleId != null)
            {
                List<SqlParameter> myParameters = new List<SqlParameter>();

                myParameters.Add(new SqlParameter("ActivityRuleId", p_activityRuleId));
                myParameters.Add(new SqlParameter("ProjectId", p_projectId));

                var myTableResult = DatabaseHelper.PerformProcedureQuery("Rule_Read_ActivityRule_ElementRuleExclusionList", myParameters, DataSourceEnum.LearnThis);

                if (myTableResult != null && myTableResult.Rows.Count > 0)
                {
                    r_elementRuleList = new List<ElementRule>();
                    foreach (DataRow myRow in myTableResult.Rows)
                    {
                        var myElementRule = GetElementRule(ConversionHelper.ObjToInteger(myRow["ElementRuleId"]));
                        if (myElementRule != null)
                        {
                            r_elementRuleList.Add(myElementRule);
                        }
                    }
                }
            }

            return r_elementRuleList;
        }


        public void UpdateRule(ElementRule p_elementRule)
        {
            if (p_elementRule != null && p_elementRule.RuleId.HasValue)
            {
                //  ClearElementRuleForeignData(p_elementRule.RuleId);

                List<SqlParameter> myParameters = new List<SqlParameter>();

                myParameters.Add(new SqlParameter("ElementRuleId", p_elementRule.RuleId));
                myParameters.Add(new SqlParameter("RuleName", p_elementRule.RuleName));
                myParameters.Add(new SqlParameter("VersionId", p_elementRule.EffectiveVersion == null ? null : p_elementRule.EffectiveVersion.VersionId));
                DatabaseHelper.PerformProcedureQuery("Rule_Update_ElementRule", myParameters, DataSourceEnum.LearnThis);

                UpdateElementFindRule(p_elementRule.HowToFindElement);

                if (p_elementRule.HowToIdentifyElementList != null && p_elementRule.HowToIdentifyElementList.Count > 0)
                {
                    foreach (var myIdentifyRule in p_elementRule.HowToIdentifyElementList)
                    {
                        myParameters = new List<SqlParameter>();

                        myParameters.Add(new SqlParameter("ElementRuleId", p_elementRule.RuleId));
                        myParameters.Add(new SqlParameter("Alias", myIdentifyRule.Alias));
                        myParameters.Add(new SqlParameter("IdentifyRuleId", CreateIdentifyRule(myIdentifyRule.HowToIdentifyElement)));

                        DatabaseHelper.PerformProcedureCommand("Rule_Create_ElementRuleIdentifyRule", myParameters, DataSourceEnum.LearnThis);
                    }
                }
                if (p_elementRule.HowToUseElementList != null)
                {
                    foreach (var myUsageRule in p_elementRule.HowToUseElementList)
                    {
                        myParameters = new List<SqlParameter>();

                        myParameters.Add(new SqlParameter("ElementRuleId", p_elementRule.RuleId));
                        myParameters.Add(new SqlParameter("Alias", myUsageRule.Alias));
                        myParameters.Add(new SqlParameter("UsageRuleId", CreateUsageRule(myUsageRule.HowToUseElement)));

                        DatabaseHelper.PerformProcedureCommand("Rule_Create_ElementRuleUsageRule", myParameters, DataSourceEnum.LearnThis);
                    }
                }
            }
        }


        public void UpdateElementFindRule(FindElementRule p_elementFindRule)
        {
            if (p_elementFindRule != null && p_elementFindRule.ElementFindRuleId.HasValue)
            {
                List<SqlParameter> myParameters = new List<SqlParameter>();

                myParameters.Add(new SqlParameter("ElementFindRuleId", p_elementFindRule.ElementFindRuleId));
                myParameters.Add(new SqlParameter("FindProcedureId", UpsertElementInteraction(p_elementFindRule.FindingProcedure)));

                DatabaseHelper.PerformProcedureCommand("Rule_Update_ElementFindRule", myParameters, DataSourceEnum.LearnThis);
            }
        }

        public void UpdateElementIdentificationRule(IdentifyElementRule p_elementIdentifyRule)
        {
            if (p_elementIdentifyRule != null && p_elementIdentifyRule.ElementIdentifyRuleId.HasValue)
            {
                List<SqlParameter> myParameters = new List<SqlParameter>();

                myParameters.Add(new SqlParameter("ElementIdentifyRuleId", p_elementIdentifyRule.ElementIdentifyRuleId));
                myParameters.Add(new SqlParameter("IsUseFindRule", p_elementIdentifyRule.IsUseFindRule));
                myParameters.Add(new SqlParameter("IdentifyingProcedureId", UpsertElementInteraction(p_elementIdentifyRule.IdentifyingProcedure)));
                myParameters.Add(new SqlParameter("ConstantIdentifier", p_elementIdentifyRule.ConstantIdentifier));

                DatabaseHelper.PerformProcedureCommand("Rule_Update_ElementIdentifyRule", myParameters, DataSourceEnum.LearnThis);
            }
        }



        //public void ClearElementRuleForeignData(int? p_elementRuleId)
        //{
        //    List<SqlParameter> myParameters = new List<SqlParameter>();

        //    myParameters.Add(new SqlParameter("ElementRuleId", p_elementRuleId));

        //    DatabaseHelper.PerformProcedureCommand("Rule_Delete_ElementRule_ForeignData", myParameters, DataSourceEnum.LearnThis);
        //}


        public int? CreateFindFule(FindElementRule p_elementFindRule)
        {
            int? r_RuleId = null;

            if (p_elementFindRule != null)
            {
                List<SqlParameter> myParameters = new List<SqlParameter>();

                myParameters.Add(new SqlParameter("FindProcedureId", UpsertElementInteraction(p_elementFindRule.FindingProcedure)));
                myParameters.Add(new SqlParameter("Title", p_elementFindRule.Title));

                var identityResult = DatabaseHelper.PerformProcedureQuery("Rule_Create_ElementFindRule", myParameters, DataSourceEnum.LearnThis);
                if (identityResult.Rows.Count > 0 && !DBNull.Value.Equals(identityResult.Rows[0][0]))
                {
                    r_RuleId = ConversionHelper.ObjToInteger(identityResult.Rows[0][0]);
                }
            }
            return r_RuleId;
        }

        public int? CreateIdentifyRule(IdentifyElementRule p_elementIdentifyRule)
        {
            int? r_RuleId = null;
            if (p_elementIdentifyRule != null)
            {

                List<SqlParameter> myParameters = new List<SqlParameter>();

                myParameters.Add(new SqlParameter("IdentifyingProcedureId", UpsertElementInteraction(p_elementIdentifyRule.IdentifyingProcedure)));
                myParameters.Add(new SqlParameter("Title", p_elementIdentifyRule.Title));
                myParameters.Add(new SqlParameter("ProjectId", p_elementIdentifyRule.ProjectId));
                myParameters.Add(new SqlParameter("IsUseFindRule", p_elementIdentifyRule.IsUseFindRule));
                myParameters.Add(new SqlParameter("ConstantIdentifier", p_elementIdentifyRule.ConstantIdentifier));

                var identityResult = DatabaseHelper.PerformProcedureQuery("Rule_Create_ElementIdentifyRule", myParameters, DataSourceEnum.LearnThis);
                if (identityResult.Rows.Count > 0 && !DBNull.Value.Equals(identityResult.Rows[0][0]))
                {
                    r_RuleId = ConversionHelper.ObjToInteger(identityResult.Rows[0][0]);
                }
            }
            return r_RuleId;
        }


        public int? CreateElementBranch(ElementBranch p_elementLocator, int? p_parentElementId = null)
        {
            int? r_branchId = null;

            if (p_elementLocator != null)
            {
                List<SqlParameter> myParameters = new List<SqlParameter>();

                myParameters.Add(new SqlParameter("ElementName", p_elementLocator.ElementName));
                myParameters.Add(new SqlParameter("ElementTypeId", (short)(p_elementLocator.ElementType)));
                myParameters.Add(new SqlParameter("InnerText", p_elementLocator.InnerText));
                myParameters.Add(new SqlParameter("ParentElementId", p_parentElementId));
                myParameters.Add(new SqlParameter("IsFocalElement", p_elementLocator.IsFocalElement));

                var identityResult = DatabaseHelper.PerformProcedureQuery("DE_Create_Element", myParameters, DataSourceEnum.LearnThis);
                if (identityResult.Rows.Count > 0 && !DBNull.Value.Equals(identityResult.Rows[0][0]))
                {
                    var newBranchId = ConversionHelper.ObjToInteger(identityResult.Rows[0][0]);
                    if (CreateElementAttributes(newBranchId, p_elementLocator.AttributeList))
                    {
                        r_branchId = newBranchId;
                    }
                }
                if (p_elementLocator.ChildElementList != null)
                {
                    foreach (var myChild in p_elementLocator.ChildElementList.Values)
                    {
                        CreateElementBranch(myChild, r_branchId);
                    }
                }
            }
            return r_branchId;
        }


        private bool CreateElementAttributes(int p_branchId, Dictionary<string, ElementAttribute> p_attributeList)
        {
            if (p_attributeList != null)
            {
                foreach (var myAttribute in p_attributeList.Values)
                {
                    CreateAttributeForElement(p_branchId, myAttribute);
                }
            }
            return true;
        }


        private void CreateAttributeForElement(int p_branchId, ElementAttribute p_Attribute)
        {
            if (p_Attribute != null)
            {
                List<SqlParameter> myParameters = new List<SqlParameter>();

                myParameters.Add(new SqlParameter("ElementId", p_branchId));
                myParameters.Add(new SqlParameter("AttributeName", p_Attribute.Name));
                myParameters.Add(new SqlParameter("AttributeValue", p_Attribute.Value));
                myParameters.Add(new SqlParameter("IsTargetAttribute", p_Attribute.IsTargetAttribute));

                DatabaseHelper.PerformProcedureCommand("DE_Create_ElementAttribute", myParameters, DataSourceEnum.LearnThis);
            }
        }

        public int? CreateUsageRule(UseElementRule p_elementUsageRule)
        {
            int? r_RuleId = null;

            if (p_elementUsageRule != null)
            {
                List<SqlParameter> myParameters = new List<SqlParameter>();
                myParameters.Add(new SqlParameter("Title", p_elementUsageRule.Title));
                myParameters.Add(new SqlParameter("ProjectId", p_elementUsageRule.ProjectId));
                myParameters.Add(new SqlParameter("InputRuleId", CreateInputRule(p_elementUsageRule.InputRule)));
                myParameters.Add(new SqlParameter("ReadRuleId", CreateReadRule(p_elementUsageRule.ReadRule)));
                myParameters.Add(new SqlParameter("TabularElementRuleId", CreateTabularRule(p_elementUsageRule.TabularRule)));

                var identityResult = DatabaseHelper.PerformProcedureQuery("Rule_Create_ElementUsageRule", myParameters, DataSourceEnum.LearnThis);
                if (identityResult.Rows.Count > 0 && !DBNull.Value.Equals(identityResult.Rows[0][0]))
                {
                    r_RuleId = ConversionHelper.ObjToInteger(identityResult.Rows[0][0]);
                }
            }
            return r_RuleId;
        }


        private int? CreateTabularRule(UseTabularElementRule p_tabularRule)
        {
            int? r_RuleId = null;
            if (p_tabularRule != null)
            {
                List<SqlParameter> myParameters = new List<SqlParameter>();

                myParameters.Add(new SqlParameter("FindHeaderRowProcedureId", UpsertElementInteraction(p_tabularRule.RowHeaderLocator)));
                myParameters.Add(new SqlParameter("FindDataRowProcedutreId", UpsertElementInteraction(p_tabularRule.DataRowLocator)));

                var identityResult = DatabaseHelper.PerformProcedureQuery("Rule_Create_TabularElementRule", myParameters, DataSourceEnum.LearnThis);
                if (identityResult.Rows.Count > 0 && !DBNull.Value.Equals(identityResult.Rows[0][0]))
                {
                    r_RuleId = ConversionHelper.ObjToInteger(identityResult.Rows[0][0]);

                    if (p_tabularRule.CellRuleList != null && p_tabularRule.CellRuleList.Count > 0)
                    {
                        foreach (var myCellRule in p_tabularRule.CellRuleList)
                        {
                            myParameters = new List<SqlParameter>();

                            myParameters.Add(new SqlParameter("TabularElementRuleId", r_RuleId));
                            myParameters.Add(new SqlParameter("TextIdentifier", myCellRule.TextIdentifier));
                            myParameters.Add(new SqlParameter("UsageRuleId", CreateUsageRule(myCellRule.HowToUseCellItem)));

                            DatabaseHelper.PerformProcedureCommand("Rule_Create_TabularElementRuleCellRule", myParameters, DataSourceEnum.LearnThis);
                        }
                    }
                }
            }
            return r_RuleId;
        }


        private int? CreateInputRule(ElementInputRule p_inputRule)
        {
            int? r_RuleId = null;
            if (p_inputRule != null)
            {
                List<SqlParameter> myParameters = new List<SqlParameter>();

                myParameters.Add(new SqlParameter("ElementGroupTypeId", (short)(p_inputRule.ElementGroupType)));
                myParameters.Add(new SqlParameter("StandardInputRuleId", CreateStandardInputValueFindAndSetRule(p_inputRule.StandardValueFindAndSetRule)));
                myParameters.Add(new SqlParameter("CustomInputRuleId", CreateCustomInputValueFindAndSetRule(p_inputRule.CustomValueFindAndSetRule)));

                var identityResult = DatabaseHelper.PerformProcedureQuery("Rule_Create_ElementInputRule", myParameters, DataSourceEnum.LearnThis);
                if (identityResult.Rows.Count > 0 && !DBNull.Value.Equals(identityResult.Rows[0][0]))
                {
                    r_RuleId = ConversionHelper.ObjToInteger(identityResult.Rows[0][0]);
                }
            }
            return r_RuleId;
        }

        private int? CreateStandardInputValueFindAndSetRule(StandardInputValueFindAndSetRule p_standardValueFindAndSetRule)
        {
            int? r_RuleId = null;

            if (p_standardValueFindAndSetRule != null)
            {
                List<SqlParameter> myParameters = new List<SqlParameter>();

                myParameters.Add(new SqlParameter("InputValueFindRuleId", CreateInputValueFindRule(p_standardValueFindAndSetRule.FindRule)));
                myParameters.Add(new SqlParameter("InputValueSetRuleId", CreateInputValueSetRule(p_standardValueFindAndSetRule.SetRule)));
                myParameters.Add(new SqlParameter("InputValueVerifyRuleId", CreateInputValueVerifyRule(p_standardValueFindAndSetRule.VerifyRule)));

                var identityResult = DatabaseHelper.PerformProcedureQuery("Rule_Create_StandardInputValueFindAndSetRule", myParameters, DataSourceEnum.LearnThis);
                if (identityResult.Rows.Count > 0 && !DBNull.Value.Equals(identityResult.Rows[0][0]))
                {
                    r_RuleId = ConversionHelper.ObjToInteger(identityResult.Rows[0][0]);
                }
            }
            return r_RuleId;
        }


        private int? CreateInputValueFindRule(InputValueFindRule p_findValueRule)
        {
            int? r_RuleId = null;

            if (p_findValueRule != null)
            {
                List<SqlParameter> myParameters = new List<SqlParameter>();

                myParameters.Add(new SqlParameter("FindValueProcedureId", UpsertElementInteraction(p_findValueRule.HowToFindValue)));

                var identityResult = DatabaseHelper.PerformProcedureQuery("Rule_Create_InputValueFindRule", myParameters, DataSourceEnum.LearnThis);
                if (identityResult.Rows.Count > 0 && !DBNull.Value.Equals(identityResult.Rows[0][0]))
                {
                    r_RuleId = ConversionHelper.ObjToInteger(identityResult.Rows[0][0]);
                }
            }
            return r_RuleId;
        }

        private int? CreateInputValueSetRule(InputValueSetRule p_setValueRule)
        {
            int? r_RuleId = null;

            if (p_setValueRule != null)
            {
                List<SqlParameter> myParameters = new List<SqlParameter>();

                myParameters.Add(new SqlParameter("SetValueProcedureId", UpsertElementInteraction(p_setValueRule.HowToSetValue)));

                var identityResult = DatabaseHelper.PerformProcedureQuery("Rule_Create_InputValueSetRule", myParameters, DataSourceEnum.LearnThis);
                if (identityResult.Rows.Count > 0 && !DBNull.Value.Equals(identityResult.Rows[0][0]))
                {
                    r_RuleId = ConversionHelper.ObjToInteger(identityResult.Rows[0][0]);
                }
            }
            return r_RuleId;
        }


        private int? CreateInputValueVerifyRule(InputValueVerifyRule p_verifyValueRule)
        {
            int? r_RuleId = null;

            if (p_verifyValueRule != null)
            {
                List<SqlParameter> myParameters = new List<SqlParameter>();

                myParameters.Add(new SqlParameter("VerifyValueLocatorId", CreateElementBranch(p_verifyValueRule.VerifyValueLocator)));
                myParameters.Add(new SqlParameter("LocatorDirectionId", (short)(p_verifyValueRule.LocatorDirection)));
                myParameters.Add(new SqlParameter("TargetCustomAttribute", p_verifyValueRule.TargetProperty?.AttributeName));

                var identityResult = DatabaseHelper.PerformProcedureQuery("Rule_Create_InputValueVerifyRule", myParameters, DataSourceEnum.LearnThis);
                if (identityResult.Rows.Count > 0 && !DBNull.Value.Equals(identityResult.Rows[0][0]))
                {
                    r_RuleId = ConversionHelper.ObjToInteger(identityResult.Rows[0][0]);
                }
            }
            return r_RuleId;
        }


        public int? UpsertElementInteraction(InteractWithElement p_elementInteraction)
        {
            int? r_InteractionId = null;

            if (p_elementInteraction != null)
            {
                List<SqlParameter> myParameters = new List<SqlParameter>();
                myParameters.Add(new SqlParameter("InteractProcedureId", p_elementInteraction.ProcedureId));
                myParameters.Add(new SqlParameter("LocatorId", CreateElementBranch(p_elementInteraction?.LocateElementDetail?.Locator)));
                myParameters.Add(new SqlParameter("LocatorDirectionId", (short)(p_elementInteraction?.LocateElementDetail.LocatorDirection == null ? ElementPathDirectionEnum.Descendant : p_elementInteraction?.LocateElementDetail?.LocatorDirection)));
                myParameters.Add(new SqlParameter("InputSpecificationId", CreateInputSpecification(p_elementInteraction.InputDetail)));
                myParameters.Add(new SqlParameter("TargetCustomAttribute", p_elementInteraction?.LocateElementDetail?.TargetAttributeDetail?.AttributeName));
                myParameters.Add(new SqlParameter("ChildId", UpsertElementInteraction(p_elementInteraction.NextStep)));

                var identityResult = DatabaseHelper.PerformProcedureQuery("DE_Upsert_ElementInteraction", myParameters, DataSourceEnum.LearnThis);
                if (identityResult.Rows.Count > 0 && !DBNull.Value.Equals(identityResult.Rows[0][0]))
                {
                    r_InteractionId = ConversionHelper.ObjToInteger(identityResult.Rows[0][0]);
                }
            }
            return r_InteractionId;
        }


        private int? CreateInputSpecification(InputSpecification p_inputDetail)
        {
            int? r_InputSpecificationId = null;

            if (p_inputDetail != null)
            {
                List<SqlParameter> myParameters = new List<SqlParameter>();

                myParameters.Add(new SqlParameter("InputTypeId", (short)(p_inputDetail.InputType)));
                myParameters.Add(new SqlParameter("SpecialKeyId", (short)(p_inputDetail.SpecialKey)));
                myParameters.Add(new SqlParameter("InputText", p_inputDetail.InputText));
                myParameters.Add(new SqlParameter("IsUseDataValue", p_inputDetail.IsUseDataValue));
                myParameters.Add(new SqlParameter("IsSelectBeforeInput", p_inputDetail.IsSelectBeforeInput));

                var identityResult = DatabaseHelper.PerformProcedureQuery("DE_Create_InputSpecification", myParameters, DataSourceEnum.LearnThis);
                if (identityResult.Rows.Count > 0 && !DBNull.Value.Equals(identityResult.Rows[0][0]))
                {
                    r_InputSpecificationId = ConversionHelper.ObjToInteger(identityResult.Rows[0][0]);
                }
            }
            return r_InputSpecificationId;
        }


        private int? CreateCustomInputValueFindAndSetRule(CustomInputValueFindAndSetRule p_customValueFindAndSetRule)
        {
            int? r_RuleId = null;

            if (p_customValueFindAndSetRule != null)
            {
                List<SqlParameter> myParameters = new List<SqlParameter>();

                myParameters.Add(new SqlParameter("InvokeSelectorId", UpsertElementInteraction(p_customValueFindAndSetRule.HowToInvokeSelector)));
                myParameters.Add(new SqlParameter("DismissSelectorId", UpsertElementInteraction(p_customValueFindAndSetRule.HowToDismissSelector)));
                myParameters.Add(new SqlParameter("FindAndSetValueRuleId", CreateStandardInputValueFindAndSetRule(p_customValueFindAndSetRule.FindAndSetRule)));

                var identityResult = DatabaseHelper.PerformProcedureQuery("Rule_Create_CustomInputValueFindAndSetRule", myParameters, DataSourceEnum.LearnThis);
                if (identityResult.Rows.Count > 0 && !DBNull.Value.Equals(identityResult.Rows[0][0]))
                {
                    r_RuleId = ConversionHelper.ObjToInteger(identityResult.Rows[0][0]);
                }
            }
            return r_RuleId;
        }


        private int? CreateReadRule(ElementReadRule p_readRule)
        {
            int? r_RuleId = null;

            if (p_readRule != null)
            {
                List<SqlParameter> myParameters = new List<SqlParameter>();

                myParameters.Add(new SqlParameter("ReadProcedureId", UpsertElementInteraction(p_readRule.HowToReadElement)));

                var identityResult = DatabaseHelper.PerformProcedureQuery("Rule_Create_ElementReadRule", myParameters, DataSourceEnum.LearnThis);
                if (identityResult.Rows.Count > 0 && !DBNull.Value.Equals(identityResult.Rows[0][0]))
                {
                    r_RuleId = ConversionHelper.ObjToInteger(identityResult.Rows[0][0]);
                }
            }
            return r_RuleId;
        }

        public ElementRule GetElementRule(int? p_ruleId)
        {
            ElementRule r_elementRule = null;

            List<SqlParameter> myParameters = new List<SqlParameter>();

            myParameters.Add(new SqlParameter("ElementRuleId", p_ruleId));

            var myTableResult = DatabaseHelper.PerformProcedureQuery("Rule_Read_ElementRule", myParameters, DataSourceEnum.LearnThis);

            if (myTableResult != null && myTableResult.Rows.Count > 0)
            {
                r_elementRule = new ElementRule()
                {
                    EffectiveVersion = GetVersion(ConversionHelper.ObjToIntegerNullable(myTableResult.Rows[0]["VersionId"])),
                    HowToFindElement = GetFindElementRule(ConversionHelper.ObjToIntegerNullable(myTableResult.Rows[0]["FindElementRuleId"])),
                    HowToIdentifyElementList = GetElementIdentifyRuleList(ConversionHelper.ObjToIntegerNullable(myTableResult.Rows[0]["ElementRuleId"])),
                    HowToUseElementList = GetElementRuleUsageRuleList(ConversionHelper.ObjToIntegerNullable(myTableResult.Rows[0]["ElementRuleId"])),
                    RuleName = ConversionHelper.ObjToString(myTableResult.Rows[0]["RuleName"]),
                    RuleId = ConversionHelper.ObjToInteger(myTableResult.Rows[0]["ElementRuleId"])
                };
            }
            return r_elementRule;
        }

        public DefineMe.Version GetVersion(int? p_versionId)
        {
            DefineMe.Version r_version = null;

            if (p_versionId.HasValue)
            {
                List<SqlParameter> myParameters = new List<SqlParameter>();

                myParameters.Add(new SqlParameter("VersionId", p_versionId));

                var myTableResult = DatabaseHelper.PerformProcedureQuery("DE_Read_Version", myParameters, DataSourceEnum.LearnThis);

                if (myTableResult != null && myTableResult.Rows.Count > 0)
                {
                    r_version = new DefineMe.Version
                    {
                        VersionId = ConversionHelper.ObjToInteger(myTableResult.Rows[0]["VersionId"]),
                        VersionNumberPart1 = ConversionHelper.ObjToInteger(myTableResult.Rows[0]["VersionNumber1"]),
                        VersionNumberPart2 = ConversionHelper.ObjToInteger(myTableResult.Rows[0]["VersionNumber2"])
                    };
                }
            }
            return r_version;
        }

        public FindElementRule GetFindElementRule(int? p_findRuleId)
        {
            FindElementRule r_Rule = null;

            if (p_findRuleId.HasValue)
            {
                List<SqlParameter> myParameters = new List<SqlParameter>();

                myParameters.Add(new SqlParameter("FindRuleId", p_findRuleId));

                var myTableResult = DatabaseHelper.PerformProcedureQuery("Rule_Read_ElementFindRule", myParameters, DataSourceEnum.LearnThis);

                if (myTableResult != null && myTableResult.Rows.Count > 0)
                {
                    r_Rule = new FindElementRule()
                    {
                        Title = ConversionHelper.ObjToString(myTableResult.Rows[0]["Title"]),
                        FindingProcedure = GetElementInteraction(ConversionHelper.ObjToInteger(myTableResult.Rows[0]["FindProcedureId"])),
                    };
                }
            }
            return r_Rule;
        }

        public ElementBranch GetElement(int? p_elementId)
        {
            ElementBranch r_element = null;

            if (p_elementId.HasValue)
            {
                List<SqlParameter> myParameters = new List<SqlParameter>();

                myParameters.Add(new SqlParameter("ElementId", p_elementId));

                var myTableResult = DatabaseHelper.PerformProcedureQuery("DE_Read_Element", myParameters, DataSourceEnum.LearnThis);

                if (myTableResult != null && myTableResult.Rows.Count > 0)
                {
                    r_element = new ElementBranch()
                    {
                        AttributeList = GetElementAttributeList(p_elementId),
                        BranchId = ConversionHelper.ObjToInteger(myTableResult.Rows[0]["ElementBranchId"]),
                        ElementName = ConversionHelper.ObjToString(myTableResult.Rows[0]["ElementName"]),
                        ElementType = (ElementTypeEnum)Enum.Parse(typeof(ElementTypeEnum), ConversionHelper.ObjToString(myTableResult.Rows[0]["ElementTypeId"])),
                        InnerText = ConversionHelper.ObjToString(myTableResult.Rows[0]["InnerText"]),
                        IsFocalElement = ConversionHelper.ObjToBool(myTableResult.Rows[0]["IsFocalElement"]),
                        ChildElementList = GetElementChildList(p_elementId)
                    };
                }
            }
            return r_element;
        }


        private SortedDictionary<int, ElementBranch> GetElementChildList(int? p_elementId)
        {
            SortedDictionary<int, ElementBranch> r_childList = null;

            if (p_elementId != null)
            {
                List<SqlParameter> myParameters = new List<SqlParameter>();

                myParameters.Add(new SqlParameter("ElementId", p_elementId));

                var myTableResult = DatabaseHelper.PerformProcedureQuery("DE_Read_Element_Children", myParameters, DataSourceEnum.LearnThis);

                if (myTableResult != null && myTableResult.Rows.Count > 0)
                {
                    r_childList = new SortedDictionary<int, ElementBranch>();
                    int cnt = 1;
                    foreach (DataRow myRow in myTableResult.Rows)
                    {
                        var myElement = GetElement(ConversionHelper.ObjToIntegerNullable(myRow["ElementBranchId"]));
                        if (myElement != null)
                        {
                            r_childList.Add(cnt++, myElement);
                        }
                    }
                }
            }

            return r_childList;
        }


        private Dictionary<string, ElementAttribute> GetElementAttributeList(int? p_elementId)
        {
            Dictionary<string, ElementAttribute> r_attributeList = null;

            if (p_elementId.HasValue)
            {
                List<SqlParameter> myParameters = new List<SqlParameter>();

                myParameters.Add(new SqlParameter("ElementId", p_elementId));

                var myTableResult = DatabaseHelper.PerformProcedureQuery("DE_Read_ElementAttributes", myParameters, DataSourceEnum.LearnThis);

                if (myTableResult != null && myTableResult.Rows.Count > 0)
                {
                    r_attributeList = new Dictionary<string, ElementAttribute>();
                    foreach (DataRow myRow in myTableResult.Rows)
                    {
                        ElementAttribute myAttribute = new ElementAttribute()
                        {
                            Name = ConversionHelper.ObjToString(myRow["AttributeName"]),
                            Value = ConversionHelper.ObjToString(myRow["AttributeValue"]),
                            IsTargetAttribute = ConversionHelper.ObjToBool(myRow["IsTargetAttribute"]),
                        };
                        r_attributeList.Add(myAttribute.Name, myAttribute);
                    }
                }
            }

            return r_attributeList;
        }

        public IdentifyElementRule GetIdentifyElementRule(int? p_identifyElementRuleId)
        {
            IdentifyElementRule r_identifyElementRule = null;

            if (p_identifyElementRuleId.HasValue)
            {
                List<SqlParameter> myParameters = new List<SqlParameter>();

                myParameters.Add(new SqlParameter("IdentifyElementRuleId", p_identifyElementRuleId));

                var myTableResult = DatabaseHelper.PerformProcedureQuery("Rule_Read_IdentifyElementRule", myParameters, DataSourceEnum.LearnThis);

                if (myTableResult != null && myTableResult.Rows.Count > 0)
                {
                    r_identifyElementRule = new IdentifyElementRule()
                    {
                        ElementIdentifyRuleId = p_identifyElementRuleId,
                        Title = ConversionHelper.ObjToString(myTableResult.Rows[0]["IsUseFindRule"]),
                        IdentifyingProcedure = GetElementInteraction(ConversionHelper.ObjToIntegerNullable(myTableResult.Rows[0]["IdentifyingProcedureId"])),
                        IsUseFindRule = ConversionHelper.ObjToBool(myTableResult.Rows[0]["IsUseFindRule"]),
                        ProjectId = ConversionHelper.ObjToIntegerNullable(myTableResult.Rows[0]["IsUseFindRule"]),
                        ConstantIdentifier = ConversionHelper.ObjToString(myTableResult.Rows[0]["ConstantIdentifier"]),
                    };
                }
            }
            return r_identifyElementRule;
        }

        public dynamic CreateElementRule(string projectId, string elementRuleTitle)
        {
            List<SqlParameter> myParameters = new List<SqlParameter>();

            myParameters.Add(new SqlParameter("ProjectId", projectId));
            myParameters.Add(new SqlParameter("ElementRuleTitle", elementRuleTitle));

            var myTableResult = DatabaseHelper.PerformProcedureQuery("Capture_Create_ElementRule", myParameters, DataSourceEnum.LearnThis);

            if (myTableResult != null && myTableResult.Rows.Count > 0)
            {
                return ConversionHelper.ObjToString(myTableResult.Rows[0][0]);
            }

            return null;
        }


        public void RenameElementRule(string elementRuleId, string elementRuleTitle)
        {
            List<SqlParameter> myParameters = new List<SqlParameter>();

            myParameters.Add(new SqlParameter("ElementRuleId", elementRuleId));
            myParameters.Add(new SqlParameter("RuleName", elementRuleTitle));

            DatabaseHelper.PerformProcedureCommand("Rule_Rename_ElementRule", myParameters, DataSourceEnum.LearnThis);
        }


        public void RenameElementIdentifyRule(string elementIdenifyRuleId, string elementIdentifyRuleTitle)
        {
            List<SqlParameter> myParameters = new List<SqlParameter>();

            myParameters.Add(new SqlParameter("ElementIdentificationRuleId", elementIdenifyRuleId));
            myParameters.Add(new SqlParameter("RuleName", elementIdentifyRuleTitle));

            DatabaseHelper.PerformProcedureCommand("Rule_Rename_ElementIdentificationRule", myParameters, DataSourceEnum.LearnThis);
        }

        public void RenameElementUsageRule(string elementUsageRuleId, string elementUsageRuleTitle)
        {
            List<SqlParameter> myParameters = new List<SqlParameter>();

            myParameters.Add(new SqlParameter("ElementUsageRuleId", elementUsageRuleId));
            myParameters.Add(new SqlParameter("RuleName", elementUsageRuleTitle));

            DatabaseHelper.PerformProcedureCommand("Rule_Rename_ElementUsageRule", myParameters, DataSourceEnum.LearnThis);
        }


        public dynamic CreateElementUsageRuleTabularRule(string elementUsageRuleId)
        {
            List<SqlParameter> myParameters = new List<SqlParameter>();

            myParameters.Add(new SqlParameter("ElementUsageRuleId", elementUsageRuleId));

            var myTableResult = DatabaseHelper.PerformProcedureQuery("Rule_Create_ElementUsageRuleTabularRule", myParameters, DataSourceEnum.LearnThis);

            if (myTableResult != null && myTableResult.Rows.Count > 0)
            {
                return ConversionHelper.ObjToString(myTableResult.Rows[0][0]);
            }

            return null;
        }

        public dynamic CreateRowHeaderProcedureForElementTabularRule(string elementTabularRuleId)
        {
            List<SqlParameter> myParameters = new List<SqlParameter>();

            myParameters.Add(new SqlParameter("TabularElementRuleId", elementTabularRuleId));

            var myTableResult = DatabaseHelper.PerformProcedureQuery("Rule_Create_RowHeaderProcedureForElementTabularRule", myParameters, DataSourceEnum.LearnThis);

            if (myTableResult != null && myTableResult.Rows.Count > 0)
            {
                return ConversionHelper.ObjToString(myTableResult.Rows[0][0]);
            }

            return null;
        }


        public dynamic CreateFindInputElementProcedureForElementUsageRule(string elemenUsageRuleId)
        {
            List<SqlParameter> myParameters = new List<SqlParameter>();

            myParameters.Add(new SqlParameter("ElementUsageRuleId", elemenUsageRuleId));

            var myTableResult = DatabaseHelper.PerformProcedureQuery("Rule_Create_FindInputElementProcedureForElementUsageRule", myParameters, DataSourceEnum.LearnThis);

            if (myTableResult != null && myTableResult.Rows.Count > 0)
            {
                return ConversionHelper.ObjToString(myTableResult.Rows[0][0]);
            }

            return null;
        }

        public dynamic CreateSetInputElementProcedureForElementUsageRule(string elemenUsageRuleId)
        {
            List<SqlParameter> myParameters = new List<SqlParameter>();

            myParameters.Add(new SqlParameter("ElementUsageRuleId", elemenUsageRuleId));

            var myTableResult = DatabaseHelper.PerformProcedureQuery("Rule_Create_SetInputElementProcedureForElementUsageRule", myParameters, DataSourceEnum.LearnThis);

            if (myTableResult != null && myTableResult.Rows.Count > 0)
            {
                return ConversionHelper.ObjToString(myTableResult.Rows[0][0]);
            }

            return null;
        }



        public void DeleteRowHeaderProcedureForElementTabularRule(string elementTabularRuleId)
        {
            List<SqlParameter> myParameters = new List<SqlParameter>();

            myParameters.Add(new SqlParameter("TabularElementRuleId", elementTabularRuleId));

            DatabaseHelper.PerformProcedureCommand("Rule_Delete_RowHeaderProcedureForElementTabularRule", myParameters, DataSourceEnum.LearnThis);

        }

        public void DeleteScopeProcedureForActivityRule(string activityRuleId)
        {
            List<SqlParameter> myParameters = new List<SqlParameter>();

            myParameters.Add(new SqlParameter("ActivityRuleId", activityRuleId));

            DatabaseHelper.PerformProcedureCommand("Rule_Delete_ScopeProcedureForActivityRule", myParameters, DataSourceEnum.LearnThis);

        }


        public void DeleteIdentificationProcedureForActivityRule(string activityRuleId)
        {
            List<SqlParameter> myParameters = new List<SqlParameter>();

            myParameters.Add(new SqlParameter("ActivityRuleId", activityRuleId));

            DatabaseHelper.PerformProcedureCommand("Rule_Delete_IdentificationProcedureForActivityRule", myParameters, DataSourceEnum.LearnThis);

        }



        public dynamic CreateDataRowProcedureForElementTabularRule(string elementTabularRuleId)
        {
            List<SqlParameter> myParameters = new List<SqlParameter>();

            myParameters.Add(new SqlParameter("TabularElementRuleId", elementTabularRuleId));

            var myTableResult = DatabaseHelper.PerformProcedureQuery("Rule_Create_DataRowProcedureForElementTabularRule", myParameters, DataSourceEnum.LearnThis);

            if (myTableResult != null && myTableResult.Rows.Count > 0)
            {
                return ConversionHelper.ObjToString(myTableResult.Rows[0][0]);
            }

            return null;
        }




        public dynamic CreateDataColumnProcedureForElementTabularRule(string elementTabularRuleId)
        {
            List<SqlParameter> myParameters = new List<SqlParameter>();

            myParameters.Add(new SqlParameter("TabularElementRuleId", elementTabularRuleId));

            var myTableResult = DatabaseHelper.PerformProcedureQuery("Rule_Create_DataColumnProcedureForElementTabularRule", myParameters, DataSourceEnum.LearnThis);

            if (myTableResult != null && myTableResult.Rows.Count > 0)
            {
                return ConversionHelper.ObjToString(myTableResult.Rows[0][0]);
            }

            return null;
        }


        public dynamic CreateScopeProcedureForActivityRule(string activityRuleId)
        {
            List<SqlParameter> myParameters = new List<SqlParameter>();

            myParameters.Add(new SqlParameter("ActivityRuleId", activityRuleId));

            var myTableResult = DatabaseHelper.PerformProcedureQuery("Rule_Create_ScopeProcedureForActivityRule", myParameters, DataSourceEnum.LearnThis);

            if (myTableResult != null && myTableResult.Rows.Count > 0)
            {
                return ConversionHelper.ObjToString(myTableResult.Rows[0][0]);
            }

            return null;
        }

        public dynamic CreateIdentifyingProcedureForActivityRule(string activityRuleId)
        {
            List<SqlParameter> myParameters = new List<SqlParameter>();

            myParameters.Add(new SqlParameter("ActivityRuleId", activityRuleId));

            var myTableResult = DatabaseHelper.PerformProcedureQuery("Rule_Create_IdentifyingProcedureForActivityRule", myParameters, DataSourceEnum.LearnThis);

            if (myTableResult != null && myTableResult.Rows.Count > 0)
            {
                return ConversionHelper.ObjToString(myTableResult.Rows[0][0]);
            }

            return null;
        }


        public void DeleteDataRowProcedureForElementTabularRule(string elementTabularRuleId)
        {
            List<SqlParameter> myParameters = new List<SqlParameter>();

            myParameters.Add(new SqlParameter("TabularElementRuleId", elementTabularRuleId));

            DatabaseHelper.PerformProcedureCommand("Rule_Delete_DataRowProcedureForElementTabularRule", myParameters, DataSourceEnum.LearnThis);
        }


        public void DeleteFindElementProcedureForElementUsageRule(string elementUsageRuleId)
        {
            List<SqlParameter> myParameters = new List<SqlParameter>();

            myParameters.Add(new SqlParameter("ElementUsageRuleId", elementUsageRuleId));

            DatabaseHelper.PerformProcedureCommand("Rule_Delete_FindInputElementProcedureForElementUsageRule", myParameters, DataSourceEnum.LearnThis);
        }

        public void DeleteSetElementProcedureForElementUsageRule(string elementUsageRuleId)
        {
            List<SqlParameter> myParameters = new List<SqlParameter>();

            myParameters.Add(new SqlParameter("ElementUsageRuleId", elementUsageRuleId));

            DatabaseHelper.PerformProcedureCommand("Rule_Delete_SetInputElementProcedureForElementUsageRule", myParameters, DataSourceEnum.LearnThis);
        }



        public void DeleteDataColumnProcedureForElementTabularRule(string elementTabularRuleId)
        {
            List<SqlParameter> myParameters = new List<SqlParameter>();

            myParameters.Add(new SqlParameter("TabularElementRuleId", elementTabularRuleId));

            DatabaseHelper.PerformProcedureCommand("Rule_Delete_DataColumnProcedureForElementTabularRule", myParameters, DataSourceEnum.LearnThis);
        }


        public dynamic CreateFindElementProcedureForTabularCellRule(string tabularCellRuleId)
        {
            List<SqlParameter> myParameters = new List<SqlParameter>();

            myParameters.Add(new SqlParameter("TabularCellRuleId", tabularCellRuleId));

            var myTableResult = DatabaseHelper.PerformProcedureQuery("Rule_Create_FindElementProcedureForTabularCellRule", myParameters, DataSourceEnum.LearnThis);

            if (myTableResult != null && myTableResult.Rows.Count > 0)
            {
                return ConversionHelper.ObjToString(myTableResult.Rows[0][0]);
            }

            return null;
        }



        public void DeleteFindElementProcedureForTabularCellRule(string tabularCellRuleId)
        {
            List<SqlParameter> myParameters = new List<SqlParameter>();

            myParameters.Add(new SqlParameter("TabularCellRuleId", tabularCellRuleId));

            DatabaseHelper.PerformProcedureCommand("Rule_Delete_FindElementProcedureForTabularCellRule", myParameters, DataSourceEnum.LearnThis);
        }


        public dynamic CreateTabularCellRule(int? elementTabularRuleId)
        {
            List<SqlParameter> myParameters = new List<SqlParameter>();

            myParameters.Add(new SqlParameter("TabularElementRuleId", elementTabularRuleId));

            var myTableResult = DatabaseHelper.PerformProcedureQuery("Rule_Create_TabularElementRuleCellRule", myParameters, DataSourceEnum.LearnThis);

            if (myTableResult != null && myTableResult.Rows.Count > 0)
            {
                return GetTabularCellRule(ConversionHelper.ObjToIntegerNullable(myTableResult.Rows[0][0]));
            }

            return null;
        }

        public void UpdateElementRuleIdentificationRule(int? p_elementRuleId, int? p_identifyElementRuleId)
        {
            if (p_elementRuleId.HasValue && p_identifyElementRuleId.HasValue)
            {
                List<SqlParameter> myParameters = new List<SqlParameter>();

                myParameters.Add(new SqlParameter("ElementRuleId", p_elementRuleId));
                myParameters.Add(new SqlParameter("IdentifyElementRuleId", p_identifyElementRuleId));

                DatabaseHelper.PerformProcedureCommand("Rule_Update_ElementRuleIdentifyRule", myParameters, DataSourceEnum.LearnThis);

            }
        }



        public UseElementRule GetElementUsageRule(int? p_elementUsageRuleId)
        {
            UseElementRule r_elementUsageRule = null;

            if (p_elementUsageRuleId.HasValue)
            {
                List<SqlParameter> myParameters = new List<SqlParameter>();

                myParameters.Add(new SqlParameter("ElementUsageRuleId", p_elementUsageRuleId));

                var myTableResult = DatabaseHelper.PerformProcedureQuery("Rule_Read_ElementUsageRule", myParameters, DataSourceEnum.LearnThis);

                if (myTableResult != null && myTableResult.Rows.Count > 0)
                {
                    r_elementUsageRule = new UseElementRule()
                    {
                        ElementUsageRuleId = p_elementUsageRuleId,
                        Title = ConversionHelper.ObjToString(myTableResult.Rows[0]["Title"]),
                        ProjectId = ConversionHelper.ObjToIntegerNullable(myTableResult.Rows[0]["ProjectId"]),
                        InputRule = GetElementInputRule(ConversionHelper.ObjToIntegerNullable(myTableResult.Rows[0]["InputRuleId"])),
                        ReadRule = GetElementReadRule(ConversionHelper.ObjToIntegerNullable(myTableResult.Rows[0]["ReadRuleId"])),
                        TabularRule = GetTabularElementRule(ConversionHelper.ObjToIntegerNullable(myTableResult.Rows[0]["TabularElementRuleId"])),
                    };
                }
            }
            return r_elementUsageRule;
        }


        public UseTabularElementRule GetTabularElementRule(int? p_tabularElementRuleId)
        {
            UseTabularElementRule r_tabularElementInputRule = null;

            if (p_tabularElementRuleId.HasValue)
            {
                List<SqlParameter> myParameters = new List<SqlParameter>();

                myParameters.Add(new SqlParameter("TabularElementRuleId", p_tabularElementRuleId));

                var myTableResult = DatabaseHelper.PerformProcedureQuery("Rule_Read_TabularElementRule", myParameters, DataSourceEnum.LearnThis);

                if (myTableResult != null && myTableResult.Rows.Count > 0)
                {
                    r_tabularElementInputRule = new UseTabularElementRule()
                    {
                        TabularRuleId = p_tabularElementRuleId,
                        RowHeaderLocator = GetElementInteraction(ConversionHelper.ObjToIntegerNullable(myTableResult.Rows[0]["FindHeaderRowProcedureId"])),
                        DataRowLocator = GetElementInteraction(ConversionHelper.ObjToIntegerNullable(myTableResult.Rows[0]["FindDataRowProcedureId"])),
                        DataColumnLocator = GetElementInteraction(ConversionHelper.ObjToIntegerNullable(myTableResult.Rows[0]["IdentifyColumnProcedureId"])),
                        CellRuleList = GetTabularRuleCellRuleList(p_tabularElementRuleId)
                    };
                }
            }
            return r_tabularElementInputRule;
        }


        private List<TableCellRule> GetTabularRuleCellRuleList(int? p_tabularElementRuleId)
        {
            List<TableCellRule> r_cellList = null;

            if (p_tabularElementRuleId.HasValue)
            {
                List<SqlParameter> myParameters = new List<SqlParameter>();

                myParameters.Add(new SqlParameter("TabularElementRuleId", p_tabularElementRuleId));

                var myTableResult = DatabaseHelper.PerformProcedureQuery("Rule_Read_TabularElementCellRules", myParameters, DataSourceEnum.LearnThis);

                if (myTableResult != null && myTableResult.Rows.Count > 0)
                {
                    r_cellList = new List<TableCellRule>();
                    foreach (DataRow myRow in myTableResult.Rows)
                    {
                        TableCellRule tCell = new TableCellRule()
                        {
                            CellRuleId = ConversionHelper.ObjToIntegerNullable(myRow["TabularElementCellRuleId"]),
                            TextIdentifier = ConversionHelper.ObjToString(myRow["TextIdentifier"]),
                            PositionalIdentifier_Start = ConversionHelper.ObjToIntegerNullable(myRow["PositionalIdentifier_Start"]),
                            PositionalIdentifier_End = ConversionHelper.ObjToIntegerNullable(myRow["PositionalIdentifier_End"]),
                            HowToFindCellItem = GetElementInteraction(ConversionHelper.ObjToIntegerNullable(myRow["ElementFindProcedureId"])),
                            HowToUseCellItem = GetElementUsageRule(ConversionHelper.ObjToIntegerNullable(myRow["ElementUsageRuleId"]))
                        };
                        r_cellList.Add(tCell);
                    }
                }
            }

            return r_cellList;
        }

        private TableCellRule GetTabularCellRule(int? p_tabularCellRuleId)
        {
            TableCellRule r_cellRule = null;

            if (p_tabularCellRuleId.HasValue)
            {
                List<SqlParameter> myParameters = new List<SqlParameter>();

                myParameters.Add(new SqlParameter("TabularCellRuleId", p_tabularCellRuleId));

                var myTableResult = DatabaseHelper.PerformProcedureQuery("Rule_Read_TabularCellRule", myParameters, DataSourceEnum.LearnThis);

                if (myTableResult != null && myTableResult.Rows.Count > 0)
                {
                    r_cellRule = new TableCellRule()
                    {
                        CellRuleId = ConversionHelper.ObjToIntegerNullable(myTableResult.Rows[0]["TabularElementCellRuleId"]),
                        TextIdentifier = ConversionHelper.ObjToString(myTableResult.Rows[0]["TextIdentifier"]),
                        PositionalIdentifier_Start = ConversionHelper.ObjToIntegerNullable(myTableResult.Rows[0]["PositionalIdentifier_Start"]),
                        PositionalIdentifier_End = ConversionHelper.ObjToIntegerNullable(myTableResult.Rows[0]["PositionalIdentifier_End"]),
                        HowToFindCellItem = GetElementInteraction(ConversionHelper.ObjToIntegerNullable(myTableResult.Rows[0]["ElementFindProcedureId"])),
                        HowToUseCellItem = GetElementUsageRule(ConversionHelper.ObjToIntegerNullable(myTableResult.Rows[0]["ElementUsageRuleId"]))
                    };
                }
            }

            return r_cellRule;
        }


        public List<ElementUsageDetail> GetElementRuleUsageRuleList(int? p_elementRuleId)
        {
            List<ElementUsageDetail> r_usageList = null;

            if (p_elementRuleId.HasValue)
            {
                List<SqlParameter> myParameters = new List<SqlParameter>();

                myParameters.Add(new SqlParameter("ElementRuleId", p_elementRuleId));

                var myTableResult = DatabaseHelper.PerformProcedureQuery("Rule_Read_ElementUsageRules", myParameters, DataSourceEnum.LearnThis);

                if (myTableResult != null && myTableResult.Rows.Count > 0)
                {
                    r_usageList = new List<ElementUsageDetail>();
                    foreach (DataRow myRow in myTableResult.Rows)
                    {
                        ElementUsageDetail tCell = new ElementUsageDetail()
                        {
                            ElementUsageRuleId = ConversionHelper.ObjToIntegerNullable(myRow["ElementUsageRuleId"]),
                            Alias = ConversionHelper.ObjToString(myRow["Alias"]),
                            HowToUseElement = GetElementUsageRule(ConversionHelper.ObjToIntegerNullable(myRow["ElementUsageRuleId"])),
                            SequenceNumber = ConversionHelper.ObjToInteger(myRow["SequenceNumber"])
                        };
                        r_usageList.Add(tCell);
                    }
                }
            }

            return r_usageList;
        }

        private List<IdentifyElementDetail> GetElementIdentifyRuleList(int? p_elementRuleId)
        {
            List<IdentifyElementDetail> r_identifyList = null;

            if (p_elementRuleId.HasValue)
            {
                List<SqlParameter> myParameters = new List<SqlParameter>();

                myParameters.Add(new SqlParameter("ElementRuleId", p_elementRuleId));

                var myTableResult = DatabaseHelper.PerformProcedureQuery("Rule_Read_ElementIdentifyRules", myParameters, DataSourceEnum.LearnThis);

                if (myTableResult != null && myTableResult.Rows.Count > 0)
                {
                    r_identifyList = new List<IdentifyElementDetail>();
                    foreach (DataRow myRow in myTableResult.Rows)
                    {
                        IdentifyElementDetail tCell = new IdentifyElementDetail()
                        {

                            Alias = ConversionHelper.ObjToString(myRow["Alias"]),
                            HowToIdentifyElement = GetIdentifyElementRule(ConversionHelper.ObjToIntegerNullable(myRow["IdentifyElementRuleId"]))
                        };
                        r_identifyList.Add(tCell);
                    }
                }
            }

            return r_identifyList;
        }


        private ElementInputRule GetElementInputRule(int? p_elementInputRuleId)
        {
            ElementInputRule r_elementInputRule = null;

            if (p_elementInputRuleId.HasValue)
            {
                List<SqlParameter> myParameters = new List<SqlParameter>();

                myParameters.Add(new SqlParameter("ElementInputRuleId", p_elementInputRuleId));

                var myTableResult = DatabaseHelper.PerformProcedureQuery("Rule_Read_ElementInputRule", myParameters, DataSourceEnum.LearnThis);

                if (myTableResult != null && myTableResult.Rows.Count > 0)
                {
                    r_elementInputRule = new ElementInputRule()
                    {
                        ElementGroupType = DBNull.Value.Equals(myTableResult.Rows[0]["ElementGroupTypeId"]) ? InputGroupTypeEnum.Unknown : (InputGroupTypeEnum)Enum.Parse(typeof(InputGroupTypeEnum), ConversionHelper.ObjToString(myTableResult.Rows[0]["ElementGroupTypeId"])),
                        StandardValueFindAndSetRule = GetStandardValueFindAndSetRule(ConversionHelper.ObjToIntegerNullable(myTableResult.Rows[0]["StandardInputValueFindAndSetRuleId"])),
                        CustomValueFindAndSetRule = GetCustomValueFindAndSetRule(ConversionHelper.ObjToIntegerNullable(myTableResult.Rows[0]["CustomInputValueFindAndSetRuleId"])),
                    };
                }
            }
            return r_elementInputRule;
        }

        private StandardInputValueFindAndSetRule GetStandardValueFindAndSetRule(int? p_standardValueFindAndSetRuleId)
        {
            StandardInputValueFindAndSetRule r_standardInputValueFindAndSetRule = null;

            if (p_standardValueFindAndSetRuleId.HasValue)
            {
                List<SqlParameter> myParameters = new List<SqlParameter>();

                myParameters.Add(new SqlParameter("StandardValueFindAndSetRuleId", p_standardValueFindAndSetRuleId));

                var myTableResult = DatabaseHelper.PerformProcedureQuery("Rule_Read_StandardValueFindAndSetRuleId", myParameters, DataSourceEnum.LearnThis);

                if (myTableResult != null && myTableResult.Rows.Count > 0)
                {
                    r_standardInputValueFindAndSetRule = new StandardInputValueFindAndSetRule()
                    {
                        FindRule = GetFindValueRule(ConversionHelper.ObjToIntegerNullable(myTableResult.Rows[0]["InputValueFindRuleId"])),
                        SetRule = GetSetValueRule(ConversionHelper.ObjToIntegerNullable(myTableResult.Rows[0]["InputValueSetRuleId"])),
                        VerifyRule = GetVerifyValueRule(ConversionHelper.ObjToIntegerNullable(myTableResult.Rows[0]["InputValueVerifyRuleId"])),
                    };
                }
            }
            return r_standardInputValueFindAndSetRule;
        }

        private InputValueFindRule GetFindValueRule(int? p_findValueRuleId)
        {
            InputValueFindRule r_inputValueFindRule = null;

            if (p_findValueRuleId.HasValue)
            {
                List<SqlParameter> myParameters = new List<SqlParameter>();

                myParameters.Add(new SqlParameter("InputValueFindRuleId", p_findValueRuleId));

                var myTableResult = DatabaseHelper.PerformProcedureQuery("Rule_Read_InputValueFindRule", myParameters, DataSourceEnum.LearnThis);

                if (myTableResult != null && myTableResult.Rows.Count > 0)
                {
                    r_inputValueFindRule = new InputValueFindRule()
                    {
                        HowToFindValue = GetElementInteraction(ConversionHelper.ObjToIntegerNullable(myTableResult.Rows[0]["FindValueProcedureId"])),

                    };
                }
            }
            return r_inputValueFindRule;
        }


        private InputValueSetRule GetSetValueRule(int? p_setValueRule)
        {
            InputValueSetRule r_inputValueSetRule = null;

            if (p_setValueRule.HasValue)
            {
                List<SqlParameter> myParameters = new List<SqlParameter>();

                myParameters.Add(new SqlParameter("InputValueSetRuleId", p_setValueRule));

                var myTableResult = DatabaseHelper.PerformProcedureQuery("Rule_Read_InputValueSetRule", myParameters, DataSourceEnum.LearnThis);

                if (myTableResult != null && myTableResult.Rows.Count > 0)
                {
                    r_inputValueSetRule = new InputValueSetRule()
                    {
                        HowToSetValue = GetElementInteraction(ConversionHelper.ObjToIntegerNullable(myTableResult.Rows[0]["SetValueProcedureId"]))
                    };
                }
            }
            return r_inputValueSetRule;
        }

        private InputValueVerifyRule GetVerifyValueRule(int? p_verifyValueRule)
        {
            InputValueVerifyRule r_inputValueVerifyRule = null;

            if (p_verifyValueRule.HasValue)
            {
                List<SqlParameter> myParameters = new List<SqlParameter>();

                myParameters.Add(new SqlParameter("InputValueVerifyRuleId", p_verifyValueRule));

                var myTableResult = DatabaseHelper.PerformProcedureQuery("Rule_Read_InputValueVerifyRule", myParameters, DataSourceEnum.LearnThis);

                if (myTableResult != null && myTableResult.Rows.Count > 0)
                {
                    r_inputValueVerifyRule = new InputValueVerifyRule()
                    {
                        VerifyValueLocator = GetElement(ConversionHelper.ObjToIntegerNullable(myTableResult.Rows[0]["VerifyValueLocatorId"])),
                        LocatorDirection = (ElementPathDirectionEnum)Enum.Parse(typeof(ElementPathDirectionEnum), ConversionHelper.ObjToString(myTableResult.Rows[0]["LocatorDirectionId"])),
                    };
                }
            }
            return r_inputValueVerifyRule;
        }


        public InteractWithElement GetElementInteraction(int? p_elementInteractionId)
        {
            InteractWithElement r_interactWithElement = null;

            if (p_elementInteractionId.HasValue)
            {
                List<SqlParameter> myParameters = new List<SqlParameter>();

                myParameters.Add(new SqlParameter("InteractWithElementId", p_elementInteractionId));

                var myTableResult = DatabaseHelper.PerformProcedureQuery("DE_Read_ElementInteraction", myParameters, DataSourceEnum.LearnThis);

                if (myTableResult != null && myTableResult.Rows.Count > 0)
                {
                    r_interactWithElement = new InteractWithElement()
                    {
                        ProcedureId = p_elementInteractionId,
                        InputDetail = GetInputSpecification(ConversionHelper.ObjToIntegerNullable(myTableResult.Rows[0]["InputSpecificationId"])),
                        LocateElementDetail = new LocateElement()
                        {
                            Locator = GetElement(ConversionHelper.ObjToIntegerNullable(myTableResult.Rows[0]["LocatorId"])),
                            LocatorDirection = DBNull.Value.Equals(myTableResult.Rows[0]["LocatorDirectionId"])
                            ? ElementPathDirectionEnum.Descendant
                            : (ElementPathDirectionEnum)Enum.Parse(typeof(ElementPathDirectionEnum), ConversionHelper.ObjToString(myTableResult.Rows[0]["LocatorDirectionId"])),
                            SelectionActivity = new ActivityPM().GetActivity(new ActivityItemContextIdentifier()
                            {
                                ActivityId = ConversionHelper.ObjToIntegerNullable(myTableResult.Rows[0]["LocatingActivityId"])
                            })
                        }
                    };
                    r_interactWithElement.NextStep = GetElementInteraction(ConversionHelper.ObjToIntegerNullable(myTableResult.Rows[0]["ChildId"]));
                }
            }
            return r_interactWithElement;
        }

        private InputSpecification GetInputSpecification(int? p_inputSpecificationId)
        {
            InputSpecification r_inputSpecification = null;

            if (p_inputSpecificationId.HasValue)
            {
                List<SqlParameter> myParameters = new List<SqlParameter>();

                myParameters.Add(new SqlParameter("InputSpecificationId", p_inputSpecificationId));

                var myTableResult = DatabaseHelper.PerformProcedureQuery("DE_Read_InputSpecification", myParameters, DataSourceEnum.LearnThis);

                if (myTableResult != null && myTableResult.Rows.Count > 0)
                {
                    r_inputSpecification = new InputSpecification()
                    {
                        InputSpecificationId = p_inputSpecificationId,
                        InputText = ConversionHelper.ObjToString(myTableResult.Rows[0]["InputText"]),
                        InputType = (InputTypeEnum)Enum.Parse(typeof(InputTypeEnum), ConversionHelper.ObjToString(myTableResult.Rows[0]["InputTypeId"])),
                        SpecialKey = (SpecialKeysEnum)Enum.Parse(typeof(SpecialKeysEnum), ConversionHelper.ObjToString(myTableResult.Rows[0]["SpecialKeyId"])),
                        IsUseDataValue = ConversionHelper.ObjToBool(myTableResult.Rows[0]["IsUseDataValue"]),
                        IsSelectBeforeInput = ConversionHelper.ObjToBool(myTableResult.Rows[0]["IsSelectBeforeInput"]),
                    };
                }
            }
            return r_inputSpecification;
        }

        private CustomInputValueFindAndSetRule GetCustomValueFindAndSetRule(int? p_customValueFindAndSetRuleId)
        {
            CustomInputValueFindAndSetRule r_customInputValueFindAndSetRule = null;

            if (p_customValueFindAndSetRuleId.HasValue)
            {
                List<SqlParameter> myParameters = new List<SqlParameter>();

                myParameters.Add(new SqlParameter("CustomValueFindAndSetRuleId", p_customValueFindAndSetRuleId));

                var myTableResult = DatabaseHelper.PerformProcedureQuery("Rule_Read_CustomValueFindAndSetRule", myParameters, DataSourceEnum.LearnThis);

                if (myTableResult != null && myTableResult.Rows.Count > 0)
                {
                    r_customInputValueFindAndSetRule = new CustomInputValueFindAndSetRule()
                    {
                        FindAndSetRule = GetStandardValueFindAndSetRule(ConversionHelper.ObjToIntegerNullable(myTableResult.Rows[0]["FindAndSetValueRuleId"])),
                        HowToInvokeSelector = GetElementInteraction(ConversionHelper.ObjToIntegerNullable(myTableResult.Rows[0]["InvokeSelectorId"])),
                        HowToDismissSelector = GetElementInteraction(ConversionHelper.ObjToIntegerNullable(myTableResult.Rows[0]["DismissSelectorId"]))
                    };
                }
            }
            return r_customInputValueFindAndSetRule;
        }


        private ElementReadRule GetElementReadRule(int? p_readRuleId)
        {
            ElementReadRule r_elementReadRule = null;

            if (p_readRuleId.HasValue)
            {
                List<SqlParameter> myParameters = new List<SqlParameter>();

                myParameters.Add(new SqlParameter("ElementReadRuleId", p_readRuleId));

                var myTableResult = DatabaseHelper.PerformProcedureQuery("Rule_Read_ElementReadRule", myParameters, DataSourceEnum.LearnThis);

                if (myTableResult != null && myTableResult.Rows.Count > 0)
                {
                    r_elementReadRule = new ElementReadRule()
                    {
                        HowToReadElement = GetElementInteraction(ConversionHelper.ObjToIntegerNullable(myTableResult.Rows[0]["ReadProcedureId"]))
                    };
                }
            }
            return r_elementReadRule;
        }

        public int CreateInputSpecificationForElementUsageRule(InputSpecification p_inputDetail)
        {
            int r_InputSpecificationId = 0;
            if (p_inputDetail != null)
            {
                List<SqlParameter> myParameters = new List<SqlParameter>();

                myParameters.Add(new SqlParameter("ElementUsageRuleId", (p_inputDetail.ElementUsageRuleId)));
                myParameters.Add(new SqlParameter("InputTypeId", (short)(p_inputDetail.InputType)));
                myParameters.Add(new SqlParameter("SpecialKeyId", (short)(p_inputDetail.SpecialKey)));
                myParameters.Add(new SqlParameter("InputText", p_inputDetail.InputText));
                myParameters.Add(new SqlParameter("IsUseDataValue", p_inputDetail.IsUseDataValue));
                myParameters.Add(new SqlParameter("IsSelectBeforeInput", p_inputDetail.IsSelectBeforeInput));

                var identityResult = DatabaseHelper.PerformProcedureQuery("Rule_Create_InputSpecificationForElementUsageRule", myParameters, DataSourceEnum.LearnThis);
                if (identityResult.Rows.Count > 0 && !DBNull.Value.Equals(identityResult.Rows[0][0]))
                {
                    r_InputSpecificationId = ConversionHelper.ObjToInteger(identityResult.Rows[0][0]);
                }
            }
            return r_InputSpecificationId;
        }

        public void UpdateInputSpecification(InputSpecification p_inputDetail)
        {
            if (p_inputDetail != null)
            {
                List<SqlParameter> myParameters = new List<SqlParameter>();

                myParameters.Add(new SqlParameter("InputSpecificationId", (p_inputDetail.InputSpecificationId)));
                myParameters.Add(new SqlParameter("InputTypeId", (short)(p_inputDetail.InputType)));
                myParameters.Add(new SqlParameter("SpecialKeyId", (short)(p_inputDetail.SpecialKey)));
                myParameters.Add(new SqlParameter("InputText", p_inputDetail.InputText));
                myParameters.Add(new SqlParameter("IsUseDataValue", p_inputDetail.IsUseDataValue));
                myParameters.Add(new SqlParameter("IsSelectBeforeInput", p_inputDetail.IsSelectBeforeInput));

                DatabaseHelper.PerformProcedureCommand("DE_Update_InputSpecification", myParameters, DataSourceEnum.LearnThis);

            }
        }


        public void RemoveElementRuleUsage_InputSpecification(int elementUsageRuleId)
        {
                List<SqlParameter> myParameters = new List<SqlParameter>();

                myParameters.Add(new SqlParameter("ElementUsageRuleId", elementUsageRuleId));

                DatabaseHelper.PerformProcedureCommand("Rule_Delete_ElementRuleUsage_InputRule", myParameters, DataSourceEnum.LearnThis);

        }

        

        public void UpdateElementRule_UsageRule(int elementRuleId, int elementUsageRuleId, int sequenceNumber)
        {

            List<SqlParameter> myParameters = new List<SqlParameter>();

            myParameters.Add(new SqlParameter("ElementRuleId", elementRuleId));
            myParameters.Add(new SqlParameter("ElementUsageRuleId", elementUsageRuleId));
            myParameters.Add(new SqlParameter("SequenceNumber", sequenceNumber));

            DatabaseHelper.PerformProcedureCommand("Rule_Update_ElementRuleUsageRule", myParameters, DataSourceEnum.LearnThis);

        }

        public void UpdateTabularCellRule(string cellRuleId, string textIdentifier, string positionIdentifier_Start, string positionIdentifier_End, string usageDefintionType, string usageInputType)
        {
            List<SqlParameter> myParameters = new List<SqlParameter>();

            myParameters.Add(new SqlParameter("CellRuleId", cellRuleId));
            myParameters.Add(new SqlParameter("TextIdentifier", textIdentifier));
            myParameters.Add(new SqlParameter("PositionIdentifier_Start", positionIdentifier_Start));
            myParameters.Add(new SqlParameter("PositionIdentifier_End", positionIdentifier_End));
            myParameters.Add(new SqlParameter("UsageDefintionType", usageDefintionType));
            myParameters.Add(new SqlParameter("UsageInputType", usageInputType));

            DatabaseHelper.PerformProcedureCommand("Rule_Update_TabularCellRule", myParameters, DataSourceEnum.LearnThis);
        }

    }
}
