using LearnMe.DefineMe;
using LearnMe.DefineMe.AlgorithmBuilder;
using LearnMe.DefineMe.Data;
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

namespace LearnMe.Dialogs.AlgorithmBuilder
{
    public partial class dlgOperand : Form
    {
        private Operand _Operand = null;
        private OperationModeEnum _OperationMode = OperationModeEnum.Undefined;
        bool _IsInitialised = false;

        public Operand DefinedOperand
        {
            get
            {
                switch (_Operand.OperandType)
                {
                    case OperandTypeEnum.GlobalDataItem:
                        {
                            if (txtDescription.Text.ToLower().StartsWith("my new"))
                            {
                                txtDescription.Text = txtPageElementTagName.Text;
                            }
                            _Operand = new Operand()
                            {
                                MyDataTag = new DataItemTag()
                                {
                                    TagName = txtPageElementTagName.Text,
                                    MyDataItem = null
                                },
                                OperandType = OperandTypeEnum.GlobalDataItem

                            };
                        }
                        break;
                    case OperandTypeEnum.Literal:
                        {
                            if (txtDescription.Text.ToLower().StartsWith("my new"))
                            {
                                txtDescription.Text = txtLiteral.Text;
                            }
                            _Operand = new Operand()
                            {
                                MyDataTag = new DataItemTag()
                                {
                                    MyDataItem = new DataItem()
                                    {
                                        ScalarValue = new ScalarData()
                                        {
                                            TextValue = txtLiteral.Text
                                        }
                                    }
                                },
                                OperandType = OperandTypeEnum.Literal
                            };
                        }
                        break;
                    case OperandTypeEnum.Condition:
                        {
                            _Operand = new Operand()
                            {
                                MyCondition = cccoCondition.ResultingCondition,
                                OperandType = OperandTypeEnum.Condition
                            };
                        }
                        break;
                    case OperandTypeEnum.Operation:
                        {
                            _Operand = new Operand()
                            {
                                MyOperation = ccopOperation.ResultingOperation,
                                OperandType = OperandTypeEnum.Operation
                            };
                        }
                        break;
                    case OperandTypeEnum.Function:
                        {
                            if (cmbFunction.SelectedValue != null)
                            {
                                _Operand = new Operand()
                                {
                                    MyFunctionUsage = new InbuiltFunctionUsage()
                                    {
                                        MyFunction = InbuiltFunctionIM.GetFunction((int)cmbFunction.SelectedValue),
                                        ParameterMapping = GetFunctionParameterMapping()
                                    },
                                    OperandType = OperandTypeEnum.Function
                                };
                            }
                        }
                        break;

                }
                _Operand.Description = txtDescription.Text;
                return _Operand;
            }
        }


        public dlgOperand(Operand p_operand, OperationModeEnum p_operationMode = OperationModeEnum.Undefined)
        {
            InitializeComponent();
            _Operand = p_operand;
            if (_Operand == null)
            {
                _Operand = new Operand()
                {
                    OperandType = OperandTypeEnum.GlobalDataItem,
                    Description = "my new operand"
                };
            }

            _IsInitialised = false;
            InitialiseControls();
            PopulateControls();
            ValidateDisplay();
            _IsInitialised = true;

        }


        private void PopulateControls()
        {
            txtDescription.Text = string.IsNullOrEmpty(_Operand.Description) ? "My new Operand" : _Operand.Description;

            switch (_Operand.OperandType)
            {
                case OperandTypeEnum.GlobalDataItem:
                    {
                        rdbDataItem.Checked = true;
                        rdbReferencedItem.Checked = true;                        
                        if (txtPageElementTagName.Text.Length == 0)
                        {
                            txtPageElementTagName.Text = _Operand.MyDataTag?.TagName;
                        }
                    }
                    break;
                case OperandTypeEnum.Literal:
                    {
                        rdbDataItem.Checked = true;
                        rdbLiteral.Checked = true;
                        if (txtLiteral.Text.Length == 0)
                        {
                            txtLiteral.Text = _Operand.MyDataTag?.MyDataItem?.ScalarValue?.TextValue ?? string.Empty;
                        }
                    }
                    break;
                case OperandTypeEnum.Condition:
                    {
                        rdbCondition.Checked = true;
                        cccoCondition.Initialise(_Operand.MyCondition);
                    }
                    break;
                case OperandTypeEnum.Operation:
                    {
                        rdbOperation.Checked = true;
                        ccopOperation.Initialise(_Operand.MyOperation);
                    }
                    break;
                case OperandTypeEnum.Function:
                    {
                        rdbFunction.Checked = true;
                        InitialiseFunctionControls();
                    }
                    break;

            }
            ValidateDisplay();

        }

