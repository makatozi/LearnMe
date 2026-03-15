using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using LearnMe.DefineMe;


namespace LearnMe.User_Controls
{
    public partial class ucElementInteraction : UserControl
    {
        private int _width = 50;
        private int _height = 50;
        private bool _isIdentificationDefinition = false;
        private bool _isInteractionDefinition = false;
        private InteractWithElement _CurrentElementInteraction;
        private IdentifyElementRule _CurrentElementIdentification;

        public event SaveUIItemHandler SaveUIItemRequested;



        [DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
        [Description("Do we need the locator direction?")]
        [Browsable(true)]
        public bool IsDirectionVisible
        {
            set
            {
                ucelElementLocator.IsDirectionVisible = value;

            }
            get
            {
                return ucelElementLocator.IsDirectionVisible;
            }
        }

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
        [Description("Do we need the target property?")]
        [Browsable(true)]
        public bool IsTargetPropertyVisible
        {
            set
            {
                ucelElementLocator.IsTargetPropertyVisible = value;

            }
            get
            {
                return ucelElementLocator.IsTargetPropertyVisible;
            }
        }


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
                ucelElementLocator.Width = value;
                pnlInteractionOptions.Width = value;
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
                int controlMargin = 5;

                _height = value;
                this.Size = new Size(this.Width, value);
                if (_isIdentificationDefinition || _isInteractionDefinition)
                {
                    ucelElementLocator.Height = value - bottomPadding - pnlInteractionOptions.Height - controlMargin - cmdSave.Height - controlMargin - bottomPadding - controlMargin;
                    pnlInteractionOptions.Top = ucelElementLocator.Top + ucelElementLocator.Height + controlMargin + cmdSave.Height + controlMargin + bottomPadding;
                    pnlIdentificationOptions.Top = pnlInteractionOptions.Top;
                }
                else
                {
                    ucelElementLocator.Height = value - controlMargin - cmdSave.Height - controlMargin - bottomPadding - controlMargin;
                    pnlInteractionOptions.Visible = false;
                    pnlIdentificationOptions.Visible = false;

                }
            }
            get
            {
                return _height;
            }
        }



