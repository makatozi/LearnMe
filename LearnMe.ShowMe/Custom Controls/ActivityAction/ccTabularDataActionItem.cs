using LearnMe.DefineMe;
using LearnMe.HepMe;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml.XPath;
using static LearnMe.DefineMe.ActivityAction;

namespace LearnMe.Custom_Controls
{
    public partial class ccTabularDataActionItem : UserControl
    {
        public event ActivityActionNotificationHandler RemoveActionRequested;
        public event ActivityActionNotificationHandler PositionUpdateRequested;
        //  public event MessagingHandler ErrorRaised;
        public event MessagingHandler MessageReceived;
        public event IsUpdatedHandler BreakpointUpdated;
        public event IsUpdatedHandler EnsureVisibleRequested;
        public event IsUpdatedHandler ActionDisabled;
        public event IsUpdatedHandler RightMouseClicked;

        public event ProcessRequestHandler TestTabularRuleIdentifierRequested;
        public event ProcessRequestHandler TestTableInputRequested;

        private ActivityTabularDataAction _CurrentActivityTabularDataAction;

        private int _width = 70;
        private int _height = 80;


        public ActivityTabularDataAction ResultingActivityAction
        {
            get
            {
                if (_CurrentActivityTabularDataAction == null)
                {
                    _CurrentActivityTabularDataAction = new ActivityTabularDataAction();
                }

                _CurrentActivityTabularDataAction.VerificationDetail = null;
                if (_CurrentActivityTabularDataAction.ActionDataTag == null)
                {
                    _CurrentActivityTabularDataAction.ActionDataTag = new DefineMe.Data.DataItemTag()
                    {
                        MyDataItem = new DataItem()
                        {
                            ElementIdentifierDetail = new ElementIdentifierKey()
                        }
                    };
                }

                _CurrentActivityTabularDataAction.IsEnabled = pbxActionEnabled.Visible;
                _CurrentActivityTabularDataAction.IsBreakpoint = pbxBreakpoint.Visible;

                TabularActionConfig actionConfig = new TabularActionConfig();
                if (!string.IsNullOrEmpty(cmbColPositionalIdentifier.Text))
                {
                    actionConfig.SelectByColumnNumber = ConversionHelper.ObjToIntegerNullable(cmbColPositionalIdentifier.Text);
                }
                if (!string.IsNullOrEmpty(cmbTextIdentifier.Text))
                {
                    actionConfig.SelectByColumnName = cmbTextIdentifier.Text;
                }
                if (!string.IsNullOrEmpty(cmbActionColumn.Text))
                {
                    actionConfig.TargetColumn = cmbActionColumn.Text;
                }
                actionConfig.RowColumnValue = txtSelectByValue.Text;
                actionConfig.TargetValue = txtValue_TextEntry.Text;
                actionConfig.TargetTable = _CurrentActivityTabularDataAction?.ActionDataTag?.MyDataItem?.TabularValue;
                actionConfig.TableIdentifier = cmbRuleIdentifier.Text;

                _CurrentActivityTabularDataAction.TabularActionConfigInfo = actionConfig;

                return _CurrentActivityTabularDataAction;
            }
        }

        public ccTabularDataActionItem()
        {
            InitializeComponent();
        }