        private void InitialiseFunctionControls()
        {
            InitialiseFunctionParameterMappingControls();
            InitialiseFunctionSelection();
            if (_Operand.MyFunctionUsage != null)
            {
                PopulateFunctionParameterMappingControls();
                PopulateFunctionSelection();

            }
        }


        private void InitialiseFunctionSelection()
        {
            if (cmbFunction.Items.Count == 0)
            {
                lblFunctionReturnTypeDesc.Text = "N/A";
                cmbFunction.DataSource = null;
                cmbFunction.Items.Clear();
                List<InbuiltFunction> functionList = InbuiltFunctionIM.GetFunctionList();
                if (functionList != null)
                {
                    functionList.Insert(0, new InbuiltFunction() { FunctionName = string.Empty });
                    cmbFunction.DataSource = functionList;
                    cmbFunction.DisplayMember = "FunctionName";
                    cmbFunction.ValueMember = "FunctionId";
                }
            }
        }

        private void InitialiseFunctionParameterMappingControls()
        {
            if (dgvFunctionParameterMapping.Columns.Count == 0)
            {
                dgvFunctionParameterMapping.Columns.Add("Parameter", "Parameter");
                dgvFunctionParameterMapping.Columns.Add(new DataGridViewTextBoxColumn() { Name = "MappedValue", HeaderText = "Mapped Value" });
                dgvFunctionParameterMapping.Columns[0].Width = (int)(dgvFunctionParameterMapping.Width * 0.5);
                dgvFunctionParameterMapping.Columns[1].Width = (int)(dgvFunctionParameterMapping.Width * 0.5);
            }
        }

        private void InitialiseControls()
        {
            try
            {
                ClearMessages();
                if (_OperationMode == OperationModeEnum.Functional)
                {
                    rdbCondition.Enabled = false;
                    rdbOperation.Enabled = true;
                }
                else
                {
                    rdbCondition.Enabled = true;
                    rdbOperation.Enabled = false;
                }
            }
            catch (Exception ex)
            {
                ShowErrorMessage(ex.Message);
            }
        }

        private void PopulateFunctionSelection()
        {
            if (_Operand.MyFunctionUsage?.MyFunction != null)
            {
                cmbFunction.SelectedValue = _Operand.MyFunctionUsage.MyFunction.FunctionId;
                lblFunctionReturnTypeDesc.Text = Enum.GetName(typeof(FunctionResultTypeEnum), _Operand.MyFunctionUsage.MyFunction.ResultType);
            }
        }

        private void PopulateFunctionParameterMappingControls()
        {
            dgvFunctionParameterMapping.Rows.Clear();
            var myFunction = InbuiltFunctionIM.GetFunction((int?)cmbFunction.SelectedValue);
            if (myFunction != null && myFunction.ParameterList != null)
            {
                foreach (var myParam in myFunction.ParameterList)
                {
                    int rowIndex = dgvFunctionParameterMapping.Rows.Add();
                    dgvFunctionParameterMapping.Rows[rowIndex].Cells["Parameter"].Value = myParam;                    
                    dgvFunctionParameterMapping.Rows[rowIndex].Cells["MappedValue"].Value = _Operand.MyFunctionUsage != null 
                        && _Operand.MyFunctionUsage.MyFunction.FunctionId == myFunction.FunctionId
                        && _Operand.MyFunctionUsage.ParameterMapping != null
                        && _Operand.MyFunctionUsage.ParameterMapping.ContainsKey(myParam)
                        ? _Operand.MyFunctionUsage.ParameterMapping[myParam]
                        : string.Empty;


                }
            }

        }

