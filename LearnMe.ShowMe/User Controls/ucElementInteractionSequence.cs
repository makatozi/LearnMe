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

namespace LearnMe.User_Controls
{
    public partial class ucElementInteractionSequence : UserControl
    {
        private int _width = 50;
        private int _height = 50;

        private List<InteractWithElement> _CurrentInteractionList;
        private int? _CurrentActiveStep;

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
                pnlSequence.Width = _width - rightPadding;
                pnlInteraction.Width = _width - rightPadding;
                uceiInteractionDetail.Width = pnlInteraction.Width - rightPadding;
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
                pnlInteraction.Height = _height - pnlSequence.Height - bottomPadding;
                uceiInteractionDetail.Height = pnlInteraction.Height - bottomPadding;
            }
            get
            {
                return _height;
            }
        
        }

        public ucElementLocator Control_ElementLocator
        {
            get
            {
                return uceiInteractionDetail.Control_ElementLocator;
            }
        }

        public ucElementInteractionSequence()
        {
            InitializeComponent();
        }


        public void Initialise(InteractWithElement p_elementInteraction = null)
        {
            InitialiseControls();
            _CurrentInteractionList = null;
            _CurrentActiveStep = null;
            if (p_elementInteraction != null)
            {
                _CurrentInteractionList = new List<InteractWithElement>() { p_elementInteraction };
                _CurrentActiveStep = 1;
                var myInteractionDetail = p_elementInteraction.NextStep;
                while (myInteractionDetail != null)
                {
                    _CurrentInteractionList.Add(myInteractionDetail);
                    myInteractionDetail = myInteractionDetail.NextStep;
                }
            }
            PopulateControls();
        }


        public InteractWithElement GetDataItemFromUI()
        {
            InteractWithElement r_data = null;

            var unsavedData = uceiInteractionDetail.GetDataItemFromUI();
            if (_CurrentInteractionList != null && _CurrentInteractionList.Count > 0)
            {
                if(unsavedData != null)
                {
                    if(_CurrentActiveStep == null || _CurrentActiveStep > _CurrentInteractionList.Count)
                    {
                        _CurrentInteractionList.Add(unsavedData);
                    }
                    else
                    {
                       _CurrentInteractionList[_CurrentActiveStep.Value - 1] = unsavedData;
                    }
                    r_data = _CurrentInteractionList[0];
                    var myParentData = r_data;
                    for (int i = 1; i < _CurrentInteractionList.Count; ++i)
                    {
                        myParentData.NextStep = _CurrentInteractionList[i];
                        myParentData = myParentData.NextStep;
                    }
                }
            }
            else
            {
                r_data = unsavedData;
            }
            return r_data;
        }


        private void InitialiseControls()
        {
            uceiInteractionDetail.Initialise(null, false, true);
            tvwSequence.Nodes.Clear();
        }


        private void PopulateControls()
        {
            if(_CurrentActiveStep.HasValue)
            {
                if(_CurrentActiveStep > _CurrentInteractionList.Count)
                {
                    uceiInteractionDetail.Initialise(null, false, true);
                }
                else
                {
                    uceiInteractionDetail.Initialise(_CurrentInteractionList[_CurrentActiveStep.Value - 1], false, true);
                }
            }
            else
            {
                uceiInteractionDetail.Initialise(null, false, true);
            }

            tvwSequence.Nodes.Clear();
            if (_CurrentInteractionList != null && _CurrentInteractionList.Count > 0)
            {
                int stepNumber = 1;
                TreeNode myNode = null;
                TreeNode prevNode = null;
                foreach (var myInteraction in _CurrentInteractionList)
                {
                    myNode = new TreeNode(string.Format("Step {0}", stepNumber)) { Tag = stepNumber };
                    if (prevNode == null)
                    {
                        tvwSequence.Nodes.Add(myNode);

                    }
                    else
                    {
                        prevNode.Nodes.Add(myNode);
                    }
                    prevNode = myNode;

                    ++stepNumber;
                }
            }
            else
            {
                tvwSequence.Nodes.Add("Undefined Step");
            }
        }

        private void mniAddToolStrip_Click(object sender, EventArgs e)
        {
            var myNode = tvwSequence.SelectedNode;
            InteractWithElement myData = uceiInteractionDetail.GetDataItemFromUI();
            if (myData != null)
            {
                if (myNode.Tag == null)
                {
                    if (_CurrentInteractionList == null)
                    {
                        _CurrentInteractionList = new List<InteractWithElement>();
                    }
                    _CurrentInteractionList.Add(myData);
                    _CurrentActiveStep = 2;
                }
                else
                {
                    int myStepNumber = (int)myNode.Tag;
                    int savedListCount = _CurrentInteractionList.Count;
                    int savedActiveStepNumber = _CurrentActiveStep.Value;
                    if (savedListCount == myStepNumber)
                    {
                        _CurrentActiveStep = _CurrentInteractionList.Count + 1;
                    }
                    else
                    {
                        _CurrentInteractionList.Insert(myStepNumber - 1, new InteractWithElement());
                        _CurrentActiveStep = myStepNumber;
                    }
                    if (savedActiveStepNumber > savedListCount)
                    {
                        _CurrentInteractionList.Add(myData);
                    }
                    else
                    {
                        _CurrentInteractionList[savedActiveStepNumber - 1] = myData;
                    }

                }

                PopulateControls();

            }
        }

        private void mniRemoveToolStrip_Click(object sender, EventArgs e)
        {
            var myNode = tvwSequence.SelectedNode;
            int myStepNumber = (int)myNode.Tag;
            _CurrentInteractionList.RemoveAt(myStepNumber - 1);
            PopulateControls();
        }

        private void tvwSequence_MouseUp(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Right)
            {
                Point p = new Point(e.X, e.Y);
                TreeNode selectedNode = tvwSequence.GetNodeAt(p);
                if (selectedNode != null)
                {
                    cxmStepOptions.Show(tvwSequence, p);                    
                }
            }
        }

        private void tvwSequence_DoubleClick(object sender, EventArgs e)
        {
            if(tvwSequence.SelectedNode?.Tag != null)
            {
                _CurrentActiveStep = (int)tvwSequence.SelectedNode.Tag;
                PopulateControls();
            }
        }
    }
}
