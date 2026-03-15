using LearnMe.DefineMe;
using LearnMe.DefineMe.Data;
using System;
using System.Collections.Generic;
using System.Linq;

namespace LearnMe.DefineMe
{
    public class Activity
    {
        public event IsUpdatedHandler IAmUpdated;

        public int? Id { get; set; }

        public string ActivityName { get; set; }

        public ActivityItemTypeEnum ActivityType
        {
            get
            {
                return MyFunctionUsage != null ? MyFunctionUsage.MyFunction.ResultType == FunctionResultTypeEnum.Boolean
                    ? ActivityItemTypeEnum.Activity_Verification : ActivityItemTypeEnum.Activity_ResultBased
                    : ActivityItemTypeEnum.Activity;
            }
        }
        public Version EffectiveVersion { get; set; }

        public ActivityRule EffectiveRule { get; set; }

      public Data.ActivityFunctionalData FunctionalData { get; set; }

        public Data.ActivityOperationalData OperationalData { get; set; }

        public InbuiltFunctionUsage MyFunctionUsage { get; set; }

        public dynamic Result { get; set; }

        public ExecutionModeEnum ExecutionMode { get; set; }


        public void MergeDataList(List<DataItem> dataList)
        {
            dataList = GetUniqueDataItems(dataList);
            if (FunctionalData == null || FunctionalData.ActionList == null || FunctionalData.ActionList.Count == 0)
            {
                FunctionalData = new Data.ActivityFunctionalData();
                FunctionalData.ActionList = new SortedDictionary<long, ActivityAction>();
                int elementNumber = 0;
                foreach (var item in dataList)
                {
                    ++elementNumber;
                    if (item.DataType == DataTypeEnum.Tabular)
                    {
                        FunctionalData.ActionList.Add(elementNumber, new ActivityTabularDataAction()
                        {
                            ActionDataTag = new Data.DataItemTag { MyDataItem = item },
                            SequenceNumber = elementNumber,
                            ActionType = ActivityActionTypeEnum.TabularData,
                            ActionElementRule = item.AssociatedElementRule
                        });
                    }
                    else
                    {
                        FunctionalData.ActionList.Add(elementNumber, new ActivityScalarDataAction()
                        {
                            ActionDataTag = new Data.DataItemTag { MyDataItem = item },
                            SequenceNumber = elementNumber,
                            ActionType = ActivityActionTypeEnum.ScalarData
                        });
                    }
                }
            }
            else
            {
                for (int i = 0; i < dataList.Count; ++i)
                {
                    var myItem = dataList[i];
                    if (myItem.DataType == DataTypeEnum.Tabular)
                    {
                        var matchedItem = FunctionalData.ActionList.Values.FirstOrDefault(d => d is ActivityTabularDataAction && d.ActionType == ActivityActionTypeEnum.ScalarData
                        && ((ActivityTabularDataAction)d).ActionDataTag?.MyDataItem != null
                        && ((ActivityTabularDataAction)d).ActionDataTag.MyDataItem.ElementIdentifierDetail == myItem.ElementIdentifierDetail);
                        if (matchedItem == null || myItem.ElementIdentifierDetail?.AliasList?.Count > 0)
                        {
                            FunctionalData.ActionList.Add(FunctionalData.ActionList.Keys.Max() + 1,
                                 new ActivityTabularDataAction()
                                 {
                                     ActionDataTag = new Data.DataItemTag { MyDataItem = myItem },
                                     SequenceNumber = FunctionalData.ActionList.Keys.Max() + 1,
                                     ActionType = ActivityActionTypeEnum.TabularData,
                                     ActionElementRule = myItem.AssociatedElementRule
                                 });
                        }
                        else
                        {
                            DataItem matchedDataItem = ((ActivityTabularDataAction)matchedItem).ActionDataTag.MyDataItem;
                            matchedDataItem.PotentialValueList = myItem.PotentialValueList;
                            matchedDataItem.AssociatedElementRule = myItem.AssociatedElementRule;
                            matchedDataItem.ControlType = myItem.ControlType;
                            matchedDataItem.DataType = myItem.DataType;

                            if (matchedDataItem.ElementIdentifierDetail.ElementIdentifier == myItem.ElementIdentifierDetail.ElementIdentifier)
                            {
                                matchedDataItem.ElementIdentifierDetail.AliasList = myItem.ElementIdentifierDetail.AliasList;
                            }
                            else
                            {
                                if (matchedDataItem.ElementIdentifierDetail.AliasList == null)
                                {
                                    matchedDataItem.ElementIdentifierDetail.AliasList = new List<string>();
                                }
                                matchedDataItem.ElementIdentifierDetail.AliasList.Add(myItem.ElementIdentifierDetail.ElementIdentifier);
                                matchedDataItem.ElementIdentifierDetail.AliasList.AddRange
                                    (myItem.ElementIdentifierDetail.AliasList.Where(x => x != matchedDataItem.ElementIdentifierDetail.ElementIdentifier).ToList());

                            }
                        }
                    }
                    else
                    {
                        var matchedItem = FunctionalData.ActionList.Values.FirstOrDefault(d => d is ActivityScalarDataAction && d.ActionType == ActivityActionTypeEnum.ScalarData
                        && ((ActivityScalarDataAction)d).ActionDataTag?.MyDataItem != null
                        && ((ActivityScalarDataAction)d).ActionDataTag.MyDataItem.ElementIdentifierDetail == myItem.ElementIdentifierDetail);
                        if (matchedItem == null || myItem.ElementIdentifierDetail?.AliasList?.Count > 0)
                        {
                            FunctionalData.ActionList.Add(FunctionalData.ActionList.Keys.Max() + 1,
                                 new ActivityScalarDataAction()
                                 {
                                     ActionDataTag = new Data.DataItemTag { MyDataItem = myItem },
                                     SequenceNumber = FunctionalData.ActionList.Keys.Max() + 1,
                                     ActionType = ActivityActionTypeEnum.ScalarData
                                 });
                        }
                        else
                        {
                            DataItem matchedDataItem = ((ActivityScalarDataAction)matchedItem).ActionDataTag.MyDataItem;
                            matchedDataItem.PotentialValueList = myItem.PotentialValueList;
                            matchedDataItem.AssociatedElementRule = myItem.AssociatedElementRule;
                            matchedDataItem.ControlType = myItem.ControlType;
                            matchedDataItem.DataType = myItem.DataType;

                            if (matchedDataItem.ElementIdentifierDetail.ElementIdentifier == myItem.ElementIdentifierDetail.ElementIdentifier)
                            {
                                matchedDataItem.ElementIdentifierDetail.AliasList = myItem.ElementIdentifierDetail.AliasList;
                            }
                            else
                            {
                                if (matchedDataItem.ElementIdentifierDetail.AliasList == null)
                                {
                                    matchedDataItem.ElementIdentifierDetail.AliasList = new List<string>();
                                }
                                matchedDataItem.ElementIdentifierDetail.AliasList.Add(myItem.ElementIdentifierDetail.ElementIdentifier);
                                matchedDataItem.ElementIdentifierDetail.AliasList.AddRange
                                    (myItem.ElementIdentifierDetail.AliasList.Where(x => x != matchedDataItem.ElementIdentifierDetail.ElementIdentifier).ToList());

                            }
                        }
                    }
                }
            }
        }


