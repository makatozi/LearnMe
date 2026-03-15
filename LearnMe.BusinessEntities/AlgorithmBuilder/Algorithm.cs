using System;
using System.Collections.Generic;
using System.Text;

namespace LearnMe.DefineMe.AlgorithmBuilder
{
    public class Algorithm
    {
        public int? Id { get; set; }
        public Condition MyCondition { get; set; }

        public Dictionary<long, Operation> OperationList_TruePath { get; set; }

        public Dictionary<long, Operation> OperationList_FalsePath { get; set; }

        public Dictionary<long, Operation> OperationList_UnconditionalPath { get; set; }

        public Operand MyReturnValue { get; set; }
        public string Description { get; set; }
    }

    public delegate void AlgorithmNotificationHandler(object sender, CustomEventArgs e);

}
