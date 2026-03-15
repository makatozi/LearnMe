using System;
using System.Collections.Generic;
using LearnMe.DefineMe;
using LearnMe.HepMe.Enumerations;
using LearnMe.HepMe;
using LearnMe.PersistMe;

namespace LearnMe.InformMe
{
    public class ElementRuleIM
    {

        public static ElementRule ReadRule(int? p_elementRuleId)
        {
            return new ElementRulePM().GetElementRule(p_elementRuleId);
        }


        public static List<ElementRule> GetActivityRuleElementRuleExclusionList(int p_projectId, int? p_activityRuleId)
        {
            return new ElementRulePM().GetActivityRuleElementRuleExclusionList(p_projectId, p_activityRuleId);
        }


        public static int? SaveRule(int? p_projectId, ElementRule p_sourceRule)
        {
            if (p_sourceRule != null)
            {
                if (p_sourceRule.RuleId.HasValue)
                {
                    new ElementRulePM().UpdateRule(p_sourceRule);

                    return p_sourceRule.RuleId;
                }
                else
                {
                    return new ElementRulePM().CreateRule(p_projectId, p_sourceRule);
                }
            }
            return null;
        }

        public static void UpdateElementFindRule(FindElementRule p_sourceElementFindRule)
        {
            new ElementRulePM().UpdateElementFindRule(p_sourceElementFindRule);
        }

        public static void UpdateElementIdentificationRule(IdentifyElementRule p_sourceElementIdentifyRule)
        {
            new ElementRulePM().UpdateElementIdentificationRule(p_sourceElementIdentifyRule);
        }

        public static IdentifyElementRule UpdateElementRuleIdentificationRule(int? p_elementRuleId, int? p_identifyElementRuleId)
        {
            new ElementRulePM().UpdateElementRuleIdentificationRule(p_elementRuleId, p_identifyElementRuleId);
            return new ElementRulePM().GetIdentifyElementRule(p_identifyElementRuleId);
        }

        public static List<ElementUsageDetail> GetElementRuleUsageRuleList(int? p_elementRuleId)
        {
            return new ElementRulePM().GetElementRuleUsageRuleList(p_elementRuleId);
        }

        public static List<ElementRule> GetRuleList(int p_projectId, bool p_insertBlank = false)
        {
            return new ElementRulePM().GetRuleList(p_projectId, p_insertBlank);
        }

        public static int UpdateElementRuleUsage_InputSpecification(InputSpecification inputDetail)
        {
            int? r_inputSpecificationId = inputDetail.InputSpecificationId;
            if (r_inputSpecificationId == null)
            {
                return new ElementRulePM().CreateInputSpecificationForElementUsageRule(inputDetail);
            }
            else
            {
                new ElementRulePM().UpdateInputSpecification(inputDetail);
                return inputDetail.InputSpecificationId.Value;
            }
        }

        public static void RemoveElementRuleUsage_InputSpecification(int elementUsageRuleid)
        {
                new ElementRulePM().RemoveElementRuleUsage_InputSpecification(elementUsageRuleid);
        }


        public static InputSpecification UpdateElementRule_UsageRule(int elementRuleId, int elementUsageRuleId, int sequenceNumber)
        {
            new ElementRulePM().UpdateElementRule_UsageRule(elementRuleId, elementUsageRuleId, sequenceNumber);

            var elementRuleDetail = new ElementRulePM().GetElementUsageRule(elementUsageRuleId);
            return elementRuleDetail.InputRule?.StandardValueFindAndSetRule?.SetRule?.HowToSetValue?.InputDetail;

        }

        public static dynamic GetElementRule(int? p_elementRuleId)
        {
            return new ElementRulePM().GetElementRule(p_elementRuleId);
        }


        public static dynamic CreateElementRule(string projectId, string elementRuleTitle)
        {
            return new ElementRulePM().CreateElementRule(projectId, elementRuleTitle);
        }

        public static void RenameElementRule(string elementRuleId, string elementRuleTitle)
        {
            new ElementRulePM().RenameElementRule(elementRuleId, elementRuleTitle);
        }

        public static void RenameElementIdentifyRule(string elementIdentifyRuleId, string elementIdentifyRuleTitle)
        {
            new ElementRulePM().RenameElementIdentifyRule(elementIdentifyRuleId, elementIdentifyRuleTitle);
        }

        public static void RenameElementUsageRule(string elementUsageRuleId, string elementUsageRuleTitle)
        {
            new ElementRulePM().RenameElementUsageRule(elementUsageRuleId, elementUsageRuleTitle);
        }

