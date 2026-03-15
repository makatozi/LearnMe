using LearnMe.DefineMe;
using LearnMe.DefineMe.Execution_Trace;
using LearnMe.PersistMe;
using System;
using System.Collections.Generic;
using System.Text;

namespace LearnMe.InformMe
{
    public class ExecutionTraceIM
    {

        public static Guid? CreateExecutionTraceContext(ActivityItemContextIdentifier p_activityId)
        {
            return new ExecutionTracePM().CreateTraceForActivity(p_activityId);
        }


        public static void CreateProcessingTraceStep(ProcessingActionStep p_traceStep, string p_detail = null)
        {
            if (!string.IsNullOrEmpty(p_detail))
            {
                p_traceStep.Detail = p_detail;
            }
            new ExecutionTracePM().CreateProcessingTraceStep(p_traceStep);
        }

        public static void CreateExecutionTraceStep(ExecutionActionStep p_traceStep)
        {
            new ExecutionTracePM().CreateExecutionTraceStep(p_traceStep);
        }

    }
}
