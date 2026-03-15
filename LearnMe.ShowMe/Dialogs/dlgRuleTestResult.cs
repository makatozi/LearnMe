using LearnMe.DefineMe;
using Microsoft.VisualBasic;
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
    public partial class dlgRuleTestResult : Form
    {
        private bool _ActivityRuleEllements_SelectedState = false;
        private RuleTestResultDetail _TestResultDetail;

        public RuleTestResultDetail SelectedIdentifiers;


        public dlgRuleTestResult(RuleTestResultDetail p_testResultDetail)
        {
            InitializeComponent();

            PopulateControls(p_testResultDetail);

            SelectedIdentifiers = null;

            _TestResultDetail = p_testResultDetail;

        }


        private void PopulateControls(RuleTestResultDetail p_testResultDetail)
        {
            if (p_testResultDetail != null)
            {
                if (!string.IsNullOrEmpty(p_testResultDetail.errorMsg))
                {
                    MessageBox.Show(p_testResultDetail.errorMsg);
                }
                else
                {
                    switch (p_testResultDetail.TestType)
                    {
                        case TestTypeEnum.ActivityScope:
                            {
                                tbcMain.TabPages.Remove(tbpElementRule);
                                lblActivityScope_ScopeResult.Text = p_testResultDetail.ScopeIsValid ? "Valid" : "Not Valid";
                                if (p_testResultDetail.ActivityRuleIdentifierList != null)
                                {
                                    foreach (var myIdentifier in p_testResultDetail.ActivityRuleIdentifierList)
                                    {
                                        lsvActivityScope_Identifiers.Items.Add(new ListViewItem() { Text = myIdentifier });

                                    }
                                    lsvActivityScope_Identifiers.View = View.List;
                                }
                                InitialiseActivityRuleDataGrid();
                                PopulateActivityRuleDataGrid(p_testResultDetail.ElementList);
                            }
                            break;
                        case TestTypeEnum.ElementRule:
                            {
                                tbcMain.TabPages.Remove(tbpActivityRuleElements);
                                tbcMain.TabPages.Remove(tbpActivityRuleScope);
                                InitialiseElementRuleDataGrid();
                                PopulateElementRuleDataGrid(p_testResultDetail.ElementList);
                            }
                            break;
                    }
                }
            }
        }

        private void InitialiseElementRuleDataGrid()
        {
            dgvElementRule_Data.Columns.Clear();
            dgvElementRule_Data.Rows.Clear();
            dgvElementRule_Data.Columns.Add("ElementIdentifier", "Identifier");
            dgvElementRule_Data.Columns.Add("DataType", "Data Type");
            dgvElementRule_Data.Columns.Add("InputMode", "Input Mode");
            dgvElementRule_Data.Columns[0].Width = (int)(dgvElementRule_Data.Width * 0.7);
            dgvElementRule_Data.Columns[1].Width = (int)(dgvElementRule_Data.Width * 0.15);
            dgvElementRule_Data.Columns[2].Width = (int)(dgvElementRule_Data.Width * 0.15);
        }

        private void InitialiseActivityRuleDataGrid()
        {
            dgvActivityElements_Data.Columns.Clear();
            dgvActivityElements_Data.Rows.Clear();
            DataGridViewCheckBoxColumn chbx_Column = new DataGridViewCheckBoxColumn();
            chbx_Column.Name = "chk_column";
            chbx_Column.HeaderText = "";
            chbx_Column.HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleRight;
            dgvActivityElements_Data.Columns.Add(chbx_Column);
            dgvActivityElements_Data.Columns.Add("ElementIdentifier", "Identifier");

            dgvActivityElements_Data.Columns[0].Width = (int)(dgvElementRule_Data.Width * 0.1);
            dgvActivityElements_Data.Columns[1].Width = (int)(dgvElementRule_Data.Width * 0.9);
        }


        private void PopulateElementRuleDataGrid(List<DataItem> p_dataList)
        {
            dgvElementRule_Data.Rows.Clear();
            if (p_dataList != null)
            {
                lblTotal.Text = p_dataList.Count.ToString();
                foreach (var myDataItem in p_dataList)
                {
                    int rowIndex = dgvElementRule_Data.Rows.Add();
                    string elementIdentifier = myDataItem.ElementIdentifierDetail.ElementIdentifier;
                    if (myDataItem.ElementIdentifierDetail.AliasList != null && myDataItem.ElementIdentifierDetail.AliasList.Count > 0)
                    {
                        foreach (var alias in myDataItem.ElementIdentifierDetail.AliasList)
                        {
                            elementIdentifier += string.Format(", [{0}]", alias);
                        }
                    }
                    dgvElementRule_Data.Rows[rowIndex].Cells["ElementIdentifier"].Value = elementIdentifier;
                    dgvElementRule_Data.Rows[rowIndex].Cells["DataType"].Value = Enum.GetName(typeof(DataTypeEnum), myDataItem.DataType);
                    //    dgvElementRule_Data.Rows[rowIndex].Cells["InputMode"].Value = Enum.GetName(typeof(ProcessModeEnum), myDataItem.ProcessMode);                   
                }
            }
            else
            {
                lblTotal.Text = "N/A";
            }
        }


        private void PopulateActivityRuleDataGrid(List<DataItem> p_dataList)
        {
            dgvActivityElements_Data.Rows.Clear();
            if (p_dataList != null)
            {
                lblTotal.Text = p_dataList.Count.ToString();
                foreach (var myDataItem in p_dataList)
                {
                    int rowIndex = dgvActivityElements_Data.Rows.Add();
                    string elementIdentifier = myDataItem.ElementIdentifierDetail.ElementIdentifier;
                    if (myDataItem.ElementIdentifierDetail.AliasList != null && myDataItem.ElementIdentifierDetail.AliasList.Count > 0)
                    {
                        foreach (var alias in myDataItem.ElementIdentifierDetail.AliasList)
                        {
                            elementIdentifier += string.Format(", [{0}]", alias);
                        }
                    }
                    dgvActivityElements_Data.Rows[rowIndex].Cells["ElementIdentifier"].Value = elementIdentifier;
                    //    dgvElementRule_Data.Rows[rowIndex].Cells["InputMode"].Value = Enum.GetName(typeof(ProcessModeEnum), myDataItem.ProcessMode);                   
                }
            }
            else
            {
                lblTotal.Text = "N/A";
            }
        }

        private void cmdActivityElements_AddToActivity_Click(object sender, EventArgs e)
        {
            SelectedIdentifiers = new RuleTestResultDetail() {  ElementList = new List<DataItem>()};
            foreach (DataGridViewRow row in dgvActivityElements_Data.Rows)
            {
                DataGridViewCheckBoxCell checkBoxCell = (DataGridViewCheckBoxCell)row.Cells["chk_column"];
                if ((bool)checkBoxCell.FormattedValue)
                {
                    var selectedElement = row.Cells["ElementIdentifier"].Value.ToString().Split("[")[0].Trim();

                    SelectedIdentifiers.ElementList.Add(_TestResultDetail.ElementList.FirstOrDefault(x => x.ElementIdentifierDetail.ElementIdentifier == selectedElement));

                }
            }
            Close();
        }

        private void cmdActivityRuleElements_SelectAll_Click(object sender, EventArgs e)
        {
            _ActivityRuleEllements_SelectedState = !_ActivityRuleEllements_SelectedState;
            foreach (DataGridViewRow row in dgvActivityElements_Data.Rows)
            {
                var myNewcheckBoxCell = new DataGridViewCheckBoxCell();

                row.Cells["chk_column"] = myNewcheckBoxCell;
                myNewcheckBoxCell.Value = _ActivityRuleEllements_SelectedState;
            }
        }
    }

    public class RuleTestResultDetail
    {
        public TestTypeEnum TestType { get; set; }

        public bool ScopeIsValid { get; set; }

        public List<string> ActivityRuleIdentifierList { get; set; }

        public List<DataItem> ElementList { get; set; }

        public string errorMsg { get; set; }
    }
}
