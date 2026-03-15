using System;
using System.Collections.Generic;
using System.Text;

namespace LearnMe.DefineMe.Data
{
    public class DataItemTag
    {
        public string TagName { get; set; }

        public DataItem MyDataItem { get; set; }

        public ElementRequestTypeEnum ElementRequestType { get; set; }

        public ElementResponseTypeEnum ElementResponseType { get; set; }

    }

    public enum ElementRequestTypeEnum
    {
        Value = 0,
        IsExists,

    }

    public enum ElementResponseTypeEnum
    {
        ElementNotFound = 0,
        ElementFound,
        ValueResolved,
        ValueUnResolved

    }
}
