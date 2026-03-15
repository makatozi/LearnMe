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

namespace LearnMe.Custom_Controls.AlgorithmBuilder
{
    public partial class ccOperationList : UserControl
    {
        private int _width = 30;
        private int _height = 30;
        private Dictionary<long,Operation> _CurrentOperationList;
        public Dictionary<long, Operation> ResultingOperationList
        {
            get
            {
                return UpdateListFromUI();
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
                pnlMain.Width = _width - rightPadding - cmdNew.Width - rightPadding;
                cmdNew.Left = pnlMain.Width + rightPadding;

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


        public ccOperationList()
        {
            InitializeComponent();
        }

        public void Initialise(Dictionary<long, Operation> p_operationList = null)
        {
            InitialiseControls();
            _CurrentOperationList = p_operationList;
            PopulateControls();
        }

        private void PopulateControls()
        {
            pnlMain.Controls.Clear();
           if (_CurrentOperationList != null)
            {
                foreach(var myOperation in _CurrentOperationList)
                {
                    ccOperation ccolOperation = new ccOperation();
                    ccolOperation.Initialise(myOperation.Value, myOperation.Key);
                    ccolOperation.RemoveOperationRequested += Generic_RemoveOperationRequested;  
                    pnlMain.Controls.Add(ccolOperation);
                }
            }
        }

        private void Generic_RemoveOperationRequested(object sender, DefineMe.CustomEventArgs e)
        {
            if(e.Key.HasValue)
            {
                _CurrentOperationList.Remove(e.Key.Value);
                PopulateControls();
            }
        }

        private void InitialiseControls()
        {
        }

        private void CmdNew_Click(object sender, EventArgs e)
        {
            if(_CurrentOperationList == null)
            {
                _CurrentOperationList = new Dictionary<long, Operation>();
            }
            _CurrentOperationList.Add(_CurrentOperationList.Count == 0 ? 1 : _CurrentOperationList.Keys.Last() + 1, new Operation());
            PopulateControls();
        }


        private Dictionary<long, Operation> UpdateListFromUI()
        {
            Dictionary<long, Operation> r_list = null;

            if(pnlMain.Controls.Count > 0)
            {
                r_list = new Dictionary<long, Operation>();
                int key = 1;
                foreach(ccOperation myControl in pnlMain.Controls)
                {
                    r_list.Add(key++, myControl.ResultingOperation);
                }
            }
            return r_list;
        }

    }
}
