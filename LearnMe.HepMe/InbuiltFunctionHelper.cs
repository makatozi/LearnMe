using LearnMe.DefineMe;
using LearnMe.DefineMe.AlgorithmBuilder;
using LearnMe.DefineMe.Data;
using LearnMe.HepMe;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;

namespace LearnMe.HepMe
{

    public class InbuiltFunctionHelper
    {
        public static DataItem SolveFunction(InbuiltFunctionUsage p_functionUsage, List<DataItemTag> p_tagList)
        {
            DataItem r_result = null;

            if (p_functionUsage?.MyFunction != null)
            {
                if (p_functionUsage.MyFunction.MyAlgorithm == null)
                {
                    r_result = SolveSystemFunction(p_functionUsage, new List<OperandValue>(), p_tagList);
                }
                else
                {
                    List<OperandValue> myOperandList = new List<OperandValue>();
                    AlgorithmHelper.SolveAlgorithm(p_functionUsage.MyFunction.MyAlgorithm, myOperandList, p_functionUsage, p_tagList);
                    r_result = AlgorithmHelper.GetReferencedItem(p_functionUsage.MyFunction.ReturnValueReference, myOperandList, p_functionUsage, p_tagList);

                }

            }
            return r_result;

        }

        public static DataItem SolveSystemFunction(InbuiltFunctionUsage p_functionUsage, List<OperandValue> p_operandList, List<DataItemTag> p_tagList)
        {
            DataItem r_result = null;

            if (p_functionUsage != null && p_functionUsage.MyFunction != null && p_operandList != null && p_functionUsage.MyFunction.MyAlgorithm == null)
            {
                switch (p_functionUsage.MyFunction.FunctionName)
                {
                    case "GetElementProperty":
                        {
                            r_result = new DataItem()
                            {
                                ScalarValue = GetElementProperty(p_functionUsage, p_operandList, p_tagList)
                            };
                        }
                        break;
                    case "select next event":
                        {
                            r_result = SelectNextEvent(p_functionUsage, p_operandList, p_tagList);

                        }
                        break;
                }
            }
            return r_result;

        }

        private static DataItem SelectNextEvent(InbuiltFunctionUsage p_functionUsage, List<OperandValue> p_operandList, List<DataItemTag> p_tagList)
        {
            DataItem r_result = null;
            //must:
            // be starting < 1 min
            //const byte MINIMUM_START_TIME_MINS = 1;
            //const string PARAM_NAME_EVENT_LINK = "column: select event";
            //const string PARAM_NAME_START_TIME = "column: start time";
            //const string PARAM_NAME_EVENT_TYPE = "column: event description";

            //if (p_functionUsage.ParameterMapping != null && p_functionUsage.ParameterMapping.ContainsKey(PARAM_NAME_START_TIME))
            //{
            //    string mappedItemTag = p_functionUsage.ParameterMapping["Item tag"];

            //    if (!string.IsNullOrEmpty(mappedItemTag))
            //    {
            //        DataItem itemTagData = AlgorithmHelper.GetReferencedItem(mappedItemTag.ToLower(), p_operandList, p_functionUsage, p_tagList);
            //        if (itemTagData != null)
            //        {
            //            if (itemTagData?.TabularValue. != null)
            //    {
            //        DateTime? earliestStartTime = null;
            //        while (r_result == null)
            //        {
            //            for (int rowIndex = 0; rowIndex < myParameter.ParameterValue.TabularValue.Count; ++rowIndex)
            //            {
            //                var myColumnValue = myParameter.ParameterValue.TabularValue.GetRowColumnValue(rowIndex, START_TIME_FIELD_NAME);
            //                if (!string.IsNullOrEmpty(myColumnValue?.ScalarValue?.TextValue))
            //                {
            //                    DateTime? eventStartTime = ConversionHelper.StringToDateTime(myColumnValue.ScalarValue.TextValue);
            //                    if (earliestStartTime == null || eventStartTime < earliestStartTime)
            //                    {
            //                        earliestStartTime = eventStartTime;
            //                    }
            //                    if (DateTime.Now.AddMinutes(MINIMUM_START_TIME_MINS) >= eventStartTime)
            //                    {
            //                        r_result = myParameter.ParameterValue.TabularValue.GetRowColumnValue(rowIndex, EVENT_LINK_FIELD_NAME);
            //                        break;
            //                    }
            //                }
            //            }
            //            if (r_result == null)
            //            {
            //                if (earliestStartTime.HasValue)
            //                {
            //                    int totalSecondsToWait = (earliestStartTime.Value - DateTime.Now).Seconds - 40;
            //                    Thread.Sleep(totalSecondsToWait * 1000);
            //                }
            //                else
            //                {
            //                    break;
            //                }
            //            }
            //        }
            //    }
            //  }

            return r_result;
        }

