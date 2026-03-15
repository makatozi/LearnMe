using LearnMe.DefineMe.AlgorithmBuilder;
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
    public partial class dlgOperation : Form
    {
        private Operation _Operation = null;
        bool _IsInitialised = false;

        public Operation DefinedOperation
        {
            get
            {
                return GetOperationFromUI();
            }
        }

   

        public dlgOperation(Operation p_operation)
        {
            InitializeComponent();
            _Operation = p_operation;
            if (_Operation == null)
            {
                _Operation = new Operation()
                {
                    Description = "My new operation"
                };                    
            }
            _IsInitialised = false;
            InitialiseControls();
            PopulateControls();
            _IsInitialised = true;

        }

        private Operation GetOperationFromUI()
        {
            _Operation.Description = txtDescription.Text;
            if(rdbStandard.Checked)
            {
                _Operation.LeftOperand = ccopLeftOperand.ResultingOperand;
                _Operation.RightOperand = ccopRightOperand.ResultingOperand;
                _Operation.Operator = (OperationOperatorEnum)Enum.Parse(typeof(OperationOperatorEnum), cmbFunctionalOperator.Text);
            }
            else
            {
                _Operation.MyAlgorithm = ccalAlgorithm.ResultingAlgorithm;
            }
            return _Operation;
        }


        private void PopulateControls()
        {
            txtDescription.Text = _Operation.Description;
            if (_Operation.MyAlgorithm == null)
            {
                rdbStandard.Checked = true;
            }
            else
            {
                rdbAlgorithm.Checked = true;
            }
            if (rdbStandard.Checked)
            {
                ccopLeftOperand.Initialise(_Operation.LeftOperand);
                ccopRightOperand.Initialise(_Operation.RightOperand);
                cmbFunctionalOperator.Text = Enum.GetName(typeof(OperationOperatorEnum), _Operation.Operator);
            }
            else
            {
                ccalAlgorithm.Initialise(_Operation.MyAlgorithm);
            }
        }


        private void InitialiseControls()
        {
            try
            {
                ClearMessages();
                pnlAlgorithm.Location = pnlStandardOperation.Location;
                if (cmbFunctionalOperator.Items.Count == 0)
                {
                    foreach (string prop in Enum.GetNames(typeof(OperationOperatorEnum)))
                    {
                        cmbFunctionalOperator.Items.Add(prop);
                    }
                    cmbFunctionalOperator.Text = Enum.GetName(typeof(OperationOperatorEnum), OperationOperatorEnum.None);
                }
            }
            catch (Exception ex)
            {
                ShowErrorMessage(ex.Message);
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


        private void RdbStandard_CheckedChanged(object sender, EventArgs e)
        {
            ValidateDisplay();
        }


        private void RdbAlgorithm_CheckedChanged(object sender, EventArgs e)
        {
            ValidateDisplay();
        }


        private void ValidateDisplay()
        {
            if(rdbAlgorithm.Checked)
            {
                pnlAlgorithm.Visible = true;
                pnlStandardOperation.Visible = false;
            }
            else
            {
                pnlAlgorithm.Visible = false;
                pnlStandardOperation.Visible = true;

            }
        }
    }
}
