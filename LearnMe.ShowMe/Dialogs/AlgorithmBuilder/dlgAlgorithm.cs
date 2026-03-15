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
    public partial class dlgAlgorithm : Form
    {
        private Algorithm _Algorithm = null;
        bool _IsInitialised = false;

        public Algorithm DefinedAlgorithm
        {
            get
            {
                return GetAlgorithmFromUI();
            }
        }

        public dlgAlgorithm(Algorithm p_algorithm)
        {
            InitializeComponent();
            _Algorithm = p_algorithm;
            if (_Algorithm == null)
            {
                _Algorithm = new Algorithm();
            }

            _IsInitialised = false;
            InitialiseControls();
            PopulateControls();
            _IsInitialised = true;

        }



        private Algorithm GetAlgorithmFromUI()
        {
            _Algorithm.Description = txtDescription.Text;
            _Algorithm.MyCondition = cccoCondition.ResultingCondition;
            _Algorithm.OperationList_FalsePath = ccolFalsePathList.ResultingOperationList;
            _Algorithm.OperationList_TruePath = ccolTruePathList.ResultingOperationList;
            _Algorithm.OperationList_UnconditionalPath = ccolUnconditionalPathList.ResultingOperationList;

            return _Algorithm;
        }



        private void PopulateControls()
        {
            txtDescription.Text = string.IsNullOrEmpty(_Algorithm.Description) ? "My new Algorithm" : _Algorithm.Description;
            cccoCondition.Initialise(_Algorithm.MyCondition);
            ccolTruePathList.Initialise(_Algorithm.OperationList_TruePath);
            ccolFalsePathList.Initialise(_Algorithm.OperationList_FalsePath);
            ccolUnconditionalPathList.Initialise(_Algorithm.OperationList_UnconditionalPath);



        }


        private void InitialiseControls()
        {
            try
            {
                ClearMessages();
                cccoCondition.Width = pnlCondition.Width - 2;
                cccoCondition.Height = pnlCondition.Height - 2;
                ccolFalsePathList.Width = pnlFalsePath.Width - 2;
                ccolFalsePathList.Height = pnlFalsePath.Height - 2;
                ccolTruePathList.Width = pnlTruePath.Width - 2;
                ccolTruePathList.Height = pnlTruePath.Height - 2;
                ccolUnconditionalPathList.Width = pnlUnconditionalPath.Width - 2;
                ccolUnconditionalPathList.Height = pnlUnconditionalPath.Height - 2;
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


    }
}
