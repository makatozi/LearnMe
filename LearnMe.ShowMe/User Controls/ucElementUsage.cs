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
    public partial class ucElementUsage : UserControl
    {
        public event ProcessRequestHandler RediscoverSelected;
        public event ProcessRequestHandler HighlightElementSelected;
        private int _width = 50;
        private int _height = 50;

        private UseElementRule _CurrentElementRule;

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
                int tabPanelPadding = 26;
                tbcMain.Width = _width - rightPadding;
                tbpInputRule.Width = tbcMain.Width - tabPanelPadding;
                cmbInputRule_ElementType.Width = tbpInputRule.Width - 93 - rightPadding;
                tbcInputRule_Main.Width = tbpInputRule.Width - rightPadding;

                tbpInputRule_CustomInvoke.Width = tbcInputRule_Main.Width - tabPanelPadding;
                tbpInputRule_FindValue.Width = tbpInputRule_CustomInvoke.Width;
                tbpInputRule_SetValue.Width = tbpInputRule_CustomInvoke.Width;
                tbpInputRule_CustomDismiss.Width = tbpInputRule_CustomInvoke.Width;
                uceiInputRule_CustomInvoke_Selector.Width = tbpInputRule_CustomInvoke.Width - rightPadding;
                uceiInputRule_FindValue_Selector.Width = tbpInputRule_FindValue.Width - rightPadding;
                uceisInputRule_SetValue_Selector.Width = tbpInputRule_SetValue.Width - rightPadding;
                uceiInputRule_CustomDismissal_Locator.Width = tbpInputRule_CustomDismiss.Width - rightPadding;

                tbpReadRule.Width = tbpInputRule.Width;
                cmbReadRule_ElementType.Width = tbpReadRule.Width - 91 - rightPadding;
                uceiReadRule_Locator.Width = tbpReadRule.Width - rightPadding;

                tbpTabularRule.Width = tbpInputRule.Width;
                ucteTabularRule_Definition.Width = tbpTabularRule.Width - rightPadding;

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
                int tabPanelPadding = 2;
                tbcMain.Height = value - bottomPadding;
                tbpInputRule.Height = value - bottomPadding - tabPanelPadding;
                tbpReadRule.Height = value - bottomPadding - tabPanelPadding;
                tbpTabularRule.Height = value - bottomPadding - tabPanelPadding;

                tbcInputRule_Main.Top = cmbInputRule_ElementType.Top + cmbInputRule_ElementType.Height + (bottomPadding * 2);
                tbcInputRule_Main.Height = tbpInputRule.Height - cmbInputRule_ElementType.Height - (bottomPadding * 3);
                tbpInputRule_CustomInvoke.Height = (value - bottomPadding - tabPanelPadding) - tabPanelPadding;
                tbpInputRule_FindValue.Height = (value - bottomPadding - tabPanelPadding) - tabPanelPadding;
                tbpInputRule_SetValue.Height = (value - bottomPadding - tabPanelPadding) - tabPanelPadding;
                tbpInputRule_CustomDismiss.Height = (value - bottomPadding - tabPanelPadding) - tabPanelPadding;

                uceiInputRule_CustomInvoke_Selector.Height = 1000;
                uceiInputRule_FindValue_Selector.Height = 1000;
                uceisInputRule_SetValue_Selector.Height = 1000;
                uceiInputRule_CustomDismissal_Locator.Height = 1000;
                uceiReadRule_Locator.Top = cmbReadRule_ElementType.Top + cmbReadRule_ElementType.Height + (bottomPadding * 2);
                uceiReadRule_Locator.Height = tbpReadRule.Height - cmbReadRule_ElementType.Height - (bottomPadding * 3);
                ucteTabularRule_Definition.Height = (value - bottomPadding - tabPanelPadding) - bottomPadding;
            }
            get
            {
                return _height;
            }
        }


        public ucElementInteraction Control_InputRule_Invoke
        {
            get
            {
                return uceiInputRule_CustomInvoke_Selector;
            }
        }


        public ucElementInteraction Control_InputRule_Dismiss
        {
            get
            {
                return uceiInputRule_CustomDismissal_Locator;
            }
        }


        public ucElementInteraction Control_InputRule_FindValue
        {
            get
            {
                return uceiInputRule_FindValue_Selector;
            }
        }

        public ucElementInteractionSequence Control_InputRule_SetValue
        {
            get
            {
                return uceisInputRule_SetValue_Selector;
            }
        }

        public ucElementInteraction Control_ReadRule
        {
            get
            {
                return uceiReadRule_Locator;
            }
        }

        public ucTabularElementRule Control_TabularRule
        {
            get
            {
                return ucteTabularRule_Definition;
            }
        }

        public ucElementUsage()
        {
            InitializeComponent();
        }

        public void Initialise(UseElementRule p_elementRule = null)
        {
            InitialiseControls();
            _CurrentElementRule = p_elementRule;
            PopulateControls();
        }


        public UseElementRule GetDataItemFromUI()
        {
            UseElementRule r_data = new UseElementRule();
            r_data.InputRule = new ElementInputRule();
            r_data.InputRule.ElementGroupType = (InputGroupTypeEnum)Enum.Parse(typeof(InputGroupTypeEnum), cmbInputRule_ElementType.Text);
            StandardInputValueFindAndSetRule myFindAndSetRule = new StandardInputValueFindAndSetRule()
            {
                FindRule = new InputValueFindRule()
                {
                    HowToFindValue = uceiInputRule_FindValue_Selector.GetDataItemFromUI()
                },
                SetRule = new InputValueSetRule()
                {
                    HowToSetValue = uceisInputRule_SetValue_Selector.GetDataItemFromUI()
                }
            };
            var invokeSpec = uceiInputRule_CustomInvoke_Selector.GetDataItemFromUI();
            if (invokeSpec != null && invokeSpec.InputDetail != null)
            {
                r_data.InputRule.CustomValueFindAndSetRule = new CustomInputValueFindAndSetRule()
                {
                    HowToInvokeSelector = invokeSpec,
                    HowToDismissSelector = uceiInputRule_CustomDismissal_Locator.GetDataItemFromUI(),
                    FindAndSetRule = myFindAndSetRule
                };
            }
            else
            {
                r_data.InputRule.StandardValueFindAndSetRule = myFindAndSetRule;
            }
            var readRuleProcedure = uceiReadRule_Locator.GetDataItemFromUI();
            if (readRuleProcedure != null)
            {
                r_data.ReadRule = new ElementReadRule()
                {
                    ElementGroupType = (InputGroupTypeEnum)Enum.Parse(typeof(InputGroupTypeEnum), cmbInputRule_ElementType.Text),
                    HowToReadElement = readRuleProcedure
                };
            }
            r_data.TabularRule = ucteTabularRule_Definition.GetDataItemFromUI();

            return r_data;
        }


        private void PopulateControls()
        {
            if (_CurrentElementRule != null)
            {
                if (_CurrentElementRule.InputRule != null)
                {
                    cmbInputRule_ElementType.Text = Enum.GetName(typeof(InputGroupTypeEnum), _CurrentElementRule.InputRule.ElementGroupType);
                    if (_CurrentElementRule.InputRule.CustomValueFindAndSetRule != null)
                    {
                        uceiInputRule_CustomInvoke_Selector.Initialise(_CurrentElementRule.InputRule.CustomValueFindAndSetRule.HowToInvokeSelector, false, true);
                        uceiInputRule_CustomDismissal_Locator.Initialise(_CurrentElementRule.InputRule.CustomValueFindAndSetRule.HowToDismissSelector, false, true);
                        uceiInputRule_FindValue_Selector.Initialise(_CurrentElementRule.InputRule.CustomValueFindAndSetRule.FindAndSetRule?.FindRule?.HowToFindValue, false, true);
                        uceisInputRule_SetValue_Selector.Initialise(_CurrentElementRule.InputRule.CustomValueFindAndSetRule.FindAndSetRule?.SetRule?.HowToSetValue);
                    }
                    else
                    {
                        uceiInputRule_CustomInvoke_Selector.Initialise(null, false, true);
                        uceiInputRule_CustomDismissal_Locator.Initialise(null, false, true);
                        uceiInputRule_FindValue_Selector.Initialise(_CurrentElementRule.InputRule.StandardValueFindAndSetRule?.FindRule?.HowToFindValue, false, true);
                        uceisInputRule_SetValue_Selector.Initialise(_CurrentElementRule.InputRule.StandardValueFindAndSetRule?.SetRule?.HowToSetValue);
                    }

                }
                if (_CurrentElementRule.ReadRule != null)
                {
                    cmbReadRule_ElementType.Text = Enum.GetName(typeof(InputGroupTypeEnum), _CurrentElementRule.ReadRule.ElementGroupType);
                }
                uceiReadRule_Locator.Initialise(_CurrentElementRule.ReadRule?.HowToReadElement);
                ucteTabularRule_Definition.Initialise(_CurrentElementRule.TabularRule);
                
            }
        }


        private void InitialiseControls()
        {
            if (cmbInputRule_ElementType.Items.Count == 0)
            {
                foreach (string prop in Enum.GetNames(typeof(InputGroupTypeEnum)))
                {
                    cmbInputRule_ElementType.Items.Add(prop);
                    cmbReadRule_ElementType.Items.Add(prop);
                }
            }
            cmbInputRule_ElementType.Text = Enum.GetName(typeof(InputGroupTypeEnum), InputGroupTypeEnum.Unknown);
            cmbReadRule_ElementType.Text = Enum.GetName(typeof(InputGroupTypeEnum), InputGroupTypeEnum.Unknown);

            uceiInputRule_CustomInvoke_Selector.Initialise(null, false, true);
            uceiInputRule_CustomDismissal_Locator.Initialise(null, false, true);
            uceiInputRule_FindValue_Selector.Initialise();
            uceisInputRule_SetValue_Selector.Initialise();
            uceiReadRule_Locator.Initialise();
            ucteTabularRule_Definition.Initialise();

            uceiInputRule_CustomInvoke_Selector.Width = tbpInputRule_CustomInvoke.Width;
            uceiInputRule_CustomInvoke_Selector.Height = tbpInputRule_CustomInvoke.Height;
            uceiInputRule_CustomDismissal_Locator.Width = tbpInputRule_CustomDismiss.Width;
            uceiInputRule_CustomDismissal_Locator.Height = tbpInputRule_CustomDismiss.Height;
            uceiInputRule_FindValue_Selector.Width = tbpInputRule_FindValue.Width;
            uceiInputRule_FindValue_Selector.Height = tbpInputRule_SetValue.Height;
            uceisInputRule_SetValue_Selector.Width = tbpInputRule_SetValue.Width;
            uceisInputRule_SetValue_Selector.Height = tbpInputRule_FindValue.Height;
            uceiReadRule_Locator.Width = tbpReadRule.Width;
            uceiReadRule_Locator.Height = tbpReadRule.Height - 44;
            ucteTabularRule_Definition.Width = tbpTabularRule.Width;
            ucteTabularRule_Definition.Height = tbpTabularRule.Height;

            uceiInputRule_CustomInvoke_Selector.Control_ElementLocator.Locator_RediscoverSelected += Generic_RediscoverSelected;
            uceiInputRule_CustomDismissal_Locator.Control_ElementLocator.Locator_RediscoverSelected += Generic_RediscoverSelected;
            uceiInputRule_FindValue_Selector.Control_ElementLocator.Locator_RediscoverSelected += Generic_RediscoverSelected;
            uceisInputRule_SetValue_Selector.Control_ElementLocator.Locator_RediscoverSelected += Generic_RediscoverSelected;
            uceiReadRule_Locator.Control_ElementLocator.Locator_RediscoverSelected += Generic_RediscoverSelected;
            ucteTabularRule_Definition.RediscoverSelected += Generic_RediscoverSelected;

            uceiInputRule_CustomInvoke_Selector.Control_ElementLocator.Locator_HighlightElementSelected += Generic_HighlightElementSelected;
            uceiInputRule_CustomDismissal_Locator.Control_ElementLocator.Locator_HighlightElementSelected += Generic_HighlightElementSelected;
            uceiInputRule_FindValue_Selector.Control_ElementLocator.Locator_HighlightElementSelected += Generic_HighlightElementSelected;
            uceisInputRule_SetValue_Selector.Control_ElementLocator.Locator_HighlightElementSelected += Generic_HighlightElementSelected;
            uceiReadRule_Locator.Control_ElementLocator.Locator_HighlightElementSelected += Generic_HighlightElementSelected;
            ucteTabularRule_Definition.HighlightElementSelected += Generic_HighlightElementSelected;

        }

        private void Generic_HighlightElementSelected(object sender, CustomProcessRequestEventArgs e)
        {
            HighlightElementSelected?.Invoke(sender, e);
        }

        private void Generic_RediscoverSelected(object sender, CustomProcessRequestEventArgs e)
        {
            RediscoverSelected?.Invoke(sender, e);
        }

    }
}
