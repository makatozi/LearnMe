using System;
using System.Collections.Generic;
using System.Text;

namespace LearnMe.DefineMe.Rule
{
    public class GeneralAlert
    {
        public int? AlertId { get; set; }
        public string AlertTitle { get; set; }
        public AlertTypeEnum AlertType { get; set; }
        public ElementPathContextEnum ElementPathContext { get; set; }
        public ElementBranch AlertLocator { get; set; }

        public Dictionary<AlertResponseTypeEnum, AlertResponse> ResponseList {get; set;}

        public int _RetryCount_ { get; set; }
    }

    public class AlertResponse
    {
        public AlertResponseTypeEnum ResponseType { get; set; }
        public InteractWithElement ResponseMethod { get; set; }

    }

    public enum AlertTypeEnum
    {
        Unknown = 0,
        Busy,
        ExitPageConfirmation,
        GeneralError,
        MissingFields,
        OperationSuccessful,
        LoginRequest
    }

    public enum AlertResponseTypeEnum
    {
        None = 0,
        OK,
        Yes,
        No,
        Cancel
    }


    public enum PostAlertReactionEnum
    {
        NoAlert = 0,
        Continue,
        Break,
        RetryInteraction,
        RetryActivity,
        Wait

    }

}
