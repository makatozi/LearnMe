using LearnMe.DefineMe;
using LearnMe.DefineMe.Execution_Trace;
using System;
using System.Collections.Generic;
using System.Text;

namespace LearnMe.DefineMe
{
    public delegate void IsUpdatedHandler(object sender, CustomEventArgs e);
    public delegate void MessagingHandler(object sender, MessagingEventArgs e);
    public delegate void ErrorHandler(object sender, MessagingEventArgs e);
    public delegate void CaptureHandler(object sender, CustomTreeViewEventArgs e);
    public delegate void ProcessRequestHandler(object sender, CustomProcessRequestEventArgs e);
    public delegate void AutomationHandler(object sender, CustomAutomationEventArgs e);
    public delegate void SaveUIItemHandler(object sender, SaveUIItemEventArgs e);

    public abstract class AbstractBE
    {
        public dynamic DriverElement { get; set; } //interaction capsule
       
        public ElementRule AssociatedElementRule { get; set; }

        public UseElementRule AssociatedUsageElementRule { get; set; }

        public string SourceElementId { get; set; }


        public string Description { get; set; }

        public string Tag { get; set; }

        public InputGroupTypeEnum ControlType { get; set; }

    }

    public partial class DriverResult
    {
        public bool IsSuccess { get; set; }
        public bool IsAborted { get; set; }

        public string ErrorMessage { get; set; }
        public string FeedbackMessage { get; set; }

        public dynamic CapturedScreenShot { get; set; }

        public ElementBranch ElementStructure { get; set; }

        public List<DataItem> DataListResult { get; set; }

        public List<string> IdentifierListResult { get; set; }

        public dynamic ImplementationDriver { get; set; }

        public ExecutionActionStep StepExecutionDetail { get; set; }


        public DriverResult()
        {
            IsSuccess = true;
        }
    }
    public enum TestTypeEnum
    {
        ActivityScope,
        ActivityElements,
        ElementRule
    }

    public enum ExecutionModeEnum
    {
        Normal = 0,
        Recon
    }

    public class PropertyResult
    {
        public ElementPropertyEnum PropertyRequested { get; set; }

        public DataItem PropertyValue { get; set; }
    }

}
