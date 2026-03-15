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

namespace LearnMe.Dialogs.AlgorithmBuilder
{
    public partial class dlgCondition : Form
    {
        private Condition _Condition = null;
        bool _IsInitialised = false;

        public Condition DefinedCondition
        {
            get
            {
                return GetConditionFromUI();
            }
        }


        public dlgCondition(Condition p_condition)
        {
            InitializeComponent();
            _Condition = p_condition;
            if (_Condition == null)
            {
                _Condition = new Condition();
            }

            _IsInitialised = false;
            InitialiseControls();
            PopulateControls();
            _IsInitialised = true;

        }



        private Condition GetConditionFromUI()
        {
            _Condition.Description = txtDescription.Text;

            _Condition.LeftOperand = ccopLeftOperand.ResultingOperand;
            _Condition.RightOperand = ccopRightOperand.ResultingOperand;
            _Condition.Operator = (LogicalOperatorEnum)Enum.Parse(typeof(LogicalOperatorEnum), cmbLogicalOperator.Text);
            return _Condition;
        }



        private void PopulateControls()
        {
            txtDescription.Text = string.IsNullOrEmpty(_Condition.Description) ? "My new Condition" : _Condition.Description;
            ccopLeftOperand.Initialise(_Condition.LeftOperand);
            ccopRightOperand.Initialise(_Condition.RightOperand);
            cmbLogicalOperator.Text = Enum.GetName(typeof(LogicalOperatorEnum), _Condition.Operator);
        }


        private void InitialiseControls()
        {
            try
            {
                ClearMessages();
                if (cmbLogicalOperator.Items.Count == 0)
                {
                    foreach (string prop in Enum.GetNames(typeof(LogicalOperatorEnum)))
                    {
                        cmbLogicalOperator.Items.Add(prop);
                    }
                    cmbLogicalOperator.Text = Enum.GetName(typeof(LogicalOperatorEnum), LogicalOperatorEnum.None);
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


        private void RdbPageElement_CheckedChanged(object sender, EventArgs e)
        {
            //if (rdbPageElement.Checked)
            //{
            //    _OperandType = OperandTypeEnum.PageElement;
            //}
            //else
            //{
            //    _OperandType = OperandTypeEnum.Literal;
            //}
            //PopulateControls();
        }


        private void RdbLiteral_CheckedChanged(object sender, EventArgs e)
        {
            //if (rdbPageElement.Checked)
            //{
            //    _OperandType = OperandTypeEnum.PageElement;
            //}
            //else
            //{
            //    _OperandType = OperandTypeEnum.Literal;
            //}
            //PopulateControls();
        }
    }
}
