using System;
using System.Collections.Generic;
using System.Text;

namespace LearnMe.DefineMe
{
    public class DataItem : AbstractBE
    {
        public ElementIdentifierKey ElementIdentifierDetail { get; set; }

        public Guid ExecutionContextId { get; set; }

        public int? ElementSourceSequenceNumber { get; set; }

        public DataTypeEnum DataType { get; set; }

        public ElementTypeEnum ElementType { get; set; }

        public ScalarData ScalarValue { get; set; }

        public List<ScalarData> ScalarValueList { get; set; }

        public TabularData TabularValue { get; set; }

        public ScalarData VerifiedValue { get; set; }

        public dynamic DynamicDataValue { get; set; }

        public Dictionary<string, List<ScalarData>> PotentialValueList { get; set; }

        public List<ActivityAction> ReferencedByActivityActionList { get; set; }

        public bool IsEnabled { get; set; }

        public string DisplayValue
        {
            get
            {
                switch(DataType)
                {
                    case DataTypeEnum.Tabular:
                        return string.Format("Collection {0} by {1}", TabularValue.Count, TabularValue.ColumnCount);
                    case DataTypeEnum.Boolean:
                        return ScalarValue.BooleanValue.Value ? "True/Yes" : "False/No";
                    case DataTypeEnum.Date:
                        return ScalarValue.DateValue.Value.ToString("dd/MMM/yyyy");
                    case DataTypeEnum.Number:
                        return Math.Round(ScalarValue.NumericValue.Value,2).ToString();
                    case DataTypeEnum.Text:
                        return ScalarValue == null ? null : ScalarValue.TextValue;
                }
                return string.Empty;
            }
        }

        public bool IsEmpty
        {
            get
            {
                if (DataType == DataTypeEnum.Clickable)
                {
                    return false;
                }
                else
                {
                    return                      
                        (ScalarValue == null ||
                        (DataType == DataTypeEnum.Text && string.IsNullOrEmpty(ScalarValue.TextValue) ||
                        (DataType == DataTypeEnum.Date && ScalarValue.DateValue == null) ||
                        (DataType == DataTypeEnum.Number && ScalarValue.NumericValue == null)
                        ));
                }
            }
        }

        public static bool operator ==(DataItem item1, DataItem item2)
        {
            return ((object)item1 == null && (object)item2 == null)
                ||
                ((object)item1 != null && (object)item2 != null)
                && (item1.ScalarValue == item2.ScalarValue);
        }

        public static bool operator !=(DataItem item1, DataItem item2)
        {
            return !(item1 == item2);
        }
        public DataItem()
        {
            IsEnabled = true;
            ExecutionContextId = Guid.NewGuid();
        }

    }

    public class ElementIdentifierKey
    {
        public int? ElementRuleId { get; set; }

        public List<string> AliasList { get; set; }
        public string ElementIdentifier { get; set; }

        public static bool operator ==(ElementIdentifierKey key1, ElementIdentifierKey key2)
        {
            return ((object)key1 == null && (object)key2 == null) 
                ||
                ((object)key1 != null && (object)key2 != null)
                && (key1.ElementRuleId == key2.ElementRuleId
                && (key1.ElementIdentifier.ToLower() == key2.ElementIdentifier.ToLower() 
                    || (key2.AliasList != null && key2.AliasList.Contains(key1.ElementIdentifier.ToLower()))
                    || (key1.AliasList != null && key1.AliasList.Contains(key2.ElementIdentifier.ToLower())))
                    );
        }

        public static bool operator !=(ElementIdentifierKey key1, ElementIdentifierKey key2)
        {
            return !(key1 == key2);
        }     
    }
}
