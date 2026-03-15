using LearnMe.DefineMe.Data;
using System;
using System.Collections.Generic;
using System.Text;

namespace LearnMe.DefineMe.AlgorithmBuilder
{
    public class Condition
    {
        public Operand LeftOperand { get; set; }

        public LogicalOperatorEnum Operator { get; set; }
        public Operand RightOperand { get; set; }

        public string Description { get; set; }
    }

    public class Operand
    {
        public DataItemTag MyDataTag { get; set; }
        public Operation MyOperation { get; set; }
        public Condition MyCondition { get; set; }

 
        public OperandTypeEnum OperandType { get; set; }
        public string Description { get; set; }

        public InbuiltFunctionUsage MyFunctionUsage { get; set; }
    }

    public class OperandValue
    {
        public string OperandName { get; set; }

        public DataItem OperandData { get; set; }
    }

    public enum LogicalOperatorEnum
    {
        None = 0,
        Exists,
        Or,
        And,
        EqualTo,
        Contains,
        LessThan,
        GreaterThan,
        LessThanOrEqualTo,
        GreaterThanOrEqualTo,
        Not,
        ParentActivityScopeIsValid

    }

    public enum OperandTypeEnum
    {
        Undefined = 0,
        Literal,
        GlobalDataItem,
        Condition,
        Operation,
        Function
    }

    public enum OperationModeEnum
    {
        Undefined = 0,
        Conditional,
        Functional
    }
}
