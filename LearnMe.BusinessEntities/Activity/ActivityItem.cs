using System;
using System.Collections.Generic;
using System.Text;

namespace LearnMe.DefineMe
{
    public class ActivityItem : AbstractBE
    {
        public event IsUpdatedHandler BreakpointUpdated;

        private bool _isBreakpoint = false;
        public ActivityItemContextIdentifier ActivityItemContextId { get; set; }

        public string Title
        {
            get
            {
                return EffectiveActivity != null ? EffectiveActivity.ActivityName : EffectiveActivitySwitch != null ? EffectiveActivitySwitch.Title : null;
            }
        }

        public Activity EffectiveActivity { get; set; }

        public ActivitySwitch EffectiveActivitySwitch { get; set; }

        public bool IsMarkedForDeletion { get; set; }

        public ActivityItemContextIdentifier OriginalActivityItemContextId { get; set; }

        public int? ActivityId
        {
            get
            {
                return ActivityItemContextId != null ? ActivityItemContextId.ActivityId : null;
            }
        }

        public int? ActivitySwitchId
        {
            get
            {
                return ActivityItemContextId != null ? ActivityItemContextId.ActivitySwitchId : null;
            }
        }

        public ActivityItemTypeEnum ActivityItemType
        {
            get
            {
                return ActivityId != null ? EffectiveActivity == null ? ActivityItemTypeEnum.Activity_Unresolved : EffectiveActivity.ActivityType
                    : ActivitySwitchId != null ? EffectiveActivitySwitch == null ? ActivityItemTypeEnum.ActivitySwitch_Unresolved : ActivityItemTypeEnum.ActivitySwitch
                    : ActivityItemTypeEnum.Unknown;
            }
        }

        public bool IsBreakpoint
        {
            get
            {
                return _isBreakpoint;
            }
            set
            {
                _isBreakpoint = value;
                BreakpointUpdated?.Invoke(this, null);

            }
        }

        public Guid? ExecutionContextId { get; set; }

        public void InitialiseActions()
        {
            if(EffectiveActivity?.FunctionalData?.ActionList?.Count > 0)
            {
                foreach(var activityAction in EffectiveActivity.FunctionalData.ActionList.Values)
                {
                    activityAction.ActionResultDetail = null;
                }
            }
        }
    }


    public enum ActivityItemTypeEnum
    {
        Unknown = 0,
        Activity,
        ActivitySwitch,
        Activity_ResultBased,
        Activity_Verification,
        Activity_Unresolved,
        ActivitySwitch_Unresolved

    }


    public class ActivityItemContextIdentifier
    {
        public int? UserId { get; set; }

        public int? ActivityPlanId { get; set; }

        public int? ActivityPlanSequenceNumber { get; set; }

        public int? ActivityId { get; set; }

        public int? ActivitySwitchId { get; set; }

        public bool? ActivitySwitchConditional { get; set; }

        public int? ParentActivityId { get; set; }

        public int? ParentActivitySwitchId { get; set; }

        public long? NestingSequenceNumber { get; set; }

        public long? ActionSequenceNumber { get; set; }

        public long? ParentNestingSequenceNumber { get; set; }

        public long? ParentActionSequenceNumber { get; set; }
        public int? BranchLevel { get; set; }


        public ActivityItemContextIdentifier Copy()
        {
            return new ActivityItemContextIdentifier()
            {
                ActivityPlanId = this.ActivityPlanId,
                ActivitySwitchId = this.ActivitySwitchId,
                ActivitySwitchConditional = this.ActivitySwitchConditional,
                ActivityId = this.ActivityId,
                ActivityPlanSequenceNumber = this.ActivityPlanSequenceNumber,
                NestingSequenceNumber = this.NestingSequenceNumber,
                ParentActivityId = this.ParentActivityId,
                ParentActivitySwitchId = this.ParentActivitySwitchId,
                ActionSequenceNumber = this.ActionSequenceNumber,
                ParentActionSequenceNumber = this.ParentActionSequenceNumber,
                ParentNestingSequenceNumber = this.ParentNestingSequenceNumber,
                BranchLevel = this.BranchLevel,
                UserId = this.UserId
            };
        }


        public static bool operator ==(ActivityItemContextIdentifier Id1, ActivityItemContextIdentifier Id2)
        {
            return ((object)Id1 == null && (object)Id2 == null)
                ||
                ((object)Id1 != null && (object)Id2 != null)
                && (Id1.ActivityPlanId == Id2.ActivityPlanId
                && Id1.ActivitySwitchId == Id2.ActivitySwitchId
                && Id1.ActivitySwitchConditional == Id2.ActivitySwitchConditional
                && Id1.ActivityId == Id2.ActivityId
                && Id1.ActivityPlanSequenceNumber == Id2.ActivityPlanSequenceNumber
                && Id1.NestingSequenceNumber == Id2.NestingSequenceNumber
                && Id1.ParentActivityId == Id2.ParentActivityId
                 && Id1.ParentActivitySwitchId == Id2.ParentActivitySwitchId
                 && Id1.ActionSequenceNumber == Id2.ActionSequenceNumber
                 && Id1.ParentActionSequenceNumber == Id2.ParentActionSequenceNumber
                 && Id1.ParentNestingSequenceNumber == Id2.ParentNestingSequenceNumber
                 && Id1.BranchLevel == Id2.BranchLevel
                 && Id1.UserId == Id2.UserId);
        }

        public static bool operator !=(ActivityItemContextIdentifier Id1, ActivityItemContextIdentifier Id2)
        {
            return !(Id1 == Id2);
        }

    }

    public class ExecutionDetail
    {
        public ExecutionModeEnum? ExecutionMode { get; set; }

        public int? StrategicPauseStageProcessed { get; set; }
    }


}
