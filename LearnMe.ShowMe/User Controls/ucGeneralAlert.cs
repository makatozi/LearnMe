using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using LearnMe.DefineMe.Rule;
using LearnMe.InformMe;
using LearnMe.DefineMe;

namespace LearnMe.User_Controls
{
    public partial class ucGeneralAlert : UserControl
    {
        public event CaptureHandler RedefineSelected;

        private bool _IsInitialised = false;
        private GeneralAlert _SelectedAlert = null;
        private AlertResponse _SelectedAlertResponse = null;
        public ucGeneralAlert()
        {
                InitializeComponent();
        }

        public void Initialise()
        {
            try
            {
                InitialiseControls();
                PopulateControls();
            }
            catch (Exception ex)
            {
                ShowErrorMessage(ex.Message);
            }

        }

        private void ShowErrorMessage(string message)
        {
            lblErrorMessage.Text = message;
            lblMessage.Visible = false;
            lblErrorMessage.Visible = true;
        }

        private void ShowNormalMessage(string message)
        {
            lblMessage.Text = message;
            lblErrorMessage.Visible = false;
            lblMessage.Visible = true;
        }


        private void ClearMessages()
        {
            lblErrorMessage.Visible = false;
            lblMessage.Visible = false;
        }


        private void InitialiseControls()
        {
            if (!_IsInitialised)
            {
                try
                {
                    ClearMessages();
                    InitialiseAlertSelectionDropDown();
                    InitialiseSelectedAlertControls();
                    _IsInitialised = true;
                }
                catch (Exception ex)
                {
                    ShowErrorMessage(ex.Message);
                }
            }
        }

        private void InitialiseAlertSelectionDropDown()
        {
            cmbAlert.DataSource = null;
            cmbAlert.Items.Clear();
            List<GeneralAlert> alertDefinitionList = AlertIM.GetGeneralAlertList();
            if (alertDefinitionList != null)
            {
                cmbAlert.DataSource = alertDefinitionList;
                cmbAlert.DisplayMember = "AlertTitle";
                cmbAlert.ValueMember = "AlertId";
                cmbAlert.SelectedIndex = 0;
                if (_SelectedAlert != null && _SelectedAlert.AlertId.HasValue)
                {
                    cmbAlert.Text = _SelectedAlert.AlertTitle;
                }
            }
        }

        private void InitialiseSelectedAlertControls()
        {

            cctvAlertLocator.InitialiseElementTree(null);
            cctvAlertLocator.Width = pnlAlertLocator.Width - 10;
            cctvAlertLocator.Height = pnlAlertLocator.Height - 10;
            cctvAlertLocator.CheckBoxes = true;

            cmbAlertType.Items.Clear();
            foreach (string alertType in Enum.GetNames(typeof(AlertTypeEnum)))
            {
                cmbAlertType.Items.Add(alertType);
            }

            cmbAlertPathContext.Items.Clear();
            foreach (string pathContext in Enum.GetNames(typeof(ElementPathContextEnum)))
            {
                cmbAlertPathContext.Items.Add(pathContext);
            }

            lsbAvailableResponses.Items.Clear();
            lsbCurrentResponses.Items.Clear();

            InitialiseAlertResponseControls();

        }

        private void CctvAlertLocator_RedefineSelected(object sender, CustomTreeViewEventArgs e)
        {
            RedefineSelected?.Invoke(this, new CustomTreeViewEventArgs() { TargetControl = cctvAlertLocator });
        }

