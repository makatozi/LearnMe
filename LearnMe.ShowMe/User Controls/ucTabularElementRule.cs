using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using LearnMe.DefineMe;

namespace LearnMe.User_Controls
{
    public partial class ucTabularElementRule : UserControl
    {
        public event ProcessRequestHandler RediscoverSelected;
        public event ProcessRequestHandler HighlightElementSelected;

        private int _width = 0;
        private int _height = 0;

        private UseTabularElementRule _CurrentTabularElementRule;
        private List<CellDefinition> _CellList = null;

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
        [Description("Set the width of the custom control")]
        [Browsable(true)]
        public new int Width
        {
            set
            {
                int rightPadding = 2;
                _width = value;
                this.Size = new Size(value, this.Height);
                int tabPanelPadding = 8;
                tbcMain.Width = _width - rightPadding;
                tbpColumnHeader.Width = tbcMain.Width - tabPanelPadding;
                tbpRowLocator.Width = tbcMain.Width - tabPanelPadding;
                tbpCellValue.Width = tbcMain.Width - tabPanelPadding;

                uceiColumnHeaderDefintion.Width = tbpColumnHeader.Width - rightPadding;
                uceiRowScope.Width = tbpRowLocator.Width - rightPadding;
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
                int bottomPadding = 2;

                _height = value;
                this.Size = new Size(this.Width, value);
                int tabPanelPadding = 26;

                tbcMain.Height = value - bottomPadding;
                tbpColumnHeader.Height = tbcMain.Height - tabPanelPadding;
                tbpRowLocator.Height = tbcMain.Height - tabPanelPadding;
                tbpCellValue.Height = tbcMain.Height - tabPanelPadding;

                uceiColumnHeaderDefintion.Height = tbpColumnHeader.Height - bottomPadding;
                uceiRowScope.Height = tbpRowLocator.Height - bottomPadding;
            }
            get
            {
                return _height;
            }
        }


        private bool IsNewCellDefinition
        {
            get
            {
                return pnlCellDef_Detail.Controls.Count == 0;
            }
        }


        public ucElementInteraction Control_RowScope
        {
            get
            {
                return uceiRowScope;
            }
        }


        public ucElementInteraction Control_ColumnHeader
        {
            get
            {
                return uceiColumnHeaderDefintion;
            }
        }


        public ucTabularElementRule()
        {
            InitializeComponent();
        }


        public void Initialise(UseTabularElementRule p_tabularRule = null)
        {
            InitialiseControls();
            _CurrentTabularElementRule = p_tabularRule;
            PopulateControls();
        }


        public UseTabularElementRule GetDataItemFromUI()
        {
            UseTabularElementRule r_data = null;
            if (_CellList != null && _CellList.Count > 0)
            {
                r_data = new UseTabularElementRule();
                r_data.RowHeaderLocator = uceiColumnHeaderDefintion.GetDataItemFromUI();
                r_data.DataRowLocator = uceiRowScope.GetDataItemFromUI();
                r_data.CellRuleList = new List<TableCellRule>();
                foreach (var myCell in _CellList)
                {
                    r_data.CellRuleList.Add(new TableCellRule()
                    {
                        TextIdentifier = myCell.Alias,
                        HowToUseCellItem = myCell.UsageRuleControl.GetDataItemFromUI()
                    });
                }
            }

            return r_data;
        }


        private void PopulateControls()
        {
            if (_CurrentTabularElementRule != null)
            {
                uceiColumnHeaderDefintion.Initialise(_CurrentTabularElementRule.RowHeaderLocator);
                uceiRowScope.Initialise(_CurrentTabularElementRule.DataColumnLocator);
                InitialiseCellDefinition(_CurrentTabularElementRule.CellRuleList);
            }
        }


