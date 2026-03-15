using LearnMe.DefineMe;
using LearnMe.InformMe;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static LearnMe.DefineMe.ActivityAction;

namespace LearnMe.Custom_Controls
{
    public partial class ccActivityActionItem : UserControl
    {
        public event ActivityActionNotificationHandler RemoveActionRequested;
        public event ActivityActionNotificationHandler PositionUpdateRequested;
        public event ProcessRequestHandler TestActivityRuleRequested;
        public event ProcessRequestHandler TestActivityRuleIdentifierRequested;
        public event MessagingHandler ErrorRaised;
        public event MessagingHandler MessageReceived;
        public event IsUpdatedHandler BreakpointUpdated;
        public event IsUpdatedHandler ActionDisabled;
        public event IsUpdatedHandler ResizeOccured;
        public event IsUpdatedHandler EnsureVisibleRequested;

        public Activity _ParentActivity;

        private ActivityActionItem _CurrentActivityAction;
        public ActivityActionItem ResultingActivityAction
        {
            get
            {
                if (_CurrentActivityAction?.ActionActivity?.EffectiveActivity != null)
                {
                    var myActionList = ccalActionList.ResultingActivityActionList;
                    if (myActionList != null && myActionList.Count > 0)
                    {
                        _CurrentActivityAction.ActionActivity.EffectiveActivity.FunctionalData = new DefineMe.Data.ActivityFunctionalData()
                        {
                            ActionList = myActionList
                        };
                    }
                    _CurrentActivityAction.ActionActivity.EffectiveActivity.OperationalData = new DefineMe.Data.ActivityOperationalData()
                    {
                        ActivityRuleIdentifier = cmbRuleIdentifier.Text
                    };
                }
                _CurrentActivityAction.ActionActivity.ActivityItemContextId.ParentActionSequenceNumber = _CurrentActivityAction.SequenceNumber;
                _CurrentActivityAction.IsEnabled = pbxActionEnabled.Visible;
                _CurrentActivityAction.IsBreakpoint = pbxBreakpoint.Visible;
                return _CurrentActivityAction;
            }
        }


        public int CalculatedHeight
        {
            get
            {
                return ccalActionList.CalculatedControlListHeight < 125 ? 194 : 75 + (ccalActionList.CalculatedControlListHeight);
            }
        }


        public ccActivityActionItem()
        {
            InitializeComponent();
        }

        public void Initialise(ActivityAction p_activityAction = null)
        {
            InitialiseControls();
            if (p_activityAction != null && p_activityAction is ActivityActionItem)
            {
                p_activityAction.ResultUpdated -= Generic_ResultUpdated;
                p_activityAction.ResultUpdated += Generic_ResultUpdated;
                _CurrentActivityAction = (ActivityActionItem)p_activityAction;
                if (_CurrentActivityAction.ActionActivity.ActivityId.HasValue && _CurrentActivityAction.ActionActivity?.EffectiveActivity == null)
                {
                    _CurrentActivityAction.ActionActivity = ActivityIM.GetActivity(_CurrentActivityAction.ActionActivity.ActivityItemContextId);
                }
            }
            else
            {
                ShowErrorMessage("Error initializing Action");
            }

            PopulateControls();
        }


        public void UpdateSequenceNumber(long p_sequenceNumber)
        {
            if (_CurrentActivityAction != null)
            {
                _CurrentActivityAction.SequenceNumber = p_sequenceNumber;
                lblSequenceNumber.Text = p_sequenceNumber.ToString();
                txtParentActionSequenceNumber.Text = p_sequenceNumber.ToString();
            }
        }


        private void Generic_ResultUpdated(object sender, CustomEventArgs e)
        {
            ValidateExecutingControls(_CurrentActivityAction.IsExecuting);

            PopulateResultControls();

            EnsureVisibleRequested?.Invoke(this, new CustomEventArgs() { ControlList = new List<Control>() { this } });

        }

        private void ShowErrorMessage(string p_message)
        {
            if (InvokeRequired)
            {
                this.Invoke(new Action(() => ShowErrorMessage_InvokeFree(p_message)));
            }
            else
            {
                ShowErrorMessage_InvokeFree(p_message);
            }
        }


