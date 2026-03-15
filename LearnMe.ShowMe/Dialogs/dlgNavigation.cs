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
    public partial class dlgNavigation : Form
    {
        public event IsUpdatedHandler IAmUpdated;

        Navigation _Navigation;

        bool _IsInitialised = false;
        public dlgNavigation(Navigation p_Navigation = null)
        {
            InitializeComponent();
            _Navigation = p_Navigation == null ? new Navigation() : p_Navigation;

            InitialiseControls();
            PopulateControls();
        }


        private void InitialiseControls()
        {
            if (!_IsInitialised)
            {
                _IsInitialised = true;
            }

            InitializeCustomEventHandlers();

            txtTitle.Text = string.Empty;
            txtPath.Text = string.Empty;
        }


        private void InitializeCustomEventHandlers()
        {
 
        }

        private void PopulateControls()
        {
            if (_Navigation != null)
            {
                txtTitle.Text = _Navigation.Title;
                txtPath.Text = _Navigation.Path;
            }
        }


        private void CmdSave_Click(object sender, EventArgs e)
        {
            if (ValidateUpdates())
            {
                _Navigation.Title = txtTitle.Text;
                _Navigation.Path = txtPath.Text;
                CustomEventArgs myArgs = new CustomEventArgs();
                myArgs.NavigationData = _Navigation;

                IAmUpdated?.Invoke(this, myArgs);

                Close();
            }
        }

        private bool ValidateUpdates()
        {
            bool r_isValid = false;
            if(txtTitle.Text.Length > 0 && txtPath.Text.Length > 0)
            {
                r_isValid = true;
            }

            return r_isValid;
        }

        private void CmdClose_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}
