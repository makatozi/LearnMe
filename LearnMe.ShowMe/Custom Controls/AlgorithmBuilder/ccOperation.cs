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
using LearnMe.Dialogs;

namespace LearnMe.Custom_Controls.AlgorithmBuilder
{
    public partial class ccOperation : UserControl
    {
        public event AlgorithmNotificationHandler RemoveOperationRequested;

        private int _width = 30;
        private int _height = 30;
        private Operation _CurrentOperation;
        private long? _Key;
        public Operation ResultingOperation
        {
            get
            {
                return _CurrentOperation;
            }
        }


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
                cmdRemove.Left = pnlMain.Width + rightPadding;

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

        public ccOperation()
        {
            InitializeComponent();
        }

        public void Initialise(Operation p_operation = null, long? p_key = null)
        {
            InitialiseControls();
            _CurrentOperation = p_operation;
            _Key = p_key;
            PopulateControls();
        }

        private void PopulateControls()
        {
            if (_CurrentOperation?.Description == null)
            {
                lblDescription.Text = "Undefined";
            }
            else
            {
                lblDescription.Text = _CurrentOperation.Description;
            }
        }

        private void InitialiseControls()
        {
        }

        private void CmdEdit_Click(object sender, EventArgs e)
        {
            var myDialog = new dlgOperation(_CurrentOperation);
            myDialog.ShowDialog();
            _CurrentOperation = myDialog.DefinedOperation;
            PopulateControls();

        }

        private void CmdRemove_Click(object sender, EventArgs e)
        {
            RemoveOperationRequested?.Invoke(sender, new DefineMe.CustomEventArgs() { Key = _Key });
        }
    }
}