        private void ShowErrorMessage_InvokeFree(string p_message)
        {
            lblErrorMessage.Text = p_message;
            pnlError.Visible = true;
            Application.DoEvents();
        }


        private void InitialiseControls()
        {
            if (InvokeRequired)
            {
                this.Invoke(new Action(() => txtActivityRule.Text = string.Empty));
                this.Invoke(new Action(() => cmbRuleIdentifier.Items.Clear()));
            }
            else
            {
                txtActivityRule.Text = string.Empty;
                cmbRuleIdentifier.Items.Clear();
            }
            InitialiseActivityActionList();
            InitialiseActivityDropDown();
            InitialiseResultControls();
            InitialiseMiscControls();
        }


        private void InitialiseActivityActionList()
        {
            if (InvokeRequired)
            {
                this.Invoke(new Action(() => InitialiseActivityActionList_InvokeFree()));
            }
            else
            {
                InitialiseActivityActionList_InvokeFree();
            }
        }

        private void InitialiseActivityActionList_InvokeFree()
        {
            ccalActionList.ReloadActionListRequested -= CcalActionList_ReloadActionListRequested;
            ccalActionList.BreakpointUpdated -= CcalActionList_BreakpointUpdated;
            ccalActionList.ActionDisabled -= CcalActionList_ActionDisabled;
            ccalActionList.ResizeOccured -= CcalActionList_ResizeOccured;
            ccalActionList.EnsureVisibleRequested -= CcalActionList_EnsureVisibleRequested;

            ccalActionList.ReloadActionListRequested += CcalActionList_ReloadActionListRequested;
            ccalActionList.BreakpointUpdated += CcalActionList_BreakpointUpdated;
            ccalActionList.ActionDisabled += CcalActionList_ActionDisabled;
            ccalActionList.ResizeOccured += CcalActionList_ResizeOccured;
            ccalActionList.EnsureVisibleRequested += CcalActionList_EnsureVisibleRequested;
            ccalActionList.Initialise(null);
        }

        private void CcalActionList_EnsureVisibleRequested(object sender, CustomEventArgs e)
        {
            e.ControlList.Insert(0, this);
            EnsureVisibleRequested?.Invoke(sender, e);
        }

        private void CcalActionList_ResizeOccured(object sender, CustomEventArgs e)
        {
            this.Height = CalculatedHeight + 3;
            ResizeOccured?.Invoke(sender, e);

        }


        private void CcalActionList_BreakpointUpdated(object sender, CustomEventArgs e)
        {
            e.ActivityItemId = _CurrentActivityAction.ActionActivity.ActivityItemContextId.Copy();
            BreakpointUpdated?.Invoke(sender, e);
        }

        private void CcalActionList_ActionDisabled(object sender, CustomEventArgs e)
        {
            e.ActivityItemId = _CurrentActivityAction.ActionActivity.ActivityItemContextId.Copy();
            ActionDisabled?.Invoke(sender, e);
        }


        private void CcalActionList_ReloadActionListRequested(object sender, CustomEventArgs e)
        {
            var myActivityFunctionalData = ActivityIM.GetActivityFunctionalData(_CurrentActivityAction.ActionActivity.ActivityItemContextId);
            if (myActivityFunctionalData != null)
            {
                ccalActionList.Initialise(_CurrentActivityAction.ActionActivity.ActivityItemContextId, myActivityFunctionalData.ActionList);
            }
        }


        private void InitialiseActivityDropDown()
        {
            if (InvokeRequired)
            {
                this.Invoke(new Action(() => InitialiseActivityDropDown_InvokeFree()));
            }
            else
            {
                InitialiseActivityDropDown_InvokeFree();
            }
        }