        private void InitialiseControls()
        {
            uceiColumnHeaderDefintion.Initialise();
            uceiRowScope.Initialise();
            _CellList = null;

            uceiColumnHeaderDefintion.Control_ElementLocator.Locator_RediscoverSelected += Generic_RediscoverSelected;
            uceiRowScope.Control_ElementLocator.Locator_RediscoverSelected += Generic_RediscoverSelected;

            uceiColumnHeaderDefintion.Control_ElementLocator.Locator_HighlightElementSelected += Generic_HighlightElementSelected;
            uceiRowScope.Control_ElementLocator.Locator_HighlightElementSelected += Generic_HighlightElementSelected;

            uceiColumnHeaderDefintion.Width = tbpColumnHeader.Width;
            uceiColumnHeaderDefintion.Height = tbpColumnHeader.Height - 26;

            uceiRowScope.Width = tbpRowLocator.Width;
            uceiRowScope.Height = tbpRowLocator.Height - 26;

        }


        private void Generic_HighlightElementSelected(object sender, CustomProcessRequestEventArgs e)
        {
            HighlightElementSelected?.Invoke(sender, e);
        }


        private void Generic_RediscoverSelected(object sender, CustomProcessRequestEventArgs e)
        {
            RediscoverSelected?.Invoke(sender, e);
        }


        private void InitialiseCellDefinition(List<TableCellRule> p_cellList = null)
        {
            pnlCellDef_Detail.Controls.Clear();
            InitialiseCellDefintionControlList(p_cellList);
            ToggleCellAliasEditControlsVisibility(false);


        }


        private void InitialiseCellDefintionControlList(List<TableCellRule> p_cellList)
        {
            if (_CurrentTabularElementRule.CellRuleList != null)
            {
                _CellList = new List<CellDefinition>();
                foreach (var myCellRule in p_cellList)
                {
                    var mydef = new CellDefinition()
                    {
                        Alias = myCellRule.TextIdentifier,
                        UsageRuleControl = new ucElementUsage()
                    };
                    InitialiseCellDefinition(mydef.UsageRuleControl, myCellRule.HowToUseCellItem);
                    _CellList.Add(mydef);
                }
            }
        }


        private void ToggleCellAliasEditControlsVisibility(bool p_isVisible)
        {
            txtCellDef_DefinitionName.Visible = p_isVisible;
            cmdCellDef_Cancel.Visible = p_isVisible;
            cmdCellDef_Save.Visible = p_isVisible;
        }

        private void PopulateCellDefinitionList(List<CellDefinition> p_cellList)
        {
            cmbCellDef_DefinitionList.DataSource = null;
            cmbCellDef_DefinitionList.Items.Clear();

            if (p_cellList != null)
            {
                cmbCellDef_DefinitionList.DataSource = p_cellList;
                cmbCellDef_DefinitionList.ValueMember = "Alias";
                cmbCellDef_DefinitionList.DisplayMember = "Alias";
                cmbCellDef_DefinitionList.SelectedIndex = 0;
            }
        }

        //@13:17 19/10/20 - remember father crying in disappointment!!!!!!!!!!!!!@!Q
        private void InitialiseCellDefinition(ucElementUsage p_cellDefinitionControl, UseElementRule p_cellRule = null)
        {
            if (p_cellDefinitionControl != null)
            {
                p_cellDefinitionControl.Initialise(p_cellRule);

                p_cellDefinitionControl.Control_InputRule_Invoke.Control_ElementLocator.CheckBoxes = true;
                p_cellDefinitionControl.Control_InputRule_Dismiss.Control_ElementLocator.CheckBoxes = true;
                p_cellDefinitionControl.Control_InputRule_FindValue.Control_ElementLocator.CheckBoxes = true;
                p_cellDefinitionControl.Control_InputRule_SetValue.Control_ElementLocator.CheckBoxes = true;

                p_cellDefinitionControl.Control_ReadRule.Control_ElementLocator.CheckBoxes = true;

                p_cellDefinitionControl.Control_TabularRule.Control_ColumnHeader.Control_ElementLocator.CheckBoxes = true;
                p_cellDefinitionControl.Control_TabularRule.Control_RowScope.Control_ElementLocator.CheckBoxes = true;

                p_cellDefinitionControl.RediscoverSelected += Generic_RediscoverSelected;
            }
        }


