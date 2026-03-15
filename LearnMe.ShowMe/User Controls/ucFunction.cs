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
using LearnMe.Custom_Controls.AlgorithmBuilder;
using LearnMe.InformMe;

namespace LearnMe.User_Controls
{
    public partial class ucFunction : UserControl
    {
        public event ProcessRequestHandler TestAlgorithmRequested;

        private bool _IsInitialised = false;
        private InbuiltFunction _CurrentFunction = null;

        public InbuiltFunction DefinedFunction
        {
            get
            {
                UpdateFunctionDefinitionFromUI();
                return _CurrentFunction;

            }
        }


        public ucFunction()
        {
            InitializeComponent();
        }


        public void Initialise(InbuiltFunction p_function = null)
        {
            try
            {
                _CurrentFunction = p_function;
                InitialiseControls();
                PopulateControls();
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


        private void InitialiseControls()
        {
            if (!_IsInitialised)
            {
                try
                {
                    ClearMessages();

                    InitialiseFunctionSelectionDropDown();
                    InitialiseReturnTypeDropDown();
                    lblTestResults.Text = string.Empty;
                    _IsInitialised = true;
                }
                catch (Exception ex)
                {
                    ShowErrorMessage(ex.Message);
                }
            }
        }


        private void PopulateControls()
        {
            if (_CurrentFunction == null)
            {
                _CurrentFunction = new InbuiltFunction()
                {
                    FunctionName = "My new function",
                    ResultType = FunctionResultTypeEnum.Boolean
                };
                cmbFunction.SelectedIndex = 0;
            }
            txtName.Text = _CurrentFunction.FunctionName;
            cmbReturnType.Text = Enum.GetName(typeof(FunctionResultTypeEnum), _CurrentFunction.ResultType);
            ccalAlgorithm.Height = pnlAlgorithm.Height;
            ccalAlgorithm.Width = pnlAlgorithm.Width;
            ccalAlgorithm.Initialise(_CurrentFunction.MyAlgorithm);
            if (_CurrentFunction.ReturnValueReference == null)
            {
                txtReturnOperand.Text = string.Empty;
            }
            else
            {
                txtReturnOperand.Text = _CurrentFunction.ReturnValueReference;
            }

            PopulateParameterListing();

        }

        private void PopulateParameterListing()
        {
            cmbParameters.Items.Clear();
            if (_CurrentFunction.ParameterList != null)
            {
                foreach (var pName in _CurrentFunction.ParameterList)
                {
                    cmbParameters.Items.Add(pName);
                }
                cmbParameters.SelectedIndex = _CurrentFunction.ParameterList.Count - 1;

            }
        }

        private void InitialiseFunctionSelectionDropDown()
        {
            cmbFunction.DataSource = null;
            cmbFunction.Items.Clear();
            List<InbuiltFunction> functionList = InbuiltFunctionIM.GetFunctionList();
            if (functionList != null)
            {
                functionList.Insert(0, new InbuiltFunction() { FunctionName = string.Empty });
                cmbFunction.DataSource = functionList;
                cmbFunction.DisplayMember = "FunctionName";
                cmbFunction.ValueMember = "FunctionId";
                cmbFunction.SelectedIndex = 0;
                if (functionList != null && _CurrentFunction?.FunctionId != null)
                {
                    cmbFunction.Text = _CurrentFunction.FunctionName;
                }
            }
        }

        private void InitialiseReturnTypeDropDown()
        {

            cmbReturnType.Items.Clear();
            foreach (string resultType in Enum.GetNames(typeof(FunctionResultTypeEnum)))
            {
                cmbReturnType.Items.Add(resultType);
            }

        }




        private void CmdNew_Click(object sender, EventArgs e)
        {
            _CurrentFunction = null;
            InitialiseFunctionSelectionDropDown();
            txtName.Text = string.Empty;
            txtParamterName.Text = string.Empty;
            cmbParameters.Text = string.Empty;
            cmbParameters.Items.Clear();
            txtReturnOperand.Text = string.Empty;
            ClearMessages();
            PopulateControls();
        }

        private void CmdSave_Click(object sender, EventArgs e)
        {
            UpdateFunctionDefinitionFromUI();

            InbuiltFunctionIM.SaveFunction(_CurrentFunction);

            ShowNormalMessage(string.Format("Function '{0}' successfully saved", txtName.Text));

            _CurrentFunction = InbuiltFunctionIM.GetFunction(_CurrentFunction.FunctionId);
            InitialiseFunctionSelectionDropDown();
            PopulateControls();
        }

        private void UpdateFunctionDefinitionFromUI()
        {
            _CurrentFunction.FunctionName = txtName.Text;
            _CurrentFunction.MyAlgorithm = ccalAlgorithm.ResultingAlgorithm;
            _CurrentFunction.ParameterList = GetParameterListFromUI();
            _CurrentFunction.ResultType = (FunctionResultTypeEnum)Enum.Parse(typeof(FunctionResultTypeEnum), cmbReturnType.Text);
            if(txtReturnOperand.Text.Length > 0)
            {
                _CurrentFunction.ReturnValueReference = txtReturnOperand.Text;
            }

        }


        private List<string> GetParameterListFromUI()
        {
            List<string> r_list = null;
            if (cmbParameters.Items.Count > 0)
            {
                r_list = new List<string>();
                foreach (var item in cmbParameters.Items)
                {
                    r_list.Add(item.ToString());
                }
            }
            return r_list;
        }

        private void CmbFunction_SelectionChangeCommitted(object sender, EventArgs e)
        {
            _CurrentFunction = InbuiltFunctionIM.GetFunction((int?)cmbFunction.SelectedValue);
            txtName.Text = string.Empty;
            txtParamterName.Text = string.Empty;
            cmbParameters.Text = string.Empty;
            cmbParameters.Items.Clear();
            txtReturnOperand.Text = string.Empty;
            ClearMessages();
            PopulateControls();
        }

        private void CmdAddParameter_Click(object sender, EventArgs e)
        {
            if (_CurrentFunction.ParameterList == null)
            {
                _CurrentFunction.ParameterList = new List<string>();
            }
            if (!_CurrentFunction.ParameterList.Contains(txtParamterName.Text))
            {
                _CurrentFunction.ParameterList.Add(txtParamterName.Text);
                PopulateParameterListing();
            }
        }

        private void CmdRemoveParameter_Click(object sender, EventArgs e)
        {
            if (cmbParameters.Items.Count > 0 && _CurrentFunction.ParameterList.Contains(cmbParameters.Text))
            {
                _CurrentFunction.ParameterList.Remove(cmbParameters.Text);
                PopulateParameterListing();
            }

        }

        private void CmdTestAlgorithm_Click(object sender, EventArgs e)
        {
            try
            {
                Cursor = Cursors.WaitCursor;
                UpdateFunctionDefinitionFromUI();

                var myArgs = new CustomProcessRequestEventArgs()
                {
                    CustomEventHandler = OnTestAlgorithmCompleted,
                     DefinedFunction = _CurrentFunction
                     
                };

                TestAlgorithmRequested?.Invoke(sender, myArgs);
            }
            catch
            {

            }
        }

        private void OnTestAlgorithmCompleted(object sender, CustomAutomationEventArgs e)
        {
            if (e.ExecutionResult?.DataListResult != null)
            {                
                var myResultData = e.ExecutionResult.DataListResult[0];

                switch(_CurrentFunction.ResultType)
                {
                    case FunctionResultTypeEnum.Boolean:
                        {
                            lblTestResults.Text = myResultData.ScalarValue.BooleanValue.ToString();
                        }
                        break;
                    case FunctionResultTypeEnum.Text:
                        {
                            lblTestResults.Text = myResultData.ScalarValue.TextValue;
                        }
                        break;
                    case FunctionResultTypeEnum.WebElement:
                        {
                            lblTestResults.Text = myResultData.DriverElement == null 
                                ? "no elements found"
                                : string.IsNullOrEmpty(myResultData?.ElementIdentifierDetail.ElementIdentifier) 
                                    ? "1 element found"
                                    : string.Format("Element {0} found", myResultData?.ElementIdentifierDetail.ElementIdentifier);
                        }
                        break;
                }


            }
            else
            {
                lblTestResults.Text = "no elements found";
            }
            Cursor = Cursors.Default;
        }

    }
}
