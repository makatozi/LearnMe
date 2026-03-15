using LearnMe.DefineMe;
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
    public partial class dlgDiscovery : Form
    {
        public event CaptureHandler HighlightElementSelected;

        private ActivityRule _ActivityRule = null;
        private ElementRule _ElementRule = null;
        bool _IsInitialised = false;
        ElementBranch _TreeData = null;

        public ActivityRule DefinedRule
        {
            get
            {
                return _ActivityRule;
            }
        }

        public dlgDiscovery(ElementBranch p_treeData = null)
        {
            InitializeComponent();

            if (p_treeData != null)
            {
                _TreeData = p_treeData;
                ctvMain.InitialiseElementTree(_TreeData);

            }
            InitialiseControls();
            PopulateControls();
        }


        private void InitialiseControls()
        {
            if (!_IsInitialised)
            {
                ctvMain.HighlightElementSelected += CtvMain_HighlightElementSelected;
                ctvMain.Width = pnlTVContainer.Width;
                ctvMain.Height = pnlTVContainer.Height;
                _IsInitialised = true;
            }
        }


        private void CtvMain_DefineElementRuleSelected(object sender, CustomTreeViewEventArgs e)
        {
            dlgElementRuleDefinition myRuleDefinition = new dlgElementRuleDefinition(e.ElementArg, e.ItemId);
            myRuleDefinition.ShowDialog();
            _ElementRule = myRuleDefinition.DefinedRule;
        }


        private void CtvMain_DefineActivityRuleSelected(object sender, CustomTreeViewEventArgs e)
        {
            dlgActivityRuleDefinition myRuleDefinition = new dlgActivityRuleDefinition(e.ElementArg, e.ItemId);
            myRuleDefinition.ShowDialog();
            _ActivityRule = myRuleDefinition.DefinedRule;
        }


        private void CtvMain_HighlightElementSelected(object sender, CustomTreeViewEventArgs e)
        {
            HighlightElementSelected?.Invoke(this, e);
        }


        private void PopulateControls()
        {

        }


        private void CmdClose_Click(object sender, EventArgs e)
        {
            if (_ElementRule != null)
            {
                _ActivityRule.HowToImplement.ElementRuleList = new SortedDictionary<int, ElementRule>();
                _ActivityRule.HowToImplement.ElementRuleList.Add(1, _ElementRule);
                Close();
            }
        }

    }
}
