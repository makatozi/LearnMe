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
using LearnMe.InformMe;
using LearnMe.CustomClasses;

namespace LearnMe.User_Controls
{
    public partial class ucElementLocator : UserControl
    {
        public event ProcessRequestHandler Locator_HighlightElementSelected;
        public event CaptureHandler Locator_ContextMenuItemSelected;
        public event CaptureHandler Locator_ItemSelected;
        public event CaptureHandler Locator_DragDropOccurred;
        public event ProcessRequestHandler Locator_RediscoverSelected;
        public event CaptureHandler Locator_ItemMoveOccurred;

        private int _width = 50;
        private int _height = 50;
        ElementBranch _DiscoveryElement = null;
        private bool _isDirectionVisible = true;
        private bool _isTargetPropertyVisible = true;
        private bool _isActivitySelectionVisible = true;
        private LocateElement _CurrentLocateElement;

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
        [Description("Do we need the locator direction?")]
        [Browsable(true)]
        public bool IsDirectionVisible
        {
            set
            {
                _isDirectionVisible = value;
                ValidateDisplayOfConfigurableItems();

            }
            get
            {
                return _isDirectionVisible;
            }
        }

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
        [Description("Do we need the target property?")]
        [Browsable(true)]
        public bool IsTargetPropertyVisible
        {
            set
            {
                _isTargetPropertyVisible = value;
                ValidateDisplayOfConfigurableItems();

            }
            get
            {
                return _isTargetPropertyVisible;
            }
        }



