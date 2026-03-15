using LearnMe.DefineMe;
using LearnMe.HepMe;
using LearnMe.InformMe;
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
    public partial class ucExecutionConfig : UserControl
    {
        private ActivityPlanConfig _CurrentConfig = null;

        private EditModeEnum _EffectiveEditMode;

        public ActivityPlanConfig ResultingConfig
        {
            get
            {
                GetConfigFromUI();
                return _CurrentConfig;
            }
        }


        public ucExecutionConfig()
        {
            InitializeComponent();
        }


        public void Initialise(ActivityPlanConfig p_config = null)
        {
            _CurrentConfig = p_config;

            InitialiseControls();

            PopulateControls();

        }

        private void InitialiseControls()
        {
            InitialiseEnvironmentDropDown();
            InitialiseBrowserTypeDropDown();
            _EffectiveEditMode = EditModeEnum.Read;
            ValidateControlsForEditMode();
        }


        private void ValidateControlsForEditMode()
        {
            switch(_EffectiveEditMode)
            {
                case EditModeEnum.Read:
                    {
                        txtConfig_Environment_URL.Enabled = false;
                        cmdCancel.Visible = false;
                        cmdSaveEnvironment.Visible = false;
                        cmdEditEnvironment.Visible = true;
                        cmdNewEnvironment.Visible = true;
                    }
                    break;
                case EditModeEnum.Edit:
                    {
                        txtConfig_Environment_URL.Enabled = true;
                        cmdCancel.Visible = true;
                        cmdSaveEnvironment.Visible = true;
                        cmdEditEnvironment.Visible = false;
                        cmdNewEnvironment.Visible = false;

                    }
                    break;
                case EditModeEnum.New:
                    {
                        txtConfig_Environment_URL.Enabled = true;
                        cmdCancel.Visible = true;
                        cmdSaveEnvironment.Visible = true;
                        cmdEditEnvironment.Visible = false;
                        cmdNewEnvironment.Visible = false;
                    }
                    break;
            }
        }


        private void PopulateControls()
        {
            PopulateAutomationControls();
        }


        private void InitialiseEnvironmentDropDown()
        {
            cmb_Config_Automation_Environment.DataSource = null;
            cmb_Config_Automation_Environment.Items.Clear();
            txtConfig_Environment_URL.Text = string.Empty;

            List<DefineMe.Environment> environmentList = EnvironmentIM.GetEnvironmentList();
            if (environmentList != null)
            {
                environmentList.Insert(0, new DefineMe.Environment() { EnvironmentId = null, Title = string.Empty });

                cmb_Config_Automation_Environment.DataSource = environmentList;
                cmb_Config_Automation_Environment.DisplayMember = "Title";
                cmb_Config_Automation_Environment.ValueMember = "EnvironmentId";
                cmb_Config_Automation_Environment.SelectedIndex = 0;
            }
        }


        private void InitialiseBrowserTypeDropDown()
        {
            cmb_Config_Automation_BrowserType.Items.Clear();

            foreach (string prop in Enum.GetNames(typeof(WebBrowserTypeEnum)))
            {
                cmb_Config_Automation_BrowserType.Items.Add(prop);
            }
        }

        private void PopulateBrowserVersionDropDown()
        {
            cmb_Config_Automation_BrowserVersion.DataSource = null;
            cmb_Config_Automation_BrowserVersion.Items.Clear();
            string browserTypeDescription = (string)cmb_Config_Automation_BrowserType.SelectedItem;
            if(string.IsNullOrEmpty(browserTypeDescription) && cmb_Config_Automation_BrowserType.SelectedItem != null)
            {
                browserTypeDescription = cmb_Config_Automation_BrowserType.SelectedItem.ToString();
            }
            if (!string.IsNullOrEmpty(browserTypeDescription))
            {
                var browserVersionList = BrowserIM.GetBrowserVersionListForBrowserType((WebBrowserTypeEnum)Enum.Parse(typeof(WebBrowserTypeEnum), 
                    browserTypeDescription));
                if (browserVersionList != null)
                {
                    browserVersionList.Insert(0, new DefineMe.WebBrowser()
                    {
                        BrowserType = WebBrowserTypeEnum.Unknown,
                        WebBrowserId = 0,
                        VersionNumber = string.Empty
                    });
                    cmb_Config_Automation_BrowserVersion.DataSource = browserVersionList;
                    cmb_Config_Automation_BrowserVersion.DisplayMember = "VersionNumber";
                    cmb_Config_Automation_BrowserVersion.ValueMember = "WebBrowserId";

                    cmb_Config_Automation_BrowserVersion.SelectedValue 
                        = _CurrentConfig?.AutomationDetails?.BrowserSettings == null 
                        ? 0 : _CurrentConfig?.AutomationDetails?.BrowserSettings.WebBrowserId;
                }
            }
        }

        private void PopulateEnvironmentControls()
        {
            if (_EffectiveEditMode == EditModeEnum.Read && _CurrentConfig != null && _CurrentConfig.AutomationDetails != null &&
                _CurrentConfig.AutomationDetails.EffectiveEnvironment != null &&
                !string.IsNullOrEmpty(_CurrentConfig.AutomationDetails.EffectiveEnvironment.Url))
            {
                cmb_Config_Automation_Environment.Text = _CurrentConfig.AutomationDetails.EffectiveEnvironment.Title;
                txtConfig_Environment_URL.Text = _CurrentConfig.AutomationDetails.EffectiveEnvironment.Url;
            }
            else
            {
                cmb_Config_Automation_Environment.Text = string.Empty;
                txtConfig_Environment_URL.Text = string.Empty;
            }
        }


        private void PopulateAutomationControls()
        {
            if (_CurrentConfig != null && _CurrentConfig.AutomationDetails != null
                && _CurrentConfig.AutomationDetails.BrowserSettings != null)
            {
                cmb_Config_Automation_BrowserType.Text = Enum.GetName(typeof(WebBrowserTypeEnum), _CurrentConfig.AutomationDetails.BrowserSettings.BrowserType);
            }
            else
            {
                cmb_Config_Automation_BrowserType.Text = string.Empty;
            }
            PopulateBrowserVersionDropDown();

            PopulateEnvironmentControls();
        }

        private void GetConfigFromUI()
        {
            if (ValidateInput())
            {
                if (_CurrentConfig == null)
                {
                    _CurrentConfig = new ActivityPlanConfig();
                }
                if (_CurrentConfig.AutomationDetails == null)
                {
                    _CurrentConfig.AutomationDetails = new Automation();
                }
                if (_CurrentConfig.AutomationDetails.EffectiveEnvironment == null)
                {
                    _CurrentConfig.AutomationDetails.EffectiveEnvironment = new DefineMe.Environment();
                }
                if (_CurrentConfig.AutomationDetails.BrowserSettings == null)
                {
                    _CurrentConfig.AutomationDetails.BrowserSettings = new DefineMe.WebBrowser();
                }
                _CurrentConfig.AutomationDetails.BrowserSettings.BrowserType
                    = (WebBrowserTypeEnum)Enum.Parse(typeof(WebBrowserTypeEnum), cmb_Config_Automation_BrowserType.Text);

                _CurrentConfig.AutomationDetails.BrowserSettings.WebBrowserId
                    = ConversionHelper.ObjToInteger(cmb_Config_Automation_BrowserVersion.SelectedValue);
                _CurrentConfig.AutomationDetails.EffectiveEnvironment.EnvironmentId
                     = ConversionHelper.ObjToInteger(cmb_Config_Automation_Environment.SelectedValue);
            }
          else
            {
                _CurrentConfig = null;
            }    
        }

        private bool ValidateInput()
        {
            bool r_retValue = true;
            if (cmb_Config_Automation_BrowserType.Text == string.Empty || cmb_Config_Automation_BrowserType.Text == "Unknown")
            {
                ShowErrorMessage("Please select a Browser Type");
                r_retValue = false;
            }
            else if(cmb_Config_Automation_BrowserVersion.SelectedIndex == 0)
            {
                ShowErrorMessage("Please select a Browser Version");
                r_retValue = false;
            }
            else if (cmb_Config_Automation_Environment.SelectedValue == null)
            {
                ShowErrorMessage("Please select an Environment");
                r_retValue = false;
            }
            return r_retValue;
        }


        private void ShowErrorMessage(string p_message)
        {
            throw new Exception(p_message);
        }


        private void cmdEditEnvironment_Click(object sender, EventArgs e)
        {
            _EffectiveEditMode = EditModeEnum.Edit;
            ValidateControlsForEditMode();
        }

        private void cmdNewEnvironment_Click(object sender, EventArgs e)
        {
            _EffectiveEditMode = EditModeEnum.New;
            InitialiseEnvironmentDropDown();
            ValidateControlsForEditMode();

        }

        private void cmdCancel_Click(object sender, EventArgs e)
        {
            PopulateEnvironmentControls();
            _EffectiveEditMode = EditModeEnum.Read;
            ValidateControlsForEditMode();
        }

        private void cmdSaveEnvironment_Click(object sender, EventArgs e)
        {
            switch (_EffectiveEditMode)
            {                
                case EditModeEnum.Edit:
                    {
                        if(cmb_Config_Automation_Environment.SelectedValue != null && txtConfig_Environment_URL.Text.Length > 0)
                        {
                            int selectedEnvironmentId = ConversionHelper.ObjToInteger(cmb_Config_Automation_Environment.SelectedValue);
                            EnvironmentIM.SaveEnvironment(new DefineMe.Environment()
                            {
                                EnvironmentId = selectedEnvironmentId,
                                Title = cmb_Config_Automation_Environment.Text,
                                Url = txtConfig_Environment_URL.Text
                            });
                            if(_CurrentConfig?.AutomationDetails?.EffectiveEnvironment?.EnvironmentId != null
                                && selectedEnvironmentId == _CurrentConfig.AutomationDetails.EffectiveEnvironment.EnvironmentId)
                            {
                                _CurrentConfig.AutomationDetails.EffectiveEnvironment.Url = txtConfig_Environment_URL.Text;
                            }
                            
                            InitialiseEnvironmentDropDown();
                            PopulateEnvironmentControls();
                        }
                        _EffectiveEditMode = EditModeEnum.Read;
                        ValidateControlsForEditMode();

                    }
                    break;
                case EditModeEnum.New:
                    {
                        if (cmb_Config_Automation_Environment.Text.Length > 0 && txtConfig_Environment_URL.Text.Length > 0)
                        {
                            EnvironmentIM.SaveEnvironment(new DefineMe.Environment()
                            {
                                Title = cmb_Config_Automation_Environment.Text,
                                Url = txtConfig_Environment_URL.Text
                            });
                            _EffectiveEditMode = EditModeEnum.Read;
                            InitialiseEnvironmentDropDown();
                            PopulateEnvironmentControls();
                        }
                        ValidateControlsForEditMode();
                    }
                    break;
            }
        }


        private void cmb_Config_Automation_Environment_SelectionChangeCommitted(object sender, EventArgs e)
        {
            var myEnvironment = EnvironmentIM.GetEnvironment(ConversionHelper.ObjToInteger(cmb_Config_Automation_Environment.SelectedValue));
            if(myEnvironment != null)
            {
                txtConfig_Environment_URL.Text = myEnvironment.Url;
            }
        }

        private void cmb_Config_Automation_BrowserType_SelectionChangeCommitted(object sender, EventArgs e)
        {
            PopulateBrowserVersionDropDown();
        }
    }



    public enum EditModeEnum
    {
        Read,
        Edit,
        New
    }
}
