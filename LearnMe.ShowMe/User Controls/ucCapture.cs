using LearnMe.DefineMe;
using LearnMe.DefineMe.Capture;
using LearnMe.ExecuteMe;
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
    public partial class ucCapture : UserControl
    {
        private int _width = 100;
        private int _height = 200;
        private bool _IsInitialised = false;
        private List<CaptureDetail> _CaptureDetailList;


        [DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
        [Description("Set the width of the custom control")]
        [Browsable(true)]
        public new int Width
        {
            set
            {
                _width = value;
                tbcCaptureMain.Width = _width - 5;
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
                _height = value;
                tbcCaptureMain.Height = _height - 5;

            }
            get
            {
                return _height;
            }
        }


        public int? _SelectedProjectId
        {
            get
            {
                return (int?)cmbProject.SelectedValue;
            }
        }

        public ucCapture()
        {
            InitializeComponent();
        }


        public void Initialise()
        {
            _IsInitialised = false;

            InitialiseControls();
            PopulateControls();

            _IsInitialised = true;

        }

        private void InitialiseControls()
        {
            InitialiseMessages();
            InitialiseLookupTab();
            InitialiseDetailTab();
        }

        private void InitialiseMessages()
        {
            lblMasterMessage.Text = string.Empty;
            lblDetailMessage.Text = string.Empty;
        }

        private void ShowMasterMessage(string message)
        {
            lblMasterMessage.Text = message;
        }

        private void ShowDetailMessage(string message)
        {
            lblDetailMessage.Text = message;
        }


        private void InitialiseLookupTab()
        {
            PopulateProjectDropDown();
            txtSearch.Text = string.Empty;
            InitialiseSearchResultsGrid();

        }

        private void PopulateProjectDropDown()
        {
            cmbProject.DataSource = null;
            var proejctList = AdminIM.GetProjectList();
            cmbProject.DataSource = proejctList;
            cmbProject.DisplayMember = "ProjectTitle";
            cmbProject.ValueMember = "ProjectId";

            cmbProject.SelectedValue = EnvironmentVariables.ProjectId;
        }

        private void InitialiseSearchResultsGrid()
        {
            dgvLookupResults.Width = tbpMaster.Width - 15;
            dgvLookupResults.Height = tbpMaster.Height - 5 - pnlMasterMessages.Height - 5;
            pnlMasterMessages.Top = dgvLookupResults.Top + dgvLookupResults.Height + 5;
            pnlMasterMessages.Width = tbpMaster.Width - 15;

            dgvLookupResults.Columns.Clear();
            dgvLookupResults.Rows.Clear();
            dgvLookupResults.Columns.Add("CaptureDate", "Capture Date");
            DataGridViewLinkColumn col = new DataGridViewLinkColumn();
            col.DataPropertyName = "CaptureTitle";
            col.Name = "CaptureTitle";
            dgvLookupResults.Columns.Add(col);
            dgvLookupResults.Columns.Add("CaptureID", "Capture ID");
            dgvLookupResults.Columns[0].Width = (int)(dgvLookupResults.Width * 0.2);
            dgvLookupResults.Columns[1].Width = (int)(dgvLookupResults.Width * 0.6);
            dgvLookupResults.Columns[2].Width = (int)(dgvLookupResults.Width * 0.2);
        }

        private void InitialiseDetailTab()
        {
            lblCapturetTitle.Text = "N/A";
            lblCaptureID.Text = "N/A";
            lblCaptureDate.Text = "N/A";

            InitialiseCaptureDetailGrid();
        }

        private void InitialiseCaptureDetailGrid()
        {
            dgvCaptureDetail.Width = tbpDetail.Width - 15;
            dgvCaptureDetail.Height = tbpDetail.Height - pnlDetailMessages.Height - cmdPlayback.Height - 15;
            cmdProcess.Left = (dgvLookupResults.Left + dgvLookupResults.Width) - cmdProcess.Width;
            cmdProcess.Top = dgvCaptureDetail.Top + dgvCaptureDetail.Height + 3;
            cmdPlayback.Left = cmdProcess.Left - 5 - cmdPlayback.Width;
            cmdPlayback.Top = dgvCaptureDetail.Top + dgvCaptureDetail.Height + 3;
            pnlDetailMessages.Top = cmdProcess.Top + cmdProcess.Height + 5;
            pnlDetailMessages.Width = tbpDetail.Width - 15;

            dgvCaptureDetail.Columns.Clear();
            dgvCaptureDetail.Rows.Clear();
            dgvCaptureDetail.Columns.Add("EventDate", "Timestamp");
            dgvCaptureDetail.Columns.Add("EventType", "Event Type");
            dgvCaptureDetail.Columns.Add("EventDetail", "Event Detail");
            dgvCaptureDetail.Columns[0].Width = (int)(dgvLookupResults.Width * 0.2);
            dgvCaptureDetail.Columns[1].Width = (int)(dgvLookupResults.Width * 0.2);
            dgvCaptureDetail.Columns[2].Width = (int)(dgvLookupResults.Width * 0.6);
        }


        private void PopulateControls()
        {
            PopulateSearchResultsGrid();
        }

        private void PopulateSearchResultsGrid()
        {
            try
            {
                dgvLookupResults.Rows.Clear();
                var searchResults = CaptureIM.GetCaptureMasterList(txtSearch.Text);
                if (searchResults != null && searchResults.Count > 0)
                {
                    foreach (var mySearchResult in searchResults)
                    {
                        int rowIndex = dgvLookupResults.Rows.Add();
                        dgvLookupResults.Rows[rowIndex].Cells["CaptureDate"].Value = mySearchResult.Timestamp.Value.ToString("dd/MM/yyyy HH:mm:ss");
                        dgvLookupResults.Rows[rowIndex].Cells["CaptureTitle"].Value = mySearchResult.captureCommonData.captureTitle;
                        dgvLookupResults.Rows[rowIndex].Cells["CaptureID"].Value = mySearchResult.captureCommonData.captureId;
                    }
                }
            }
            catch (Exception ex)
            {
                ShowDetailMessage($"Error: {ex.Message}");
            }
        }


        private void PopulateCaptureDetail(string p_captureId, string p_captureTitle, DateTime? p_captureTimestamp)
        {
            try
            {
                lblCaptureDate.Text = p_captureTimestamp.Value.ToString("dd/MM/yyyy HH:mm:ss");
                lblCaptureID.Text = p_captureId;
                lblCapturetTitle.Text = p_captureTitle;

                _CaptureDetailList = CaptureIM.GetCaptureDetail(p_captureId);
                PopulateCaptureDetailGrid();
            }
            catch (Exception ex)
            {
                ShowDetailMessage($"Error: {ex.Message}");
            }
        }

        private void PopulateCaptureDetailGrid()
        {
            try
            {
                dgvCaptureDetail.Rows.Clear();
                if (_CaptureDetailList != null && _CaptureDetailList.Count > 0)
                {
                    foreach (var myCaptureDetail in _CaptureDetailList)
                    {
                        int rowIndex = dgvCaptureDetail.Rows.Add();
                        dgvCaptureDetail.Rows[rowIndex].Cells["EventDate"].Value = myCaptureDetail.Timestamp.Value.ToString("dd/MM/yyyy HH:mm:ss");
                        dgvCaptureDetail.Rows[rowIndex].Cells["EventType"].Value = myCaptureDetail.EventType;
                        dgvCaptureDetail.Rows[rowIndex].Cells["EventDetail"].Value = myCaptureDetail.Detail;
                    }
                }
            }
            catch (Exception ex)
            {
                ShowDetailMessage($"Error: {ex.Message}");
            }
        }

        private void cmdProject_Refresh_Click(object sender, EventArgs e)
        {
            PopulateProjectDropDown();
        }

        private void cmdSearch_Click(object sender, EventArgs e)
        {
            PopulateSearchResultsGrid();
        }

        private void dgvLookupResults_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
                if (e.RowIndex >= 0 && e.ColumnIndex == dgvLookupResults.Columns["CaptureTitle"].Index)
                {
                    string captureId = dgvLookupResults.Rows[e.RowIndex].Cells["CaptureID"].Value.ToString();
                    string captureTitle = dgvLookupResults.Rows[e.RowIndex].Cells["CaptureTitle"].Value.ToString();
                    DateTime? captureTimestamp = ConversionHelper.ObjToDate(dgvLookupResults.Rows[e.RowIndex].Cells["CaptureDate"].Value);
                    PopulateCaptureDetail(captureId, captureTitle, captureTimestamp);
                    tbcCaptureMain.SelectedTab = tbpDetail;
                }
            }
            catch (Exception ex)
            {
                ShowDetailMessage($"Error: {ex.Message}");
            }
        }

        private void cmdProcess_Click(object sender, EventArgs e)
            {
                try
                {
                    ShowDetailMessage(string.Empty);
                    Activity myDerivedActivity = GetActivityFromCapture();
                    if (myDerivedActivity != null)
                    {
                        if (myDerivedActivity.EffectiveRule != null)
                        {
                            myDerivedActivity.EffectiveRule.RuleId =
                                ActivityRuleIM.SaveRule(_SelectedProjectId, myDerivedActivity.EffectiveRule);
                            if (myDerivedActivity.EffectiveRule.HowToImplement?.ElementRuleList != null)
                            {
                                foreach (var elementRule in myDerivedActivity.EffectiveRule.HowToImplement.ElementRuleList.Values)
                                {
                                    var elementRuleId = ElementRuleIM.SaveRule(_SelectedProjectId, elementRule);
                                    elementRule.RuleId = elementRuleId;
                                    ActivityRuleIM.AttachElementRule(myDerivedActivity.EffectiveRule.RuleId, elementRuleId);
                                }
                            }

                        }
                        ActivityIM.SaveActivity(_SelectedProjectId, new ActivityItemContextIdentifier(), myDerivedActivity);
                    }

                }
                catch (Exception ex)
                {
                    ShowDetailMessage(ex.Message);
                }
            }
            // @ ~10am 10/04/2021
            // for each event
            //- if event is click
            //-- if target element belongs to #ActiveElementRule
            //--- add event to #ActiveElementRule.HowToUseElementList
            //-- else
            //--- start new #ActiveElementRule
            //--- determine and set #ActiveElementRule.HowToFindElement
            //--- determine and set #ActiveElementRule.HowToIdentifyElementList
            //-- end if
            //- else if event is keypress
            //-- add event to #ActiveElementRule.HowToUseElementList
            //- end if

            // next
            private Activity GetActivityFromCapture()
            {
                Activity r_activity = null;

                List<CaptureDetail> captureList = CaptureIM.GetCaptureDetail(lblCaptureID.Text);

                while (captureList != null && captureList.Count > 0)
                {

                    ElementRule activeElementRule = null;
                    foreach (CaptureDetail thisCapturedEvent in captureList)
                    {
                        if (thisCapturedEvent.EventType == CaptureEventTypeEnum.MouseClick)
                        {
                            if (EventIsForNewElement(thisCapturedEvent, activeElementRule))
                            {
                                activeElementRule = InitialiseElementRuleDefinition(thisCapturedEvent);
                            }
                            else
                            {
                                AddEventToElementRuleImplementation(thisCapturedEvent, activeElementRule);
                            }
                        }
                        else if (thisCapturedEvent.EventType == CaptureEventTypeEnum.Keypress)
                        {
                            AddEventToElementRuleImplementation(thisCapturedEvent, activeElementRule);

                        }
                    }
                }


                return r_activity;
            }

            private bool EventIsForNewElement(CaptureDetail p_capturedEvent, ElementRule p_elementRule)
            {
                bool r_result = true;

                if (p_capturedEvent != null && p_elementRule != null)
                {
                    if (!EventTargetIsInputField(p_capturedEvent.Detail))
                    {
                        r_result = false;
                    }
                }

                return r_result;
            }


            private bool EventTargetIsInputField(string p_pathToTarget)
            {
                bool r_isInputField = false;

                if (!string.IsNullOrEmpty(p_pathToTarget))
                {
                    var pathElementParts = p_pathToTarget.Split(new string[] { "//" }, StringSplitOptions.RemoveEmptyEntries);
                    r_isInputField = pathElementParts[pathElementParts.Length - 1].StartsWith("input");
                }
                return r_isInputField;
            }


            private ElementRule InitialiseElementRuleDefinition(CaptureDetail p_capturedEvent)
            {
                ElementRule r_elementRule = null;

                if (p_capturedEvent?.Detail != null)
                {
                    r_elementRule = new ElementRule()
                    {
                        HowToFindElement = new FindElementRule()
                        {
                            FindingProcedure = new InteractWithElement()
                            {
                                LocateElementDetail = new LocateElement()
                                {
                                    Locator = AutomationManager._ProcessManager.GetElementLocator(p_capturedEvent?.Detail)
                                }
                            }
                        },
                        HowToIdentifyElementList = new List<IdentifyElementDetail>()
                    {
                        new IdentifyElementDetail()
                        {
                            HowToIdentifyElement = AutomationManager._ProcessManager.GetElementIdentifier(p_capturedEvent?.Detail)
                        }
                    }
                    };
                }
                return r_elementRule;
            }


            private void AddEventToElementRuleImplementation(CaptureDetail p_capturedEvent, ElementRule p_elementRule)
            {
                if (p_capturedEvent?.Detail != null && p_elementRule != null)
                {
                    if (p_elementRule.HowToUseElementList == null)
                    {
                        p_elementRule.HowToUseElementList = new List<ElementUsageDetail>();
                    }

                }
            }
        }
    }