        private void InitialiseAlertResponseControls()
        {
            cctvResponseLocator.InitialiseElementTree(null);
            cctvResponseLocator.Width = pnlResponseLocator.Width - 10;
            cctvResponseLocator.Height = pnlResponseLocator.Height - 10;
            cctvResponseLocator.CheckBoxes = true;

            cmbResponseTargetProperty.Items.Clear();
            foreach (string val in Enum.GetNames(typeof(ElementAttributeEnum)))
            {
                cmbResponseTargetProperty.Items.Add(val);
            }
            cmbResponseTargetProperty.Text = string.Empty;

            cmbResponseInputType.Items.Clear();
            foreach (string val in Enum.GetNames(typeof(InputTypeEnum)))
            {
                cmbResponseInputType.Items.Add(val);
            }
            cmbResponseInputType.Text = string.Empty;

            cmbResponseSpecialKey.Items.Clear();
            foreach (string val in Enum.GetNames(typeof(SpecialKeysEnum)))
            {
                cmbResponseSpecialKey.Items.Add(val);
            }
            cmbResponseSpecialKey.Text = string.Empty;

            txtResponsenputText.Text = string.Empty;

        }

        private void CctvResponseLocator_RedefineSelected(object sender, CustomTreeViewEventArgs e)
        {
            RedefineSelected?.Invoke(this, new CustomTreeViewEventArgs() { TargetControl = cctvResponseLocator });

        }

        private void PopulateControls()
        {
            if (_SelectedAlert != null)
            {
                PopulateSelectedAlertControls();
            }
        }


        private void PopulateSelectedAlertControls()
        {
            cctvAlertLocator.InitialiseElementTree(_SelectedAlert.AlertLocator);
            cmbAlert.Text = _SelectedAlert.AlertTitle;
            cmbAlertType.Text = Enum.GetName(typeof(AlertTypeEnum), _SelectedAlert.AlertType);

            cmbAlertPathContext.Text = Enum.GetName(typeof(ElementPathContextEnum), _SelectedAlert.ElementPathContext);

            PopulateAlertResponseControls();

        }

        private void PopulateAlertResponseControls()
        {
            lsbAvailableResponses.Items.Clear();
            lsbCurrentResponses.Items.Clear();

            foreach (string responseType in Enum.GetNames(typeof(AlertResponseTypeEnum)))
            {
                if (_SelectedAlert.ResponseList == null)
                {
                    lsbAvailableResponses.Items.Add(responseType);
                }
                else
                {
                    var sourceResponse = _SelectedAlert.ResponseList.Values.FirstOrDefault(x => Enum.GetName(typeof(AlertResponseTypeEnum), x.ResponseType) == responseType);
                    if (sourceResponse == null)
                    {
                        lsbAvailableResponses.Items.Add(responseType);
                    }
                    else
                    {
                        lsbCurrentResponses.Items.Add(responseType);
                    }
                }
            }

            PopulateSelectedAlertResponseControls();
        }

        private void PopulateSelectedAlertResponseControls()
        {
            if (_SelectedAlertResponse == null)
            {
                cctvResponseLocator.InitialiseElementTree(null);
                cmbResponseInputType.Text = string.Empty;
                cmbResponseSpecialKey.Text = string.Empty;
                cmbResponseTargetProperty.Text = string.Empty;
                txtResponsenputText.Text = string.Empty;
            }
            else
            {
                cctvResponseLocator.InitialiseElementTree(_SelectedAlertResponse.ResponseMethod.LocateElementDetail.Locator);
                cmbResponseInputType.Text = Enum.GetName(typeof(InputTypeEnum), _SelectedAlertResponse.ResponseMethod.InputDetail.InputType);
                cmbResponseSpecialKey.Text = Enum.GetName(typeof(SpecialKeysEnum), _SelectedAlertResponse.ResponseMethod.InputDetail.SpecialKey);
                //cmbResponseTargetProperty.Text = Enum.GetName(typeof(ElementAttributeEnum), 
                //    _SelectedAlertResponse.ResponseMethod.LocateElementDetail.TargetProperty);
            }
        }