        private void InitialiseActivityDropDown_InvokeFree()
        {
            var mySelectedIndex = cmbActivity.SelectedIndex;
            cmbActivity.DataSource = null;
            cmbActivity.Items.Clear();
            List<ActivityItem> activityList = ActivityIM.GetActivityList(EnvironmentVariables.ProjectId.Value, ActivityItemTypeEnum.Activity);
            if (activityList != null)
            {
                activityList.Insert(0, new ActivityItem()
                {
                    ActivityItemContextId = new ActivityItemContextIdentifier(),
                    EffectiveActivity = new Activity()
                    {
                        ActivityName = string.Empty
                    }
                });
                cmbActivity.DataSource = activityList;
                cmbActivity.DisplayMember = "Title";
                cmbActivity.ValueMember = "ActivityId";

                cmbActivity.SelectedIndex = mySelectedIndex;
            }
        }

        private void InitialiseResultControls()
        {
            if (InvokeRequired)
            {
                this.Invoke(new Action(() => InitialiseResultControls_InvokeFree()));
            }
            else
            {
                InitialiseResultControls_InvokeFree();
            }
        }

        private void InitialiseResultControls_InvokeFree()
        {
            lblResult.Text = string.Empty;
            pnlExecutionResult.Visible = false;
            lblErrorMessage.Text = string.Empty;
            pnlError.Visible = false;
        }

        internal void EnsureControlVisiblity(List<Control> p_controlList)
        {
            if (p_controlList != null && p_controlList.Count > 0)
            {
                var myControl = p_controlList[0];
                ccalActionList.EnsureControlVisiblity(p_controlList);
            }
        }

        private void InitialiseMiscControls()
        {
            if (InvokeRequired)
            {
                this.Invoke(new Action(() => InitialiseMiscControls_InvokeFree()));
            }
            else
            {
                InitialiseMiscControls_InvokeFree();
            }

        }

        private void InitialiseMiscControls_InvokeFree()
        {
            lblSequenceNumber.Text = string.Empty;
            pbxBreakpoint.Visible = false;
            pbxNoBreakpoint.Visible = false;
            pbxExecuting.Visible = false;
            pbxNoBreakpoint.Location = pbxBreakpoint.Location;

        }

        private void PopulateControls()
        {
            PopulateActivityDropDown();
            PopulateActivityRuleControls();
            PopulateActionListControls();
            PopulateResultControls();
            PopulateMiscControls();

        }


        private void PopulateActivityDropDown()
        {
            if (InvokeRequired)
            {
                this.Invoke(new Action(() => PopulateActivityDropDown_InvokeFree()));
            }
            else
            {
                PopulateActivityDropDown_InvokeFree();
            }
        }


        private void PopulateActivityDropDown_InvokeFree()
        {
            cmbActivity.SelectedIndex = 0;
            if (_CurrentActivityAction?.ActionActivity?.ActivityId != null)
            {
                cmbActivity.SelectedValue = _CurrentActivityAction.ActionActivity.ActivityId;
            }
        }

        private void PopulateActivityRuleControls()
        {
            if (InvokeRequired)
            {
                this.Invoke(new Action(() => PopulateActivityRuleControls_InvokeFree()));
            }
            else
            {
                PopulateActivityRuleControls_InvokeFree();
            }
        }


        private void PopulateActivityRuleControls_InvokeFree()
        {
            txtActivityRule.Text = string.Empty;
            cmbRuleIdentifier.Text = string.Empty;

            if (_CurrentActivityAction?.ActionActivity?.EffectiveActivity?.EffectiveRule != null)
            {
                txtActivityRule.Text = _CurrentActivityAction.ActionActivity.EffectiveActivity.EffectiveRule.Title;
                cmbRuleIdentifier.Text = _CurrentActivityAction.ActionActivity.EffectiveActivity.OperationalData.ActivityRuleIdentifier;
            }

        }

        private void PopulateActionListControls()
        {
            if (InvokeRequired)
            {
                this.Invoke(new Action(() => PopulateActionListControls_InvokeFree()));
            }
            else
            {
                PopulateActionListControls_InvokeFree();
            }
        }

        private void PopulateActionListControls_InvokeFree()
        {
            ccalActionList.Initialise(_CurrentActivityAction?.ActionActivity?.ActivityItemContextId, _CurrentActivityAction?.ActionActivity?.EffectiveActivity?.FunctionalData?.ActionList);
        }


        private void PopulateResultControls()
        {
            if (InvokeRequired)
            {
                this.Invoke(new Action(() => PopulateResultControls_InvokeFree()));
            }
            else
            {
                PopulateResultControls_InvokeFree();
            }
        }

