using System;
using System.Collections.Generic;
using System.Text;

namespace LearnMe.DefineMe.Execution_Trace
{
    public abstract class ActionStep
    {
        public Guid? ActivityExecutionContextId { get; set; }
          
        public int? ActivityStepNumber { get; set; }

        public string Detail { get; set; }

        public TraceLevelEnum TraceLevel { get; set; }

    }


    public class ExecutionActionStep : ActionStep
    {
        public ActionTypeEnum ActionType { get; set; }
        public Guid? TargetItemExecutionId { get; set; }
        public ActionStatusEnum ActionStatus { get; set; }

    }


    public class ProcessingActionStep : ActionStep
    {
        public string MethodName { get; set; }

    }



    public enum TraceLevelEnum
    {
        DebugYourArseOff = 0,
        CutTheCrap,
        NeedToKnow
    }
}