        [DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
        [Description("Set the checking of the custom control")]
        [Browsable(true)]
        public bool? CheckBoxes
        {
            set
            {
                ucelElementLocator.CheckBoxes = value;
            }
            get
            {
                return ucelElementLocator.CheckBoxes;
            }
        }

        public ucElementLocator Control_ElementLocator
        {
            get
            {
                return ucelElementLocator;
            }
        }


        public ucElementInteraction()
        {
            InitializeComponent();
        }

        public void Initialise(InteractWithElement p_elementInteraction = null, bool p_isIdentificationDefinition = false, bool p_isInteractionDefinition = false)
        {
            InitialiseControls();
            _CurrentElementInteraction = p_elementInteraction;
            _isIdentificationDefinition = p_isIdentificationDefinition;
            _isInteractionDefinition = p_isInteractionDefinition;
            PopulateControls();
        }

        public void Initialise(IdentifyElementRule p_identifyElementRule)
        {
            InitialiseControls();
            _CurrentElementInteraction = p_identifyElementRule.IdentifyingProcedure;
            _CurrentElementIdentification = p_identifyElementRule;
            _isIdentificationDefinition = true;
            _isInteractionDefinition = false;
            PopulateControls(p_identifyElementRule);
        }


        public InteractWithElement GetDataItemFromUI()
        {
            InteractWithElement r_data = new InteractWithElement();

            if (cmbInteraction_InputType.Text != Enum.GetName(typeof(InputTypeEnum), InputTypeEnum.Unknown))
            {
                r_data.InputDetail = new InputSpecification();

                r_data.InputDetail.InputType = (InputTypeEnum)Enum.Parse(typeof(InputTypeEnum), cmbInteraction_InputType.Text);
                r_data.InputDetail.InputText = txtIntreraction_InputText.Text;
                r_data.InputDetail.IsSelectBeforeInput = chkInteraction_Preselect.Checked;
                r_data.InputDetail.IsUseDataValue = chkInteraction_UseDataValue.Checked;
                r_data.InputDetail.SpecialKey = cmbInteraction_SpecialKey.Text.Length == 0
                    ? SpecialKeysEnum.None
                    : (SpecialKeysEnum)Enum.Parse(typeof(SpecialKeysEnum), cmbInteraction_SpecialKey.Text);
            }

            r_data.LocateElementDetail = ucelElementLocator.GetDataItemFromUI();


            return r_data;
        }


        public IdentifyElementRule GetIdentificationDataItemFromUI()
        {
            IdentifyElementRule r_data = new IdentifyElementRule();

            r_data.IdentifyingProcedure = new InteractWithElement()
            {
                LocateElementDetail = ucelElementLocator.GetDataItemFromUI(),
            };
            r_data.ConstantIdentifier = chkIdentification_UseConstantIdentifier.Checked ? txtIdentification_ConstantIdentifier.Text : null;
            r_data.IsUseFindRule = chkIdentification_UseFindRule.Checked;
            return r_data;
        }


        private void PopulateControls()
        {
            if (_CurrentElementInteraction != null)
            {
                ucelElementLocator.Initialise(_CurrentElementInteraction.LocateElementDetail);
                if (_CurrentElementInteraction.InputDetail != null)
                {
                    cmbInteraction_InputType.Text = Enum.GetName(typeof(InputTypeEnum), _CurrentElementInteraction.InputDetail.InputType);
                    cmbInteraction_SpecialKey.Text = Enum.GetName(typeof(SpecialKeysEnum), _CurrentElementInteraction.InputDetail.SpecialKey);
                    chkInteraction_Preselect.Checked = _CurrentElementInteraction.InputDetail.IsSelectBeforeInput;
                    chkInteraction_UseDataValue.Checked = _CurrentElementInteraction.InputDetail.IsUseDataValue;
                    txtIntreraction_InputText.Text = _CurrentElementInteraction.InputDetail.InputText;
                }
            }
            if (_isIdentificationDefinition)
            {
                pnlIdentificationOptions.Visible = true;
                pnlInteractionOptions.Visible = false;

            }
            else
            {
                if (_isInteractionDefinition)
                {
                    pnlIdentificationOptions.Visible = false;
                    pnlInteractionOptions.Visible = true;
                    pnlInteractionOptions.Top = pnlIdentificationOptions.Top;
                }
                else
                {
                    pnlIdentificationOptions.Visible = false;
                    pnlInteractionOptions.Visible = false;
                    ucelElementLocator.Height = this.Height - 2;


                }
            }

            ValidateControlDisplay();
        }

        private void PopulateControls(IdentifyElementRule p_identifiyElementRule)
        {
            if (p_identifiyElementRule != null)
            {
                pnlIdentificationOptions.Visible = true;
                pnlInteractionOptions.Visible = false;
                chkIdentification_UseConstantIdentifier.Checked = p_identifiyElementRule.ConstantIdentifier != null;
                chkIdentification_UseFindRule.Checked = p_identifiyElementRule.IsUseFindRule;
                txtIdentification_ConstantIdentifier.Text = p_identifiyElementRule.ConstantIdentifier;

            }

            ValidateControlDisplay();
        }

        private void ValidateControlDisplay(bool isInputOverule = false)
        {
            if (isInputOverule)
            {
                if ((InputTypeEnum)Enum.Parse(typeof(InputTypeEnum), cmbInteraction_InputType.Text) == InputTypeEnum.Keyboard)
                {
                    cmbInteraction_SpecialKey.Enabled = true;
                    chkInteraction_Preselect.Enabled = true;
                    chkInteraction_UseDataValue.Enabled = true;
                    txtIntreraction_InputText.Enabled = !chkInteraction_UseDataValue.Checked;
                }
                else if ((InputTypeEnum)Enum.Parse(typeof(InputTypeEnum), cmbInteraction_InputType.Text) == InputTypeEnum.MouseClick)
                {
                    cmbInteraction_SpecialKey.Enabled = false;
                    chkInteraction_Preselect.Enabled = false;
                    chkInteraction_UseDataValue.Enabled = false;
                    txtIntreraction_InputText.Enabled = false;
                }
            }
            else
            {
                if (_CurrentElementInteraction == null)
                {
                    ucelElementLocator.Initialise(null);
                    cmbInteraction_InputType.Text = Enum.GetName(typeof(InputTypeEnum), InputTypeEnum.Unknown);
                    cmbInteraction_SpecialKey.Text = Enum.GetName(typeof(SpecialKeysEnum), SpecialKeysEnum.None);
                    chkInteraction_Preselect.Checked = false;
                    chkInteraction_UseDataValue.Checked = false;
                    txtIntreraction_InputText.Text = string.Empty;
                }
                else
                {
                    if ((InputTypeEnum)Enum.Parse(typeof(InputTypeEnum), cmbInteraction_InputType.Text) == InputTypeEnum.Keyboard)
                    {
                        cmbInteraction_SpecialKey.Enabled = true;
                        chkInteraction_Preselect.Enabled = true;
                        chkInteraction_UseDataValue.Enabled = true;
                        txtIntreraction_InputText.Enabled = true;
                        txtIntreraction_InputText.Enabled = !chkInteraction_UseDataValue.Checked;
                    }
                    else if ((InputTypeEnum)Enum.Parse(typeof(InputTypeEnum), cmbInteraction_InputType.Text) == InputTypeEnum.MouseClick)
                    {
                        cmbInteraction_SpecialKey.Enabled = false;
                        chkInteraction_Preselect.Enabled = false;
                        chkInteraction_UseDataValue.Enabled = false;
                        txtIntreraction_InputText.Enabled = false;
                    }
                }

            }
        }


        private void InitialiseControls()
        {
            if (cmbInteraction_InputType.Items.Count == 0)
            {
                foreach (string prop in Enum.GetNames(typeof(InputTypeEnum)))
                {
                    cmbInteraction_InputType.Items.Add(prop);
                }
            }
            if (cmbInteraction_SpecialKey.Items.Count == 0)
            {
                foreach (string prop in Enum.GetNames(typeof(SpecialKeysEnum)))
                {
                    cmbInteraction_SpecialKey.Items.Add(prop);
                }
            }
            cmbInteraction_InputType.Text = Enum.GetName(typeof(InputTypeEnum), InputTypeEnum.Unknown);
            cmbInteraction_SpecialKey.Text = Enum.GetName(typeof(SpecialKeysEnum), SpecialKeysEnum.None);
            chkInteraction_UseDataValue.Checked = false;
            chkInteraction_Preselect.Checked = false;
            txtIntreraction_InputText.Text = string.Empty;
            ucelElementLocator.Initialise();
        }

        private void CmbInteraction_InputType_SelectedIndexChanged(object sender, EventArgs e)
        {
            ValidateControlDisplay(true);
        }

        private void ChkInteraction_UseDataValue_CheckedChanged(object sender, EventArgs e)
        {
            ValidateControlDisplay(true);

        }

        private void cmdSave_Click(object sender, EventArgs e)
        {
            if(SaveUIItemRequested != null)
            {
                SaveUIItemEventArgs eArgs = null;
                if(_isIdentificationDefinition)
                {
                    _CurrentElementIdentification.ConstantIdentifier = chkIdentification_UseConstantIdentifier.Checked ? txtIdentification_ConstantIdentifier.Text : null;
                    _CurrentElementIdentification.IsUseFindRule = chkIdentification_UseConstantIdentifier.Checked;
                    eArgs = new SaveUIItemEventArgs
                    {
                        IdentifyElementRuleItem = _CurrentElementIdentification  
                    };

                }
                SaveUIItemRequested.Invoke(sender, new SaveUIItemEventArgs()
                {

                });
            }
        }
    }
}
