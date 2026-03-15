using LearnMe.DefineMe;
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

namespace LearnMe.Dialogs
{
    public partial class dlgActivityRuleDefinition : Form
    {
        public event ProcessRequestHandler HighlightElementSelected;
        public event ProcessRequestHandler AbortAutomationRequested;
        public event ProcessRequestHandler RediscoverSelected;
        public event ProcessRequestHandler TestRuleRequested;

        ActivityRule _SourceRule = null;
        List<ElementRule> _AvailableElementRuleList = null;
        List<ElementRule> _LinkedElementRuleList = null;

        bool _IsInitialised = false;
        public ActivityRule DefinedRule
        {
            get
            {
                return _SourceRule;
            }
        }

        public dlgActivityRuleDefinition(ActivityRule p_activityRule = null)
        {
            InitializeComponent();
            _SourceRule = p_activityRule;
            if (_SourceRule == null)
            {
                _SourceRule = new ActivityRule();
            }
            _AvailableElementRuleList = null;
            _LinkedElementRuleList = null;

            _IsInitialised = false;
            InitialiseControls();
            PopulateControls();
            _IsInitialised = true;

        }


        private void InitialiseControls()
        {
            try
            {
                ClearMessages();
                InitialiseScopeRuleControls();
                InitialiseIdentifyRuleControls();
                InitialiseImplementRuleControls();
            }
            catch (Exception ex)
            {
                ShowErrorMessage(ex.Message);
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


        private void InitialiseScopeRuleControls()
        {
            uceiActivityScope.Initialise(null, false, false);
            uceiActivityScope.Width = tbpScope.Width;
            uceiActivityScope.Height = tbpScope.Height - 14;
            uceiActivityScope.CheckBoxes = true;
            uceiActivityScope.Control_ElementLocator.IsActivitySelectionVisible = false;
            uceiActivityScope.Control_ElementLocator.Locator_RediscoverSelected += Generic_ElementLocator_RediscoverSelected;
            uceiActivityScope.Control_ElementLocator.Locator_HighlightElementSelected += Generic_ElementLocator_HighlightElementSelected;
        }


        private void InitialiseIdentifyRuleControls()
        {
            uceiActivityIdentify.Initialise(null, true, false);
            uceiActivityIdentify.Width = tbpIdentify.Width;
            uceiActivityIdentify.Height = tbpIdentify.Height - 14;
            uceiActivityIdentify.CheckBoxes = true;
            uceiActivityIdentify.Control_ElementLocator.IsActivitySelectionVisible = false;
            uceiActivityIdentify.Control_ElementLocator.Locator_RediscoverSelected += Generic_ElementLocator_RediscoverSelected;
            uceiActivityIdentify.Control_ElementLocator.Locator_HighlightElementSelected += Generic_ElementLocator_HighlightElementSelected;

        }


        private void InitialiseImplementRuleControls()
        {
            uceiActivityImplement_Commence.Initialise(null, false, true);
            uceiActivityImplement_Commence.Width = tbpImplementRule_Commecement.Width;
            uceiActivityImplement_Commence.Height = tbpImplementRule_Commecement.Height;
            uceiActivityImplement_Commence.CheckBoxes = true;
            uceiActivityImplement_Commence.Control_ElementLocator.IsActivitySelectionVisible = false;
            uceiActivityImplement_Commence.Control_ElementLocator.Locator_RediscoverSelected += Generic_ElementLocator_RediscoverSelected;
            uceiActivityImplement_Commence.Control_ElementLocator.Locator_HighlightElementSelected += Generic_ElementLocator_HighlightElementSelected;

            InitialiseElementRuleSelectionControls();

            uceiActivityImplement_Complete.Initialise(null, false, true);
            uceiActivityImplement_Complete.Width = tbpImplementRule_Complete.Width;
            uceiActivityImplement_Complete.Height = tbpImplementRule_Complete.Height;
            uceiActivityImplement_Complete.CheckBoxes = true;
            uceiActivityImplement_Complete.Control_ElementLocator.IsActivitySelectionVisible = false;
            uceiActivityImplement_Complete.Control_ElementLocator.Locator_RediscoverSelected += Generic_ElementLocator_RediscoverSelected;
            uceiActivityImplement_Complete.Control_ElementLocator.Locator_HighlightElementSelected += Generic_ElementLocator_HighlightElementSelected;

        }


        private void Generic_ElementLocator_RediscoverSelected(object sender, CustomProcessRequestEventArgs e)
        {
            RediscoverSelected?.Invoke(sender, e);
        }


        private void Generic_ElementLocator_HighlightElementSelected(object sender, CustomProcessRequestEventArgs e)
        {
            HighlightElementSelected?.Invoke(sender, e);
        }


        private void InitialiseElementRuleSelectionControls()
        {
            InitialiseLinkedElementRulesGrid();
            InitialiseAvailableElementRulesGrid();
        }

        private void InitialiseAvailableElementRulesGrid()
        {
            dgvImplement_Complete_AvailableElementRules.Columns.Clear();
            dgvImplement_Complete_AvailableElementRules.Rows.Clear();
            dgvImplement_Complete_AvailableElementRules.Columns.Add("ElementRuleId", "Id");
            dgvImplement_Complete_AvailableElementRules.Columns.Add("ElementRuleTitle", "Title");
            DataGridViewButtonColumn btn = new DataGridViewButtonColumn();
            dgvImplement_Complete_AvailableElementRules.Columns.Add(btn);
            btn.Name = "EditRule";
            btn.Text = "...";
            btn.UseColumnTextForButtonValue = true;
            btn = new DataGridViewButtonColumn();
            dgvImplement_Complete_AvailableElementRules.Columns.Add(btn);
            btn.Name = "TestRule";
            btn.Text = "T";
            btn.UseColumnTextForButtonValue = true;
            btn = new DataGridViewButtonColumn();
            dgvImplement_Complete_AvailableElementRules.Columns.Add(btn);
            btn.Name = "AddRule";
            btn.Text = "Halo";
            btn.UseColumnTextForButtonValue = true;
            dgvImplement_Complete_AvailableElementRules.Columns[0].Visible = false;
            dgvImplement_Complete_AvailableElementRules.Columns[1].Width = (int)(dgvImplement_Complete_AvailableElementRules.Width * 0.7);
            dgvImplement_Complete_AvailableElementRules.Columns[2].Width = (int)(dgvImplement_Complete_AvailableElementRules.Width * 0.1);
            dgvImplement_Complete_AvailableElementRules.Columns[3].Width = (int)(dgvImplement_Complete_AvailableElementRules.Width * 0.1);
            dgvImplement_Complete_AvailableElementRules.Columns[4].Width = (int)(dgvImplement_Complete_AvailableElementRules.Width * 0.1);
        }

        private void InitialiseLinkedElementRulesGrid()
        {
            dgvImplement_Complete_CurrentRules.Columns.Clear();
            dgvImplement_Complete_CurrentRules.Rows.Clear();
            dgvImplement_Complete_CurrentRules.Columns.Add("ElementRuleId", "Id");
            dgvImplement_Complete_CurrentRules.Columns.Add("ElementRuleTitle", "Title");
            DataGridViewButtonColumn btn = new DataGridViewButtonColumn();
            dgvImplement_Complete_CurrentRules.Columns.Add(btn);
            btn.Text = "...";
            btn.Name = "EditRule";
            btn.UseColumnTextForButtonValue = true;
            btn = new DataGridViewButtonColumn();
            dgvImplement_Complete_CurrentRules.Columns.Add(btn);
            btn.Text = "T";
            btn.Name = "TestRule";
            btn.UseColumnTextForButtonValue = true;
            btn = new DataGridViewButtonColumn();
            dgvImplement_Complete_CurrentRules.Columns.Add(btn);
            btn.Text = "Adios";
            btn.Name = "RemoveRule";
            btn.UseColumnTextForButtonValue = true;

            dgvImplement_Complete_CurrentRules.Columns[0].Visible = false;
            dgvImplement_Complete_CurrentRules.Columns[1].Width = (int)(dgvImplement_Complete_CurrentRules.Width * 0.7);
            dgvImplement_Complete_CurrentRules.Columns[2].Width = (int)(dgvImplement_Complete_CurrentRules.Width * 0.1);
            dgvImplement_Complete_CurrentRules.Columns[3].Width = (int)(dgvImplement_Complete_CurrentRules.Width * 0.1);
            dgvImplement_Complete_CurrentRules.Columns[4].Width = (int)(dgvImplement_Complete_CurrentRules.Width * 0.1);

        }



        private void PopulateControls()
        {
            try
            {
                PopulateActivityRuleDropDown();

                PopulateScopeRuleControls();
                PopulateIdentifyRuleControls();
                PopulateImplementRuleControls();
            }
            catch (Exception ex)
            {
                ShowErrorMessage(ex.Message);
            }

        }

        private void PopulateActivityRuleDropDown()
        {
            cmbActivityRule.DataSource = null;
            cmbActivityRule.Items.Clear();
            List<ActivityRule> ruleList = ActivityRuleIM.GetRuleList(EnvironmentVariables.ProjectId.Value, true);
            if (ruleList != null)
            {
                cmbActivityRule.DataSource = ruleList;
                cmbActivityRule.DisplayMember = "Title";
                cmbActivityRule.ValueMember = "RuleId";
                cmbActivityRule.SelectedIndex = 0;
                if (_SourceRule != null && _SourceRule.RuleId.HasValue)
                {
                    cmbActivityRule.Text = _SourceRule.Title;
                }
            }

        }

        private void PopulateScopeRuleControls()
        {
            uceiActivityScope.Initialise(_SourceRule?.HowToScope?.FindingProcedure);

        }


        private void PopulateIdentifyRuleControls()
        {
            uceiActivityIdentify.Initialise(_SourceRule?.HowToIdentify?.IdentifyingProcedure, true);
        }

        private void PopulateElementRuleSelectionControls()
        {
            if (_LinkedElementRuleList == null)
            {
                _LinkedElementRuleList = _SourceRule?.HowToImplement?.ElementRuleList == null ? null : _SourceRule.HowToImplement.ElementRuleList.Values.ToList();
            }
            if (_AvailableElementRuleList == null)
            {
                RefreshAvailableElementRuleList();
            }
            PopulateLinkedElementRuleGrid(_LinkedElementRuleList);
            PopulateAvailableElementRuleGrid(_AvailableElementRuleList);
        }


        private void PopulateImplementRuleControls()
        {
            uceiActivityImplement_Commence.Initialise(_SourceRule?.HowToImplement?.HowToCommence, false, true);
            PopulateElementRuleSelectionControls();
            uceiActivityImplement_Complete.Initialise(_SourceRule?.HowToImplement?.HowToComplete, false, true);

        }



        private void PopulateAvailableElementRuleGrid(List<ElementRule> elementRuleList)
        {
            dgvImplement_Complete_AvailableElementRules.Rows.Clear();
            if (elementRuleList != null)
            {
                foreach (ElementRule myRule in elementRuleList)
                {
                    int rowIndex = dgvImplement_Complete_AvailableElementRules.Rows.Add();
                    dgvImplement_Complete_AvailableElementRules.Rows[rowIndex].Cells["ElementRuleId"].Value = myRule.RuleId;
                    dgvImplement_Complete_AvailableElementRules.Rows[rowIndex].Cells["ElementRuleTitle"].Value = myRule.RuleName;
                }
            }
        }


        private void PopulateLinkedElementRuleGrid(List<ElementRule> elementRuleList)
        {
            dgvImplement_Complete_CurrentRules.Rows.Clear();
            if (elementRuleList != null)
            {
                foreach (ElementRule myRule in elementRuleList)
                {
                    int rowIndex = dgvImplement_Complete_CurrentRules.Rows.Add();
                    dgvImplement_Complete_CurrentRules.Rows[rowIndex].Cells["ElementRuleId"].Value = myRule.RuleId;
                    dgvImplement_Complete_CurrentRules.Rows[rowIndex].Cells["ElementRuleTitle"].Value = myRule.RuleName;
                }

            }
        }


        private void CmdClose_Click(object sender, EventArgs e)
        {
            Close();
        }


        private void DgvImplement_Complete_CurrentRules_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
                if (e.RowIndex >= 0)
                {
                    var selectedRow = dgvImplement_Complete_CurrentRules.Rows[e.RowIndex];
                    int selectedRuleId = ConversionHelper.ObjToInteger(selectedRow.Cells["ElementRuleId"].Value);
                    string selectedRuleTitle = ConversionHelper.ObjToString(selectedRow.Cells["ElementRuleTitle"].Value);
                    if (e.ColumnIndex == dgvImplement_Complete_CurrentRules.Columns["EditRule"].Index)
                    {
                        dlgElementRuleDefinition myElementRuleDefinition =
                            new dlgElementRuleDefinition(p_elementRule: ElementRuleIM.ReadRule(selectedRuleId));
                        myElementRuleDefinition.TestElementRuleRequested += MyElementRuleDefinition_TestElementRuleRequested;
                        myElementRuleDefinition.AbortAutomationRequested += MyElementRuleDefinition_AbortAutomationRequested;
                        myElementRuleDefinition.RediscoverSelected += Generic_ElementLocator_RediscoverSelected;
                        myElementRuleDefinition.ShowDialog();
                        PopulateElementRuleSelectionControls();

                    }
                    else if (e.ColumnIndex == dgvImplement_Complete_CurrentRules.Columns["TestRule"].Index)
                    {
                        InvokeTestElementRuleRequest(ElementRuleIM.ReadRule(selectedRuleId));
                    }

                    else if (e.ColumnIndex == dgvImplement_Complete_CurrentRules.Columns["RemoveRule"].Index)
                    {
                        _SourceRule.HowToImplement.ElementRuleList.Remove(e.RowIndex);

                        if (_AvailableElementRuleList == null)
                        {
                            _AvailableElementRuleList = new List<ElementRule>() { new ElementRule() { RuleId = selectedRuleId, RuleName = selectedRuleTitle } };
                        }
                        else
                        {
                            _AvailableElementRuleList.Add(new ElementRule() { RuleId = selectedRuleId, RuleName = selectedRuleTitle });

                        }
                        _LinkedElementRuleList.RemoveAt(e.RowIndex);
                        PopulateElementRuleSelectionControls();
                    }
                }
            }
            catch (Exception ex)
            {
                ShowErrorMessage(ex.Message);
            }

        }

