using System;
using System.Collections.Generic;
using System.Text;

namespace LearnMe.DefineMe.AlgorithmBuilder
{
    public class Operation
    {
        public Operand LeftOperand { get; set; }
        public OperationOperatorEnum Operator { get; set; }
        public Operand RightOperand { get; set; }

        public Algorithm MyAlgorithm { get; set; }
        public string Description { get; set; }
    }

    public enum OperationOperatorEnum
    {
        None = 0,
        Equals,
        Indicie,
        Division,
        Multiplication,
        Addition,
        Subtraction
    }
}
