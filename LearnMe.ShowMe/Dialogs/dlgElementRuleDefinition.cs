using LearnMe.DefineMe;
using LearnMe.HepMe;
using LearnMe.InformMe;
using LearnMe.User_Controls;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace LearnMe.Dialogs
{
    public partial class dlgElementRuleDefinition : Form
    {
        public event ProcessRequestHandler HighlightElementSelected;
        public event ProcessRequestHandler TestElementRuleRequested;
        public event ProcessRequestHandler AbortAutomationRequested;
        public event ProcessRequestHandler RediscoverSelected;

        ElementRule? _SourceRule = null;
        List<UsageDefinition> _UsageList = null;
        List<IdentificationDefinition> _IdentificationList = null;

        bool _IsInitialised = false;

        public ElementRule? DefinedRule
        {
            get
            {
                return _SourceRule;
            }
        }

        private bool IsNewUsageRuleDefinition
        {
            get
            {
                return pnlUsageRule_Detail.Controls.Count == 0;
            }
        }

        private bool IsNewIdentifyRuleDefinition
        {
            get
            {
                return pnlIdentifyRule_Detail.Controls.Count == 0;
            }
        }


        public dlgElementRuleDefinition(ElementRule p_elementRule = null)
        {
            InitializeComponent();
            _SourceRule = p_elementRule;
            if (_SourceRule == null)
            {
                _SourceRule = new ElementRule();
                _SourceRule.RuleName = string.Format("Element Rule created {0}", DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss"));

            }
            InitialiseControls();
            PopulateControls();

        }

        private void InitialiseControls()
        {
            if (!_IsInitialised)
            {
                try
                {
                    ClearMessages();
                    InitialiseFindRuleControls();
                    _UsageList = null;
                    _IsInitialised = true;
                }
                catch (Exception ex)
                {
                    ShowErrorMessage(ex.Message);
                }
            }
        }


        private void InitialiseFindRuleControls()
        {
            uceiFindRule.Initialise();
            uceiFindRule.Width = tbpFindRule.Width;
            uceiFindRule.Height = 1200;
            uceiFindRule.CheckBoxes = true;
            uceiFindRule.Control_ElementLocator.IsActivitySelectionVisible = false;
            uceiFindRule.Control_ElementLocator.Locator_RediscoverSelected += Generic_ElementLocator_RediscoverSelected;
            uceiFindRule.Control_ElementLocator.Locator_HighlightElementSelected += Generic_ElementLocator_HighlightElementSelected;
        }


        private void Generic_ElementLocator_RediscoverSelected(object sender, CustomProcessRequestEventArgs e)
        {
            RediscoverSelected?.Invoke(sender, e);
        }


        private void Generic_ElementLocator_HighlightElementSelected(object sender, CustomProcessRequestEventArgs e)
        {
            HighlightElementSelected?.Invoke(sender, e);
        }



        private void InitialiseUsageDefinition(List<ElementUsageDetail> p_usageList = null)
        {
            pnlUsageRule_Detail.Controls.Clear();
            InitialiseUsageDefinitionControlList(p_usageList);
            PopulateUsageDefinitionList(_UsageList);
            ToggleUsageAliasEditControlsVisibility(false);
        }


        private void InitialiseIdentificationDefinition(List<IdentifyElementDetail> p_identifyList = null)
        {
            pnlIdentifyRule_Detail.Controls.Clear();
            InitialiseIdentificationDefinitionControlList(p_identifyList);
            PopulateIdentificationDefinitionList(_IdentificationList);
            ToggleIdentificationAliasEditControlsVisibility(false);


        }


        private void InitialiseUsageDefinitionControlList(List<ElementUsageDetail> p_usageList)
        {
            if (p_usageList != null)
            {
                _UsageList = new List<UsageDefinition>();
                foreach (var myUsageRule in p_usageList)
                {
                    var mydef = new UsageDefinition()
                    {
                        Alias = myUsageRule.Alias,
                        UsageRuleControl = new ucElementUsage()
                    };
                    InitialiseUsageDefinition(mydef.UsageRuleControl, myUsageRule.HowToUseElement);
                    _UsageList.Add(mydef);
                }
            }
        }


        private void InitialiseIdentificationDefinitionControlList(List<IdentifyElementDetail> p_IdentificationList)
        {
            if (p_IdentificationList != null)
            {
                _IdentificationList = new List<IdentificationDefinition>();
                foreach (var myIdentificationRule in p_IdentificationList)
                {
                    var mydef = new IdentificationDefinition()
                    {
                        Alias = myIdentificationRule.Alias,
                        IdentifyRuleControl = new ucElementInteraction()
                    };
                    InitialiseIdentificationDefinition(mydef.IdentifyRuleControl, myIdentificationRule.HowToIdentifyElement);
                    _IdentificationList.Add(mydef);
                }
            }
        }


        private void ToggleUsageAliasEditControlsVisibility(bool p_isVisible)
        {
            txtUsageRule_DefinitionName.Visible = p_isVisible;
            cmdUsageRule_Cancel.Visible = p_isVisible;
            cmdUsageRule_Save.Visible = p_isVisible;
        }

        private void ToggleIdentificationAliasEditControlsVisibility(bool p_isVisible)
        {
            txtIdentifyRule_DefinitionName.Visible = p_isVisible;
            cmdIdentifyRule_Cancel.Visible = p_isVisible;
            cmdIdentifyRule_Save.Visible = p_isVisible;
        }


        private void PopulateUsageDefinitionList(List<UsageDefinition> p_usageList)
        {
            cmbUsageRule_RuleList.DataSource = null;
            cmbUsageRule_RuleList.Items.Clear();

            if (p_usageList != null && p_usageList.Count > 0)
            {
                cmbUsageRule_RuleList.DataSource = p_usageList;
                cmbUsageRule_RuleList.ValueMember = "Alias";
                cmbUsageRule_RuleList.DisplayMember = "Alias";
                cmbUsageRule_RuleList.SelectedIndex = 0;
            }
            if (cmbUsageRule_RuleList.Items.Count == 1)
            {
                ToggleUsageAliasEditControlsVisibility(false);

                LoadUsageDefinitionControl(_UsageList[0].UsageRuleControl);
            }
        }

        private void InitialiseUsageDefinition(ucElementUsage p_UsageDefinitionControl, UseElementRule p_usageRule = null)
        {
            if (p_UsageDefinitionControl != null)
            {
                p_UsageDefinitionControl.Initialise(p_usageRule);

                p_UsageDefinitionControl.Control_InputRule_Invoke.Control_ElementLocator.CheckBoxes = true;
                p_UsageDefinitionControl.Control_InputRule_Dismiss.Control_ElementLocator.CheckBoxes = true;
                p_UsageDefinitionControl.Control_InputRule_FindValue.Control_ElementLocator.CheckBoxes = true;
                p_UsageDefinitionControl.Control_InputRule_SetValue.Control_ElementLocator.CheckBoxes = true;

                p_UsageDefinitionControl.Control_ReadRule.Control_ElementLocator.CheckBoxes = true;

                p_UsageDefinitionControl.Control_TabularRule.Control_ColumnHeader.Control_ElementLocator.CheckBoxes = true;
                p_UsageDefinitionControl.Control_TabularRule.Control_RowScope.Control_ElementLocator.CheckBoxes = true;

                p_UsageDefinitionControl.RediscoverSelected += Generic_ElementLocator_RediscoverSelected;
            }
        }


        private void LoadUsageDefinitionControl(ucElementUsage p_UsageDefinitionControl)
        {
            pnlUsageRule_Detail.Controls.Clear();
            if (p_UsageDefinitionControl != null)
            {
                pnlUsageRule_Detail.Controls.Add(p_UsageDefinitionControl);
                p_UsageDefinitionControl.Width = pnlUsageRule_Detail.Width;
                p_UsageDefinitionControl.Height = pnlUsageRule_Detail.Height;
                p_UsageDefinitionControl.Location = new Point(0, 7);
            }
        }


        private void PopulateIdentificationDefinitionList(List<IdentificationDefinition> p_IdentificationList)
        {
            cmbIdentifyRule_RuleList.DataSource = null;
            cmbIdentifyRule_RuleList.Items.Clear();

            if (p_IdentificationList != null)
            {
                cmbIdentifyRule_RuleList.DataSource = p_IdentificationList;
                cmbIdentifyRule_RuleList.ValueMember = "Alias";
                cmbIdentifyRule_RuleList.DisplayMember = "Alias";
                cmbIdentifyRule_RuleList.SelectedIndex = 0;
            }
            if (cmbIdentifyRule_RuleList.Items.Count == 1)
            {
                ToggleIdentificationAliasEditControlsVisibility(false);

                LoadIdentificationDefinitionControl(_IdentificationList[0].IdentifyRuleControl);
            }
        }


        private void InitialiseIdentificationDefinition(ucElementInteraction p_IdentificationDefinitionControl, IdentifyElementRule p_IdentificationRule = null)
        {
            if (p_IdentificationDefinitionControl != null)
            {
                p_IdentificationDefinitionControl.CheckBoxes = true;
                p_IdentificationDefinitionControl.Initialise(p_IdentificationRule);

                p_IdentificationDefinitionControl.Width = pnlIdentifyRule_Detail.Width;
                p_IdentificationDefinitionControl.Height = pnlIdentifyRule_Detail.Height;
                p_IdentificationDefinitionControl.Control_ElementLocator.IsActivitySelectionVisible = false;
                p_IdentificationDefinitionControl.Control_ElementLocator.Locator_RediscoverSelected += Generic_ElementLocator_RediscoverSelected;
                p_IdentificationDefinitionControl.Control_ElementLocator.Locator_HighlightElementSelected += Generic_ElementLocator_HighlightElementSelected;

            }
        }


        private void LoadIdentificationDefinitionControl(ucElementInteraction p_IdentificationDefinitionControl)
        {
            pnlIdentifyRule_Detail.Controls.Clear();
            if (p_IdentificationDefinitionControl != null)
            {
                p_IdentificationDefinitionControl.Width = pnlIdentifyRule_Detail.Width;
                p_IdentificationDefinitionControl.Height = pnlIdentifyRule_Detail.Height - 7;

                pnlIdentifyRule_Detail.Controls.Add(p_IdentificationDefinitionControl);
                p_IdentificationDefinitionControl.Location = new Point(0, 7);
            }
        }

        private void InitialiseTestRuleControls()
        {
            dgvTestRule_TestResultData.Columns.Clear();
            dgvTestRule_TestResultData.Rows.Clear();
            dgvTestRule_TestResultData.Columns.Add("ElementIdentifier", "Identifier");
            dgvTestRule_TestResultData.Columns.Add("DataType", "Data Type");
            dgvTestRule_TestResultData.Columns.Add("InputMode", "Input Mode");
            dgvTestRule_TestResultData.Columns.Add("Value", "Value");
            dgvTestRule_TestResultData.Columns[0].Width = (int)(dgvTestRule_TestResultData.Width * 0.2);
            dgvTestRule_TestResultData.Columns[1].Width = (int)(dgvTestRule_TestResultData.Width * 0.15);
            dgvTestRule_TestResultData.Columns[2].Width = (int)(dgvTestRule_TestResultData.Width * 0.15);
            dgvTestRule_TestResultData.Columns[3].Width = (int)(dgvTestRule_TestResultData.Width * 0.5);
        }



        private void PopulateControls()
        {
            try
            {
                PopulateElementRuleDropDown();

                uceiFindRule.Initialise(_SourceRule?.HowToFindElement?.FindingProcedure);
                InitialiseIdentificationDefinition(_SourceRule?.HowToIdentifyElementList);
                InitialiseUsageDefinition(_SourceRule?.HowToUseElementList);

            }
            catch (Exception ex)
            {
                ShowErrorMessage(ex.Message);
            }
        }
        


        private void PopulateElementRuleDropDown()
        {
            cmbElementRule.DataSource = null;
            cmbElementRule.Items.Clear();
            List<ElementRule> ruleList = ElementRuleIM.GetRuleList(EnvironmentVariables.ProjectId.Value, true);
            if (ruleList != null)
            {
                cmbElementRule.DataSource = ruleList;
                cmbElementRule.DisplayMember = "RuleName";
                cmbElementRule.ValueMember = "RuleId";
                cmbElementRule.SelectedIndex = 0;
                if (_SourceRule != null && _SourceRule.RuleId.HasValue)
                {
                    cmbElementRule.Text = _SourceRule.RuleName;
                }
            }

        }



        private void CmdClose_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void NewToolStripMenuItem_Click(object sender, EventArgs e)
        {
            _SourceRule = new ElementRule();
            PopulateControls();
        }

        private void SaveToolStripMenuItem_Click(object sender, EventArgs e)
        {
            try
            {
                GetSourceRuleFromUI();

                _SourceRule.RuleId = ElementRuleIM.SaveRule(EnvironmentVariables.ProjectId.Value, _SourceRule);

                ShowNormalMessage(string.Format("Element Rule {0} saved successfully", cmbElementRule.Text));

                _SourceRule = ElementRuleIM.ReadRule(ConversionHelper.ObjToIntegerNullable(_SourceRule.RuleId));
                PopulateControls();

            }
            catch (Exception ex)
            {
                ShowErrorMessage(ex.Message);
            }
        }


        private void GetSourceRuleFromUI()
        {
            if (string.IsNullOrEmpty(cmbElementRule.Text))
            {
                _SourceRule.RuleName = string.Format("Element Rule created {0}", DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss"));
            }
            else
            {
                _SourceRule.RuleName = cmbElementRule.Text;
            }

            _SourceRule.HowToFindElement = new FindElementRule() { FindingProcedure = uceiFindRule.GetDataItemFromUI() };

            if (_IdentificationList != null && _IdentificationList.Count > 0)
            {
                _SourceRule.HowToIdentifyElementList = new List<IdentifyElementDetail>();
                foreach (var myIdentificationDef in _IdentificationList)
                {
                    _SourceRule.HowToIdentifyElementList.Add(new IdentifyElementDetail()
                    {
                        Alias = myIdentificationDef.Alias,
                        HowToIdentifyElement = myIdentificationDef.IdentifyRuleControl.GetIdentificationDataItemFromUI()
                    });
                }
            }

            if (_UsageList != null && _UsageList.Count > 0)
            {
                _SourceRule.HowToUseElementList = new List<ElementUsageDetail>();
                foreach (var myUsageDef in _UsageList)
                {
                    _SourceRule.HowToUseElementList.Add(new ElementUsageDetail()
                    {
                        Alias = myUsageDef.Alias,
                        HowToUseElement = myUsageDef.UsageRuleControl.GetDataItemFromUI()
                    });
                }
            }

        }

        private void ShowErrorMessage(string message)
        {
            lblErrorMessage.Text = message;
            lblMessage.Visible = false;
            lblErrorMessage.Visible = true;
        }

        private void ShowNormalMessage(string message)
        {
            lblMessage.Text = message;
            lblErrorMessage.Visible = false;
            lblMessage.Visible = true;
        }

        private void ClearMessages()
        {
            lblErrorMessage.Visible = false;
            lblMessage.Visible = false;
        }

        private void CmdTestRule_Refresh_Click(object sender, EventArgs e)
        {
            GetSourceRuleFromUI();

            TestElementRuleRequested?.Invoke(sender, new CustomProcessRequestEventArgs()
            { TestingElementRule = _SourceRule, CustomEventHandler = OnTestElementRuleIdentifierCompleted });
        }

        public void OnTestElementRuleIdentifierCompleted(object sender, CustomAutomationEventArgs e)
        {
            if (e.ExecutionResult.IsSuccess)
            {
                if (e.ExecutionResult.IsAborted)
                {
                    AbortAutomationRequested?.Invoke(sender, null);

                    //_DiscoveryElement = e.ExecutionResult.ElementStructure;
                    //_DiscoveredDataList = e.ExecutionResult.DataListResult;
                }
            }
        }

        private void PopulateTestRuleDataResults(List<DataItem> p_dataList)
        {
            dgvTestRule_TestResultData.Rows.Clear();
            if (p_dataList != null)
            {
                foreach (var myDataItem in p_dataList)
                {
                    int rowIndex = dgvTestRule_TestResultData.Rows.Add();
                    dgvTestRule_TestResultData.Rows[rowIndex].Cells["ElementIdentifier"].Value = myDataItem.ElementIdentifierDetail;
                    dgvTestRule_TestResultData.Rows[rowIndex].Cells["DataType"].Value = Enum.GetName(typeof(DataTypeEnum), myDataItem.DataType);
                    //                    dgvTestRule_TestResultData.Rows[rowIndex].Cells["InputMode"].Value = Enum.GetName(typeof(ProcessModeEnum), myDataItem.ProcessMode);
                    dgvTestRule_TestResultData.Rows[rowIndex].Cells["Value"].Value = myDataItem.DisplayValue;
                }
            }
        }

        private void CmdTestRule_TransferDiscoveredItems_Click(object sender, EventArgs e)
        {
            //cctvUsageRule_Input_FindValue_Locator.InitialiseElementTree(_DiscoveryElement);
            //cctvUsageRule_Input_SetValue_Locator.InitialiseElementTree(_DiscoveryElement);
            //PopulateTestRuleDataResults(_DiscoveredDataList);
        }

        private void TestRuleToolStripMenuItem_Click(object sender, EventArgs e)
        {
            GetSourceRuleFromUI();
            TestElementRuleRequested?.Invoke(sender, new CustomProcessRequestEventArgs()
            {
                TestTypeRequested = TestTypeEnum.ElementRule,
                TestingElementRule = _SourceRule
            });

        }


        private void CmbUsageRule_RuleList_SelectedIndexChanged(object sender, EventArgs e)
        {
            ToggleUsageAliasEditControlsVisibility(false);

            LoadUsageDefinitionControl(_UsageList.First(x => x.Alias == (string)(cmbUsageRule_RuleList.SelectedValue)).UsageRuleControl);

        }


        private void CmdUsageRule_New_Click(object sender, EventArgs e)
        {
            pnlUsageRule_Detail.Controls.Clear();
            txtUsageRule_DefinitionName.Text = string.Empty;
            ToggleUsageAliasEditControlsVisibility(true);

        }


        private void CmdUsageRule_Edit_Click(object sender, EventArgs e)
        {
            ToggleUsageAliasEditControlsVisibility(true);
            txtUsageRule_DefinitionName.Text = cmbUsageRule_RuleList.Text;

        }

        private void CmdUsageRule_Delete_Click(object sender, EventArgs e)
        {
            pnlUsageRule_Detail.Controls.Clear();
            ToggleUsageAliasEditControlsVisibility(false);
            _UsageList.Remove(_UsageList.First(x => x.Alias == cmbUsageRule_RuleList.Text));
            PopulateUsageDefinitionList(_UsageList);
            if (cmbUsageRule_RuleList.Items.Count > 0)
            {
                LoadUsageDefinitionControl(_UsageList.First(x => x.Alias == cmbUsageRule_RuleList.Text).UsageRuleControl);
            }

        }


        private void CmdUsageRule_Save_Click(object sender, EventArgs e)
        {
            if (txtUsageRule_DefinitionName.Text.Length > 0)
            {
                if (IsNewUsageRuleDefinition)
                {
                    if (_UsageList == null)
                    {
                        _UsageList = new List<UsageDefinition>();
                    }
                    if (_UsageList.FirstOrDefault(x => x.Alias == txtUsageRule_DefinitionName.Text) == null)
                    {
                        var mydef = new UsageDefinition()
                        {
                            Alias = txtUsageRule_DefinitionName.Text,
                            UsageRuleControl = new ucElementUsage()
                        };
                        InitialiseUsageDefinition(mydef.UsageRuleControl);
                        _UsageList.Add(mydef);
                        PopulateUsageDefinitionList(_UsageList);
                    }
                }
                else
                {
                    var myItem = _UsageList.FirstOrDefault(x => x.Alias == cmbUsageRule_RuleList.Text);
                    if (myItem != null)
                    {
                        myItem.Alias = txtUsageRule_DefinitionName.Text;
                    }
                    PopulateUsageDefinitionList(_UsageList);
                }
                ToggleUsageAliasEditControlsVisibility(false);

                LoadUsageDefinitionControl(_UsageList.First(x => x.Alias == cmbUsageRule_RuleList.Text).UsageRuleControl);

            }
        }

        private void CmdUsageRule_Cancel_Click(object sender, EventArgs e)
        {
            ToggleUsageAliasEditControlsVisibility(false);

        }



        private void CmbIdentificationRule_RuleList_SelectedIndexChanged(object sender, EventArgs e)
        {
            ToggleIdentificationAliasEditControlsVisibility(false);

            LoadIdentificationDefinitionControl(_IdentificationList.First(x => x.Alias == cmbIdentifyRule_RuleList.Text).IdentifyRuleControl);

        }


        private void CmdIdentificationRule_New_Click(object sender, EventArgs e)
        {
            pnlIdentifyRule_Detail.Controls.Clear();
            txtIdentifyRule_DefinitionName.Text = string.Empty;
            ToggleIdentificationAliasEditControlsVisibility(true);

        }


        private void CmdIdentificationRule_Edit_Click(object sender, EventArgs e)
        {
            ToggleIdentificationAliasEditControlsVisibility(true);
            txtIdentifyRule_DefinitionName.Text = cmbIdentifyRule_RuleList.Text;

        }

        private void CmdIdentificationRule_Delete_Click(object sender, EventArgs e)
        {
            pnlIdentifyRule_Detail.Controls.Clear();
            ToggleIdentificationAliasEditControlsVisibility(false);
            _IdentificationList.Remove(_IdentificationList.First(x => x.Alias == cmbIdentifyRule_RuleList.Text));
            PopulateIdentificationDefinitionList(_IdentificationList);
            if (cmbIdentifyRule_RuleList.Items.Count > 0)
            {
                LoadIdentificationDefinitionControl(_IdentificationList.First(x => x.Alias == cmbIdentifyRule_RuleList.Text).IdentifyRuleControl);
            }

        }


        private void CmdIdentificationRule_Save_Click(object sender, EventArgs e)
        {
            if (txtIdentifyRule_DefinitionName.Text.Length > 0)
            {
                if (IsNewIdentifyRuleDefinition)
                {
                    if (_IdentificationList == null)
                    {
                        _IdentificationList = new List<IdentificationDefinition>();
                    }
                    if (_IdentificationList.FirstOrDefault(x => x.Alias == txtIdentifyRule_DefinitionName.Text) == null)
                    {
                        var mydef = new IdentificationDefinition()
                        {
                            Alias = txtIdentifyRule_DefinitionName.Text,
                            IdentifyRuleControl = new ucElementInteraction()
                        };
                        InitialiseIdentificationDefinition(mydef.IdentifyRuleControl);
                        _IdentificationList.Add(mydef);
                        PopulateIdentificationDefinitionList(_IdentificationList);
                    }
                }
                else
                {
                    var myItem = _IdentificationList.FirstOrDefault(x => x.Alias == cmbIdentifyRule_RuleList.Text);
                    if (myItem != null)
                    {
                        myItem.Alias = txtIdentifyRule_DefinitionName.Text;
                    }
                    PopulateIdentificationDefinitionList(_IdentificationList);
                }
                ToggleIdentificationAliasEditControlsVisibility(false);

                LoadIdentificationDefinitionControl(_IdentificationList.First(x => x.Alias == cmbIdentifyRule_RuleList.Text).IdentifyRuleControl);

            }
        }

        private void CmdIdentificationRule_Cancel_Click(object sender, EventArgs e)
        {
            ToggleIdentificationAliasEditControlsVisibility(false);

        }


        private void cmbElementRule_SelectionChangeCommitted(object sender, EventArgs e)
        {
            try
            {
                if (cmbElementRule.SelectedIndex > 0)
                {
                    _SourceRule = ElementRuleIM.ReadRule(ConversionHelper.ObjToIntegerNullable(cmbElementRule.SelectedValue));
                }
                else
                {
                    _SourceRule = null;
                }
                uceiFindRule.Initialise(_SourceRule?.HowToFindElement?.FindingProcedure);
                InitialiseIdentificationDefinition(_SourceRule?.HowToIdentifyElementList);
                InitialiseUsageDefinition(_SourceRule?.HowToUseElementList);

            }
            catch (Exception ex)
            {
                ShowErrorMessage(ex.Message);
            }
        }
    }


    public class UsageDefinition
    {
        public string Alias { get; set; }

        public ucElementUsage UsageRuleControl { get; set; }
    }

    public class IdentificationDefinition
    {
        public string Alias { get; set; }

        public ucElementInteraction IdentifyRuleControl { get; set; }
    }
}