        private void CmbAlert_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                if (cmbAlert.SelectedValue != null)
                {
                    _SelectedAlert = AlertIM.GetGeneralAlert((int)cmbAlert.SelectedValue);
                    PopulateSelectedAlertControls();
                    _SelectedAlertResponse = null;
                    PopulateSelectedAlertResponseControls();
                }
            }
            catch (Exception ex)
            {
                ShowErrorMessage(ex.Message);
            }
        }


        private void CmdSave_Click(object sender, EventArgs e)
        {
            try
            {
                UpdateSelectedAlertFromUI();

                AlertIM.UpdateAlert(_SelectedAlert);

                ShowNormalMessage(string.Format("Alert {0} saved successfully", _SelectedAlert.AlertTitle));
            }
            catch (Exception ex)
            {
                ShowErrorMessage(ex.Message);
            }

        }


        private void UpdateSelectedAlertFromUI()
        {
            _SelectedAlert.AlertTitle = cmbAlert.Text;
            _SelectedAlert.AlertType = (AlertTypeEnum)Enum.Parse(typeof(AlertTypeEnum), cmbAlertType.Text);
            _SelectedAlert.ElementPathContext = (ElementPathContextEnum)Enum.Parse(typeof(ElementPathContextEnum), cmbAlertPathContext.Text);
            _SelectedAlert.AlertLocator = cctvAlertLocator.TreeData;
            UpdateSelectedAlertResponseFromUI();
        }

        private void UpdateSelectedAlertResponseFromUI()
        {
            if (_SelectedAlertResponse != null)
            {
                _SelectedAlertResponse.ResponseMethod = new InteractWithElement() { LocateElementDetail = new LocateElement() } ;
                _SelectedAlertResponse.ResponseMethod.LocateElementDetail.Locator = cctvResponseLocator.TreeData;
                //_SelectedAlertResponse.ResponseMethod.LocateElementDetail.TargetProperty = cmbResponseTargetProperty.Text == string.Empty ?
                //    ElementAttributeEnum.Unknown :
                //    (ElementAttributeEnum)Enum.Parse(typeof(ElementAttributeEnum), cmbResponseTargetProperty.Text);
                if(_SelectedAlertResponse.ResponseMethod.InputDetail == null)
                {
                    _SelectedAlertResponse.ResponseMethod.InputDetail = new InputSpecification();
                }
                _SelectedAlertResponse.ResponseMethod.InputDetail.InputType = cmbResponseInputType.Text == string.Empty ?
                    InputTypeEnum.Unknown : 
                    (InputTypeEnum)Enum.Parse(typeof(InputTypeEnum), cmbResponseInputType.Text);
                _SelectedAlertResponse.ResponseMethod.InputDetail.SpecialKey = cmbResponseSpecialKey.Text == string.Empty ?
                    SpecialKeysEnum.None : 
                    (SpecialKeysEnum)Enum.Parse(typeof(SpecialKeysEnum), cmbResponseSpecialKey.Text);
                _SelectedAlertResponse.ResponseMethod.InputDetail.InputText = txtResponsenputText.Text;
            }
        }

        private void LsbCurrentResponses_MouseDown(object sender, MouseEventArgs e)
        {
            try
            {
                if (lsbCurrentResponses.Items.Count == 0)
                    return;

                int index = lsbCurrentResponses.IndexFromPoint(e.X, e.Y);
                string s = lsbCurrentResponses.Items[index].ToString();
                DragDropEffects dde1 = DoDragDrop(s, DragDropEffects.All);
            }
            catch (Exception ex)
            {
                ShowErrorMessage(ex.Message);
            }
        }


        private void LsbCurrentResponses_DragOver(object sender, DragEventArgs e)
        {
            try
            {
                e.Effect = DragDropEffects.All;
            }
            catch (Exception ex)
            {
                ShowErrorMessage(ex.Message);
            }
        }

        private void LsbCurrentResponses_DragDrop(object sender, DragEventArgs e)
        {
            try
            {
                if (e.Data.GetDataPresent(DataFormats.StringFormat))
                {
                    string str = (string)e.Data.GetData(DataFormats.StringFormat);
                    if (lsbCurrentResponses.Items.IndexOf(str) < 0)
                    {
                        lsbCurrentResponses.Items.Add(str);
                        AlertResponse myResponse = new AlertResponse()
                        {
                            ResponseMethod = new InteractWithElement()
                            { InputDetail = new InputSpecification() },
                            ResponseType = (AlertResponseTypeEnum)Enum.Parse(typeof(AlertResponseTypeEnum), str)
                        };

                        if (_SelectedAlert.ResponseList == null)
                        {
                            _SelectedAlert.ResponseList = new Dictionary<AlertResponseTypeEnum, AlertResponse>();
                        }
                        _SelectedAlert.ResponseList.Add(myResponse.ResponseType, myResponse);
                    }
                }
            }
            catch (Exception ex)
            {
                ShowErrorMessage(ex.Message);
            }
        }


        private void LsbAvailableResponses_MouseDown(object sender, MouseEventArgs e)
        {
            try
            {
                if (lsbAvailableResponses.Items.Count == 0)
                    return;

                int index = lsbAvailableResponses.IndexFromPoint(e.X, e.Y);
                string s = lsbAvailableResponses.Items[index].ToString();
                DragDropEffects dde1 = DoDragDrop(s, DragDropEffects.All);              
            }
            catch (Exception ex)
            {
                ShowErrorMessage(ex.Message);
            }
        }


        private void LsbAvailableResponses_DragOver(object sender, DragEventArgs e)
        {
            try
            {
                e.Effect = DragDropEffects.All;
            }
            catch (Exception ex)
            {
                ShowErrorMessage(ex.Message);
            }
        }

        private void LsbAvailableResponses_DragDrop(object sender, DragEventArgs e)
        {
            try
            {
                if (e.Data.GetDataPresent(DataFormats.StringFormat))
                {
                    string str = (string)e.Data.GetData(DataFormats.StringFormat);

                    if (lsbAvailableResponses.Items.IndexOf(str) < 0)
                    {
                        lsbAvailableResponses.Items.Add(str);

                        var responseType = (AlertResponseTypeEnum)Enum.Parse(typeof(AlertResponseTypeEnum), str);
                        if (_SelectedAlertResponse.ResponseType == responseType)
                        {
                            _SelectedAlertResponse = null;
                            PopulateSelectedAlertResponseControls();
                        }
                        _SelectedAlert.ResponseList.Remove(responseType);
                    }
                }
            }
            catch (Exception ex)
            {
                ShowErrorMessage(ex.Message);
            }
        }


        private void LsbCurrentResponses_DoubleClick(object sender, EventArgs e)
        {
            
        }

        private void CmdNewAlert_Click(object sender, EventArgs e)
        {
            _SelectedAlert = new GeneralAlert() { ResponseList = new Dictionary<AlertResponseTypeEnum, AlertResponse>() };
            PopulateSelectedAlertControls();
            _SelectedAlertResponse = null;
            PopulateSelectedAlertResponseControls();
        }

        private void CmdReloadActivity_Click(object sender, EventArgs e)
        {
            if (cmbAlert.SelectedValue != null)
            {
                _SelectedAlert = AlertIM.GetGeneralAlert((int)cmbAlert.SelectedValue);
                PopulateSelectedAlertControls();
                _SelectedAlertResponse = null;
                PopulateSelectedAlertResponseControls();
            }
        }

        private void CmdLoadSelectedActivity_Click(object sender, EventArgs e)
        {
            try
            {
                if (lsbCurrentResponses.SelectedItem != null)
                {
                    _SelectedAlertResponse = _SelectedAlert.ResponseList[(AlertResponseTypeEnum)Enum.Parse(typeof(AlertResponseTypeEnum), lsbCurrentResponses.SelectedItem.ToString())];
                    PopulateSelectedAlertResponseControls();
                }
            }
            catch (Exception ex)
            {
                ShowErrorMessage(ex.Message);
            }
        }
    }
}
