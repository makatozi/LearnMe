using LearnMe.DefineMe.Data;
using System;
using System.Collections.Generic;
using System.Text;

namespace LearnMe.DefineMe
{
    public class ActivityAction
    {
        public ActivityAction() 
        {
            DataRequested = new List<DataItemTag>();
        }

        public delegate void ActivityActionNotificationHandler(object sender, CustomEventArgs e);

        public event IsUpdatedHandler ResultUpdated;

        private ActionResult _resultDetail = null;

        public List<DataItemTag> DataRequested { get; set; }

        private bool _IsExecuting = false;

        public long SequenceNumber { get; set; }

        public bool IsBreakpoint { get; set; }

        public bool IsEnabled { get; set; }

        public ActionResult ActionResultDetail { 
            get
            {
                return _resultDetail;
            }
            set
            {
                _resultDetail = value;
                ResultUpdated?.Invoke(this, null);
            }
        }

        public bool IsExecuting
        {
            get
            {
                return _IsExecuting;
            }
            set
            {
                _IsExecuting = value;
                ResultUpdated?.Invoke(this, null);
            }
        }



        public ActivityActionTypeEnum ActionType { get; set; }

        public ProcessModeEnum ProcessMode { get; set; }      

    }

    public class ActionResult
    {
        public ActionResultEnum ResultStatus { get; set; }

        public dynamic ResultValue { get; set; }

        public string ActionMessage { get; set; }

    }


    public enum ActionResultEnum
    {
        NotRun = 0,
        Skipped,
        IdentifierNotFound,
        Passed,
        VerifyFailed,
        Error
    }

    public enum ActivityActionTypeEnum
    {
        ScalarData = 0,
        TabularData,
        SubActivity,
        Switch

    }
}
