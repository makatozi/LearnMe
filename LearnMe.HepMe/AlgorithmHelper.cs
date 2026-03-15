using LearnMe.DefineMe;
using LearnMe.DefineMe.AlgorithmBuilder;
using LearnMe.DefineMe.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography.Xml;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace LearnMe.HepMe
{
    public class AlgorithmHelper
    {
        public static void SolveAlgorithm(Algorithm p_algorithm, List<OperandValue> p_operandList, InbuiltFunctionUsage p_functionUsage, List<DataItemTag> p_tagList)
        {

            if (p_algorithm != null)
            {

                bool? conditionResult = ValidateCondition(p_algorithm.MyCondition, p_operandList, p_functionUsage, p_tagList);

                if (conditionResult.HasValue)
                {
                    if (conditionResult.Value)
                    {
                        if (p_algorithm.OperationList_TruePath != null)
                        {
                            foreach (var myOperation in p_algorithm.OperationList_TruePath.Values)
                            {
                                EvaluateOperation(myOperation, p_operandList, p_functionUsage, p_tagList);
                            }

                        }
                    }
                    else
                    {
                        if (p_algorithm.OperationList_FalsePath != null)
                        {
                            foreach (var myOperation in p_algorithm.OperationList_FalsePath.Values)
                            {
                                EvaluateOperation(myOperation, p_operandList, p_functionUsage, p_tagList);
                            }

                        }
                    }
                }
                if (p_algorithm.OperationList_UnconditionalPath != null)
                {
                    foreach (var myOperation in p_algorithm.OperationList_UnconditionalPath.Values)
                    {
                        EvaluateOperation(myOperation, p_operandList, p_functionUsage, p_tagList);
                    }

                }
            }
        }


        public static bool? ValidateCondition(Condition p_condition, List<OperandValue> p_operandList, InbuiltFunctionUsage p_functionUsage, List<DataItemTag> p_tagList)
        {
            bool? r_retVal = null;

            if (p_condition != null)
            {
                DataItem leftOperand = EvaluateOperand(p_condition.LeftOperand, p_operandList, p_functionUsage, p_tagList);

                DataItem rightOperand = EvaluateOperand(p_condition.RightOperand, p_operandList, p_functionUsage, p_tagList);

                ScalarData leftValue = leftOperand?.ScalarValue;
                ScalarData rightValue = rightOperand?.ScalarValue;

                switch (p_condition.Operator)
                {
                    case LogicalOperatorEnum.And:
                        {
                            if (leftValue?.BooleanValue != null && leftValue.BooleanValue.Value
                                && rightValue?.BooleanValue != null && rightValue.BooleanValue.Value)
                            {
                                r_retVal = true;
                            }
                            else
                            {
                                r_retVal = false;
                            }
                        }
                        break;
                    case LogicalOperatorEnum.EqualTo:
                        {

                            if (leftValue != null && rightValue != null && leftValue == rightValue)
                            {
                                r_retVal = true;
                            }
                            else
                            {
                                r_retVal = false;
                            }
                        }
                        break;
                    case LogicalOperatorEnum.Or:
                        {
                            if (leftValue?.BooleanValue != null && leftValue.BooleanValue.Value
                                   || rightValue?.BooleanValue != null && rightValue.BooleanValue.Value)
                            {
                                r_retVal = true;
                            }
                            else
                            {
                                r_retVal = false;
                            }
                        }
                        break;
                    case LogicalOperatorEnum.Contains:
                        {
                            string leftOperandValue = leftOperand?.ScalarValue?.TextValue ?? leftOperand.DynamicDataValue;
                            string rightOperandValue = rightOperand?.ScalarValue?.TextValue ?? rightOperand.DynamicDataValue;

                            if (!string.IsNullOrEmpty(leftOperandValue) && !string.IsNullOrEmpty(rightOperandValue) && leftOperandValue.Contains(rightOperandValue))
                            {
                                r_retVal = true;
                            }
                            else
                            {
                                r_retVal = false;
                            }
                        }
                        break;
                    case LogicalOperatorEnum.Exists:
                        {
                            if (p_condition.LeftOperand.OperandType == OperandTypeEnum.GlobalDataItem)
                            {
                                leftOperand.DynamicDataValue = p_tagList.FirstOrDefault(x => x.TagName == p_condition.LeftOperand.MyDataTag.TagName);
                                if (leftOperand.DynamicDataValue != null)
                                {
                                    r_retVal = true;
                                }
                                else
                                {
                                    r_retVal = false;
                                }
                            }
                        }
                        break;
                }
            }
            return r_retVal;
        }


        private static DataItem EvaluateOperand(Operand p_operand, List<OperandValue> p_operandList, InbuiltFunctionUsage p_functionUsage, List<DataItemTag> p_tagList)
        {
            DataItem r_dataItem = null;
            if (p_operand != null)
            {
                r_dataItem = new DataItem();
                switch (p_operand.OperandType)
                {
                    case OperandTypeEnum.Condition:
                        {
                            r_dataItem.ScalarValue = new ScalarData()
                            {
                                BooleanValue = ValidateCondition(p_operand.MyCondition, p_operandList, p_functionUsage, p_tagList)
                            };
                            r_dataItem.DataType = DataTypeEnum.Boolean;

                        }
                        break;

                    case OperandTypeEnum.Function:
                        {
                            r_dataItem = EvaluateFunction(new InbuiltFunctionUsage()
                            {
                                MyFunction = p_operand.MyFunctionUsage.MyFunction,
                                ParameterMapping = p_operand.MyFunctionUsage.ParameterMapping,
                                ParentUsageDetail = p_functionUsage
                            }, p_operandList, p_tagList);
                        }
                        break;
                    case OperandTypeEnum.Operation:
                        {
                            r_dataItem = EvaluateOperation(p_operand.MyOperation, p_operandList, p_functionUsage, p_tagList);
                        }
                        break;
                    case OperandTypeEnum.Literal:
                        {
                            r_dataItem = p_operand.MyDataTag.MyDataItem;
                        }
                        break;
                    case OperandTypeEnum.GlobalDataItem:
                        {
                            r_dataItem = p_tagList.FirstOrDefault(x => x.TagName == p_operand.MyDataTag.TagName)?.MyDataItem;
                        }
                        break;

                }
            }
            return r_dataItem;
        }


        private static DataItem EvaluateOperation(Operation p_operation, List<OperandValue> p_operandList, InbuiltFunctionUsage p_functionUsage,
            List<DataItemTag> p_tagList, OperandTypeEnum p_parentOperand = OperandTypeEnum.Undefined)
        {
            DataItem r_result = null;
            if (p_operation != null)
            {
                if (p_operation.MyAlgorithm != null)
                {
                    SolveAlgorithm(p_operation.MyAlgorithm, p_operandList, p_functionUsage, p_tagList);
                }
                else
                {
                    if (p_parentOperand == OperandTypeEnum.Undefined && p_operation.LeftOperand.OperandType == OperandTypeEnum.Literal
                        && p_operation.Operator == OperationOperatorEnum.Equals)
                    {
                        p_operandList.Add(new OperandValue()
                        {
                            OperandData = EvaluateOperand(p_operation.RightOperand, p_operandList, p_functionUsage, p_tagList),
                            OperandName = p_operation.LeftOperand.MyDataTag.MyDataItem.ScalarValue.TextValue.Replace("[", string.Empty).Replace("]", string.Empty)
                        });
                    }
                    else
                    {
                        double computedValue = 0;
                        double leftValue = 0;
                        DataItem leftDataItem = p_operation.LeftOperand.OperandType == OperandTypeEnum.Function
                            ? EvaluateFunction(new InbuiltFunctionUsage()
                            {
                                MyFunction = p_operation.LeftOperand.MyFunctionUsage.MyFunction,
                                ParameterMapping = p_operation.LeftOperand.MyFunctionUsage.ParameterMapping,
                                ParentUsageDetail = p_functionUsage
                            }, p_operandList, p_tagList)
                            : p_operation.LeftOperand.OperandType == OperandTypeEnum.Operation
                            ? EvaluateOperation(p_operation.LeftOperand.MyOperation, p_operandList, p_functionUsage, p_tagList)
                            : p_operation.LeftOperand.OperandType == OperandTypeEnum.Literal
                            ? p_operation.LeftOperand.MyDataTag.MyDataItem : null;
                        if (leftDataItem != null)
                        {
                            leftValue = leftDataItem.DataType == DataTypeEnum.Text ? ConversionHelper.ObjToDouble(leftDataItem.ScalarValue.TextValue)
                                : leftDataItem.DataType == DataTypeEnum.Number ? leftDataItem.ScalarValue.NumericValue.Value : 0;
                        }
                        double rightValue = 0;
                        DataItem rightDataItem = p_operation.RightOperand.OperandType == OperandTypeEnum.Function
                            ? EvaluateFunction(new InbuiltFunctionUsage()
                            {
                                MyFunction = p_operation.RightOperand.MyFunctionUsage.MyFunction,
                                ParameterMapping = p_operation.RightOperand.MyFunctionUsage.ParameterMapping,
                                ParentUsageDetail = p_functionUsage
                            }, p_operandList, p_tagList)
                            : p_operation.RightOperand.OperandType == OperandTypeEnum.Operation
                            ? EvaluateOperation(p_operation.RightOperand.MyOperation, p_operandList, p_functionUsage, p_tagList)
                            : p_operation.RightOperand.OperandType == OperandTypeEnum.Literal
                            ? p_operation.RightOperand.MyDataTag.MyDataItem : null;
                        if (rightDataItem != null)
                        {
                            rightValue = rightDataItem.DataType == DataTypeEnum.Text ? ConversionHelper.ObjToDouble(rightDataItem.ScalarValue.TextValue)
                                : rightDataItem.DataType == DataTypeEnum.Number ? rightDataItem.ScalarValue.NumericValue.Value : 0;
                        }

                        switch (p_operation.Operator)
                        {
                            case OperationOperatorEnum.Addition:
                                {
                                    computedValue = leftValue + rightValue;
                                }
                                break;
                            case OperationOperatorEnum.Division:
                                {
                                    computedValue = leftValue / rightValue;
                                }
                                break;
                            case OperationOperatorEnum.Indicie:
                                {
                                    computedValue = Math.Pow(leftValue, rightValue);
                                }
                                break;
                            case OperationOperatorEnum.Multiplication:
                                {
                                    computedValue = leftValue * rightValue;
                                }
                                break;
                            case OperationOperatorEnum.Subtraction:
                                {
                                    computedValue = leftValue - rightValue;
                                }
                                break;
                        }

                        r_result = new DataItem()
                        {
                            DataType = DataTypeEnum.Number,
                            ScalarValue = new ScalarData()
                            {
                                NumericValue = computedValue
                            }
                        };
                    }
                }
            }

            return r_result;
        }

        private static DataItem EvaluateFunction(InbuiltFunctionUsage p_functionUsage, List<OperandValue> p_operandList, List<DataItemTag> p_tagList)
        {
            DataItem r_result = null;

            if (p_functionUsage?.MyFunction != null)
            {
                if (p_functionUsage.MyFunction.MyAlgorithm == null)
                {
                    r_result = InbuiltFunctionHelper.SolveSystemFunction(p_functionUsage, p_operandList, p_tagList);
                }
                else
                {
                    SolveAlgorithm(p_functionUsage.MyFunction.MyAlgorithm, p_operandList, p_functionUsage, p_tagList);
                    r_result = GetReferencedItem(p_functionUsage.MyFunction.ReturnValueReference, p_operandList, p_functionUsage, p_tagList);
                }
            }

            return r_result;
        }

        public static DataItem GetReferencedItem(string p_targetTag, List<OperandValue> p_operandList, InbuiltFunctionUsage p_functionUsage, List<DataItemTag> p_tagList)
        {
            DataItem r_targetItem = null;

            if (p_targetTag.StartsWith("datatag["))
            {
                string tagName = p_targetTag.Substring(8, p_targetTag.LastIndexOf("]") - 8);

                var mydataTag = p_tagList.FirstOrDefault(x => x.TagName.ToLower() == tagName);
                if (mydataTag != null)
                {
                    r_targetItem = mydataTag.MyDataItem;
                }

            }
            else if (p_targetTag.StartsWith("param["))
            {
                string paramName = p_targetTag.Substring(6, p_targetTag.LastIndexOf("]") - 6);

                r_targetItem = FindMappedParameterDataItem(paramName, p_functionUsage, p_tagList);
            }
            else if (p_targetTag.StartsWith("operand["))
            {
                string operandName = p_targetTag.Substring(8, p_targetTag.LastIndexOf("]") - 8);

                var myOperandValue = p_operandList.FirstOrDefault(x => x.OperandName.ToLower() == operandName);
                if (myOperandValue != null)
                {
                    r_targetItem = myOperandValue.OperandData;
                }
            }
            return r_targetItem;
        }

        private static DataItem FindMappedParameterDataItem(string p_paramName, InbuiltFunctionUsage p_functionUsage, List<DataItemTag> p_tagList)
        {

            if (p_functionUsage?.ParameterMapping != null && p_functionUsage.ParameterMapping.ContainsKey(p_paramName))
            {
                var myMappedItem = p_tagList.FirstOrDefault(x => x.TagName == p_functionUsage.ParameterMapping[p_paramName]);
                if (myMappedItem != null)
                {
                    return myMappedItem.MyDataItem;
                }
            }
            if (p_functionUsage?.ParentUsageDetail != null)
            {
                return FindMappedParameterDataItem(p_paramName, p_functionUsage.ParentUsageDetail, p_tagList);
            }
            return null;
        }

        public static DivendStakeSetup IsDividendsProfitable(DivendStakeSetup oddsSetup)
        {

            // divide all dividends into 1
            // sum the quotients
            // if the sum of the quotients is less than 1, then  dividends are profitable

            if (oddsSetup == null) return null;

            DivendStakeSetup r_setup = new DivendStakeSetup() { DividendStakeList = new List<DividendStake>() };

            List<DividendStake> profitableSetup = GetProfitableSetup(oddsSetup.DividendStakeList);

            int totalIterations = 0;
            while (profitableSetup?.Count > 0)
            {
                r_setup.DividendStakeList.AddRange(profitableSetup);
                profitableSetup = GetProfitableSetup(oddsSetup.DividendStakeList.Where(x => !profitableSetup.Any(y => y.DividendID == x.DividendID)));
                ++totalIterations;

            }
            if (totalIterations == 1)
            {
                r_setup.ProfitabilityType = ProfitabilityTypeEnum.Full;
            }
            else
            {
                r_setup.ProfitabilityType = ProfitabilityTypeEnum.Partial;
            }


            return r_setup;

        }

        private static List<DividendStake> GetProfitableSetup(IEnumerable<DividendStake> p_oddsList)
        {
            List<DividendStake> r_result = null;

            if (p_oddsList?.Count() > 0)
            {
                var oddsList = p_oddsList.OrderBy(x => x.DividendAmount).ToList();
                if (oddsList.Count == 1)
                {
                    if (IsDividendsRangeProfitable(oddsList))
                    {
                        r_result = new List<DividendStake>() { oddsList[0] };
                    }
                }
                else if (oddsList.Count == 2)
                {
                    if (IsDividendsRangeProfitable(oddsList))
                    {
                        r_result = new List<DividendStake>() { oddsList[0], oddsList[1] };
                    }
                }
                else
                {
                    bool isCompletedProcessing = false;

                    int index = 0;

                    const double VariationFactor = 0.4d;

                    r_result = new List<DividendStake>();

                    while (!isCompletedProcessing)
                    {
                        double effectiveVariation = oddsList[index].DividendAmount * VariationFactor;
                        double effectiveDividwendVariation_Min = oddsList[index].DividendAmount - effectiveVariation;
                        double effectiveDividwendVariation_Max = oddsList[index].DividendAmount + effectiveVariation;

                        List<DividendStake> variationDevidendList = new List<DividendStake>() { oddsList[index++] };
                        bool isVariationValid = true;
                        while (isVariationValid)
                        {
                            if (index >= oddsList.Count)
                            {
                                isCompletedProcessing = true;
                                break;
                            }
                            if (oddsList[index].DividendAmount >= effectiveDividwendVariation_Min && oddsList[index].DividendAmount <= effectiveDividwendVariation_Max)
                            {
                                variationDevidendList.Add(oddsList[index++]);

                            }
                            else
                            {
                                isVariationValid = false;
                            }
                        }
                        if (variationDevidendList.Count == 1)
                        {
                            if (oddsList[0].DividendAmount > 0 && index <= 1)
                            {
                                r_result.Add(oddsList[0]);
                            }
                        }
                        else if (IsDividendsRangeProfitable(variationDevidendList))
                        {
                            r_result.AddRange(variationDevidendList);
                        }
                    }
                }

            }

            return r_result;
        }


        private static bool IsDividendsRangeProfitable(List<DividendStake> variationDevidendList)
        {
            if (variationDevidendList?.Count > 0)
            {
                double totalQuotient = 0;
                foreach (var variationDividend in variationDevidendList)
                {
                    variationDividend.SuggestedStake = 1d / variationDividend.DividendAmount;
                    totalQuotient += variationDividend.SuggestedStake.Value;
                }
                if (totalQuotient > 0d && totalQuotient < 1d)
                {
                    return true;
                }
            }
            return false;
        }
    }
}
