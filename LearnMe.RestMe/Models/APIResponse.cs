using LearnMe.DefineMe;
using LearnMe.DefineMe.Capture;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace LearnMe.RestMe.Models
{
    public class APIResponse
    {
        public bool IsSuccess { get; set; }

        public string ErrorMessage { get; set; }

        public dynamic ResponseData { get; set; }

        public APIResponse()
        {
            IsSuccess = true;
        }
    }


    public class APIParameters_ConfigDetail
    {
        public string projectId { get; set; }

        public string genericTitle { get; set; }
        public string genericId { get; set; }

        public object genericVal1 { get; set; }
        public object genericVal2 { get; set; }
        public object genericVal3 { get; set; }
        public object genericVal4 { get; set; }
        public object genericVal5 { get; set; }
    }


    public class APIParameters_CreateCapture
    {
        public CaptureCommonData captureData { get; set; }    
    
    }

    public class APIParameters_AddCapture
    {
        public string captureId { get; set; }

        public string eventType { get; set; }
        public string detail { get; set; }

        public DateTime? eventTimestamp { get; set; }
    }

    public class APIParameters_InputSpecification
    {   
            public string ElementUsageRuleId { get; set; }
            public string InputSpecificationId { get; set; }
            public string InputType { get; set; }
            public string SpecialKey { get; set; }

            public string InputText { get; set; }

            public bool IsUseDataValue { get; set; }

            public bool IsSelectBeforeInput { get; set; } 
    }

    public class APIParameters_TabularcellRule
    {
        public string cellRuleId { get; set; }
        public string textIdentifier { get; set; }
        public string positionIdentifier_Start { get; set; }
        public string positionIdentifier_End { get; set; }

        public string usageDefintionType { get; set; }

        public string usageInputType { get; set; }

    }
}

