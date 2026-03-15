using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace LearnMe.DefineMe
{
    public class TabularData
    {
        public string TableName { get; set; }
        private List<TabularColumn> _Columns { get; set; }
        private SortedDictionary<int, List<ColumnData>> _Rows { get; set; }

        public List<TabularColumn> Columns
        {
            get
            {
                return _Columns;
            }
        }


        public SortedDictionary<int, List<ColumnData>> Rows
        {
            get
            {
                return _Rows;
            }
        }


        public int Count
        {
            get
            {
                return _Rows == null ? 0 : _Rows.Count;
            }
        }

        public int ColumnCount
        {
            get
            {
                return _Columns == null ? 0 : _Columns.Count;
            }
        }


        public void AddColumn(ColumnIdentity p_columnId, DataTypeEnum p_DataType)
        {
            if (_Columns == null)
            {
                _Columns = new List<TabularColumn>();
            }
            if(p_columnId.ColumnNumber == null)
            {
                p_columnId.ColumnNumber = _Columns.Count + 1;
            }
            if(p_columnId.ColumnName != null)
            {
                p_columnId.ColumnName = p_columnId.ColumnName.Trim().ToLower();
            }
            _Columns.Add(new TabularColumn { ColumnIdentifier = p_columnId, DataType = p_DataType });
        }


        public void AddRow(List<ColumnData> p_Row)
        {
            if (_Rows == null)
            {
                _Rows = new SortedDictionary<int, List<ColumnData>>();
            }
            _Rows.Add(_Rows.Count + 1, p_Row);
            foreach (var columnValue in p_Row)
            {
                if (columnValue?.Data != null)
                {
                    columnValue.Data.ElementSourceSequenceNumber = _Rows.Count + 1;
                }

            }
        }

    
        public List<DataItem> Sort(ColumnIdentity p_columnId)
        {
            List<DataItem> r_sortedList = new List<DataItem>();

            var myColumn = _Columns.FirstOrDefault(x => x.ColumnIdentifier == p_columnId);
            if (myColumn != null)
            {
                var myList = new List<DataItem>();
                foreach (var myRow in _Rows.Values)
                {
                    myList.Add(myRow.FirstOrDefault(x=>x.Identity == p_columnId)?.Data);
                }
                switch (myColumn.DataType)
                {
                    case DataTypeEnum.Date:
                        {
                            r_sortedList = myList.OrderBy(x => x.ScalarValue.DateValue).ToList();
                        }
                        break;
                    case DataTypeEnum.Number:
                        {
                            r_sortedList = myList.OrderBy(x => x.ScalarValue.NumericValue).ToList();
                        }
                        break;
                    case DataTypeEnum.Text:
                        {
                            r_sortedList = myList.OrderBy(x => x.ScalarValue.TextValue).ToList();
                        }
                        break;
                }
            }
            return r_sortedList;

        }
    }


    public class TabularColumn
    {
        public ColumnIdentity ColumnIdentifier { get; set; }

        public int? ColSpan { get; set; }

        public DataTypeEnum DataType { get; set; }
        
        public SortedDictionary<int, ScalarData> PotentialValues { get; set; }
    }


    public class ColumnIdentity
    {
        public int? ColumnNumber { get; set; }

        public string ColumnName { get; set; }

        public string ColumnTag { get; set; }

        public static bool operator ==(ColumnIdentity Id1, ColumnIdentity Id2)
        {
            bool r_isEqual = false;

            r_isEqual = Id1 != null && Id2 != null
                && ((Id1.ColumnName == Id2.ColumnName) 
                || (Id1.ColumnTag == Id2.ColumnTag)
                || (Id1.ColumnNumber == Id2.ColumnNumber));

            return r_isEqual;
        }

        public static bool operator !=(ColumnIdentity Id1, ColumnIdentity Id2)
        {
            return !(Id1 == Id2);
        }

        public override bool Equals(object o)
        {
            if (o == null)
                return false;

            var second = o as ColumnIdentity;

            return second != null && (ColumnName == second.ColumnName)
                || (ColumnTag == second.ColumnTag)
                || (ColumnNumber == second.ColumnNumber);
        }

        public override int GetHashCode()
        {
            return 123.GetHashCode();
        }
    }

    public class ColumnData
    {
        public ColumnIdentity Identity { get; set; }

        public DataItem Data { get; set; }
    }

}