        private static ScalarData GetElementProperty(InbuiltFunctionUsage p_functionUsage, List<OperandValue> p_operandList, List<DataItemTag> p_tagList)
        {
            ScalarData r_result = null;

            if (p_functionUsage.ParameterMapping != null && p_functionUsage.ParameterMapping.ContainsKey("Item tag"))
            {
                string mappedItemTag = p_functionUsage.ParameterMapping["Item tag"];

                if (!string.IsNullOrEmpty(mappedItemTag))
                {
                    DataItem itemTagData = AlgorithmHelper.GetReferencedItem(mappedItemTag.ToLower(), p_operandList, p_functionUsage, p_tagList);
                    if (itemTagData != null)
                    {
                        if (p_functionUsage.ParameterMapping != null && p_functionUsage.ParameterMapping.ContainsKey("Item tag"))
                        {
                            string mappedPropertyRequested = p_functionUsage.ParameterMapping["property requested"];

                            if (!string.IsNullOrEmpty(mappedPropertyRequested))
                            {
                                // ElementPropertyEnum requestedProperty = (ElementPropertyEnum)Enum.Parse(typeof(ElementPropertyEnum), mappedPropertyRequested);

                                if (itemTagData.ReferencedByActivityActionList != null)
                                {
                                    var propertyResult = itemTagData.ReferencedByActivityActionList.FirstOrDefault(x => x.ActionType == ActivityActionTypeEnum.ScalarData
                                    && ((ActivityScalarDataAction)x).VerificationDetail != null && ((ActivityScalarDataAction)x).VerificationDetail.Title == mappedPropertyRequested);
                                    if (propertyResult != null)
                                    {
                                        r_result = ((ActivityScalarDataAction)propertyResult).VerificationDetail.VerificationResult;
                                    }
                                }
                            }
                        }
                    }

                }
            }
            return r_result;
        }


        public class CheckLogin : InbuiltFunction
        {
            //public override dynamic Go()
            //{
            //    DataItem r_result = null;

            //    try
            //    {
            //        const string FIELD_NAME_LOGIN_BUTTON = "LogIn Button";

            //        if (InputParameters != null)
            //        {
            //            var myParameter = InputParameters.FirstOrDefault(x => x.ParameterValue?.ElementIdentifier != null 
            //                && x.ParameterValue.ElementIdentifier.ElementIdentifier == FIELD_NAME_LOGIN_BUTTON);
            //            if (myParameter != null)
            //            {
            //                r_result = new DataItem { DataType = DataTypeEnum.Boolean, ScalarValue = new ScalarData() { BooleanValue = true } };
            //            }
            //            else
            //            {
            //                throw new Exception(string.Format("Missing parameter for : '{0}'", FIELD_NAME_LOGIN_BUTTON));
            //            }

            //        }
            //        else
            //        {
            //            throw new Exception("Missing input parameters");
            //        }

            //    }
            //    catch(Exception ex)
            //    {
            //        throw ex;
            //    }
            //    return r_result;
            //}
        }


        public class SelectEvent : InbuiltFunction
        {
            //public override dynamic Go()
            //{
            //    DataItem r_result = null;
            //    //must:
            //    // be starting < 1 min
            //    const byte MINIMUM_START_TIME_MINS = 1;
            //    const string EVENT_LIST_TABLE_NAME = "EventTable";
            //    const string EVENT_LINK_FIELD_NAME = "Link";
            //    const string START_TIME_FIELD_NAME = "StartTime";
            //    const string EVENT_TYPE_FIELD_NAME = "EventType";

            //    if (InputParameters != null)
            //    {
            //        var myParameter = InputParameters.FirstOrDefault(x => x.ParameterValue?.ElementIdentifier != null
            //                && x.ParameterValue.ElementIdentifier.ElementIdentifier == EVENT_LIST_TABLE_NAME);
            //        if (myParameter?.ParameterValue?.TabularValue != null)
            //        {
            //            DateTime? earliestStartTime = null;
            //            while (r_result == null)
            //            {                        
            //                for (int rowIndex = 0; rowIndex < myParameter.ParameterValue.TabularValue.Count; ++rowIndex)
            //                {
            //                    var myColumnValue = myParameter.ParameterValue.TabularValue.GetRowColumnValue(rowIndex, START_TIME_FIELD_NAME);
            //                    if (!string.IsNullOrEmpty(myColumnValue?.ScalarValue?.TextValue))
            //                    {
            //                        DateTime? eventStartTime = ConversionHelper.StringToDateTime(myColumnValue.ScalarValue.TextValue);
            //                        if(earliestStartTime == null || eventStartTime < earliestStartTime)
            //                        {
            //                            earliestStartTime = eventStartTime;
            //                        }
            //                        if (DateTime.Now.AddMinutes(MINIMUM_START_TIME_MINS) >= eventStartTime)
            //                        {
            //                            r_result = myParameter.ParameterValue.TabularValue.GetRowColumnValue(rowIndex, EVENT_LINK_FIELD_NAME);
            //                            break;
            //                        }
            //                    }
            //                }
            //                if(r_result == null)
            //                {
            //                    if(earliestStartTime.HasValue)
            //                    {
            //                        int totalSecondsToWait = (earliestStartTime.Value - DateTime.Now).Seconds - 40;
            //                        Thread.Sleep(totalSecondsToWait * 1000);
            //                    }
            //                    else
            //                    {
            //                        break;
            //                    }
            //                }
            //            }
            //        }
            //    }

