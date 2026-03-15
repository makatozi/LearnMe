using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using LearnMe.DefineMe.AlgorithmBuilder;
using LearnMe.Dialogs.AlgorithmBuilder;

namespace LearnMe.Custom_Controls.AlgorithmBuilder
{
    public partial class ccOperand : UserControl
    {
        private int _width = 30;
        private int _height = 30;
        private Operand _CurrentOperand;
        private OperationModeEnum _OperationMode;


        [DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
        [Description("Set the width of the custom control")]
        [Browsable(true)]
        public new int Width
        {
            set
            {
                _width = value;
                this.Size = new Size(value, this.Height);
                int rightPadding = 2;
                pnlMain.Width = _width - rightPadding - cmdEdit.Width - rightPadding;
                cmdEdit.Left = pnlMain.Width + rightPadding;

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
                pnlMain.Height = _height - bottomPadding;
            }
            get
            {
                return _height;
            }
        }

        public Operand ResultingOperand
        {
            get
            {
                return _CurrentOperand;
            }
        }


        public ccOperand()
        {
            InitializeComponent();
        }


        public void Initialise(Operand p_operand = null, OperationModeEnum p_operationMode = OperationModeEnum.Functional)
        {
            InitialiseControls();
            _CurrentOperand = p_operand;
            _OperationMode = p_operationMode;
            PopulateControls();
        }

        private void PopulateControls()
        {
            if (_CurrentOperand?.Description == null)
            {
                lblDescription.Text = "Undefined";
            }
            else
            {
                lblDescription.Text = _CurrentOperand.Description;
            }
        }

        private void InitialiseControls()
        {
        }

        private void CmdEdit_Click(object sender, EventArgs e)
        {
            var myDialog = new dlgOperand(_CurrentOperand, _OperationMode);
            myDialog.ShowDialog();
            _CurrentOperand = myDialog.DefinedOperand;
            PopulateControls();
        }
    }
}
