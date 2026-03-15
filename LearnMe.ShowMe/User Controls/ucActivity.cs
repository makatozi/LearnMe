using LearnMe.DefineMe;
using LearnMe.DefineMe.Execution_Trace;
using LearnMe.Dialogs;
using LearnMe.Dialogs.AlgorithmBuilder;
using LearnMe.HepMe;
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

namespace LearnMe.User_Controls
{
    public partial class ucActivity : UserControl
    {
        public event MessagingHandler ShowMessageRequested;
        public event ErrorHandler ShowErrorRequested;
        public event ProcessRequestHandler HighlightElementSelected;
        public event ProcessRequestHandler AbortAutomationRequested;
        public event ProcessRequestHandler TestActivityRuleRequested;
        public event ProcessRequestHandler TestElementRuleRequested;
        public event ProcessRequestHandler TestActivityRuleIdentifierRequested;
        public event ProcessRequestHandler TestTabularRuleIdentifierRequested;
        public event ProcessRequestHandler TestTabularRuleTableInputRequested;
        public event ProcessRequestHandler TestAlgorithmRequested;
        public event ProcessRequestHandler RediscoverSelected;
        public event IsUpdatedHandler ActivityUpdated;
        public event IsUpdatedHandler BreakpointUpdated;
        public event IsUpdatedHandler ActionDisabled;
       
        private int? _EffectiveActivityPlanId;
        private ActivityItem _CurrentActivity = null;
        private InbuiltFunction _CurrentFunction = null;
        private int? _SelectedParameterUpdateRowIndex = null;
        private bool _IsInitialised = false;
        private ActivityEditModeEnum _ActivityEditMode;
        private int _width = 100;
        private int _height = 200;


        //[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
        //[Description("Set the size of the custom control")]
        //[Browsable(true)]
        //public new Size Size
        //{
        //    set
        //    {
        //        Width = value.Width;
        //        Height = value.Height;
        //    }
        //    get
        //    {
        //        return new Size(_width, _height);
        //    }
        //}

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
        [Description("Set the width of the custom control")]
        [Browsable(true)]
        public new int Width
        {
            set
            {
                _width = value;
                //tbcActivityData.Width = _width - 3;
                //tbpActivityData_ActionList.Width = tbcActivityData.Width - 8;
            }
            get
            {
                return _width;
            }
        }