            //    return r_result;
            //}
        }

        public class IsEventValid : InbuiltFunction
        {
            //public override dynamic Go()
            //{
            //    bool r_result = false;
            //    //must:
            //    // be starting < 30 secs
            //    // have field size 8 to 13
            //    const byte MINIMUM_START_TIME_SECS = 30;
            //    const sbyte MINIMUM_FIELD_SIZE = 8;
            //    const sbyte MAXIMUM_FIELD_SIZE = 13;
            //    const string START_TIME_FIELD_NAME = "StartTime";
            //    const string FIELD_TABLE_NAME = "FieldTable";


            //    if (InputParameters != null)
            //    {
            //        var myParameter = InputParameters.FirstOrDefault(x => x.ParameterValue?.ElementIdentifier != null
            //                && x.ParameterValue.ElementIdentifier.ElementIdentifier == START_TIME_FIELD_NAME);
            //        if (myParameter != null)
            //        {
            //            if (myParameter.ParameterValue.ScalarValue.NumericValue <= MINIMUM_START_TIME_SECS)
            //            {
            //                myParameter = InputParameters.FirstOrDefault(x => x.ParameterValue?.ElementIdentifier != null
            //                && x.ParameterValue.ElementIdentifier.ElementIdentifier == FIELD_TABLE_NAME);
            //                if (myParameter != null)
            //                {
            //                    if (myParameter.ParameterValue.TabularValue.Count >= MINIMUM_FIELD_SIZE && myParameter.ParameterValue.TabularValue.Count <= MAXIMUM_FIELD_SIZE)
            //                    {
            //                        r_result = true;
            //                    }
            //                }
            //            }
            //        }
            //    }

            //    return r_result;
            //}        
        }


        public class FindPreferredItem : InbuiltFunction
        {
            //public override dynamic Go()
            //{
            //    DataItem r_result = null;
            //    // preferred item criteria:
            //    // shortest fixed price and tote price
            //    // price has shortened

            //    const string FIELD_TABLE_NAME = "FieldTable";
            //    const string FIELD_COLUMN_NAME_FIXED_WIN = "Fixed Win";
            //    const string FIELD_COLUMN_NAME_TOTE_WIN = "Tote Win";
            //    const string FIELD_COLUMN_NAME_MARKET_MOVERS = "Market Movers";

            //    if (InputParameters != null)
            //    {
            //        var myParameter = InputParameters.FirstOrDefault(x => x.ParameterValue?.ElementIdentifier != null
            //                && x.ParameterValue.ElementIdentifier.ElementIdentifier == FIELD_TABLE_NAME);
            //        if (myParameter != null)
            //        {
            //            var fixedWinSortedList = myParameter.ParameterValue.TabularValue.Sort(FIELD_COLUMN_NAME_FIXED_WIN);
            //            var toteWinSortedList = myParameter.ParameterValue.TabularValue.Sort(FIELD_COLUMN_NAME_TOTE_WIN);
            //            if (fixedWinSortedList[0].ElementSequenceNumber == toteWinSortedList[0].ElementSequenceNumber)
            //            {
            //                var myColumnValue = myParameter.ParameterValue.TabularValue.GetRowColumnValue(fixedWinSortedList[0].ElementSequenceNumber.Value,
            //                    FIELD_COLUMN_NAME_MARKET_MOVERS);
            //                if (myColumnValue != null && myColumnValue.DataType == DataTypeEnum.Tabular && myColumnValue.TabularValue != null)
            //                {
            //                    var startPrice = myColumnValue.TabularValue.GetRowColumnValue(1, 1).ScalarValue.NumericValue;
            //                    if (startPrice >= fixedWinSortedList[0].ScalarValue.NumericValue)
            //                    {
            //                        r_result = myColumnValue;
            //                    }

            //                }
            //            }
            //        }
            //    }

            //    return r_result;
            //}


        }

    }
}