        private List<DataItem> GetUniqueDataItems(List<DataItem> p_dataList)
        {
            List<DataItem> r_dataList = null;
            if (p_dataList != null)
            {
                r_dataList = new List<DataItem>();

                foreach (var myDataItem in p_dataList)
                {
                    if (r_dataList.FirstOrDefault(x => x.ElementIdentifierDetail == myDataItem.ElementIdentifierDetail) == null)
                    {
                        r_dataList.Add(myDataItem);
                    }
                }
            }
            return r_dataList;
        }

        public void MergeActionList(ActivityFunctionalData p_updatedFunctionalData, long? p_executingActionSequenceNumber)
        {
            var mergedActionList = FunctionalData.ActionList;
            if (p_executingActionSequenceNumber != null)
            {
                if (p_updatedFunctionalData != null)
                {
                    if (FunctionalData != null)
                    {
                        for (long i = mergedActionList.Keys.Min(); i <= mergedActionList.Keys.Max(); ++i)
                        {
                            if (i >= p_executingActionSequenceNumber && mergedActionList.ContainsKey(i))
                            {
                                mergedActionList.Remove(i);
                            }
                        }
                        foreach (var thisActionItem in p_updatedFunctionalData.ActionList)
                        {
                            if (thisActionItem.Key >= p_executingActionSequenceNumber)
                            {
                                mergedActionList.Add(thisActionItem.Key, thisActionItem.Value);
                            }
                        }
                    }
                }
            }
            FunctionalData.ActionList = mergedActionList;
        }

    }

}
