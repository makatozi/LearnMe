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
using LearnMe.DefineMe;

namespace LearnMe.Custom_Controls
{
    public partial class ccExecutionStep : UserControl
    {
        private int _width = 814;

        private ExecutionActionStep _CurrentStep = null;
        

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
        [Description("Set the width of the custom control")]
        [Browsable(true)]
        public new int Width
        {
            set
            {
                _width = value;
                this.Size = new Size(value, this.Height);
                pnlDetail.Width = _width - 4;
            }
            get
            {
                return _width;
            }
        }

        public ccExecutionStep(ExecutionActionStep p_actionStep)
        {
            InitializeComponent();
            _CurrentStep = p_actionStep;

            PopulateControls();

        }

        private void PopulateControls()
        {
            if(_CurrentStep == null)
            {
                lblMissionStepNumber.Text = "N/A";
                lblActivityStepNumber.Text = "N/A";
                lblActionType.Text = "N/A";
                lblStatus.Text = "N/A";
                lblDetail.Text = "Missing step definition";

            }
            else
            {
                //lblMissionStepNumber.Text = string.IsNullOrEmpty(_CurrentStep.MissionStepNumber) ? "N/A" : _CurrentStep.MissionStepNumber;
                //lblActivityStepNumber.Text = string.IsNullOrEmpty(_CurrentStep.ActivityStepNumber) ? "N/A" : _CurrentStep.ActivityStepNumber;
                lblActionType.Text = Enum.GetName(typeof(ActionTypeEnum), _CurrentStep.ActionType);
                lblStatus.Text = Enum.GetName(typeof(ActionStatusEnum), _CurrentStep.ActionStatus);
                lblDetail.Text = string.IsNullOrEmpty(_CurrentStep.Detail) ? string.Empty : _CurrentStep.Detail;


            }
        }
    }
}
