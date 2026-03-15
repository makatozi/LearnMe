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
    public partial class ccScalarDataAction : UserControl
    {
        public event ActivityActionNotificationHandler RemoveActionRequested;
        public event ActivityActionNotificationHandler PositionUpdateRequested;
        //public event MessagingHandler ErrorRaised;
        public event MessagingHandler MessageReceived;
        public event IsUpdatedHandler BreakpointUpdated;
        public event IsUpdatedHandler EnsureVisibleRequested;
        public event IsUpdatedHandler ActionDisabled;
        public event IsUpdatedHandler RightMouseClicked;

        private int _width = 70;
        private int _height = 80;
        private ActivityScalarDataAction _CurrentActivityScalarDataAction;
        public ActivityScalarDataAction ResultingActivityAction
        {
            get
            {
                _CurrentActivityScalarDataAction.VerificationDetail = null;
                if (_CurrentActivityScalarDataAction.ActionDataTag == null)
                {
                    _CurrentActivityScalarDataAction.ActionDataTag = new DefineMe.Data.DataItemTag()
                    {
                        MyDataItem = new DataItem()
                        {
                            ElementIdentifierDetail = new ElementIdentifierKey()
                        }
                    };
                }
                _CurrentActivityScalarDataAction.ActionDataTag.MyDataItem.ScalarValue = null;
                _CurrentActivityScalarDataAction.ActionDataTag.MyDataItem.TabularValue = null;
                _CurrentActivityScalarDataAction.NominatedElementRuleUsageRuleAlias = cmbElementUsageRuleAlias.Text;
                _CurrentActivityScalarDataAction.IsEnabled = pbxActionEnabled.Visible;
                _CurrentActivityScalarDataAction.IsBreakpoint = pbxBreakpoint.Visible;
                _CurrentActivityScalarDataAction.ActionDataTag.MyDataItem.ElementIdentifierDetail.ElementIdentifier = cmbIdentifier.Text;
                _CurrentActivityScalarDataAction.ActionDataTag.MyDataItem.DataType = (DataTypeEnum)Enum.Parse(typeof(DataTypeEnum), cmbDataType.Text);
                _CurrentActivityScalarDataAction.ActionDataTag.MyDataItem.ControlType = (InputGroupTypeEnum)Enum.Parse(typeof(InputGroupTypeEnum), cmbControlType.Text);
                _CurrentActivityScalarDataAction.ProcessMode = (ProcessModeEnum)Enum.Parse(typeof(ProcessModeEnum), cmbProcessMode.Text);
                switch (_CurrentActivityScalarDataAction.ActionDataTag.MyDataItem.ControlType)
                {
                    case InputGroupTypeEnum.TextEntry:
                    case InputGroupTypeEnum.TextInputSelect:
                        {
                            _CurrentActivityScalarDataAction.ActionDataTag.MyDataItem.ScalarValue = new ScalarData();
                            if ((DataTypeEnum)Enum.Parse(typeof(DataTypeEnum), cmbDataType.Text) == DataTypeEnum.Date)
                            {
                                _CurrentActivityScalarDataAction.ActionDataTag.MyDataItem.ScalarValue.DateValue = dtpValue_DatePicker.Value;
                            }
                            else
                            {
                                _CurrentActivityScalarDataAction.ActionDataTag.MyDataItem.ScalarValue.TextValue = txtValue_TextEntry.Text;
                            }
                        }
                        break;
                    case InputGroupTypeEnum.SingleSelect:
                        {
                            _CurrentActivityScalarDataAction.ActionDataTag.MyDataItem.ScalarValue = new ScalarData();
                            _CurrentActivityScalarDataAction.ActionDataTag.MyDataItem.ScalarValue.TextValue = cmbValue_SingleSelect.Text;
                        }
                        break;
                    case InputGroupTypeEnum.MultiSelect:
                    case InputGroupTypeEnum.ListMultiSelect:
                        {
                            //if (clbValue_MultiSelect.CheckedItems.Count > 0)
                            //{
                            //    TabularData myTabularValue = new TabularData();
                            //    ColumnIdentity myColumnIdentity = new ColumnIdentity() { ColumnNumber = 1 };
                            //    myTabularValue.AddColumn(myColumnIdentity, DataTypeEnum.Text);
                            //    foreach (var myCheckedItem in clbValue_MultiSelect.CheckedItems)
                            //    {
                            //        Dictionary<ColumnIdentity, DataItem> myRowItem = new Dictionary<ColumnIdentity, DataItem>();
                            //        myRowItem.Add(myColumnIdentity, new DataItem() { ScalarValue = new ScalarData() { TextValue = myCheckedItem.ToString() } });
                            //        myTabularValue.AddRow(myRowItem);
                            //    }
                            //    _CurrentActivityScalarDataAction.ActionDataTag.MyDataItem.TabularValue = myTabularValue;
                            //}
                        }
                        break;
                }
                if (cmbVerificationType.Text.Length > 0)
                {
                    _CurrentActivityScalarDataAction.VerificationDetail = new Verification();
                    _CurrentActivityScalarDataAction.VerificationDetail.VerificationTypeDetail.VerificationTypeId = (int?)cmbVerificationType.SelectedValue;
                    _CurrentActivityScalarDataAction.VerificationDetail.ValueAgainst = new ScalarData() { TextValue = txtVerifyValue.Text };
                }

                return _CurrentActivityScalarDataAction;
            }
        }



        public int CalculatedHeight
        {
            get
            {
                return 150;
            }
        }

        public ccScalarDataAction()
        {
            InitializeComponent();
        }


        public void Initialise(ActivityAction p_activityAction = null)
        {
            p_activityAction.ResultUpdated -= P_activityAction_ResultUpdated;
            p_activityAction.ResultUpdated += P_activityAction_ResultUpdated;

            InitialiseControls();
            if (p_activityAction != null && p_activityAction is ActivityScalarDataAction)
            {

                _CurrentActivityScalarDataAction = (ActivityScalarDataAction)p_activityAction;
            }
            else
            {
                ShowErrorMessage("Error initializing Action");
                _CurrentActivityScalarDataAction = new ActivityScalarDataAction()
                {
                    ActionResultDetail = p_activityAction.ActionResultDetail,
                    ActionType = p_activityAction.ActionType,
                    IsBreakpoint = p_activityAction.IsBreakpoint,
                    IsEnabled = p_activityAction.IsEnabled,
                    ProcessMode = p_activityAction.ProcessMode,
                    SequenceNumber = p_activityAction.SequenceNumber
                };
            }

            PopulateControls();
        }

        public void UpdateSequenceNumber(long p_sequenceNumber)
        {
            if (InvokeRequired)
            {
                this.Invoke(new Action(() => UpdateSequenceNumber_InvokeFree(p_sequenceNumber)));
            }
            else
            {
                UpdateSequenceNumber_InvokeFree(p_sequenceNumber);
            }

        }

        public void UpdateSequenceNumber_InvokeFree(long p_sequenceNumber)
        {
            if (_CurrentActivityScalarDataAction != null)
            {
                _CurrentActivityScalarDataAction.SequenceNumber = p_sequenceNumber;
                lblSequenceNumber.Text = p_sequenceNumber.ToString();
            }
        }


        private void P_activityAction_ResultUpdated(object sender, CustomEventArgs e)
        {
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
                this.Invoke(new Action(() => InitialiseControls_InvokeFree()));
            }
            else
            {
                InitialiseControls_InvokeFree();
            }
        }

        private void InitialiseControls_InvokeFree()
        {
            cmbIdentifier.Items.Clear();

            InitialiseDataTypeDropDown();
            InitialiseControlTypeDropDown();
            InitialiseProcessModeDropDown();
            ValidateValueInputControls();
            InitialiseVerificationControls();
            InitialiseResultControls();
            InitialiseMiscControls();
        }

        private void ValidateValueInputControls()
        {
            if (InvokeRequired)
            {
                this.Invoke(new Action(() => ValidateValueInputControls_InvokeFree()));
            }
            else
            {
                ValidateValueInputControls_InvokeFree();
            }
        }

        private void ValidateValueInputControls_InvokeFree()
        {
            txtValue_TextEntry.Location = cmbValue_SingleSelect.Location;
            dtpValue_DatePicker.Location = cmbValue_SingleSelect.Location;
            clbValue_MultiSelect.Location = cmbValue_SingleSelect.Location;
            if (_CurrentActivityScalarDataAction == null)
            {
                txtValue_TextEntry.Visible = true;
                cmbValue_SingleSelect.Visible = false;
                dtpValue_DatePicker.Visible = false;
                clbValue_MultiSelect.Visible = false;
            }
            else
            {
                switch ((InputGroupTypeEnum)Enum.Parse(typeof(InputGroupTypeEnum), cmbControlType.Text))
                {
                    case InputGroupTypeEnum.TextEntry:
                        {
                            if ((DataTypeEnum)Enum.Parse(typeof(DataTypeEnum), cmbDataType.Text) == DataTypeEnum.Date)
                            {
                                txtValue_TextEntry.Visible = false;
                                cmbValue_SingleSelect.Visible = false;
                                dtpValue_DatePicker.Visible = true;
                                clbValue_MultiSelect.Visible = false;
                            }
                            else
                            {
                                txtValue_TextEntry.Visible = true;
                                cmbValue_SingleSelect.Visible = false;
                                dtpValue_DatePicker.Visible = false;
                                clbValue_MultiSelect.Visible = false;
                            }
                        }
                        break;
                    case InputGroupTypeEnum.SingleSelect:
                        {
                            txtValue_TextEntry.Visible = false;
                            cmbValue_SingleSelect.Visible = true;
                            dtpValue_DatePicker.Visible = false;
                            clbValue_MultiSelect.Visible = false;
                        }
                        break;
                    case InputGroupTypeEnum.MultiSelect:
                    case InputGroupTypeEnum.ListMultiSelect:
                        {
                            txtValue_TextEntry.Visible = false;
                            cmbValue_SingleSelect.Visible = false;
                            dtpValue_DatePicker.Visible = false;
                            clbValue_MultiSelect.Visible = true;
                        }
                        break;
                }

            }
        }

        private void InitialiseDataTypeDropDown()
        {
            if (InvokeRequired)
            {
                this.Invoke(new Action(() => InitialiseDataTypeDropDown_InvokeFree()));
            }
            else
            {
                InitialiseDataTypeDropDown_InvokeFree();
            }
        }

        private void InitialiseDataTypeDropDown_InvokeFree()
        {
            cmbDataType.Items.Clear();
            foreach (string prop in Enum.GetNames(typeof(DataTypeEnum)))
            {
                cmbDataType.Items.Add(prop);
            }
            cmbDataType.Text = Enum.GetName(typeof(DataTypeEnum), DataTypeEnum.Text);
        }

        private void InitialiseControlTypeDropDown()
        {
            if (InvokeRequired)
            {
                this.Invoke(new Action(() => InitialiseControlTypeDropDown_InvokeFree()));
            }
            else
            {
                InitialiseControlTypeDropDown_InvokeFree();
            }
        }

        private void InitialiseControlTypeDropDown_InvokeFree()
        {
            cmbControlType.Items.Clear();
            foreach (string prop in Enum.GetNames(typeof(InputGroupTypeEnum)))
            {
                cmbControlType.Items.Add(prop);
            }
            cmbControlType.Text = Enum.GetName(typeof(InputGroupTypeEnum), InputGroupTypeEnum.TextEntry);
        }

        private void InitialiseProcessModeDropDown()
        {
            if (InvokeRequired)
            {
                this.Invoke(new Action(() => InitialiseProcessModeDropDown_InvokeFree()));
            }
            else
            {
                InitialiseProcessModeDropDown_InvokeFree();
            }
        }

        private void InitialiseProcessModeDropDown_InvokeFree()
        {
            cmbProcessMode.Items.Clear();
            foreach (string prop in Enum.GetNames(typeof(ProcessModeEnum)))
            {
                cmbProcessMode.Items.Add(prop);
            }
            cmbProcessMode.Text = Enum.GetName(typeof(ProcessModeEnum), ProcessModeEnum.Input);
        }

        private void InitialiseVerificationControls()
        {
            if (InvokeRequired)
            {
                this.Invoke(new Action(() => InitialiseVerificationControls_InvokeFree()));
            }
            else
            {
                InitialiseVerificationControls_InvokeFree();
            }
        }
        private void InitialiseVerificationControls_InvokeFree()
        {
            cmbVerificationType.DataSource = null;
            var verificationTypeList = ConfigIM.GetVerificationTypeList();
            cmbVerificationType.DataSource = verificationTypeList;
            cmbVerificationType.DisplayMember = "Title";
            cmbVerificationType.ValueMember = "Id";

            txtVerifyValue.Text = string.Empty;
            chkVerificationNot.Checked = false;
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
            PopulateIdentifierDropDown();
            PopulateDataTypeDropDown();
            PopulateControlTypeDropDown();
            PopulateProcessModeDropDown();
            PopulateValueInputControls();
            PopulateElementRuleControls();
            PopulateVerificationControls();
            PopulateResultControls();
            PopulateMiscControls();

        }

        private void PopulateIdentifierDropDown()
        {
            if (InvokeRequired)
            {
                this.Invoke(new Action(() => PopulateIdentifierDropDown_InvokeFree()));
            }
            else
            {
                PopulateIdentifierDropDown_InvokeFree();
            }
        }

        private void PopulateIdentifierDropDown_InvokeFree()
        {
            cmbIdentifier.Items.Clear();
            if (_CurrentActivityScalarDataAction?.ActionDataTag?.MyDataItem?.ElementIdentifierDetail != null)
            {
                if (_CurrentActivityScalarDataAction.ActionDataTag.MyDataItem.ElementIdentifierDetail.ElementIdentifier != null)
                {
                    cmbIdentifier.Items.Add(_CurrentActivityScalarDataAction.ActionDataTag.MyDataItem.ElementIdentifierDetail.ElementIdentifier);
                }
                if (_CurrentActivityScalarDataAction.ActionDataTag.MyDataItem.ElementIdentifierDetail.AliasList != null)
                {
                    cmbIdentifier.Items.AddRange(_CurrentActivityScalarDataAction.ActionDataTag.MyDataItem.ElementIdentifierDetail.AliasList.ToArray());
                }
                if (_CurrentActivityScalarDataAction.ActionDataTag.MyDataItem.ElementIdentifierDetail.ElementIdentifier != null)
                {
                    cmbIdentifier.Text = _CurrentActivityScalarDataAction.ActionDataTag.MyDataItem.ElementIdentifierDetail.ElementIdentifier;
                }
            }
        }

        private void PopulateDataTypeDropDown()
        {
            if (InvokeRequired)
            {
                this.Invoke(new Action(() => PopulateDataTypeDropDown_InvokeFree()));
            }
            else
            {
                PopulateDataTypeDropDown_InvokeFree();
            }
        }

        private void PopulateDataTypeDropDown_InvokeFree()
        {
            if (_CurrentActivityScalarDataAction?.ActionDataTag == null)
            {
                cmbDataType.Text = Enum.GetName(typeof(DataTypeEnum), DataTypeEnum.Text);
            }
            else
            {
                cmbDataType.Text = Enum.GetName(typeof(DataTypeEnum), _CurrentActivityScalarDataAction.ActionDataTag.MyDataItem.DataType);

            }
        }

        private void PopulateControlTypeDropDown()
        {
            if (InvokeRequired)
            {
                this.Invoke(new Action(() => PopulateControlTypeDropDown_InvokeFree()));
            }
            else
            {
                PopulateControlTypeDropDown_InvokeFree();
            }
        }

        private void PopulateControlTypeDropDown_InvokeFree()
        {
            if (_CurrentActivityScalarDataAction?.ActionDataTag == null)
            {
                cmbControlType.Text = Enum.GetName(typeof(InputGroupTypeEnum), InputGroupTypeEnum.TextEntry);
            }
            else
            {
                cmbControlType.Text = Enum.GetName(typeof(InputGroupTypeEnum), _CurrentActivityScalarDataAction.ActionDataTag.MyDataItem.ControlType);

            }
        }

        private void PopulateProcessModeDropDown()
        {
            if (InvokeRequired)
            {
                this.Invoke(new Action(() => PopulateProcessModeDropDown_InvokeFree()));
            }
            else
            {
                PopulateProcessModeDropDown_InvokeFree();
            }
        }

        private void PopulateProcessModeDropDown_InvokeFree()
        {
            if (_CurrentActivityScalarDataAction?.ActionDataTag == null)
            {
                cmbProcessMode.Text = Enum.GetName(typeof(ProcessModeEnum), ProcessModeEnum.Input);
            }
            else
            {
                cmbProcessMode.Text = Enum.GetName(typeof(ProcessModeEnum), _CurrentActivityScalarDataAction.ProcessMode);

            }

        }



        private void PopulateElementRuleControls()
        {
            if (InvokeRequired)
            {
                this.Invoke(new Action(() => PopulateElementRuleControls_InvokeFree()));
            }
            else
            {
                PopulateElementRuleControls_InvokeFree();
            }
        }

        private void PopulateElementRuleControls_InvokeFree()
        {
            cmbElementUsageRuleAlias.Items.Clear();
            cmbElementUsageRuleAlias.Enabled = false;

            if (_CurrentActivityScalarDataAction?.ActionDataTag?.MyDataItem?.AssociatedElementRule?.HowToUseElementList?.Count > 0)
            {
                foreach (var thisElementUsageRule in _CurrentActivityScalarDataAction.ActionDataTag.MyDataItem.AssociatedElementRule.HowToUseElementList)
                {
                    cmbElementUsageRuleAlias.Items.Add(thisElementUsageRule.Alias);
                }
                cmbElementUsageRuleAlias.SelectedIndex = 0;
            }
            if (cmbElementUsageRuleAlias.Items.Count > 1)
            {
                cmbElementUsageRuleAlias.Enabled = true;
            }

            cmbElementUsageRuleAlias.Text = _CurrentActivityScalarDataAction.NominatedElementRuleUsageRuleAlias;
        }

        private void PopulateValueInputControls()
        {
            if (InvokeRequired)
            {
                this.Invoke(new Action(() => PopulateValueInputControls_InvokeFree()));
            }
            else
            {
                PopulateValueInputControls_InvokeFree();
            }
        }

        private void PopulateValueInputControls_InvokeFree()
        {
            dtpValue_DatePicker.Value = DateTime.Now;
            txtValue_TextEntry.Text = string.Empty;
            cmbValue_SingleSelect.Items.Clear();
            clbValue_MultiSelect.Items.Clear();

            if (_CurrentActivityScalarDataAction?.ActionDataTag?.MyDataItem != null)
            {
                switch (_CurrentActivityScalarDataAction.ActionDataTag.MyDataItem.ControlType)
                {
                    case InputGroupTypeEnum.TextEntry:
                    case InputGroupTypeEnum.TextInputSelect:
                        {
                            if (_CurrentActivityScalarDataAction.ActionDataTag.MyDataItem.ScalarValue != null)
                            {
                                if ((DataTypeEnum)Enum.Parse(typeof(DataTypeEnum), cmbDataType.Text) == DataTypeEnum.Date)
                                {
                                    dtpValue_DatePicker.Value = _CurrentActivityScalarDataAction.ActionDataTag.MyDataItem.ScalarValue.DateValue.Value;
                                }
                                else
                                {
                                    txtValue_TextEntry.Text = _CurrentActivityScalarDataAction.ActionDataTag.MyDataItem.ScalarValue.TextValue;
                                }
                            }
                        }
                        break;
                    case InputGroupTypeEnum.SingleSelect:
                        {
                            if (_CurrentActivityScalarDataAction.ActionDataTag.MyDataItem.ScalarValue != null)
                            {
                                cmbValue_SingleSelect.Items.Add(_CurrentActivityScalarDataAction.ActionDataTag.MyDataItem.ScalarValue.TextValue);
                            }
                            PopulatePotentialValuesForSingleSelect();

                            if (_CurrentActivityScalarDataAction.ActionDataTag.MyDataItem.ScalarValue != null)
                            {
                                cmbValue_SingleSelect.Text = _CurrentActivityScalarDataAction.ActionDataTag.MyDataItem.ScalarValue.TextValue;
                            }
                        }
                        break;
                    case InputGroupTypeEnum.MultiSelect:
                    case InputGroupTypeEnum.ListMultiSelect:
                        {
                            //clbValue_MultiSelect.Items.Clear();
                            //if (_CurrentActivityScalarDataAction?.ActionDataTag?.MyDataItem.TabularValue?.Rows != null && _CurrentActivityScalarDataAction?.ActionDataTag?.MyDataItem?.TabularValue?.Columns != null)
                            //{
                            //    ColumnIdentity myColumnId = new ColumnIdentity() { ColumnNumber = 1 };

                            //    foreach (var myRow in _CurrentActivityScalarDataAction.ActionDataTag.MyDataItem.TabularValue.Rows.Values)
                            //    {
                            //        clbValue_MultiSelect.Items.Add(myRow[myColumnId].ScalarValue.TextValue, true);
                            //    }
                            //    var columnPotentialValues = _CurrentActivityScalarDataAction.ActionDataTag.MyDataItem.TabularValue.Columns[0].PotentialValues;
                            //    if (columnPotentialValues != null)
                            //    {
                            //        foreach (var myListValue in columnPotentialValues)
                            //        {
                            //            if (!clbValue_MultiSelect.Items.Contains(myListValue.Value.TextValue))
                            //            {
                            //                clbValue_MultiSelect.Items.Add(myListValue.Value.TextValue);
                            //            }

                            //        }
                            //    }
                            //}
                        }
                        break;
                }
            }
            ValidateValueInputControls();
        }

        private void PopulatePotentialValuesForSingleSelect()
        {
            string selectedText = cmbValue_SingleSelect.Text;
            cmbValue_SingleSelect.Items.Clear();
            var dataPotentialValues = _CurrentActivityScalarDataAction.ActionDataTag.MyDataItem.PotentialValueList;
            if (dataPotentialValues != null && dataPotentialValues.ContainsKey(cmbElementUsageRuleAlias.Text))
            {
                foreach (var myListValue in dataPotentialValues[cmbElementUsageRuleAlias.Text])
                {
                    if (!cmbValue_SingleSelect.Items.Contains(myListValue.TextValue))
                    {
                        cmbValue_SingleSelect.Items.Add(myListValue.TextValue);
                    }
                }
            }
            cmbValue_SingleSelect.Text = selectedText;
        }

        private void PopulateVerificationControls()
        {
            if (InvokeRequired)
            {
                this.Invoke(new Action(() => PopulateVerificationControls_InvokeFree()));
            }
            else
            {
                PopulateVerificationControls_InvokeFree();
            }
        }

        private void PopulateVerificationControls_InvokeFree()
        {
            if (_CurrentActivityScalarDataAction?.VerificationDetail != null)
            {
                cmbVerificationType.SelectedValue = _CurrentActivityScalarDataAction?.VerificationDetail.VerificationTypeDetail.VerificationTypeId;
                txtVerifyValue.Text = _CurrentActivityScalarDataAction?.VerificationDetail.ValueAgainst.TextValue;
            }
            else
            {
                cmbVerificationType.Text = string.Empty;
                txtVerifyValue.Text = string.Empty;
            }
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
            ValidateExecutingControls(_CurrentActivityScalarDataAction.IsExecuting);

            pnlExecutionResult.Visible = true;
            if (_CurrentActivityScalarDataAction?.ActionResultDetail != null)
            {
                lblResult.Text = Enum.GetName(typeof(ActionResultEnum), _CurrentActivityScalarDataAction.ActionResultDetail.ResultStatus);
                if (_CurrentActivityScalarDataAction.ActionResultDetail.ResultStatus == ActionResultEnum.Error)
                {
                    pnlError.Visible = true;
                    lblErrorMessage.Text = _CurrentActivityScalarDataAction.ActionResultDetail.ActionMessage;
                }
                else
                {
                    pnlError.Visible = false;
                    lblErrorMessage.Text = string.Empty;
                }

            }
            else
            {
                lblResult.Text = "Not Run";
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
            if (_CurrentActivityScalarDataAction != null)
            {
                lblSequenceNumber.Text = _CurrentActivityScalarDataAction.SequenceNumber.ToString();
                pbxActionEnabled.Visible = _CurrentActivityScalarDataAction.IsEnabled;
                pbxActionDisabled.Visible = !_CurrentActivityScalarDataAction.IsEnabled;
                ValidateBreakpointDisplay();
            }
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
            pbxBreakpoint.Visible = _CurrentActivityScalarDataAction.IsBreakpoint;
            pbxNoBreakpoint.Visible = !_CurrentActivityScalarDataAction.IsBreakpoint;
        }


        public void ValidateExecutingControls(bool p_isExecuting)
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
            PositionUpdateRequested?.Invoke(sender, new CustomEventArgs() { Key = _CurrentActivityScalarDataAction.SequenceNumber, PositionUpdate = PositionUpdateEnum.Up });
        }

        private void pbxArrowDown_Click(object sender, EventArgs e)
        {
            PositionUpdateRequested?.Invoke(sender, new CustomEventArgs() { Key = _CurrentActivityScalarDataAction.SequenceNumber, PositionUpdate = PositionUpdateEnum.Down });

        }

        private void pbxRemoveAction_Click(object sender, EventArgs e)
        {
            RemoveActionRequested?.Invoke(sender, new CustomEventArgs() { Key = _CurrentActivityScalarDataAction.SequenceNumber });

        }


        private void pbxBreakpoint_Click(object sender, EventArgs e)
        {
            _CurrentActivityScalarDataAction.IsBreakpoint = false;
            ValidateBreakpointDisplay();
            BreakpointUpdated?.Invoke(sender, new CustomEventArgs() { Key = _CurrentActivityScalarDataAction.SequenceNumber, CustomBooleanAttribute = false });

        }

        private void pbxNoBreakpoint_Click(object sender, EventArgs e)
        {
            _CurrentActivityScalarDataAction.IsBreakpoint = true;
            ValidateBreakpointDisplay();
            BreakpointUpdated?.Invoke(sender, new CustomEventArgs() { Key = _CurrentActivityScalarDataAction.SequenceNumber, CustomBooleanAttribute = true });
        }

        private void pbxActionEnabled_Click(object sender, EventArgs e)
        {
            pbxActionEnabled.Visible = !pbxActionEnabled.Visible;
            pbxActionDisabled.Visible = !pbxActionDisabled.Visible;
            ActionDisabled?.Invoke(sender, new CustomEventArgs() { Key = _CurrentActivityScalarDataAction.SequenceNumber, CustomBooleanAttribute = true });

        }

        private void pbxActionDisabled_Click(object sender, EventArgs e)
        {
            pbxActionDisabled.Visible = !pbxActionDisabled.Visible;
            pbxActionEnabled.Visible = !pbxActionEnabled.Visible;
        }

        private void cmbElementUsageRuleAlias_SelectionChangeCommitted(object sender, EventArgs e)
        {
            if (_CurrentActivityScalarDataAction.ActionDataTag.MyDataItem.ControlType == InputGroupTypeEnum.SingleSelect)
            {
                PopulatePotentialValuesForSingleSelect();
            }
        }


        private void lblSequenceNumber_MouseDown(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Right)
            {
                RightMouseClicked?.Invoke(this, new CustomEventArgs() { Key = _CurrentActivityScalarDataAction.SequenceNumber });

            }
        }

    }
}