        [DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
        [Description("Set the height of the custom control")]
        [Browsable(true)]
        public new int Height
        {
            set
            {
                _height = value;
                int bottomPadding = 2;
                //tbcActivityData.Height = _height - 300- bottomPadding;
                //tbpActivityData_ActionList.Height = tbcActivityData.Height - 26;
                //ccaaActionList.Height = tbpActivityData_ActionList.Height - bottomPadding;

            }
            get
            {
                return _height;
            }
        }


        public int? EffectiveActivityPlanId
        {
            set
            {
                _EffectiveActivityPlanId = value;
            }
        }

        private bool ActivityIsResultBased
        {
            get
            {
                return _CurrentActivity?.EffectiveActivity?.MyFunctionUsage != null;
            }
        }

        public long? ExecutingActionSequenceNumber
        {
            get
            {
                return ccaaActionList.ExecutingActionSequenceNumber;
            }
        }

        public ActivityItem ResultingActivity
        {
            get
            {
                if (_CurrentActivity != null)
                {
                    if (_CurrentActivity.ActivityItemContextId == null)
                    {
                        _CurrentActivity.ActivityItemContextId = new ActivityItemContextIdentifier();
                    }
                    _CurrentActivity.EffectiveActivity = GetActivityFromUI();

                }
                return _CurrentActivity;
            }
        }


        public ucActivity()
        {
            InitializeComponent();

        }


        public void Initialise(ActivityItem p_activityItem = null)
        {
            _IsInitialised = false;
            _CurrentActivity = p_activityItem;
            if (p_activityItem == null)
            {
                _ActivityEditMode = ActivityEditModeEnum.EditNoPlan;
                InitialiseControls();
                PopulateControls();
                if (cmbActivity.Items.Count > 0)
                {
                    cmbActivity.SelectedIndex = 0;
                }
            }
            else
            {
                _ActivityEditMode = ActivityEditModeEnum.EditFromPlan;
                InitialiseControls();
                PopulateControls();
            }
            ValidateActivityControls();
            _IsInitialised = true;

        }

        private void InitialiseControls()
        {
            InitialiseConditionalDropDown();
            InitialiseActivityDropDown();
            InitialiseActivityVersionDropDown();
            InitialiseActivityRuleDropDown();
            InitialiseActivityFunctionLink();
            InitialiseActivityActionList();
            InitialiseActivityParameterGrid();
        }

        private int? GetSelectedActivityPlanId()
        {
            int? r_activityPlanId = null;
            if (cmbActivityPlan.Items.Count > 0 && ((ActivityPlan)cmbActivityPlan.SelectedItem).Id != 0)
            {
                r_activityPlanId = ((ActivityPlan)cmbActivityPlan.SelectedItem).Id;
            }

            return r_activityPlanId;
        }



        private void InitialiseConditionalDropDown()
        {
            if (InvokeRequired)
            {
                this.Invoke(new Action(() => InitialiseConditionalDropDown_InvokeFree()));
            }
            else
            {
                InitialiseConditionalDropDown_InvokeFree();
            }

        }

        private void InitialiseConditionalDropDown_InvokeFree()
        {
            cmbSwitchConditional.Items.Clear();
            cmbSwitchConditional.Items.Add("True");
            cmbSwitchConditional.Items.Add("False");
            cmbSwitchConditional.Items.Add("Unconditional");

        }


        private void InitialiseActivityFunctionLink()
        {
            if (InvokeRequired)
            {
                this.Invoke(new Action(() => InitialiseActivityFunctionLink_InvokeFree()));
            }
            else
            {
                InitialiseActivityFunctionLink_InvokeFree();
            }

        }

        private void InitialiseActivityFunctionLink_InvokeFree()
        {
            if (ActivityIsResultBased)
            {
                lblFunctionName.Text = _CurrentActivity.EffectiveActivity?.MyFunctionUsage?.MyFunction?.FunctionName;
            }
            else
            {
                lblFunctionName.Text = "Nil";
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

                cmbActivity.SelectedIndex = 0;
            }
        }


        private void InitialiseActivityRuleDropDown(bool resetSelectedIndex = true)
        {
            if (InvokeRequired)
            {
                this.Invoke(new Action(() => InitialiseActivityRuleDropDown_InvokeFree(resetSelectedIndex)));
            }
            else
            {
                InitialiseActivityRuleDropDown_InvokeFree(resetSelectedIndex);
            }
        }


        private void InitialiseActivityRuleDropDown_InvokeFree(bool resetSelectedIndex = true)
        {
            var mySelectedIndex = cmbActivityRule.SelectedIndex;
            cmbActivityRule.DataSource = null;
            cmbActivityRule.Items.Clear();
            List<ActivityRule> ruleList = ActivityRuleIM.GetRuleList(EnvironmentVariables.ProjectId.Value, true);
            if (ruleList != null)
            {
                cmbActivityRule.DataSource = ruleList;
                cmbActivityRule.DisplayMember = "Title";
                cmbActivityRule.ValueMember = "RuleId";
                if (resetSelectedIndex)
                {
                    cmbActivityRule.SelectedIndex = 0;
                }
                else
                {
                    cmbActivityRule.SelectedIndex = mySelectedIndex;
                }
            }
        }


        private void CreateNewActivity()
        {
            _CurrentActivity = new ActivityItem()
            {
                ActivityItemContextId = new ActivityItemContextIdentifier
                {
                    ActivityPlanId = _EffectiveActivityPlanId
                },
                EffectiveActivity = new Activity()
                {
                    ActivityName = "<my new activity>"
                }
            };
            PopulateContextControls();
            PopulateActivityDetailControls();
            ValidateActivityControls();
        }


        private void InitialiseActivityVersionDropDown()
        {
            if (InvokeRequired)
            {
                this.Invoke(new Action(() => InitialiseActivityVersionDropDown_InvokeFree()));
            }
            else
            {
                InitialiseActivityVersionDropDown_InvokeFree();
            }
        }

        private void InitialiseActivityVersionDropDown_InvokeFree()
        {
            cmbActivityVersion.DataSource = null;
            cmbActivityVersion.Items.Clear();
            List<DefineMe.Version> versionList = VersionIM.GetVersions();
            if (versionList != null)
            {
                cmbActivityVersion.DataSource = versionList;
                cmbActivityVersion.DisplayMember = "VersionNumber";
                cmbActivityVersion.ValueMember = "VersionId";
                cmbActivityVersion.SelectedIndex = 0;
            }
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
            ccaaActionList.Width = tbpActivityData_ActionList.Width - 20;
            ccaaActionList.Height = tbpActivityData_ActionList.Height - 3;
            ccaaActionList.ReloadActionListRequested -= CcaaActionList_ReloadActionListRequested;
            ccaaActionList.BreakpointUpdated -= CcaaActionList_BreakpointUpdated;
            ccaaActionList.ActionDisabled -= CcaaActionList_ActionDisabled;
            ccaaActionList.ResizeOccured -= CcaaActionList_ResizeOccured;
            ccaaActionList.TestActivityRuleRequested -= CcaaActionList_TestActivityRuleRequested;
            ccaaActionList.TestActivityRuleIdentifierRequested -= CcaaActionList_TestActivityRuleIdentifierRequested;
            ccaaActionList.TestTabularRuleIdentifierRequested -= CcaaActionList_TestTabularRuleIdentifierRequested;
            ccaaActionList.TestTabularRuleTableInputRequested -= CcaaActionList_TestTabularRuleTableInputRequested;


            ccaaActionList.ReloadActionListRequested += CcaaActionList_ReloadActionListRequested;
            ccaaActionList.BreakpointUpdated += CcaaActionList_BreakpointUpdated;
            ccaaActionList.ActionDisabled += CcaaActionList_ActionDisabled;
            ccaaActionList.ResizeOccured += CcaaActionList_ResizeOccured;
            ccaaActionList.TestActivityRuleRequested += CcaaActionList_TestActivityRuleRequested;
            ccaaActionList.TestActivityRuleIdentifierRequested += CcaaActionList_TestActivityRuleIdentifierRequested;
            ccaaActionList.TestTabularRuleIdentifierRequested += CcaaActionList_TestTabularRuleIdentifierRequested;
            ccaaActionList.TestTabularRuleTableInputRequested += CcaaActionList_TestTabularRuleTableInputRequested;
            ccaaActionList.Initialise(null);
        }

        private void CcaaActionList_TestTabularRuleIdentifierRequested(object sender, CustomProcessRequestEventArgs e)
        {
            try
            {
                TestTabularRuleIdentifierRequested?.Invoke(sender, e);
            }
            catch (Exception ex)
            {
                ShowErrorMessage(ex.Message);
            }
        }

        private void CcaaActionList_TestTabularRuleTableInputRequested(object sender, CustomProcessRequestEventArgs e)
        {
            try
            {
                TestTabularRuleTableInputRequested?.Invoke(sender, e);
            }
            catch (Exception ex)
            {
                ShowErrorMessage(ex.Message);
            }
        }


        

        private void CcaaActionList_TestActivityRuleIdentifierRequested(object sender, CustomProcessRequestEventArgs e)
        {
            try
            {
                TestActivityRuleIdentifierRequested?.Invoke(sender, e);
            }
            catch (Exception ex)
            {
                ShowErrorMessage(ex.Message);
            }
        }

        private void CcaaActionList_TestActivityRuleRequested(object sender, CustomProcessRequestEventArgs e)
        {
            try
            {
                TestActivityRuleRequested?.Invoke(sender, e);
            }
            catch (Exception ex)
            {
                ShowErrorMessage(ex.Message);
            }
        }

        private void CcaaActionList_ResizeOccured(object sender, CustomEventArgs e)
        {
        }


        private void CcaaActionList_BreakpointUpdated(object sender, CustomEventArgs e)
        {
            if(e.ActivityItemId == null)
            {
                e.ActivityItemId = _CurrentActivity.ActivityItemContextId.Copy();
            }
            BreakpointUpdated?.Invoke(sender, e);
        }

        private void CcaaActionList_ActionDisabled(object sender, CustomEventArgs e)
        {
            if (e.ActivityItemId == null)
            {
                e.ActivityItemId = _CurrentActivity.ActivityItemContextId.Copy();
            }
            ActionDisabled?.Invoke(sender, e);
        }
        
       
        private void CcaaActionList_ReloadActionListRequested(object sender, CustomEventArgs e)
        {
            var myActivityFunctionalData = ActivityIM.GetActivityFunctionalData(_CurrentActivity.ActivityItemContextId);
            if (myActivityFunctionalData != null)
            {
                ccaaActionList.Initialise(_CurrentActivity.ActivityItemContextId, myActivityFunctionalData.ActionList);
            }
        }

        private void InitialiseActivityParameterGrid()
        {
            if (InvokeRequired)
            {
                this.Invoke(new Action(() => InitialiseActivityParameterGrid_InvokeFree()));
            }
            else
            {
                InitialiseActivityParameterGrid_InvokeFree();
            }
        }

        private void InitialiseActivityParameterGrid_InvokeFree()
        {
            dgvParameterMapping.Width = tbpActivityData_FunctionParameterMapping.Width - 5;
            dgvParameterMapping.Height = tbpActivityData_FunctionParameterMapping.Height - 5;

            dgvParameterMapping.Columns.Clear();
            dgvParameterMapping.Rows.Clear();
            dgvParameterMapping.Columns.Add("ParameterName", "Parameter Name");
            dgvParameterMapping.Columns.Add("MappedValue", "Mapped Value");
            dgvParameterMapping.Columns[0].Width = (int)(dgvParameterMapping.Width * 0.5);
            dgvParameterMapping.Columns[1].Width = (int)(dgvParameterMapping.Width * 0.5);

            InitialiseDynamicParameterUpdateControls();
        }


        private void PopulateControls()
        {
            _IsInitialised = false;
            PopulateContextControls();

            PopulateActivityDetailControls();
            _IsInitialised = true;
        }

        private void PopulateContextControls()
        {
            PopulateActivityPlanDropDown();
            PopulateMiscControls();
            ValidateActivitySwitchDropDown();
            ValidateActivityParentDropDown();
            ValidateSwitchOptions();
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
            txtParentNestingSequenceNumber.Text = _CurrentActivity?.ActivityItemContextId?.ParentNestingSequenceNumber == null
                ? "N/A"
                : _CurrentActivity.ActivityItemContextId.ParentNestingSequenceNumber.Value.ToString();
            txtNestingSequenceNumber.Text = _CurrentActivity?.ActivityItemContextId?.NestingSequenceNumber == null
                ? "N/A"
                : _CurrentActivity.ActivityItemContextId.NestingSequenceNumber.Value.ToString();
            txtBranchLevel.Text = _CurrentActivity?.ActivityItemContextId?.BranchLevel == null
                ? "Root"
                : _CurrentActivity.ActivityItemContextId.BranchLevel.Value.ToString();

        }


        private void ValidateSwitchOptions()
        {
            if (InvokeRequired)
            {
                this.Invoke(new Action(() => ValidateSwitchOptions_InvokeFree()));
            }
            else
            {
                ValidateSwitchOptions_InvokeFree();
            }
        }


        private void ValidateSwitchOptions_InvokeFree()
        {
            if (cmbActivitySwitch.SelectedIndex == 0)
            {
                if (pnlSwitchOptions.Visible)
                {
                    pnlSwitchOptions.Visible = false;
                    pnlActivityDetail.Location = new Point(pnlActivityDetail.Location.X, cmbActivitySwitch.Location.Y + cmbActivitySwitch.Height + 3);
                    tbcActivityData.Location = new Point(tbcActivityData.Location.X, pnlHeader.Location.Y + pnlHeader.Height + 3);
                    tbcActivityData.Height += pnlSwitchOptions.Height - 3;
                    ccaaActionList.Height = tbpActivityData_ActionList.Height - 3;
                }
            }
            else
            {
                bool? switchConditional = ((ActivityItemContextIdentifier)cmbActivitySwitch.SelectedValue)?.ActivitySwitchConditional;
                if (switchConditional.HasValue)
                {
                    if (switchConditional.Value)
                    {
                        cmbSwitchConditional.Text = "True";
                    }
                    else
                    {
                        cmbSwitchConditional.Text = "False";
                    }
                }
                else
                {
                    cmbSwitchConditional.Text = "Unconditional";
                }

                if (!pnlSwitchOptions.Visible)
                {
                    pnlSwitchOptions.Visible = true;
                    pnlActivityDetail.Location = new Point(pnlActivityDetail.Location.X, pnlSwitchOptions.Location.Y + pnlSwitchOptions.Height + 3);
                    tbcActivityData.Location = new Point(tbcActivityData.Location.X, pnlHeader.Location.Y + pnlHeader.Height + 3);
                    tbcActivityData.Height -= pnlSwitchOptions.Height - 3;
                    ccaaActionList.Height = tbpActivityData_ActionList.Height - 3;
                }
            }
            cmdNewActivity.Location = new Point(cmdNewActivity.Location.X, tbcActivityData.Location.Y + tbcActivityData.Height + 3);
            cmdSaveActivity.Location = new Point(cmdSaveActivity.Location.X, tbcActivityData.Location.Y + tbcActivityData.Height + 3);
        }


        private void PopulateActivityPlanDropDown()
        {
            if (InvokeRequired)
            {
                this.Invoke(new Action(() => PopulateActivityPlanDropDown_InvokeFree()));
            }
            else
            {
                PopulateActivityPlanDropDown_InvokeFree();
            }
        }

        private void PopulateActivityPlanDropDown_InvokeFree()
        {
            cmbActivityPlan.DataSource = null;
            cmbActivityPlan.Items.Clear();
            var myPlans = ActivityPlanIM.GetActivityPlanList(EnvironmentVariables.ProjectId.Value);
            if (myPlans != null)
            {
                myPlans.Insert(0, new ActivityPlan() { Id = 0, Title = "<no selection>" });
                cmbActivityPlan.DataSource = myPlans;
                cmbActivityPlan.DisplayMember = "Title";
                cmbActivityPlan.ValueMember = "Id";
            }
            if (_CurrentActivity?.ActivityItemContextId?.ActivityPlanId != null)
            {
                cmbActivityPlan.SelectedValue = _CurrentActivity.ActivityItemContextId.ActivityPlanId.Value;
                txtPlanSequenceNumber.Text = _CurrentActivity.ActivityItemContextId.ActivityPlanSequenceNumber.HasValue ?
                    _CurrentActivity.ActivityItemContextId.ActivityPlanSequenceNumber.ToString()
                    : "TBD";
            }
            else
            {
                cmbActivityPlan.SelectedValue = 0;
                txtPlanSequenceNumber.Text = "N/A";
            }
        }

        private void ValidateActivitySwitchDropDown()
        {
            if (InvokeRequired)
            {
                this.Invoke(new Action(() => ValidateActivitySwitchDropDown_InvokeFree()));
            }
            else
            {
                ValidateActivitySwitchDropDown_InvokeFree();
            }
        }

        private void ValidateActivitySwitchDropDown_InvokeFree()
        {
            cmbActivitySwitch.DataSource = null;
            cmbActivitySwitch.Items.Clear();

            int? selectedActivityPlanId = GetSelectedActivityPlanId();
            if (selectedActivityPlanId == null)
            {
                cmbActivitySwitch.DataSource = new List<ActivityItem>() { new ActivityItem() { ActivityItemContextId = null,
                    EffectiveActivitySwitch = new ActivitySwitch() { Title = "N/A" } }};
                cmbActivitySwitch.DisplayMember = "Title";
                cmbActivitySwitch.ValueMember = "ActivityItemContextId";
            }
            else
            {
                var mySwitches = ActivityIM.GetActivitySwitchList(selectedActivityPlanId.Value);
                if (mySwitches == null)
                {
                    cmbActivitySwitch.DataSource = new List<ActivityItem>() { new ActivityItem() { ActivityItemContextId = null,
                    EffectiveActivitySwitch = new ActivitySwitch() { Title = "<none available>" } }};
                    cmbActivitySwitch.DisplayMember = "Title";
                    cmbActivitySwitch.ValueMember = "ActivityItemContextId";
                }
                else
                {
                    mySwitches.Insert(0, new ActivityItem()
                    {
                        ActivityItemContextId = null,
                        EffectiveActivitySwitch = new ActivitySwitch() { Title = "<no selection>" }
                    });
                    cmbActivitySwitch.DataSource = mySwitches;
                    cmbActivitySwitch.DisplayMember = "Title";
                    cmbActivitySwitch.ValueMember = "ActivityItemContextId";
                }

                if (!_IsInitialised)
                {
                    if (_CurrentActivity.ActivityItemContextId.ParentActivitySwitchId.HasValue)
                    {
                        int targetIndex = 0;
                        foreach (var thisSwitch in mySwitches)
                        {
                            if (thisSwitch.ActivityItemContextId != null
                                && thisSwitch.ActivitySwitchId == _CurrentActivity.ActivityItemContextId.ParentActivitySwitchId
                                && thisSwitch.ActivityItemContextId.ActivityPlanSequenceNumber == _CurrentActivity.ActivityItemContextId.ActivityPlanSequenceNumber)
                            {
                                break;
                            }
                            ++targetIndex;
                        }
                        cmbActivitySwitch.SelectedIndex = targetIndex;
                    }
                    else
                    {
                        cmbActivitySwitch.SelectedIndex = 0;
                    }
                }
                else
                {
                    cmbActivitySwitch.SelectedIndex = 0;
                }
            }
        }


        private void ValidateActivityParentDropDown()
        {
            if (InvokeRequired)
            {
                this.Invoke(new Action(() => ValidateActivityParentDropDown_InvokeFree()));
            }
            else
            {
                ValidateActivityParentDropDown_InvokeFree();
            }
        }

        private void ValidateActivityParentDropDown_InvokeFree()
        {
            cmbParentActivity.DataSource = null;
            cmbParentActivity.Items.Clear();

            int? selectedActivityPlanId = GetSelectedActivityPlanId();
            if (selectedActivityPlanId == null)
            {
                cmbParentActivity.DataSource = new List<ActivityItem>() { new ActivityItem() { ActivityItemContextId = null,
                    EffectiveActivity = new Activity() { ActivityName = "N/A" } }};
                cmbParentActivity.DisplayMember = "Title";
                cmbParentActivity.ValueMember = "ActivityItemContextId";
            }
            else
            {
                var myActivities = ActivityIM.GetActivityList(p_projectId: EnvironmentVariables.ProjectId.Value, p_activityPlanId: selectedActivityPlanId);
                if (myActivities == null)
                {
                    cmbParentActivity.DataSource = new List<ActivityItem>() { new ActivityItem() { ActivityItemContextId = null,
                    EffectiveActivity = new Activity() { ActivityName = "<none available>" } }};
                    cmbParentActivity.DisplayMember = "Title";
                    cmbParentActivity.ValueMember = "ActivityItemContextId";
                }
                else
                {
                    myActivities.Insert(0, new ActivityItem()
                    {
                        ActivityItemContextId = null,
                        EffectiveActivity = new Activity() { ActivityName = "<no selection>" }
                    });
                    cmbParentActivity.DataSource = myActivities;
                    cmbParentActivity.DisplayMember = "Title";
                    cmbParentActivity.ValueMember = "ActivityItemContextId";
                }
                if (!_IsInitialised)
                {
                    if (_CurrentActivity.ActivityItemContextId.ParentActivityId.HasValue)
                    {
                        int targetIndex = 0;
                        foreach (var thisActivity in myActivities)
                        {
                            if (thisActivity.ActivityItemContextId != null
                                && thisActivity.ActivityId == _CurrentActivity.ActivityItemContextId.ParentActivityId
                                && thisActivity.ActivityItemContextId.ActivityPlanSequenceNumber == _CurrentActivity.ActivityItemContextId.ActivityPlanSequenceNumber)
                            {
                                break;
                            }
                            ++targetIndex;
                        }
                        cmbParentActivity.SelectedIndex = targetIndex;
                    }
                    else
                    {
                        cmbParentActivity.SelectedIndex = 0;
                    }
                }
                else
                {
                    cmbParentActivity.SelectedIndex = 0;
                }
            }
        }


        private void InitialiseDynamicParameterUpdateControls()
        {
            if (InvokeRequired)
            {
                this.Invoke(new Action(() => InitialiseDynamicParameterUpdateControls_InvokeFree()));
            }
            else
            {
                InitialiseDynamicParameterUpdateControls_InvokeFree();
            }
        }

        private void InitialiseDynamicParameterUpdateControls_InvokeFree()
        {
            ValidateDynamicParameterUpdateControls(false);

            dyn_ParameterElementIdentifier.Items.Clear();
        }

        private void ValidateDynamicParameterUpdateControls(bool p_isVisible, int? p_rowIndex = null, int columnIndex = 0)
        {
            if (InvokeRequired)
            {
                this.Invoke(new Action(() => ValidateDynamicParameterUpdateControls_InvokeFree(p_isVisible, p_rowIndex, columnIndex)));
            }
            else
            {
                ValidateDynamicParameterUpdateControls_InvokeFree(p_isVisible, p_rowIndex, columnIndex);
            }
        }

        private void ValidateDynamicParameterUpdateControls_InvokeFree(bool p_isVisible, int? p_rowIndex = null, int columnIndex = 0)
        {
            var selectedColumn = dgvParameterMapping.Columns[columnIndex];

            if (p_isVisible)
            {
                dyn_ParameterElementIdentifier.Top = dgvParameterMapping.GetCellDisplayRectangle(dgvParameterMapping.Rows[p_rowIndex.Value].Cells["MappedValue"].ColumnIndex,
                    p_rowIndex.Value, false).Top + dgvParameterMapping.Top;
                dyn_ParameterElementIdentifier.Left = dgvParameterMapping.GetCellDisplayRectangle(dgvParameterMapping.Rows[p_rowIndex.Value].Cells["MappedValue"].ColumnIndex,
                        p_rowIndex.Value, false).Left + dgvParameterMapping.Left;
                dyn_ParameterElementIdentifier.Width = dgvParameterMapping.Columns["MappedValue"].Width;
                dyn_ParameterElementIdentifier.Height = dgvParameterMapping.Rows[p_rowIndex.Value].Height;

            }
            dyn_ParameterElementIdentifier.Visible = p_isVisible;
            if (p_isVisible)
            {
                dyn_ParameterElementIdentifier.BringToFront();
            }

            switch (selectedColumn.Name)
            {
                case "MappedValue":
                    dyn_ParameterElementIdentifier.Focus();
                    dyn_ParameterElementIdentifier.Text = dgvParameterMapping.Rows[p_rowIndex.Value].Cells["MappedValue"].Value == null
                        ? string.Empty
                        : dgvParameterMapping.Rows[p_rowIndex.Value].Cells["MappedValue"].Value.ToString();
                    break;

            }
            _SelectedParameterUpdateRowIndex = p_rowIndex;

        }


        private void PopulateActivityDetailControls()
        {
            if (InvokeRequired)
            {
                this.Invoke(new Action(() => PopulateActivityDetailControls_InvokeFree()));
            }
            else
            {
                PopulateActivityDetailControls_InvokeFree();
            }
        }


        private void PopulateActivityDetailControls_InvokeFree()
        {
            txtActivityId.Text = string.Empty;
            cmbActivityVersion.Text = string.Empty;
            cmbActivity.Text = string.Empty;
            cmbActivityRule.Text = string.Empty;
            cmbActivityRuleIdentifier.Text = string.Empty;
            if (_CurrentActivity == null || _CurrentActivity.EffectiveActivity == null)
            {
                //EnableDisableControls(false);
            }
            else
            {
                // EnableDisableControls(true);
                txtActivityId.Text = _CurrentActivity.ActivityItemContextId != null && _CurrentActivity.ActivityItemContextId.ActivityId.HasValue
                    ? _CurrentActivity.ActivityItemContextId.ActivityId.ToString() : "TBD";
                cmbActivityVersion.Text = _CurrentActivity.EffectiveActivity.EffectiveVersion == null ? "Any" : _CurrentActivity.EffectiveActivity.EffectiveVersion.VersionNumber;
                cmbActivity.Text = _CurrentActivity.EffectiveActivity.ActivityName;
                cmbActivityRule.Text = _CurrentActivity.EffectiveActivity.EffectiveRule == null ? string.Empty : _CurrentActivity.EffectiveActivity.EffectiveRule.Title;
                cmbActivityRuleIdentifier.Text = _CurrentActivity.EffectiveActivity.OperationalData != null && !string.IsNullOrEmpty(_CurrentActivity.EffectiveActivity.OperationalData.ActivityRuleIdentifier)
                    ? _CurrentActivity.EffectiveActivity.OperationalData.ActivityRuleIdentifier : string.Empty;

                ValidateActivityFunctionDisplay();

            }
            ValidateActivityControls();
        }


        private void ValidateActivityFunctionDisplay()
        {
            if (InvokeRequired)
            {
                this.Invoke(new Action(() => ValidateActivityFunctionDisplay_InvokeFree()));
            }
            else
            {
                ValidateActivityFunctionDisplay_InvokeFree();
            }
        }


        private void ValidateActivityFunctionDisplay_InvokeFree()
        {
            if (_CurrentActivity.ActivityItemType == ActivityItemTypeEnum.Activity_ResultBased
                || _CurrentActivity.ActivityItemType == ActivityItemTypeEnum.Activity_Verification)
            {
                _CurrentFunction = _CurrentActivity.EffectiveActivity.MyFunctionUsage.MyFunction;
                lblFunctionName.Text = _CurrentFunction.FunctionName;
                if (!tbcActivityData.TabPages.Contains(tbpActivityData_FunctionParameterMapping))
                {
                    tbcActivityData.TabPages.Add(tbpActivityData_FunctionParameterMapping);
                }
                PopulateParameterUpdateGrid();
            }
            else
            {
                lblFunctionName.Text = "Nil";
                if (tbcActivityData.TabPages.Contains(tbpActivityData_FunctionParameterMapping))
                {
                    tbcActivityData.TabPages.Remove(tbpActivityData_FunctionParameterMapping);
                }
            }
            PopulateActivityActionList(_CurrentActivity.EffectiveActivity.FunctionalData?.ActionList);
        }

        //private void EnableDisableControls(bool p_isEnabled)
        //{
        //    if (InvokeRequired)
        //    {
        //        this.Invoke(new Action(() => EnableDisableControls_InvokeFree(p_isEnabled)));
        //    }
        //    else
        //    {
        //        EnableDisableControls_InvokeFree(p_isEnabled);
        //    }
        //}

        //private void EnableDisableControls_InvokeFree(bool p_isEnabled)
        //{
        //    txtActivityId.Enabled = p_isEnabled;
        //    cmbActivityVersion.Enabled = p_isEnabled;
        //    cmbActivity.Enabled = p_isEnabled;
        //    cmbActivityRule.Enabled = p_isEnabled;
        //    cmbActivityRuleIdentifier.Enabled = p_isEnabled;
        //    ccaaActionList.Enabled = p_isEnabled;
        //    cmdTestActivityRuleIdentifier.Enabled = p_isEnabled;
        //    cmdDiscoverActivityRule.Enabled = p_isEnabled;
        //    cmdTestActivityRule.Enabled = p_isEnabled;
        //    dgvParameterMapping.Enabled = p_isEnabled;
        //    cmbActivityPlan.Enabled = p_isEnabled;
        //    txtPlanSequenceNumber.Enabled = p_isEnabled;
        //    cmbActivitySwitch.Enabled = p_isEnabled;
        //    cmbParentActivity.Enabled = p_isEnabled;
        //    txtNestingSequenceNumber.Enabled = p_isEnabled;
        //    cmbSwitchConditional.Enabled = p_isEnabled;
        //    chkValidatingActivity.Enabled = p_isEnabled;
        //}


        private void PopulateActivityActionList(SortedDictionary<long, ActivityAction> p_actionList)
        {
            if (InvokeRequired)
            {
                this.Invoke(new Action(() => PopulateActivityActionList_InvokeFree(p_actionList)));
            }
            else
            {
                PopulateActivityActionList_InvokeFree(p_actionList);
            }
        }


        private void PopulateActivityActionList_InvokeFree(SortedDictionary<long, ActivityAction> p_actionList)
        {
            ccaaActionList.Initialise(_CurrentActivity?.ActivityItemContextId, p_actionList);

            if (ActivityIsResultBased)
            {
                PopulateDynamicParameterUpdateControls();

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
            cmbActivityRuleIdentifier.DataSource = null;
            cmbActivityRuleIdentifier.DataSource = p_identfierList;
        }


        private Activity GetActivityFromUI()
        {
            Activity r_activity = new Activity();
            r_activity.ActivityName = cmbActivity.Text;
            if (r_activity.EffectiveRule == null)
            {
                r_activity.EffectiveRule = new ActivityRule();
            }
            if (cmbActivityRule.SelectedValue != null)
            {
                r_activity.EffectiveRule = ActivityRuleIM.ReadRule((int)cmbActivityRule.SelectedValue);
            }
            r_activity.EffectiveVersion = (DefineMe.Version)(cmbActivityVersion.SelectedItem);
            if (r_activity.OperationalData == null)
            {
                r_activity.OperationalData = new DefineMe.Data.ActivityOperationalData();
            }
            r_activity.OperationalData.ActivityRuleIdentifier = cmbActivityRuleIdentifier.Text;
            //if (chkUseTrigger.Checked)
            //{
            //    if (r_activity.OperationalData.ParentTrigger == null)
            //    {
            //        r_activity.OperationalData.ParentTrigger = new ActivityTrigger();
            //    }
            //    r_activity.OperationalData.ParentTrigger.LaunchElementIdentifier = cmbLaunchElement.Text;
            //}
            //else
            //{
            //    r_activity.OperationalData.ParentTrigger = null;
            //}
            if (ActivityIsResultBased)
            {
                //_CurrentFunction.InputParameters = BuildFunctionParametersFromParameterGrid();
                r_activity.MyFunctionUsage = new InbuiltFunctionUsage()
                {
                    MyFunction = _CurrentFunction,
                    ParameterMapping = GetActivityFunctionParameterMapping()
                };
            }

            if (r_activity.FunctionalData == null)
            {
                r_activity.FunctionalData = new DefineMe.Data.ActivityFunctionalData();
            }
            r_activity.FunctionalData.ActionList = ccaaActionList.ResultingActivityActionList;

            return r_activity;
        }


        private Dictionary<string, string> GetActivityFunctionParameterMapping()
        {
            Dictionary<string, string> r_mappedList = new Dictionary<string, string>();

            foreach (DataGridViewRow myRow in dgvParameterMapping.Rows)
            {
                string myParameterName = ConversionHelper.ObjToString(myRow.Cells["ParameterName"].Value);
                string myMappedValue = ConversionHelper.ObjToString(myRow.Cells["MappedValue"].Value);
                if (!string.IsNullOrEmpty(myParameterName) && !string.IsNullOrEmpty(myMappedValue))
                {
                    r_mappedList.Add(myParameterName, myMappedValue);
                }
            }

            return r_mappedList;
        }


        private void CmdDiscoverActivityRule_Click(object sender, EventArgs e)
        {
            try
            {
                ActivityRule selectedRule = null;
                if (cmbActivityRule.SelectedValue != null)
                {
                    selectedRule = ActivityRuleIM.ReadRule((int)cmbActivityRule.SelectedValue);
                }

                dlgActivityRuleDefinition myRuleDefinition = new dlgActivityRuleDefinition(selectedRule);
                myRuleDefinition.HighlightElementSelected += MyRuleDefinition_HighlightElementSelected;
                myRuleDefinition.AbortAutomationRequested += MyRuleDefinition_AbortAutomationRequested;
                myRuleDefinition.RediscoverSelected += Generic_RediscoverRequested;
                myRuleDefinition.TestRuleRequested += MyRuleDefinition_TestRuleRequested;
                myRuleDefinition.ShowDialog();
                if (_CurrentActivity != null && myRuleDefinition.DefinedRule != null)
                {
                    InitialiseActivityRuleDropDown(false);
                    _CurrentActivity.EffectiveActivity.EffectiveRule = myRuleDefinition.DefinedRule;
                }
            }
            catch (Exception ex)
            {
                ShowErrorMessage(ex.Message);
            }

        }

        private void MyRuleDefinition_HighlightElementSelected(object sender, CustomProcessRequestEventArgs e)
        {
            HighlightElementSelected?.Invoke(this, e);
        }

        private void MyRuleDefinition_AbortAutomationRequested(object sender, CustomProcessRequestEventArgs e)
        {
            AbortAutomationRequested?.Invoke(this, e);
        }

        private void Generic_RediscoverRequested(object sender, CustomProcessRequestEventArgs e)
        {
            RediscoverSelected?.Invoke(this, e);
        }

        private void MyRuleDefinition_TestRuleRequested(object sender, CustomProcessRequestEventArgs e)
        {
            if (e.TestTypeRequested == TestTypeEnum.ActivityElements)
            {
                e.EffectiveIdentifier = cmbActivityRuleIdentifier.Text;
                TestActivityRuleIdentifierRequested?.Invoke(this, e);
            }
            else if (e.TestTypeRequested == TestTypeEnum.ElementRule)
            {
                e.EffectiveIdentifier = cmbActivityRuleIdentifier.Text;
                TestElementRuleRequested?.Invoke(this, e);
            }
            else
            {
                TestActivityRuleRequested?.Invoke(this, e);
            }

        }


        private void ShowErrorMessage(string p_message)
        {
            ShowErrorRequested?.Invoke(this, new MessagingEventArgs() { ErrorMessage = p_message });
        }


        private void Dyn_ParameterElementIdentifier_KeyDown(object sender, KeyEventArgs e)
        {
            switch (e.KeyCode)
            {
                case Keys.Enter:
                    CommitChangesToDynamicParameterUpdateControls();
                    _SelectedParameterUpdateRowIndex = null;
                    ValidateDynamicParameterUpdateControls(false);
                    break;
                case Keys.Escape:
                    _SelectedParameterUpdateRowIndex = null;
                    ValidateDynamicParameterUpdateControls(false);
                    break;

            }
        }


        private void CommitChangesToDynamicParameterUpdateControls()
        {
            dgvParameterMapping.Rows[_SelectedParameterUpdateRowIndex.Value].Cells["MappedValue"].Value = dyn_ParameterElementIdentifier.Text;
        }




        private void CmdNewActivity_Click(object sender, EventArgs e)
        {
            _ActivityEditMode = ActivityEditModeEnum.New;

            CreateNewActivity();

        }

        private void CmdSaveActivity_Click(object sender, EventArgs e)
        {
            UpdateActiveActivityFromUI();

        }


        private void UpdateActiveActivityFromUI()
        {

            if (_CurrentActivity != null)
            {
                Activity myActivity = GetActivityFromUI();
                _CurrentActivity.ActivityItemContextId = GetActivityContextFromUI();
                ActivityIM.SaveActivity(EnvironmentVariables.ProjectId.Value, _CurrentActivity.ActivityItemContextId, myActivity);
                myActivity = ActivityIM.GetActivity(_CurrentActivity.ActivityItemContextId).EffectiveActivity;
                _CurrentActivity.EffectiveActivity = myActivity;
                PopulateControls();
                ActivityUpdated?.Invoke(this, null);

            }
        }

        private ActivityItemContextIdentifier GetActivityContextFromUI()
        {
            ActivityItemContextIdentifier r_context = new ActivityItemContextIdentifier();
            r_context.ActivityId = _CurrentActivity != null ? _CurrentActivity.ActivityId
                : cmbActivity.SelectedValue != null
            ? (int?)cmbActivity.SelectedValue
            : null;
            r_context.ActivityPlanId = GetSelectedActivityPlanId();
            r_context.ActivityPlanSequenceNumber = txtPlanSequenceNumber.Text.Length > 0 && txtPlanSequenceNumber.Text != "N/A"
                ? (int?)ConversionHelper.ObjToInteger(txtPlanSequenceNumber.Text)
                : null;
            r_context.ActivitySwitchConditional = GetActivitySwitchConditionalFromUI();
            r_context.ParentActivitySwitchId = cmbActivitySwitch.SelectedValue != null
                ? ((ActivityItem)cmbActivitySwitch.SelectedValue).ActivitySwitchId
                : null;
            r_context.NestingSequenceNumber = txtNestingSequenceNumber.Text.Length > 0 && txtNestingSequenceNumber.Text != "N/A"
                ? (int?)ConversionHelper.ObjToInteger(txtNestingSequenceNumber.Text)
                : null;

            r_context.ParentActivityId = cmbParentActivity.SelectedValue != null
                ? ((ActivityItemContextIdentifier)cmbParentActivity.SelectedValue).ActivityId
                : null;
            if (_CurrentActivity?.ActivityItemContextId != null)
            {
                r_context.ParentActionSequenceNumber = _CurrentActivity.ActivityItemContextId.ParentActionSequenceNumber;
                r_context.BranchLevel = _CurrentActivity.ActivityItemContextId.BranchLevel;
            }
            return r_context;
        }


        private bool? GetActivitySwitchConditionalFromUI()
        {
            bool? r_conditional = null;

            if (cmbActivitySwitch.SelectedIndex > 0)
            {
                if (cmbActivitySwitch.Text == "True")
                {
                    r_conditional = true;
                }
                else if (cmbActivitySwitch.Text == "False")
                {
                    r_conditional = false;
                }
            }
            return r_conditional;
        }


        private void CmbActivityRule_SelectedIndexChanged(object sender, EventArgs e)
        {
            PopulateActivityActionList(null);
            ValidateActivityControls();
        }

        private void CmbActivityRuleIdentifier_SelectedIndexChanged(object sender, EventArgs e)
        {
            PopulateActivityActionList(null);
            ValidateActivityControls();

        }


        private void PopulateDynamicParameterUpdateControls()
        {
            if (InvokeRequired)
            {
                this.Invoke(new Action(() => PopulateDynamicParameterUpdateControls_InvokeFree()));
            }
            else
            {
                PopulateDynamicParameterUpdateControls_InvokeFree();
            }
        }

        private void PopulateDynamicParameterUpdateControls_InvokeFree()
        {
            dyn_ParameterElementIdentifier.Items.Clear();
            dyn_ParameterElementIdentifier.Items.Add(string.Empty);

            if (_CurrentActivity?.EffectiveActivity?.FunctionalData?.ActionList != null)
            {
                foreach (var myActionItem in _CurrentActivity.EffectiveActivity.FunctionalData.ActionList.Values)
                {
                    if (myActionItem.ActionType == ActivityActionTypeEnum.ScalarData)
                    {
                        if (!string.IsNullOrEmpty(((ActivityScalarDataAction)myActionItem).ActionDataTag.TagName))
                        {
                            dyn_ParameterElementIdentifier.Items.Add(((ActivityScalarDataAction)myActionItem).ActionDataTag.TagName);
                        }
                    }
                }
            }

        }

        private void PopulateParameterUpdateGrid()
        {
            if (InvokeRequired)
            {
                this.Invoke(new Action(() => PopulateParameterUpdateGrid_InvokeFree()));
            }
            else
            {
                PopulateParameterUpdateGrid_InvokeFree();
            }
        }

        private void PopulateParameterUpdateGrid_InvokeFree()
        {
            dgvParameterMapping.Rows.Clear();
            if (_CurrentFunction != null && _CurrentFunction.ParameterList != null)
            {
                foreach (var myParameterItem in _CurrentFunction.ParameterList)
                {
                    int rowIndex = dgvParameterMapping.Rows.Add();
                    dgvParameterMapping.Rows[rowIndex].Cells["ParameterName"].Value = myParameterItem;
                    if (_CurrentActivity?.EffectiveActivity?.MyFunctionUsage?.ParameterMapping != null
                        && _CurrentActivity.EffectiveActivity.MyFunctionUsage.ParameterMapping.ContainsKey(myParameterItem))
                    {
                        dgvParameterMapping.Rows[rowIndex].Cells["MappedValue"].Value = _CurrentActivity.EffectiveActivity.MyFunctionUsage.ParameterMapping[myParameterItem];
                    }
                }
            }
        }

        private void DgvParameterMapping_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (_SelectedParameterUpdateRowIndex.HasValue)
            {
                CommitChangesToDynamicParameterUpdateControls();
            }
            int rowIndex = e.RowIndex;
            if (rowIndex < 0)
            {
                rowIndex = dgvParameterMapping.Rows.Add();
            }

            ValidateDynamicParameterUpdateControls(true, rowIndex, e.ColumnIndex);
        }



        private void LnkFunction_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            var myFunctionDialog = new dlgFunction();
            myFunctionDialog.TestAlgorithmRequested += MyFunctionDialog_TestAlgorithmRequested;

            myFunctionDialog.Initialise(_CurrentFunction);
            myFunctionDialog.ShowDialog();
            if (myFunctionDialog.DefinedFunction != null)
            {
                if (_CurrentFunction == null || myFunctionDialog.DefinedFunction.FunctionId != _CurrentFunction.FunctionId)
                {
                    _CurrentActivity.EffectiveActivity.MyFunctionUsage = new InbuiltFunctionUsage()
                    {
                        MyFunction = myFunctionDialog.DefinedFunction
                    };
                }
            }
            else
            {
                _CurrentActivity.EffectiveActivity.MyFunctionUsage = null;
                _CurrentFunction = null;
            }
            ValidateActivityFunctionDisplay();
        }


