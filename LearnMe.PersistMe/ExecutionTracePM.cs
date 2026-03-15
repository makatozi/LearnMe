using LearnMe.DefineMe;
using LearnMe.DefineMe.Execution_Trace;
using LearnMe.HepMe;
using LearnMe.HepMe.Enumerations;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;


namespace LearnMe.PersistMe
{
    public class ExecutionTracePM
    {
        public Guid? CreateTraceForActivity(ActivityItemContextIdentifier p_activityId)
        {
            Guid? r_TraceId = null;
            if (p_activityId != null)
            {
                List<SqlParameter> myParameters = new List<SqlParameter>();

                myParameters.Add(new SqlParameter("ActivityPlanId", p_activityId.ActivityPlanId));
                myParameters.Add(new SqlParameter("ActivityPlanSequenceNumber", p_activityId.ActivityPlanSequenceNumber));
                myParameters.Add(new SqlParameter("ActivityId", p_activityId.ActivityId));
                myParameters.Add(new SqlParameter("ActivitySwitchId", p_activityId.ActivitySwitchId));
                myParameters.Add(new SqlParameter("ParentActivityId", p_activityId.ParentActivityId));
                myParameters.Add(new SqlParameter("ParentActivitySwitchId", p_activityId.ParentActivitySwitchId));
                myParameters.Add(new SqlParameter("NestingSequenceNumber", p_activityId.NestingSequenceNumber));
                myParameters.Add(new SqlParameter("ActivitySwitchConditional", p_activityId.ActivitySwitchConditional));
                myParameters.Add(new SqlParameter("ParentActionSequenceNumber", p_activityId.ParentActionSequenceNumber));
                myParameters.Add(new SqlParameter("ParentNestingSequenceNumber", p_activityId.ParentNestingSequenceNumber));
                myParameters.Add(new SqlParameter("BranchLevel", p_activityId.BranchLevel));
                myParameters.Add(new SqlParameter("UserId", p_activityId.UserId));
                myParameters.Add(new SqlParameter("ExecutionTraceIdentifier", Guid.NewGuid()));

                var identityResult = DatabaseHelper.PerformProcedureQuery("ExecTrace_Create_TraceContext", myParameters, DataSourceEnum.LearnThis);
                if (identityResult.Rows.Count > 0 && !DBNull.Value.Equals(identityResult.Rows[0][0]))
                {
                    r_TraceId = ConversionHelper.ObjToGuid(identityResult.Rows[0][0]);
                }
            }

            return r_TraceId;
        }


        public void CreateExecutionTraceStep(ExecutionActionStep p_traceStep)
        {
            if (p_traceStep != null)
            {
                List<SqlParameter> myParameters = new List<SqlParameter>();

                myParameters.Add(new SqlParameter("ExecutionContextId", p_traceStep.ActivityExecutionContextId));
                myParameters.Add(new SqlParameter("ActivityStepNumber", p_traceStep.ActivityStepNumber));
                myParameters.Add(new SqlParameter("ActionType", (int)p_traceStep.ActionType));
                myParameters.Add(new SqlParameter("ActionDetail", p_traceStep.Detail));
                myParameters.Add(new SqlParameter("ActionResult", (int)p_traceStep.ActionStatus));
                myParameters.Add(new SqlParameter("TargetElementExecutionId", p_traceStep.TargetItemExecutionId));

                DatabaseHelper.PerformProcedureCommand("ExecTrace_Create_ExecutionTraceStep", myParameters, DataSourceEnum.LearnThis);
            }
        }

        public void CreateProcessingTraceStep(ProcessingActionStep p_traceStep)
        {
            if (p_traceStep != null)
            {
                List<SqlParameter> myParameters = new List<SqlParameter>();

                myParameters.Add(new SqlParameter("ExecutionContextId", p_traceStep.ActivityExecutionContextId));
                myParameters.Add(new SqlParameter("ActivityStepNumber", p_traceStep.ActivityStepNumber));
                myParameters.Add(new SqlParameter("ActionDetail", p_traceStep.Detail));
                myParameters.Add(new SqlParameter("MethodName", p_traceStep.MethodName));
                myParameters.Add(new SqlParameter("TraceLevel", (int)p_traceStep.TraceLevel));

                DatabaseHelper.PerformProcedureCommand("ExecTrace_Create_ProcessingTraceStep", myParameters, DataSourceEnum.LearnThis);
            }
        }

    }
}