        private void SaveToolStripMenuItem_Click(object sender, EventArgs e)
        {
            try
            {
                if (_SourceRule == null)
                {
                    _SourceRule = new ActivityRule();
                }
                if (string.IsNullOrEmpty(cmbActivityRule.Text))
                {
                    _SourceRule.Title = string.Format("Activity Rule created {0}", DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss"));
                }
                else
                {
                    _SourceRule.Title = cmbActivityRule.Text;
                }

                var findingProcedure = uceiActivityScope.GetDataItemFromUI();
                if(findingProcedure.IsEmpty)
                {
                    _SourceRule.HowToScope = null;
                }
                else
                {
                    _SourceRule.HowToScope = new FindElementRule() { FindingProcedure = findingProcedure };
                }
                var identifyingProcedure = uceiActivityIdentify.GetDataItemFromUI();
                if (identifyingProcedure.IsEmpty)
                {
                    _SourceRule.HowToIdentify = null;
                }
                else
                {
                    _SourceRule.HowToIdentify = new IdentifyElementRule() { IdentifyingProcedure = identifyingProcedure };
                }
                _SourceRule.HowToImplement = new ActivityImplementationRule();
                var howToCommenceDetail = uceiActivityImplement_Commence.GetDataItemFromUI();
                _SourceRule.HowToImplement.HowToCommence = howToCommenceDetail.IsEmpty ? null : howToCommenceDetail;
                var howToCompleteDetail = uceiActivityImplement_Complete.GetDataItemFromUI();
                _SourceRule.HowToImplement.HowToComplete = howToCompleteDetail.IsEmpty ? null : howToCompleteDetail;

                _SourceRule.HowToImplement.ElementRuleList = GetLinkedElementRuleList();

                _SourceRule.RuleId = ActivityRuleIM.SaveRule(EnvironmentVariables.ProjectId.Value, _SourceRule);

                ShowNormalMessage(string.Format("Activity Rule {0} saved successfully", _SourceRule.Title));
                PopulateActivityRuleDropDown();
                _SourceRule = ActivityRuleIM.ReadRule(ConversionHelper.ObjToIntegerNullable(_SourceRule.RuleId));
                _AvailableElementRuleList = null;
                _LinkedElementRuleList = null;
                PopulateControls();
            }
            catch (Exception ex)
            {
                ShowErrorMessage(ex.Message);
            }

        }

        private SortedDictionary<int, ElementRule> GetLinkedElementRuleList()
        {
            SortedDictionary<int, ElementRule> r_ruleList = null;

            if (dgvImplement_Complete_CurrentRules.Rows.Count > 0)
            {
                r_ruleList = new SortedDictionary<int, ElementRule>();
                int cnt = 1;
                foreach (DataGridViewRow myRow in dgvImplement_Complete_CurrentRules.Rows)
                {
                    int? elementRuleId = ConversionHelper.ObjToIntegerNullable(myRow.Cells["ElementRuleId"].Value);
                    if (elementRuleId.HasValue)
                    {
                        r_ruleList.Add(cnt++, new ElementRule() { RuleId = elementRuleId });
                    }
                }
            }
            return r_ruleList;
        }


        private void NewToolStripMenuItem_Click(object sender, EventArgs e)
        {
            try
            {
                _SourceRule = new ActivityRule();
                PopulateControls();
            }
            catch (Exception ex)
            {
                ShowErrorMessage(ex.Message);
            }

        }

        private void CmdNewElementRule_Click(object sender, EventArgs e)
        {
            try
            {
                dlgElementRuleDefinition myElementRuleDefinition = new dlgElementRuleDefinition(p_elementRule: new ElementRule());
                myElementRuleDefinition.TestElementRuleRequested += MyElementRuleDefinition_TestElementRuleRequested;
                myElementRuleDefinition.AbortAutomationRequested += MyElementRuleDefinition_AbortAutomationRequested;
                myElementRuleDefinition.RediscoverSelected += Generic_ElementLocator_RediscoverSelected;
                myElementRuleDefinition.ShowDialog();
                RefreshAvailableElementRuleList();
                PopulateElementRuleSelectionControls();

            }
            catch (Exception ex)
            {
                ShowErrorMessage(ex.Message);
            }


        }

        private void RefreshAvailableElementRuleList()
        {
            _AvailableElementRuleList = ElementRuleIM.GetActivityRuleElementRuleExclusionList(EnvironmentVariables.ProjectId.Value, _SourceRule?.RuleId);
        }

        private void MyElementRuleDefinition_TestElementRuleRequested(object sender, CustomProcessRequestEventArgs e)
        {
            InvokeTestElementRuleRequest(e.TestingElementRule);
        }


        private void InvokeTestElementRuleRequest(ElementRule p_effectiveRule)
        {
            CustomProcessRequestEventArgs e = new CustomProcessRequestEventArgs();
            e.TestingActivityRule = new ActivityRule()
            {
                HowToScope = new FindElementRule() { FindingProcedure = uceiActivityScope.GetDataItemFromUI() },
                HowToIdentify = new IdentifyElementRule() { IdentifyingProcedure = uceiActivityIdentify.GetDataItemFromUI() },
                HowToImplement = new ActivityImplementationRule()
                {
                    HowToCommence = uceiActivityImplement_Commence.GetDataItemFromUI(),
                    ElementRuleList = new SortedDictionary<int, ElementRule>()
                }
            };
            e.TestingActivityRule.HowToImplement.ElementRuleList.Add(1, p_effectiveRule);
            e.TestTypeRequested = TestTypeEnum.ElementRule;

            TestRuleRequested?.Invoke(this, e);
        }

        private void MyElementRuleDefinition_AbortAutomationRequested(object sender, CustomProcessRequestEventArgs e)
        {
            AbortAutomationRequested?.Invoke(sender, e);
        }


        private void DgvImplement_Complete_AvailableRules_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
                if (e.RowIndex >= 0)
                {
                    var selectedRow = dgvImplement_Complete_AvailableElementRules.Rows[e.RowIndex];
                    int selectedRuleId = ConversionHelper.ObjToInteger(selectedRow.Cells["ElementRuleId"].Value);
                    string selectedRuleTitle = ConversionHelper.ObjToString(selectedRow.Cells["ElementRuleTitle"].Value);

                    if (e.ColumnIndex == dgvImplement_Complete_AvailableElementRules.Columns["EditRule"].Index)
                    {
                        dlgElementRuleDefinition myElementRuleDefinition = new dlgElementRuleDefinition(p_elementRule: ElementRuleIM.ReadRule(selectedRuleId));
                        myElementRuleDefinition.TestElementRuleRequested += MyElementRuleDefinition_TestElementRuleRequested;
                        myElementRuleDefinition.AbortAutomationRequested += MyElementRuleDefinition_AbortAutomationRequested;
                        myElementRuleDefinition.RediscoverSelected += Generic_ElementLocator_RediscoverSelected;
                        myElementRuleDefinition.ShowDialog();
                        PopulateElementRuleSelectionControls();

                    }
                    else if (e.ColumnIndex == dgvImplement_Complete_AvailableElementRules.Columns["TestRule"].Index)
                    {
                        InvokeTestElementRuleRequest(ElementRuleIM.ReadRule(selectedRuleId));

                    }
                    else if (e.ColumnIndex == dgvImplement_Complete_AvailableElementRules.Columns["AddRule"].Index)
                    {
                        if (_SourceRule.HowToImplement == null)
                        {
                            _SourceRule.HowToImplement = new ActivityImplementationRule();
                            _SourceRule.HowToImplement.ElementRuleList = new SortedDictionary<int, ElementRule>();
                            _SourceRule.HowToImplement.ElementRuleList.Add(1, new ElementRule() { RuleId = selectedRuleId, RuleName = selectedRuleTitle });
                        }
                        else
                        {
                            if (_SourceRule.HowToImplement.ElementRuleList == null)
                            {
                                _SourceRule.HowToImplement.ElementRuleList = new SortedDictionary<int, ElementRule>();
                            }
                            int newKey = 1;
                            if(_SourceRule.HowToImplement.ElementRuleList.Count > 0)
                            {
                                newKey = _SourceRule.HowToImplement.ElementRuleList.Keys.Max() + 1;
                            }
                            _SourceRule.HowToImplement.ElementRuleList.Add(newKey, new ElementRule() { RuleId = selectedRuleId, RuleName = selectedRuleTitle });
                        }
                        if (_LinkedElementRuleList == null)
                        {
                            _LinkedElementRuleList = new List<ElementRule>() { new ElementRule() { RuleId = selectedRuleId, RuleName = selectedRuleTitle } };
                        }
                        else
                        {
                            _LinkedElementRuleList.Add(new ElementRule() { RuleId = selectedRuleId, RuleName = selectedRuleTitle });

                        }
                        _AvailableElementRuleList.RemoveAt(e.RowIndex);

                        PopulateElementRuleSelectionControls();
                    }
                }
            }
            catch (Exception ex)
            {
                ShowErrorMessage(ex.Message);
            }
        }

        private void CmbActivityRule_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbActivityRule.SelectedValue != null)
            {
                _SourceRule = ActivityRuleIM.ReadRule(ConversionHelper.ObjToIntegerNullable(cmbActivityRule.SelectedValue));
                _AvailableElementRuleList = null;
                _LinkedElementRuleList = null;
                PopulateControls();
            }
        }

        private void TestActivityRuleToolStripMenuItem_Click(object sender, EventArgs e)
        {
            TestRuleRequested?.Invoke(sender, new CustomProcessRequestEventArgs()
            {
                TestTypeRequested = TestTypeEnum.ActivityScope,
                TestingActivityRule = new ActivityRule()
                {
                    HowToScope = new FindElementRule() { FindingProcedure = uceiActivityScope.GetDataItemFromUI() },
                    HowToIdentify = new IdentifyElementRule() { IdentifyingProcedure = uceiActivityIdentify.GetDataItemFromUI() }
                }
            });
        }

        private void testUsageToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }
    }
}
