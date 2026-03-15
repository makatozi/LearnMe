using LearnMe.DefineMe;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace LearnMe.DefineMe
{
    public class CustomEventArgs : EventArgs
    {
        public ActivityItemContextIdentifier ActivityItemId { get; set; }
        public Navigation NavigationData { get; set; }

        public long? Key { get; set; }

        public PositionUpdateEnum PositionUpdate { get; set; }

        public bool CustomBooleanAttribute { get; set; }

        public List<Control> ControlList { get; set; }
    }


    public class SaveUIItemEventArgs : EventArgs
    {
        public InteractWithElement InteractWithElementItem { get; set; }
        public IdentifyElementRule IdentifyElementRuleItem { get; set; }
    }



    public enum PositionUpdateEnum
    {
        Up,
        Down,
        Left,
        Right
    }


    public class MessagingEventArgs : EventArgs
    {
        public string ErrorMessage { get; set; }
    }

    public class CustomTreeViewEventArgs : EventArgs
    {
        public ElementBranch ElementArg { get; set; }
        public TreeNodeInfo SourceNodeArg { get; set; }
        public TreeNodeInfo TargetNodeArg { get; set; }

        public MoveDirectionEnum MoveDirection { get; set; } 
        public int? ItemId { get; set; }

        public dynamic TargetControl { get; set; }

    }


    public class CustomProcessRequestEventArgs : EventArgs
    {
        public AutomationHandler CustomEventHandler { get; set; }

        public Activity TestingActivity { get; set; }
        public ActivityRule TestingActivityRule { get; set; }
        public ElementRule TestingElementRule { get; set; }

        public InbuiltFunction DefinedFunction { get; set; }

        public TabularActionConfig TabularActionTestActionConfig {  get; set; }      

        public TestTypeEnum TestTypeRequested { get; set; }

        public string EffectiveIdentifier { get; set; }

        public Guid ControlParentUniqueID { get; set; }

    }


    public class CustomAutomationEventArgs : EventArgs
    {
        public DriverResult ExecutionResult { get; set; }
        public ExecutionItemEnum ExecutingItem { get; set; } 
        public ActivityItem ProcessingActivityItem { get; set; }

        public ActivityAction ProcessingActivityAction { get; set; }

        public BreakpointSetting Breakpoint { get; set; }
        public HaltJourneyReasonEnum HaltJourneyReason { get; set; }

    }


    public enum ExecutionItemEnum
    {
        Activity = 0,
        ActivityAction,
        Breakpoint
    }
}