        private void PopulateResultControls_InvokeFree()
        {
            if (_CurrentActivityAction?.ActionResultDetail != null)
            {
                lblResult.Text = Enum.GetName(typeof(ActionResultEnum), _CurrentActivityAction.ActionResultDetail.ResultStatus);
                lblErrorMessage.Text = _CurrentActivityAction.ActionResultDetail.ActionMessage;
            }
            else
            {
                lblResult.Text = string.Empty;
            }
        }


        private void PopulateMiscControls()
        {
            if (InvokeRequired)
            {
                this.Invoke(new Action(() => PopulateMiscControls_InvokeFree()));
            }
            else
            {
                PopulateMiscControls_InvokeFree();
            }
        }


        private void PopulateMiscControls_InvokeFree()
        {
            if (_CurrentActivityAction != null)
            {
                lblSequenceNumber.Text = _CurrentActivityAction.SequenceNumber.ToString();
                txtParentNestingSequenceNumber.Text = _CurrentActivityAction?.ActionActivity?.ActivityItemContextId?.ParentNestingSequenceNumber == null
                    ? "N/A"
                    : _CurrentActivityAction.ActionActivity.ActivityItemContextId.ParentNestingSequenceNumber.Value.ToString();
                txtParentActionSequenceNumber.Text = _CurrentActivityAction?.ActionActivity?.ActivityItemContextId?.ParentActionSequenceNumber == null
                    ? "N/A"
                    : _CurrentActivityAction.ActionActivity.ActivityItemContextId.ParentActionSequenceNumber.Value.ToString();
                txtBranchLevel.Text = _CurrentActivityAction?.ActionActivity?.ActivityItemContextId?.BranchLevel == null
                 ? "N/A"
                 : _CurrentActivityAction.ActionActivity.ActivityItemContextId.BranchLevel.Value.ToString();

                pbxActionEnabled.Visible = _CurrentActivityAction.IsEnabled;
                pbxActionDisabled.Visible = !_CurrentActivityAction.IsEnabled;
                ValidateBreakpointDisplay();
            }
        }


        private void PopulateActivityRuleIdentifierDropDown(List<string> p_identfierList)
        {
            if (InvokeRequired)
            {
                this.Invoke(new Action(() => PopulateActivityRuleIdentifierDropDown_InvokeFree(p_identfierList)));
            }
            else
            {
                PopulateActivityRuleIdentifierDropDown_InvokeFree(p_identfierList);
            }
        }

        private void PopulateActivityRuleIdentifierDropDown_InvokeFree(List<string> p_identfierList)
        {
            cmbRuleIdentifier.DataSource = null;
            cmbRuleIdentifier.DataSource = p_identfierList;
        }


        private void ValidateBreakpointDisplay()
        {
            if (InvokeRequired)
            {
                this.Invoke(new Action(() => ValidateBreakpointDisplay_InvokeFree()));
            }
            else
            {
                ValidateBreakpointDisplay_InvokeFree();
            }
        }

        private void ValidateBreakpointDisplay_InvokeFree()
        {
            pbxBreakpoint.Visible = _CurrentActivityAction.IsBreakpoint;
            pbxNoBreakpoint.Visible = !_CurrentActivityAction.IsBreakpoint;
        }


        private void ValidateExecutingControls(bool p_isExecuting)
        {
            if (InvokeRequired)
            {
                this.Invoke(new Action(() => ValidateExecutingControls_InvokeFree(p_isExecuting)));
            }
            else
            {
                ValidateExecutingControls_InvokeFree(p_isExecuting);
            }
        }

        private void ValidateExecutingControls_InvokeFree(bool p_isExecuting)
        {
            pbxExecuting.Visible = p_isExecuting;
            lblResult.Text = "Executing";

        }


        private void pbxArrowUp_Click(object sender, EventArgs e)
        {
            PositionUpdateRequested?.Invoke(sender, new CustomEventArgs() { Key = _CurrentActivityAction.SequenceNumber, PositionUpdate = PositionUpdateEnum.Up });
        }

