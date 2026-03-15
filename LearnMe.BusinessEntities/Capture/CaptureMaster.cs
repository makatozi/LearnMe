using System;
using System.Collections.Generic;
using System.Text;

namespace LearnMe.DefineMe.Capture
{
    public class CaptureMaster
    {

        public CaptureCommonData captureCommonData { get; set; }

        public DateTime? Timestamp { get; set; }

        public bool IsProcessed { get; set; }
    }

    public class CaptureCommonData
    {
        public string captureId { get; set; }

        public string captureTitle { get; set; }

        public List<string> captureEventDetail { get; set; }

        public string captureContext { get; set; }

        public string targetItem { get; set; }

        public string genericId { get; set; }

        public string elementRuleId { get; set; }

        public string elementRuleLocatorId { get; set; }
       
        public string activityRuleId { get; set; }

        public string activityScopeProcedureId { get; set; }

        public string activityIdentificationProcedureId { get; set; }

        public string elementIdentificationRuleId { get; set; }

        public string elementReadRuleId { get; set; }

        public string elementInputRuleId { get; set; }

        public string tabularElementFindRowProcedureId { get; set; }

        public string tabularElementFindColumnHeaderProcedureId { get; set; }

        public InteractWithElement refinedInteractionDetail { get; set; }

        public bool useElementLocatorRule { get; set; }

        public string locatorDirection { get; set; }

        public string constantIdentifier { get; set; }

    }
}
