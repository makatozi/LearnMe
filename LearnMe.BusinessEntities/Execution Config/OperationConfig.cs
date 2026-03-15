using LearnMe.DefineMe.Data;
using LearnMe.DefineMe.Rule;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace LearnMe.DefineMe
{
    public class OperationConfig
    {
        public Dictionary<AlertTypeEnum, PostAlertReactionEnum> AlertReaction { get; set; }
        public List<GeneralAlert> AlertDefinitionList { get; set; }

        public int RetryLimit = 3;

        public bool _isStrategicPauseEnabled = true;

        public OperationConfig()
        {
            AlertReaction = new Dictionary<AlertTypeEnum, PostAlertReactionEnum>();
            AlertReaction.Add(AlertTypeEnum.MissingFields, PostAlertReactionEnum.RetryInteraction);
            AlertReaction.Add(AlertTypeEnum.ExitPageConfirmation, PostAlertReactionEnum.Continue);
            AlertReaction.Add(AlertTypeEnum.GeneralError, PostAlertReactionEnum.RetryActivity);
            AlertReaction.Add(AlertTypeEnum.Busy, PostAlertReactionEnum.Wait);
            _isStrategicPauseEnabled = true;
        }

        public ProcessingLog ProcessingLogHistory { get; set; }

        public List<BreakpointSetting> DebugDetail { get; set; }

        public List<DataItemTag> DataTagList { get; set; }

        public ActivityItem ExecutingActivity { get; set; }


        public int? OperationLatencyInSeconds { get; set; }


        public bool IsStrategicPauseEnabled
        {
            get
            {
                return _isStrategicPauseEnabled;
            }
            set
            {
                _isStrategicPauseEnabled = value;
            }
        }

    }

    public enum ActivityProcessStage
    {
        Started = 0,
        ScopeDefined,
        Commenced,
        ElementProcessingCompleted,
        Concluded
    }

    public class ProcessingLog
    {
        public List<long> ProcessedActionSequenceNumbers { get; set; }
        public ActivityProcessStage StageProcessed { get; set; }
    }


    public class HaltJourneyException : Exception
    {
        public HaltJourneyReasonEnum HaltJourneyReason { get; set; }

        public HaltJourneyException()
        {
        }

        public HaltJourneyException(string message)
            : base(message)
        {
        }

        public HaltJourneyException(string message, Exception inner)
            : base(message, inner)
        {
        }
    }

    public class ExitJourneyException : Exception
    {
        public ExitJourneyException()
        {
        }

        public ExitJourneyException(string message)
            : base(message)
        {
        }

        public ExitJourneyException(string message, Exception inner)
            : base(message, inner)
        {
        }
    }


    public class ElementTimeoutException : Exception
    {
        public ElementTimeoutException()
        {
        }

        public ElementTimeoutException(string message)
            : base(message)
        {
        }

        public ElementTimeoutException(string message, Exception inner)
            : base(message, inner)
        {
        }
    }


    public class BreakpointSetting
    {
        public ActivityItemContextIdentifier ContextId { get; set; }
        public int? ElementUsageId { get; set; }

        public long? ActivityActionSequenceNumber { get; set; }

        public bool IsProcessed { get; set; }
    }

    public enum HaltJourneyReasonEnum
    {
        StartActions = 0,
        Breakpoint,
        LastAction,
        Error
    }

}
