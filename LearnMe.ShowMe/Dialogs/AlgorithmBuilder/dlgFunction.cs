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

namespace LearnMe.Dialogs.AlgorithmBuilder
{
    public partial class dlgFunction : Form
    {
        public event ProcessRequestHandler TestAlgorithmRequested;

        InbuiltFunction _CurrentFunction = null;

        public InbuiltFunction DefinedFunction
        {
            get
            {
                return ucfuFunction.DefinedFunction;

            }
        }

        public dlgFunction()
        {
            InitializeComponent();
        }


        public void Initialise(InbuiltFunction p_function = null)
        {
            _CurrentFunction = p_function;
            ucfuFunction.Initialise(p_function);
            ucfuFunction.TestAlgorithmRequested += UcfuFunction_TestAlgorithmRequested;
        }


        private void UcfuFunction_TestAlgorithmRequested(object sender, CustomProcessRequestEventArgs e)
        {
            TestAlgorithmRequested?.Invoke(sender, e);
        }


        private void CmdOK_Click(object sender, EventArgs e)
        {
            _CurrentFunction = ucfuFunction.DefinedFunction;
            this.Close();
        }

        private void CmdCancel_Click(object sender, EventArgs e)
        {
            _CurrentFunction = null;
            this.Close();
        }
    }
}