        private Dictionary<string, string> GetFunctionParameterMapping()
        {
            Dictionary<string, string> r_parameterMapping = null;

            if (dgvFunctionParameterMapping.Rows.Count > 0)
            {
                r_parameterMapping = new Dictionary<string, string>();
                foreach (DataGridViewRow myRow in dgvFunctionParameterMapping.Rows)
                {
                    r_parameterMapping.Add((string)myRow.Cells["Parameter"].Value, (string)myRow.Cells["MappedValue"].Value);
                }
            }

            return r_parameterMapping;
        }


        private void ValidateDisplay()
        {
            switch (_Operand.OperandType)
            {
                case OperandTypeEnum.Condition:
                    {
                        pnlCondition.Visible = true;
                        pnlOperation.Visible = false;
                        grpDataItem.Visible = false;
                        pnlFunction.Visible = false;

                    }
                    break;
                case OperandTypeEnum.Operation:
                    {
                        pnlCondition.Visible = false;
                        pnlOperation.Visible = true;
                        grpDataItem.Visible = false;
                        pnlFunction.Visible = false;
                        pnlOperation.Location = pnlCondition.Location;
                    }
                    break;
                case OperandTypeEnum.GlobalDataItem:
                    {
                        pnlCondition.Visible = false;
                        pnlOperation.Visible = false;
                        grpDataItem.Visible = true;
                        pnlFunction.Visible = false;
                        pnlPageElement.Enabled = true;
                        pnlLiteral.Enabled = false;
                        grpDataItem.Location = pnlCondition.Location;
                    }
                    break;
                case OperandTypeEnum.Literal:
                    {
                        pnlCondition.Visible = false;
                        pnlOperation.Visible = false;
                        grpDataItem.Visible = true;
                        pnlFunction.Visible = false;
                        pnlPageElement.Enabled = false;
                        pnlLiteral.Enabled = true;
                        grpDataItem.Location = pnlCondition.Location;
                    }
                    break;
                case OperandTypeEnum.Function:
                    {
                        pnlCondition.Visible = false;
                        pnlOperation.Visible = false;
                        grpDataItem.Visible = false;
                        pnlFunction.Visible = true;
                        pnlFunction.Location = pnlCondition.Location;
                    }
                    break;
            }
         }


        private void ShowErrorMessage(string message)
        {
            MessageBox.Show(message);
        }


        private void ShowNormalMessage(string message)
        {
            MessageBox.Show(message);
        }


        private void ClearMessages()
        {
        }


        private void RdbPageElement_CheckedChanged(object sender, EventArgs e)
        {
            if (rdbReferencedItem.Checked)
            {
                _Operand.OperandType = OperandTypeEnum.GlobalDataItem;
                PopulateControls();
            }
            else
            {
                _Operand.OperandType = OperandTypeEnum.Literal;
            }

        }


        private void RdbLiteral_CheckedChanged(object sender, EventArgs e)
        {
            if (rdbReferencedItem.Checked)
            {
                _Operand.OperandType = OperandTypeEnum.GlobalDataItem;
                PopulateControls();
            }
            else
            {
                _Operand.OperandType = OperandTypeEnum.Literal;
            }
            PopulateControls();
        }


        private void RdbCondition_CheckedChanged(object sender, EventArgs e)
        {
            if (rdbCondition.Checked)
            {
                _Operand.OperandType = OperandTypeEnum.Condition;
                PopulateControls();
            }
        }


        private void RdbFunction_CheckedChanged(object sender, EventArgs e)
        {
            if (rdbFunction.Checked)
            {
                _Operand.OperandType = OperandTypeEnum.Function;
                PopulateControls();
            }

        }


        private void RdbOperation_CheckedChanged(object sender, EventArgs e)
        {
            if (rdbOperation.Checked)
            {
                _Operand.OperandType = OperandTypeEnum.Operation;
                PopulateControls();
            }

        }


        private void RdbDataItem_CheckedChanged(object sender, EventArgs e)
        {
            if (rdbDataItem.Checked)
            {
                if (rdbReferencedItem.Checked)
                {
                    _Operand.OperandType = OperandTypeEnum.GlobalDataItem;
                }
                else
                {
                    _Operand.OperandType = OperandTypeEnum.Literal;
                }
                PopulateControls();
            }
        }

        private void CmbFunction_SelectedIndexChanged(object sender, System.EventArgs e)
        {
            PopulateFunctionParameterMappingControls();
        }

    }
}
