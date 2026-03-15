using LearnMe.DefineMe.AlgorithmBuilder;
using System;
using System.Collections.Generic;
using System.Text;

namespace LearnMe.DefineMe
{

    //function :
    //example : find first item from list (after sorting by a column) and then 'use' a column
    //scenario : find next race (chronogical order) and use it to select it
    // 1) resolve tabular rule : get 


    public class InbuiltFunction
    {
        public int? FunctionId { get; set; }
        public string FunctionName { get; set; }

        public Algorithm MyAlgorithm { get; set; }

        public FunctionResultTypeEnum ResultType { get; set; }

        public List<string> ParameterList { get; set; }

        public string ReturnValueReference { get; set; }

    }

    public enum FunctionResultTypeEnum
    {
        WebElement = 1,
        Boolean,
        Text
    }


    public class InbuiltFunctionUsage
    {
        public InbuiltFunction MyFunction { get; set; }

        public dynamic MyResult { get; set; }

        public Dictionary<string,string> ParameterMapping { get; set; }

        public InbuiltFunctionUsage ParentUsageDetail { get; set; }

    }
}