        private void pbxArrowDown_Click(object sender, EventArgs e)
        {
            PositionUpdateRequested?.Invoke(sender, new CustomEventArgs() { Key = _CurrentActivityAction.SequenceNumber, PositionUpdate = PositionUpdateEnum.Down });

        }

        private void pbxRemoveAction_Click(object sender, EventArgs e)
        {
            RemoveActionRequested?.Invoke(sender, new CustomEventArgs() { Key = _CurrentActivityAction.SequenceNumber });

        }

        private void cmdTestActivityRule_Click(object sender, EventArgs e)
        {
            try
            {
                if (_CurrentActivityAction?.ActionActivity?.EffectiveActivity?.EffectiveRule != null)
                {
                    TestActivityRuleRequested?.Invoke(sender, new CustomProcessRequestEventArgs()
                    {
                        TestingActivityRule = _CurrentActivityAction.ActionActivity.EffectiveActivity.EffectiveRule,
                        CustomEventHandler = OnTestActivityRuleCompleted
                    });
                }
            }
            catch (Exception ex)
            {
                ShowErrorMessage(ex.Message);
            }
        }


        public void OnTestActivityRuleCompleted(object sender, CustomAutomationEventArgs e)
        {
            if (e.ExecutionResult.IsSuccess)
            {
                PopulateActivityRuleIdentifierDropDown(e.ExecutionResult.IdentifierListResult);
            }
            else
            {
                ShowErrorMessage(e.ExecutionResult.ErrorMessage);
            }
        }


        private void cmdTestActivityRuleIdentifier_Click(object sender, EventArgs e)
        {
            if (_CurrentActivityAction?.ActionActivity?.EffectiveActivity?.EffectiveRule != null)
                TestActivityRuleIdentifierRequested?.Invoke(sender, new CustomProcessRequestEventArgs()
                {
                    TestingActivityRule = _CurrentActivityAction.ActionActivity.EffectiveActivity.EffectiveRule,
                    EffectiveIdentifier = cmbRuleIdentifier.Text,
                    CustomEventHandler = OnTestActivityRuleIdentifierCompleted
                });
        }


        public void OnTestActivityRuleIdentifierCompleted(object sender, CustomAutomationEventArgs e)
        {
            if (e.ExecutionResult.IsSuccess)
            {
                _CurrentActivityAction.ActionActivity.EffectiveActivity.MergeDataList(e.ExecutionResult.DataListResult);

                PopulateActionListControls();
            }
            else
            {
                ShowErrorMessage(e.ExecutionResult.ErrorMessage);
            }
        }

        private void cmbActivity_SelectionChangeCommitted(object sender, EventArgs e)
        {
            try
            {
                _CurrentActivityAction.ActionActivity.ActivityItemContextId.ActivityId = (int?)(cmbActivity.SelectedValue);
                _CurrentActivityAction.ActionActivity = ActivityIM.GetActivity(_CurrentActivityAction.ActionActivity.ActivityItemContextId);
                PopulateControls();
            }
            catch (Exception ex)
            {
                ShowErrorMessage(ex.Message);
            }
        }

        private void pbxBreakpoint_Click(object sender, EventArgs e)
        {
            _CurrentActivityAction.IsBreakpoint = false;
            ValidateBreakpointDisplay();

        }


        private void pbxNoBreakpoint_Click(object sender, EventArgs e)
        {
            _CurrentActivityAction.IsBreakpoint = true;
            ValidateBreakpointDisplay();
        }

        private void pbxActionEnabled_Click(object sender, EventArgs e)
        {
            pbxActionEnabled.Visible = !pbxActionEnabled.Visible;
            pbxActionDisabled.Visible = !pbxActionDisabled.Visible;

        }

        private void pbxActionDisabled_Click(object sender, EventArgs e)
        {
            pbxActionDisabled.Visible = !pbxActionDisabled.Visible;
            pbxActionEnabled.Visible = !pbxActionEnabled.Visible;

        }

        private void ccalActionList_Resize(object sender, EventArgs e)
        {
            ccalActionList.Width = Width - 3;

            int bottomPadding = 3;
            ccalActionList.Height = Height - bottomPadding;

        }
    }
}