        [DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
        [Description("Do we need the Activity Selection?")]
        [Browsable(true)]
        public bool IsActivitySelectionVisible
        {
            set
            {
                _isActivitySelectionVisible = value;
                ValidateDisplayOfConfigurableItems();
            }
            get
            {
                return _isActivitySelectionVisible;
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
                tbcMain.Width = value;
                tbcMain.Refresh();
                pnlLocator.Width = tbpViaLocator.Width - rightPadding;
                cctvLocator.Width = pnlLocator.Width;
                gbxLocatorDirection.Width = tbpViaLocator.Width - rightPadding;

                ValidateDisplayOfConfigurableItems();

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
                int bottomPadding = 5;
                int bottomMargin = 3;

                _height = value;
                this.Size = new Size(this.Width, value);

                tbcMain.Height = value - bottomMargin;
                pnlLocator.Height = (tbcMain.Height - 26)
                    - (_isDirectionVisible ? gbxLocatorDirection.Height + bottomPadding : 0)
                    - bottomMargin;
                cctvLocator.Height = pnlLocator.Height;
                ValidateDisplayOfConfigurableItems();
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
                cctvLocator.CheckBoxes = value;
            }
            get
            {
                return cctvLocator.CheckBoxes;
            }
        }



        public ElementBranch TreeData
        {
            get
            {
                return cctvLocator.TreeData;
            }
        }

        public void Initialise(LocateElement p_findRule = null, ElementBranch p_discoveryElement = null)
        {
            InitialiseControls();
            _CurrentLocateElement = p_findRule;
            _DiscoveryElement = p_discoveryElement;
            PopulateControls();
        }


        public LocateElement GetDataItemFromUI()
        {
            LocateElement r_data = new LocateElement();
            if (cmbSelectionBasedActivity.SelectedValue != null)
            {
                r_data.SelectionActivity = new ActivityItem()
                {
                    ActivityItemContextId = new ActivityItemContextIdentifier()
                    {
                        ActivityId = (int?)cmbSelectionBasedActivity.SelectedValue
                    }
                };
            }
            else
            {
                r_data.Locator = cctvLocator.TreeData;
                r_data.LocatorDirection = rdbLocatorDirection_Ancestor.Checked ? ElementPathDirectionEnum.Ancestor : ElementPathDirectionEnum.Descendant;
            }
            return r_data;
        }


        private void InitialiseControls()
        {

            InitialiseActivityListDropDown();

            rdbLocatorDirection_Decendant.Checked = true;
            cctvLocator.RedefineSelected -= CctvLocator_RedefineSelected;
            cctvLocator.RedefineSelected += CctvLocator_RedefineSelected;
            cctvLocator.HighlightElementSelected -= CctvLocator_HighlightElementSelected;
            cctvLocator.HighlightElementSelected += CctvLocator_HighlightElementSelected;
            cctvLocator.InitialiseElementTree();

        }

        private void CctvLocator_RedefineSelected(object sender, CustomProcessRequestEventArgs e)
        {
            Locator_RediscoverSelected?.Invoke(sender, e);
        }


        private void InitialiseActivityListDropDown()
        {
            cmbSelectionBasedActivity.DataSource = null;
            cmbSelectionBasedActivity.Items.Clear();
            var activityList = ActivityIM.GetActivityList(EnvironmentVariables.ProjectId.Value, ActivityItemTypeEnum.Activity_ResultBased);
            if (activityList != null)
            {
                List<CustomListItem> myList = new List<CustomListItem>();
                myList.Add(new CustomListItem()
                {
                    Text = string.Empty,
                    Value = null
                });
                foreach (var myActivity in activityList)
                {
                    myList.Add(new CustomListItem()
                    {
                        Text = myActivity.EffectiveActivity.ActivityName,
                        Value = myActivity.ActivityId
                    });
                }
                cmbSelectionBasedActivity.SelectedIndex = 0;
            }
        }


        private void PopulateControls()
        {
            if (_CurrentLocateElement != null)
            {
                if (_CurrentLocateElement.SelectionActivity != null)
                {
                    cmbSelectionBasedActivity.SelectedValue = _CurrentLocateElement.SelectionActivity.ActivityId;
                    cctvLocator.InitialiseElementTree();
                }
                else
                {
                    cctvLocator.InitialiseElementTree(_CurrentLocateElement.Locator);

                    if (_CurrentLocateElement == null || _CurrentLocateElement.LocatorDirection == ElementPathDirectionEnum.Descendant)
                    {
                        rdbLocatorDirection_Decendant.Checked = true;
                    }
                    else
                    {
                        rdbLocatorDirection_Ancestor.Checked = true;
                    }
                }
            }
        }


        private void ValidateDisplayOfConfigurableItems()
        {
            gbxLocatorDirection.Top = pnlLocator.Top + pnlLocator.Height + 2;
            if (_isDirectionVisible)
            {
                gbxLocatorDirection.Visible = true;
            }
            else
            {
                gbxLocatorDirection.Visible = false;
            }
           

            if (tbcMain.TabPages.Contains(tbpViaActivity))
            {
                tbcMain.TabPages.Remove(tbpViaActivity);
            }
            if (IsActivitySelectionVisible)
            {
                tbcMain.TabPages.Add(tbpViaActivity);
            }
        }

        public ucElementLocator()
        {
            InitializeComponent();
        }

        private void CctvLocator_BranchMoveOccurred(object sender, CustomTreeViewEventArgs e)
        {
            Locator_ItemMoveOccurred?.Invoke(sender, e);
        }


        private void CctvLocator_DragDropOccurred(object sender, CustomTreeViewEventArgs e)
        {
            Locator_DragDropOccurred?.Invoke(sender, e);
        }

        private void CctvLocator_TreeItemSelected(object sender, CustomTreeViewEventArgs e)
        {
            Locator_ItemSelected?.Invoke(sender, e);
        }

        private void CctvLocator_ContextMenuItemSelected(object sender, CustomTreeViewEventArgs e)
        {
            Locator_ContextMenuItemSelected?.Invoke(sender, e);
        }


        private void CctvLocator_HighlightElementSelected(object sender, CustomProcessRequestEventArgs e)
        {
            Locator_HighlightElementSelected?.Invoke(sender, e);
        }

        private void UcElementLocator_Load(object sender, EventArgs e)
        {
        }
    }
}
