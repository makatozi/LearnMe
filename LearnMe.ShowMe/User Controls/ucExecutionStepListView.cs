using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using LearnMe.DefineMe.Execution_Trace;
using LearnMe.Custom_Controls;

namespace LearnMe.User_Controls
{
    public partial class ucExecutionStepListView : UserControl
    {
        List<ExecutionStepViewItem> _StepViewItemList = null;
        private int _width = 30;
        private int _height = 30;

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
        [Description("Set the width of the custom control")]
        [Browsable(true)]
        public new int Width
        {
            set
            {
                _width = value;
                this.Size = new Size(value, this.Height);
                pnlStepList.Width = _width;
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
                _height = value;
                this.Size = new Size(this.Width, value);
                pnlStepList.Height = _height;
            }
            get
            {
                return _height;
            }
        }


        public ucExecutionStepListView()
        {
            InitializeComponent();
        }

        public void AddStep(ExecutionActionStep p_step)
        {
            //if (p_step.TraceLevel == TraceLevelEnum.OnlyBecauseYouAsked)
            //{
                //if (_StepViewItemList == null)
                //{
                //    _StepViewItemList = new List<ExecutionStepViewItem>();
                //}

                //ExecutionStepViewItem myItem = new ExecutionStepViewItem()
                //{
                //    SequenceNumber = _StepViewItemList.Count + 1,
                //    StepData = p_step
                //};
                //myItem.StepControl = new ccExecutionStep(p_step);

                //_StepViewItemList.Add(myItem);
                //pnlStepList.Controls.Add(myItem.StepControl);
                //myItem.StepControl.Width = pnlStepList.Width;
                //myItem.StepControl.Location = new Point(0, myItem.StepControl.Height * (_StepViewItemList.Count - 1));
        //    }
        }

    }

    public class ExecutionStepViewItem
    {
        public int SequenceNumber { get; set; }

        public ExecutionActionStep StepData { get; set; }

        public Control StepControl { get; set; }
    }
}