        private void LoadCellDefinitionControl(ucElementUsage p_cellDefinitionControl)
        {
            pnlCellDef_Detail.Controls.Clear();
            if (p_cellDefinitionControl != null)
            {
                p_cellDefinitionControl.Width = pnlCellDef_Detail.Width;
                p_cellDefinitionControl.Height = pnlCellDef_Detail.Height - 7;

                pnlCellDef_Detail.Controls.Add(p_cellDefinitionControl);
                p_cellDefinitionControl.Location = new Point(0, 7);
            }
        }

        private void CmdCellDef_Edit_Click(object sender, EventArgs e)
        {
            ToggleCellAliasEditControlsVisibility(true);
            txtCellDef_DefinitionName.Text = cmbCellDef_DefinitionList.Text;
        }

        private void CmdCellDef_Delete_Click(object sender, EventArgs e)
        {
            pnlCellDef_Detail.Controls.Clear();
            ToggleCellAliasEditControlsVisibility(false);
            _CellList.Remove(_CellList.First(x => x.Alias == cmbCellDef_DefinitionList.Text));
            PopulateCellDefinitionList(_CellList);
            if (cmbCellDef_DefinitionList.Items.Count > 0)
            {
                LoadCellDefinitionControl(_CellList.First(x => x.Alias == cmbCellDef_DefinitionList.Text).UsageRuleControl);
            }
        }

        private void CmdCellDef_New_Click(object sender, EventArgs e)
        {
            pnlCellDef_Detail.Controls.Clear();
            txtCellDef_DefinitionName.Text = string.Empty;
            ToggleCellAliasEditControlsVisibility(true);
        }

        private void CmdCellDef_Save_Click(object sender, EventArgs e)
        {
            if (txtCellDef_DefinitionName.Text.Length > 0)
            {
                if (IsNewCellDefinition)
                {
                    if (_CellList == null)
                    {
                        _CellList = new List<CellDefinition>();
                    }
                    if (_CellList.FirstOrDefault(x => x.Alias == txtCellDef_DefinitionName.Text) == null)
                    {
                        var mydef = new CellDefinition()
                        {
                            Alias = txtCellDef_DefinitionName.Text,
                            UsageRuleControl = new ucElementUsage()
                        };
                        InitialiseCellDefinition(mydef.UsageRuleControl);
                        _CellList.Add(mydef);
                        PopulateCellDefinitionList(_CellList);
                    }
                }
                else
                {
                    var myItem = _CellList.FirstOrDefault(x => x.Alias == cmbCellDef_DefinitionList.Text);
                    if(myItem != null)
                    {
                        myItem.Alias = txtCellDef_DefinitionName.Text;
                    }
                    PopulateCellDefinitionList(_CellList);
                }
                ToggleCellAliasEditControlsVisibility(false);
                
                LoadCellDefinitionControl(_CellList.First(x => x.Alias == cmbCellDef_DefinitionList.Text).UsageRuleControl);

            }
        }

        private void CmdCellDef_Cancel_Click(object sender, EventArgs e)
        {
            ToggleCellAliasEditControlsVisibility(false);

        }

        private void CmbCellDef_DefinitionList_SelectedIndexChanged(object sender, EventArgs e)
        {
            ToggleCellAliasEditControlsVisibility(false);

            LoadCellDefinitionControl(_CellList.First(x => x.Alias == cmbCellDef_DefinitionList.Text).UsageRuleControl);


        }
    }

    public class CellDefinition
    {
        public string Alias { get; set; }

        public ucElementUsage UsageRuleControl { get; set; }
    }
}