        public int CalculatedHeight
        {
            get
            {
                return 150;
            }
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


        public void Initialise(ActivityAction p_activityAction = null)
        {
            p_activityAction.ResultUpdated -= P_activityAction_ResultUpdated;
            p_activityAction.ResultUpdated += P_activityAction_ResultUpdated;

            InitialiseControls();
            if (p_activityAction != null && p_activityAction is ActivityTabularDataAction)
            {

                _CurrentActivityTabularDataAction = (ActivityTabularDataAction)p_activityAction;
            }

            PopulateControls();
        }


        private void P_activityAction_ResultUpdated(object sender, CustomEventArgs e)
        {
            PopulateResultControls();

            EnsureVisibleRequested?.Invoke(this, new CustomEventArgs() { ControlList = new List<Control>() { this } });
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
            cmbRuleIdentifier.Items.Clear();
            cmbColPositionalIdentifier.Items.Clear();
            cmbTextIdentifier.Items.Clear();
            cmbControlType.Items.Clear();

            InitialiseControlTypeDropDown();
            ValidateValueInputControls();
            InitialiseMiscControls();
            InitialiseResultControls();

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
            if (_CurrentActivityTabularDataAction == null)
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
                    case InputGroupTypeEnum.Date:
                        {
                            txtValue_TextEntry.Visible = false;
                            cmbValue_SingleSelect.Visible = false;
                            dtpValue_DatePicker.Visible = true;
                            clbValue_MultiSelect.Visible = false;
                        }
                        break;
                    case InputGroupTypeEnum.TextEntry:
                        {
                            txtValue_TextEntry.Visible = true;
                            cmbValue_SingleSelect.Visible = false;
                            dtpValue_DatePicker.Visible = false;
                            clbValue_MultiSelect.Visible = false;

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
            PopulateElementIdentifierDropDown();
            PopulateResultControls();
            PopulateColumnIdDropDown();
            PopulateMiscControls();


        }

        private void PopulateElementIdentifierDropDown()
        {
            if (_CurrentActivityTabularDataAction?.ActionDataTag?.MyDataItem?.ElementIdentifierDetail?.ElementIdentifier != null)
            {
                cmbRuleIdentifier.Items.Add(_CurrentActivityTabularDataAction.ActionDataTag.MyDataItem.ElementIdentifierDetail.ElementIdentifier);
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
            ValidateExecutingControls(_CurrentActivityTabularDataAction.IsExecuting);

            pnlExecutionResult.Visible = true;
            if (_CurrentActivityTabularDataAction?.ActionResultDetail != null)
            {
                lblResult.Text = Enum.GetName(typeof(ActionResultEnum), _CurrentActivityTabularDataAction.ActionResultDetail.ResultStatus);
                if (_CurrentActivityTabularDataAction.ActionResultDetail.ResultStatus == ActionResultEnum.Error)
                {
                    pnlError.Visible = true;
                    lblErrorMessage.Text = _CurrentActivityTabularDataAction.ActionResultDetail.ActionMessage;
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


        private void PopulateColumnIdDropDown()
        {
            if (InvokeRequired)
            {
                this.Invoke(new Action(() => PopulateColumnIdDropDown_InvokeFree()));
            }
            else
            {
                PopulateColumnIdDropDown_InvokeFree();
            }
        }

        private void PopulateColumnIdDropDown_InvokeFree()
        {
            var myTabularData = _CurrentActivityTabularDataAction?.ActionDataTag?.MyDataItem?.TabularValue;
            if (myTabularData != null)
            {
                var columnDefinitions = myTabularData.Columns;
                foreach (var columnDefinition in columnDefinitions.Where(x => x?.ColumnIdentifier?.ColumnNumber != null))
                {
                    cmbColPositionalIdentifier.Items.Add(columnDefinition.ColumnIdentifier.ColumnNumber);
                }
                foreach (var columnDefinition in columnDefinitions.Where(x => x?.ColumnIdentifier?.ColumnName != null))
                {
                    cmbTextIdentifier.Items.Add(columnDefinition.ColumnIdentifier.ColumnName);
                }
            }
            if (_CurrentActivityTabularDataAction?.TabularActionConfigInfo?.SelectByColumnNumber != null)
            {
                cmbColPositionalIdentifier.Text = _CurrentActivityTabularDataAction.TabularActionConfigInfo.SelectByColumnNumber.ToString();
            }
            if (_CurrentActivityTabularDataAction?.TabularActionConfigInfo?.SelectByColumnName != null)
            {
                cmbTextIdentifier.Text = _CurrentActivityTabularDataAction.TabularActionConfigInfo.SelectByColumnName;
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
            if (_CurrentActivityTabularDataAction != null)
            {
                lblSequenceNumber.Text = _CurrentActivityTabularDataAction.SequenceNumber.ToString();
                pbxActionEnabled.Visible = _CurrentActivityTabularDataAction.IsEnabled;
                pbxActionDisabled.Visible = !_CurrentActivityTabularDataAction.IsEnabled;
                if (_CurrentActivityTabularDataAction.TabularActionConfigInfo != null)
                {
                    cmbRuleIdentifier.Text = _CurrentActivityTabularDataAction.TabularActionConfigInfo.TableIdentifier;
                    txtSelectByValue.Text = _CurrentActivityTabularDataAction.TabularActionConfigInfo.RowColumnValue;
                    cmbActionColumn.Text = _CurrentActivityTabularDataAction.TabularActionConfigInfo.TargetColumn;
                }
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
            pbxBreakpoint.Visible = _CurrentActivityTabularDataAction.IsBreakpoint;
            pbxNoBreakpoint.Visible = !_CurrentActivityTabularDataAction.IsBreakpoint;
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

        private void cmdTestRuleIdentifier_Click(object sender, EventArgs e)
        {
            try
            {
                if (_CurrentActivityTabularDataAction?.ActionElementRule != null)
                {
                    TestTabularRuleIdentifierRequested?.Invoke(sender, new CustomProcessRequestEventArgs()
                    {
                        TestingElementRule = _CurrentActivityTabularDataAction?.ActionElementRule,
                        EffectiveIdentifier = cmbRuleIdentifier.Text,
                        CustomEventHandler = OnTestTabularRuleIdentifierCompleted
                    });
                }
            }
            catch (Exception ex)
            {
                ShowErrorMessage(ex.Message);
            }
        }


        public void OnTestTabularRuleIdentifierCompleted(object sender, CustomAutomationEventArgs e)
        {
            cmbColPositionalIdentifier.Items.Clear();
            cmbTextIdentifier.Items.Clear();
            _CurrentActivityTabularDataAction.ActionDataTag = new DefineMe.Data.DataItemTag();
            if (e.ExecutionResult.IsSuccess)
            {
                if (e.ExecutionResult.DataListResult?.Count > 0)
                {
                    var myTabularResult = e.ExecutionResult.DataListResult.FirstOrDefault(x => x.TabularValue != null);
                    if (myTabularResult?.TabularValue?.Columns != null)
                    {
                        _CurrentActivityTabularDataAction.ActionDataTag.MyDataItem = myTabularResult;
                        var myTabularData = myTabularResult.TabularValue;
                        foreach (var myColumn in myTabularData.Columns.OrderBy(x => x.ColumnIdentifier.ColumnNumber))
                        {
                            cmbColPositionalIdentifier.Items.Add(myColumn.ColumnIdentifier.ColumnNumber.ToString());
                            cmbTextIdentifier.Items.Add(myColumn.ColumnIdentifier.ColumnName);
                            cmbActionColumn.Items.Add(myColumn.ColumnIdentifier.ColumnName);
                        }
                    }
                }
            }
            else
            {
                ShowErrorMessage(e.ExecutionResult.ErrorMessage);
            }
        }

        private void cmdTestTableInput_Click(object sender, EventArgs e)
        {
            try
            {
                if (_CurrentActivityTabularDataAction?.ActionElementRule != null)
                {
                    TabularActionConfig testActionConfig = new TabularActionConfig();
                    if (!string.IsNullOrEmpty(cmbColPositionalIdentifier.Text))
                    {
                        testActionConfig.SelectByColumnNumber = ConversionHelper.ObjToIntegerNullable(cmbColPositionalIdentifier.Text);
                    }
                    if (!string.IsNullOrEmpty(cmbTextIdentifier.Text))
                    {
                        testActionConfig.SelectByColumnName = cmbTextIdentifier.Text;
                    }
                    if (!string.IsNullOrEmpty(cmbActionColumn.Text))
                    {
                        testActionConfig.TargetColumn = cmbActionColumn.Text;
                    }
                    testActionConfig.RowColumnValue = txtSelectByValue.Text;
                    testActionConfig.TargetValue = txtValue_TextEntry.Text;
                    testActionConfig.TargetTable = _CurrentActivityTabularDataAction?.ActionDataTag?.MyDataItem?.TabularValue;

                    TestTableInputRequested?.Invoke(sender, new CustomProcessRequestEventArgs()
                    {
                        TestingElementRule = _CurrentActivityTabularDataAction?.ActionElementRule,
                        EffectiveIdentifier = cmbRuleIdentifier.Text,
                        TabularActionTestActionConfig = testActionConfig,

                        CustomEventHandler = OnTestTableInputCompleted
                    });
                }
            }
            catch (Exception ex)
            {
                ShowErrorMessage(ex.Message);
            }
        }

        private void OnTestTableInputCompleted(object sender, CustomAutomationEventArgs e)
        {
        }


        private void pbxArrowUp_Click(object sender, EventArgs e)
        {
            PositionUpdateRequested?.Invoke(sender, new CustomEventArgs() { Key = _CurrentActivityTabularDataAction.SequenceNumber, PositionUpdate = PositionUpdateEnum.Up });
        }

        private void pbxArrowDown_Click(object sender, EventArgs e)
        {
            PositionUpdateRequested?.Invoke(sender, new CustomEventArgs() { Key = _CurrentActivityTabularDataAction.SequenceNumber, PositionUpdate = PositionUpdateEnum.Down });

        }

        private void pbxRemoveAction_Click(object sender, EventArgs e)
        {
            RemoveActionRequested?.Invoke(sender, new CustomEventArgs() { Key = _CurrentActivityTabularDataAction.SequenceNumber });

        }


        private void pbxBreakpoint_Click(object sender, EventArgs e)
        {
            _CurrentActivityTabularDataAction.IsBreakpoint = false;
            ValidateBreakpointDisplay();
            BreakpointUpdated?.Invoke(sender, new CustomEventArgs() { Key = _CurrentActivityTabularDataAction.SequenceNumber, CustomBooleanAttribute = false });

        }

        private void pbxNoBreakpoint_Click(object sender, EventArgs e)
        {
            _CurrentActivityTabularDataAction.IsBreakpoint = true;
            ValidateBreakpointDisplay();
            BreakpointUpdated?.Invoke(sender, new CustomEventArgs() { Key = _CurrentActivityTabularDataAction.SequenceNumber, CustomBooleanAttribute = true });
        }

        private void pbxActionEnabled_Click(object sender, EventArgs e)
        {
            pbxActionEnabled.Visible = !pbxActionEnabled.Visible;
            pbxActionDisabled.Visible = !pbxActionDisabled.Visible;
            ActionDisabled?.Invoke(sender, new CustomEventArgs() { Key = _CurrentActivityTabularDataAction.SequenceNumber, CustomBooleanAttribute = true });

        }

        private void pbxActionDisabled_Click(object sender, EventArgs e)
        {
            pbxActionDisabled.Visible = !pbxActionDisabled.Visible;
            pbxActionEnabled.Visible = !pbxActionEnabled.Visible;
        }

        private void ccTabularDataActionItem_Load(object sender, EventArgs e)
        {

        }
    }
}