        public static dynamic CreateElementUsageRuleTabularRule(string elelemntUsageRuleId)
        {
            return new ElementRulePM().CreateElementUsageRuleTabularRule(elelemntUsageRuleId);
        }

        public static dynamic CreateRowHeaderProcedureForElementTabularRule(string elementTabularRuleId)
        {
            return new ElementRulePM().CreateRowHeaderProcedureForElementTabularRule(elementTabularRuleId);
        }


        public static dynamic CreateFindInputElementProcedureForElementUsageRule(string elementUsageRuleId)
        {
            return new ElementRulePM().CreateFindInputElementProcedureForElementUsageRule(elementUsageRuleId);
        }


        public static dynamic CreateSetInputElementProcedureForElementUsageRule(string elementUsageRuleId)
        {
            return new ElementRulePM().CreateSetInputElementProcedureForElementUsageRule(elementUsageRuleId);
        }


        

        public static void DeleteRowHeaderProcedureForElementTabularRule(string elementTabularRuleId)
        {
            new ElementRulePM().DeleteRowHeaderProcedureForElementTabularRule(elementTabularRuleId);
        }

        public static void DeleteScopeProcedureForActivityRule(string actifvityRuleId)
        {
            new ElementRulePM().DeleteScopeProcedureForActivityRule(actifvityRuleId);
        }

        public static void DeleteIdentificationProcedureForActivityRule(string actifvityRuleId)
        {
            new ElementRulePM().DeleteIdentificationProcedureForActivityRule(actifvityRuleId);
        }


        public static dynamic CreateDataRowProcedureForElementTabularRule(string elementTabularRuleId)
        {
            return new ElementRulePM().CreateDataRowProcedureForElementTabularRule(elementTabularRuleId);
        }

        public static dynamic CreateDataColumnProcedureForElementTabularRule(string elementTabularRuleId)
        {
            return new ElementRulePM().CreateDataColumnProcedureForElementTabularRule(elementTabularRuleId);
        }



        public static dynamic CreateScopeProcedureForActivityRule(string activityRuleId)
        {
            return new ElementRulePM().CreateScopeProcedureForActivityRule(activityRuleId);
        }

        public static dynamic CreateIdentifyingProcedureForActivityRule(string activityRuleId)
        {
            return new ElementRulePM().CreateIdentifyingProcedureForActivityRule(activityRuleId);
        }


        public static void DeleteDataRowProcedureForElementTabularRule(string elementTabularRuleId)
        {
            new ElementRulePM().DeleteDataRowProcedureForElementTabularRule(elementTabularRuleId);
        }

        public static void DeleteFindElementProcedureForElementUsageRule(string elementUsageRuleId)
        {
            new ElementRulePM().DeleteFindElementProcedureForElementUsageRule(elementUsageRuleId);
        }

        public static void DeleteSetElementProcedureForElementUsageRule(string elementUsageRuleId)
        {
            new ElementRulePM().DeleteSetElementProcedureForElementUsageRule(elementUsageRuleId);
        }


        public static void DeleteDataColumnProcedureForElementTabularRule(string elementTabularRuleId)
        {
            new ElementRulePM().DeleteDataColumnProcedureForElementTabularRule(elementTabularRuleId);
        }

        public static dynamic CreateFindElementProcedureForTabularCellRule(string elementTabularRuleId)
        {
            return new ElementRulePM().CreateFindElementProcedureForTabularCellRule(elementTabularRuleId);
        }


        public static void DeleteFindElementProcedureForTabularCellRule(string elementTabularRuleId)
        {
            new ElementRulePM().DeleteFindElementProcedureForTabularCellRule(elementTabularRuleId);
        }

        public static dynamic CreateTabularCellRule(int? elementTabularRuleId)
        {
            return new ElementRulePM().CreateTabularCellRule(elementTabularRuleId);
        }

        public static void UpdateTabularCellRule(string cellRuleId, string textIdentifier, string positionIdentifier_Start, string positionIdentifier_End, string usageDefintionType, string usageInputType)
        {
            new ElementRulePM().UpdateTabularCellRule(cellRuleId, textIdentifier, positionIdentifier_Start, positionIdentifier_End, usageDefintionType, usageInputType);
        }

        public static UseTabularElementRule ReadElementTabularRule(int? tabularRuleId)
        {
           return new ElementRulePM().GetTabularElementRule(tabularRuleId);
        }

        public static void UpdateGenericLocatorDefinition(int? procedureId, InteractWithElement refinedInteractionDetail)
        {
            refinedInteractionDetail.ProcedureId = procedureId;
            new ElementRulePM().UpsertElementInteraction(refinedInteractionDetail);
        } 
    }
}