        private void MyFunctionDialog_TestAlgorithmRequested(object sender, CustomProcessRequestEventArgs e)
        {
            TestAlgorithmRequested?.Invoke(sender, e);
        }


        private void CmdTestActivityRule_Click(object sender, EventArgs e)
        {
            try
            {
                TestActivityRuleRequested?.Invoke(sender, new CustomProcessRequestEventArgs()
                {
                    TestingActivityRule = ActivityRuleIM.ReadRule((int)cmbActivityRule.SelectedValue),
                    CustomEventHandler = OnTestActivityRuleCompleted
                });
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

        private void CmdActivityRuleIdentifierTest_Click(object sender, EventArgs e)
        {
            TestActivityRuleIdentifierRequested?.Invoke(sender, new CustomProcessRequestEventArgs()
            {
                TestingActivityRule = ActivityRuleIM.ReadRule((int)cmbActivityRule.SelectedValue),
                EffectiveIdentifier = cmbActivityRuleIdentifier.Text,
               CustomEventHandler = OnTestActivityRuleIdentifierCompleted
            });
        }


        public void OnTestActivityRuleIdentifierCompleted(object sender, CustomAutomationEventArgs e)
        {
            var myTestResult = new RuleTestResultDetail();
            List<string> identfierList = null;

            if (e.ExecutionResult.IsSuccess)
            {
                if (e.ExecutionResult.DataListResult != null)
                {
                    identfierList = new List<string>();
                    foreach (var thisDataItem in e.ExecutionResult.DataListResult)
                    {
                        identfierList.Add(thisDataItem.ElementIdentifierDetail.ElementIdentifier);
                    }
                    myTestResult.ElementList = e.ExecutionResult.DataListResult;
                }
                else
                {
                    identfierList = e.ExecutionResult.IdentifierListResult;
                }
            }
            else
            {
                myTestResult.errorMsg = e.ExecutionResult.ErrorMessage;
                ShowErrorMessage(e.ExecutionResult.ErrorMessage);
            }
            if (identfierList == null)
            {
                myTestResult.ScopeIsValid = false;
            }
            else
            {
                myTestResult.ScopeIsValid = true;
                myTestResult.ActivityRuleIdentifierList = identfierList;
            }
            myTestResult.TestType = TestTypeEnum.ActivityScope;
            if (string.IsNullOrEmpty(myTestResult.errorMsg))
            {
                var myRuleTest = new dlgRuleTestResult(myTestResult);
                myRuleTest.ShowDialog();

                if (myRuleTest.SelectedIdentifiers?.ElementList?.Count > 0)
                {
                    if (_CurrentActivity == null)
                    {
                        _CurrentActivity = new ActivityItem();
                    }
                    _CurrentActivity.EffectiveActivity.MergeDataList(myRuleTest.SelectedIdentifiers.ElementList);
                    if (ActivityIsResultBased)
                    {
                        PopulateDynamicParameterUpdateControls();
                    }
                    ccaaActionList.Initialise(_CurrentActivity.ActivityItemContextId, _CurrentActivity.EffectiveActivity.FunctionalData?.ActionList);
                }

            }
        }


        internal void ShowActiveBreakpoint(BreakpointSetting p_breakpoint)
        {
            ccaaActionList.ShowActiveBreakpoint(p_breakpoint);
        }


        private void cmbActivityPlan_SelectionChangeCommitted(object sender, EventArgs e)
        {
            ValidateActivitySwitchDropDown();
            ValidateActivityParentDropDown();
        }


        private void cmbActivitySwitch_SelectionChangeCommitted(object sender, EventArgs e)
        {
            ValidateSwitchOptions();
        }


        private void cmbActivity_SelectionChangeCommitted(object sender, EventArgs e)
        {
            _ActivityEditMode = ActivityEditModeEnum.EditNoPlan;
            ValidateActivityControls();
            _CurrentActivity = ActivityIM.GetActivity(new ActivityItemContextIdentifier()
            {
                ActivityId = (int?)cmbActivity.SelectedValue
            });
            PopulateControls();
        }

        private void ValidateActivityControls()
        {
            if (InvokeRequired)
            {
                this.Invoke(new Action(() => ValidateActivityControls_InvokeFree()));
            }
            else
            {
                ValidateActivityControls_InvokeFree();
            }
        }


        private void ValidateActivityControls_InvokeFree()
        {
            cmbActivityPlan.Enabled = false;
            txtPlanSequenceNumber.Enabled = false;
            cmbActivitySwitch.Enabled = false;
            cmbParentActivity.Enabled = false;
            txtNestingSequenceNumber.Enabled = false;
            cmbSwitchConditional.Enabled = false;
            chkValidatingActivity.Enabled = false;
            cmbActivityRule.Enabled = cmbActivity.Text != string.Empty;
            cmbActivityRuleIdentifier.Enabled = cmbActivity.Text != string.Empty;
            cmdTestActivityRule.Enabled = cmbActivityRule.Text != string.Empty;
            cmdTestActivityRuleIdentifier.Enabled = cmbActivityRule.Text != string.Empty;
            switch (_ActivityEditMode)
            {
                case ActivityEditModeEnum.EditFromPlan:
                    {
                    }
                    break;
                default:
                    {
                        cmbActivityPlan.SelectedValue = 0;
                        txtPlanSequenceNumber.Text = "N/A";
                        txtNestingSequenceNumber.Text = "N/A";
                        txtParentNestingSequenceNumber.Text = "N/A";
                        txtBranchLevel.Text = "Root";
                        ValidateSwitchOptions();
                    }
                    break;
            }
        }

        internal void SetHeaderBackColor(Color p_color)
        {
            pnlHeader.BackColor = p_color;

        }
    }

    public enum ActivityEditModeEnum
    {
        New,
        EditFromPlan,
        EditNoPlan

    }
}
