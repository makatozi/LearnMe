
using System;
using System.Collections.Generic;
using System.Windows.Forms;
using LearnMe.DefineMe;
using LearnMe.ExecuteMe;
using LearnMe.Dialogs;
using LearnMe.InformMe;
using LearnMe.HepMe;
using System.Threading;
using System.Drawing;
using System.Linq;
using LearnMe.Custom_Controls;
using LearnMe.ShowMe.Properties;
using LearnMe.DefineMe.Execution_Trace;
using LearnMe.Dialogs.AlgorithmBuilder;
using LearnMe.DefineMe.Data;
using LearnMe.DefineMe.Admin;

namespace LearnMe
{
    public partial class frmForm : Form
    {
        private bool _LiveExecutionInitialized = false;
        private bool _ActivityManagementInitialized = false;

        private ActivityPlan _CurrentPlan = null;
        private ActivityItem _CurrentActivity = null;
        private OperationConfig _OperationConfig = null;
        public frmForm()
        {
            InitializeComponent();
            ulong fib = FibonacciOf(30);
            if (!_LiveExecutionInitialized)
            {
                if (EnvironmentVariables.ProjectId == null)
                {
                    EnvironmentVariables.ProjectId = 1;
                }
                ucAdmin1.Initialise();
                InitializeConfig();
                InitializeControls();
                PopulateControls();

                _LiveExecutionInitialized = true;
            }

        }

        private ulong FibonacciOf(int numberOf, int totalSoFar = 0, ulong fibNumberCurrent = 0, ulong fibNumberPrevious = 0)
        {
            if(numberOf <= 1)
            {
                return 0;
            }
            if(totalSoFar == numberOf)
            {
                return fibNumberCurrent;
            }
            if(totalSoFar == 0)
            {
                return FibonacciOf(numberOf, 1, 0, 0);
            }
            if (totalSoFar == 1)
            {
                return FibonacciOf(numberOf, 2, 1, 0);
            }
            ulong fibNumberNext = fibNumberCurrent + fibNumberPrevious;
            fibNumberPrevious = fibNumberCurrent;
            return FibonacciOf(numberOf, totalSoFar + 1, fibNumberNext, fibNumberPrevious);
        }


        private void InitializeConfig()
        {
            _OperationConfig = ConfigIM.GetSystemConfigurationSettings();
            _OperationConfig.IsStrategicPauseEnabled = chkDebug_StrategicPause.Checked;
            _OperationConfig.OperationLatencyInSeconds = ConversionHelper.ObjToIntegerNullable(lblDebug_Latency.Text);
        }


        private void InitializeControls()
        {
            InitialiseProjectDropDown();
            InitialiseMessageControls();
            InitializeDebugControls();
            InitializeActivityPlanTab();
            InitializeActivityManagementTab();
            InitializeCaptureTab();

        }

        private void InitializeCaptureTab()
        {
            ucCapture1.Width = tbpCapture.Width - 5;
            ucCapture1.Height = tbpCapture.Height - 5;

            ucCapture1.Initialise();
        }


        private void InitializeDebugControls()
        {
            ValidateControlsForExecutionStatus(ExecutionStatus.Stopped);
            chkDebug_StrategicPause.Checked = true;
        }

        private void InitialiseMessageControls()
        {
            lblErrorMessage.Visible = false;
            lblNormalMessage.Visible = false;
        }

        private void InitializeActivityManagementTab()
        {
            if (!_ActivityManagementInitialized)
            {
                _ActivityManagementInitialized = true;

            }
        }


        private void InitializeActivityPlanTab()
        {
            InitialiseAutomationTabs();
            InitialiseActivityListTreeView();
            InitialiseActivityConfig();
            InitialiseExecutionTraceDisplay();

        }

        private void InitialiseActivityConfig()
        {
            ucacActivity.Initialise();
            ucacActivity.HighlightElementSelected -= Generic_HighlightElementSelected;
            ucacActivity.TestAlgorithmRequested -= Generic_TestAlgorithmRequested;
            ucacActivity.TestActivityRuleRequested -= Generic_TestActivityRuleRequested;
            ucacActivity.TestActivityRuleIdentifierRequested -= Generic_TestActivityRuleIdentifierRequested;
            ucacActivity.TestTabularRuleIdentifierRequested -= Generic_TestTabularRuleIdentifierRequested;
            ucacActivity.TestTabularRuleTableInputRequested -= Generic_TestTabularRuleTableInputRequested;

            ucacActivity.TestElementRuleRequested -= Generic_TestElementRuleRequested;
            ucacActivity.ShowErrorRequested -= Generic_ShowErrorRequested;
            ucacActivity.ActivityUpdated -= Generic_HandleActivityUpdate;
            ucacActivity.RediscoverSelected -= Generic_RediscoverRequested;
            ucacActivity.BreakpointUpdated -= Generic_BreakpointUpdated;
            ucacActivity.ActionDisabled -= Generic_ActionDisabled;

            ucacActivity.HighlightElementSelected += Generic_HighlightElementSelected;
            ucacActivity.TestAlgorithmRequested += Generic_TestAlgorithmRequested;
            ucacActivity.TestActivityRuleRequested += Generic_TestActivityRuleRequested;
            ucacActivity.TestTabularRuleIdentifierRequested += Generic_TestTabularRuleIdentifierRequested;
            ucacActivity.TestActivityRuleIdentifierRequested += Generic_TestActivityRuleIdentifierRequested;
            ucacActivity.TestTabularRuleTableInputRequested += Generic_TestTabularRuleTableInputRequested;
            ucacActivity.TestElementRuleRequested += Generic_TestElementRuleRequested;
            ucacActivity.ShowErrorRequested += Generic_ShowErrorRequested;
            ucacActivity.ActivityUpdated += Generic_HandleActivityUpdate;
            ucacActivity.RediscoverSelected += Generic_RediscoverRequested;
            ucacActivity.BreakpointUpdated += Generic_BreakpointUpdated;
            ucacActivity.ActionDisabled += Generic_ActionDisabled;

        }


        private void Generic_BreakpointUpdated(object sender, CustomEventArgs e)
        {
            if (e.CustomBooleanAttribute)
            {
                AddBreakpoint(e.ActivityItemId, e.Key);
            }
            else
            {
                RemoveBreakpoint(e.ActivityItemId, e.Key);
            }
        }

        private void Generic_ActionDisabled(object sender, CustomEventArgs e)
        {
            if (_OperationConfig?.ProcessingLogHistory?.ProcessedActionSequenceNumbers != null)
            {
                _OperationConfig.ProcessingLogHistory.ProcessedActionSequenceNumbers.Remove(e.Key.Value);
            }
        }



        private void Generic_HandleActivityUpdate(object sender, CustomEventArgs e)
        {
            _CurrentPlan = ActivityPlanIM.GetActivityPlan(ConversionHelper.ObjToInteger(cmbActivityPlan.SelectedValue));

            PopulateActivityListControls();
        }


        private void InitialiseExecutionTraceDisplay()
        {
            tbpExecution_Activity.Controls.Clear();
            tbpExecution_Mission.Controls.Clear();
        }

        private void InitialiseAutomationTabs()
        {

            ucecExecutionConfig.Initialise(_CurrentPlan?.ExecutionConfig);

        }


        private void InitialiseActivityListTreeView()
        {
            cctvActivityList.Width = pnlActivityList.Width - 10;
            cctvActivityList.Height = pnlActivityList.Height - 10;
            cctvActivityList.CheckBoxes = true;
            cctvActivityList.ContextMenuItemSelected -= CctvActivityList_CustomMenuItemSelected;
            cctvActivityList.TreeItemSelected -= CctvActivityList_TreeItemSelected;
            cctvActivityList.DragDropOccurred -= CctvActivityList_DragDropOccurred;
            cctvActivityList.BranchMoveOccurred -= CctvActivityList_BranchMoveOccurred;

            cctvActivityList.ContextMenuItemSelected += CctvActivityList_CustomMenuItemSelected;
            cctvActivityList.TreeItemSelected += CctvActivityList_TreeItemSelected;
            cctvActivityList.DragDropOccurred += CctvActivityList_DragDropOccurred;
            cctvActivityList.BranchMoveOccurred += CctvActivityList_BranchMoveOccurred;

            cctvActivityList.ActiveContextMenu = ContextMenuTypeEnum.Activity;
            ucMission_ExecutionStepListView.Width = tbpExecution_Mission.Width - 12;
            ucMission_ExecutionStepListView.Height = tbpExecution_Mission.Height - 12;
            cctvActivityList.InitialiseActivityTree(null);
        }

        private void CctvActivityList_BranchMoveOccurred(object sender, CustomTreeViewEventArgs e)
        {
            //if (e.SourceNodeArg != null)
            //{
            //    if (e.SourceNodeArg.ActivityData.OriginalActivityItemContextId == null)
            //    {
            //        e.SourceNodeArg.ActivityData.OriginalActivityItemContextId = new ActivityItemContextIdentifier()
            //        {
            //            ActivityId = e.SourceNodeArg.ActivityData.ActivityItemContextId.ActivityId,
            //            ActivityPlanId = e.SourceNodeArg.ActivityData.ActivityItemContextId.ActivityPlanId,
            //            ActivityPlanSequenceNumber = e.SourceNodeArg.ActivityData.ActivityItemContextId.ActivityPlanSequenceNumber,
            //            NestingSequenceNumber = e.SourceNodeArg.ActivityData.ActivityItemContextId.NestingSequenceNumber,
            //            ParentActivityId = e.SourceNodeArg.ActivityData.ActivityItemContextId.ParentActivityId
            //        };
            //    }
            //    switch (e.MoveDirection)
            //    {
            //        case MoveDirectionEnum.Up:
            //            {
            //                TreeNodeInfo prevNodeInfo = (TreeNodeInfo)e.SourceNodeArg.MyNode.PrevNode?.Tag;
            //                if (prevNodeInfo != null && prevNodeInfo.NodeType == TreeNodeTypeEnum.Activity)
            //                {
            //                    if (prevNodeInfo.ActivityData.OriginalActivityItemContextId == null)
            //                    {
            //                        prevNodeInfo.ActivityData.OriginalActivityItemContextId = new ActivityItemContextIdentifier()
            //                        {
            //                            ActivityId = prevNodeInfo.ActivityData.ActivityItemContextId.ActivityId,
            //                            ActivityPlanId = prevNodeInfo.ActivityData.ActivityItemContextId.ActivityPlanId,
            //                            ActivityPlanSequenceNumber = prevNodeInfo.ActivityData.ActivityItemContextId.ActivityPlanSequenceNumber,
            //                            NestingSequenceNumber = prevNodeInfo.ActivityData.ActivityItemContextId.NestingSequenceNumber,
            //                            ParentActivityId = prevNodeInfo.ActivityData.ActivityItemContextId.ParentActivityId
            //                        };
            //                    }
            //                    if ((e.SourceNodeArg.MyNode.Parent == null && prevNodeInfo.ActivityData.ActivityItemContextId.ActivityPlanSequenceNumber == null)
            //                        || (e.SourceNodeArg.MyNode.Parent != null && prevNodeInfo.ActivityData.ActivityItemContextId.NestingSequenceNumber == null))
            //                    {
            //                        var currentNode = e.SourceNodeArg.MyNode.PrevNode.PrevNode;
            //                        TreeNode lastGoodNode = null;
            //                        while (currentNode != null)
            //                        {
            //                            if (currentNode.Parent == null)
            //                            {
            //                                if (((TreeNodeInfo)currentNode.Tag).ActivityData?.ActivityItemContextId?.ActivityPlanSequenceNumber != null)
            //                                {
            //                                    break;
            //                                }
            //                            }
            //                            else
            //                            {
            //                                if (((TreeNodeInfo)currentNode.Tag).ActivityData?.ActivityItemContextId?.NestingSequenceNumber != null)
            //                                {
            //                                    break;
            //                                }
            //                            }
            //                            lastGoodNode = currentNode;
            //                            currentNode = currentNode.PrevNode;
            //                        }
            //                        int sequenceNumber = currentNode == null ? 1 : e.SourceNodeArg.MyNode.Parent == null
            //                            ? ((TreeNodeInfo)currentNode.Tag).ActivityData.ActivityItemContextId.ActivityPlanSequenceNumber.Value
            //                            : ((TreeNodeInfo)currentNode.Tag).ActivityData.ActivityItemContextId.NestingSequenceNumber.Value;
            //                        currentNode = currentNode ?? lastGoodNode;
            //                        while (currentNode != e.SourceNodeArg.MyNode.PrevNode)
            //                        {
            //                            TreeNodeInfo currentNodeInfo = (TreeNodeInfo)currentNode.Tag;

            //                            if (currentNodeInfo.ActivityData.OriginalActivityItemContextId == null)
            //                            {
            //                                currentNodeInfo.ActivityData.OriginalActivityItemContextId = new ActivityItemContextIdentifier()
            //                                {
            //                                    ActivityId = currentNodeInfo.ActivityData.ActivityItemContextId.ActivityId,
            //                                    ActivityPlanId = currentNodeInfo.ActivityData.ActivityItemContextId.ActivityPlanId,
            //                                    ActivityPlanSequenceNumber = currentNodeInfo.ActivityData.ActivityItemContextId.ActivityPlanSequenceNumber,
            //                                    NestingSequenceNumber = currentNodeInfo.ActivityData.ActivityItemContextId.NestingSequenceNumber,
            //                                    ParentActivityId = currentNodeInfo.ActivityData.ActivityItemContextId.ParentActivityId
            //                                };
            //                            }
            //                            if (currentNode.Parent == null)
            //                            {
            //                                currentNodeInfo.ActivityData.ActivityItemContextId.ActivityPlanSequenceNumber = sequenceNumber++;
            //                            }
            //                            else
            //                            {
            //                                currentNodeInfo.ActivityData.ActivityItemContextId.NestingSequenceNumber = sequenceNumber++;
            //                            }
            //                            currentNode = currentNode.NextNode;
            //                        }
            //                        if (currentNode.Parent == null)
            //                        {
            //                            ((TreeNodeInfo)currentNode.Tag).ActivityData.ActivityItemContextId.ActivityPlanSequenceNumber = sequenceNumber++;
            //                            e.SourceNodeArg.ActivityData.ActivityItemContextId.ActivityPlanSequenceNumber = sequenceNumber;
            //                        }
            //                        else
            //                        {
            //                            ((TreeNodeInfo)currentNode.Tag).ActivityData.ActivityItemContextId.NestingSequenceNumber = sequenceNumber++;
            //                            e.SourceNodeArg.ActivityData.ActivityItemContextId.NestingSequenceNumber = sequenceNumber;
            //                        }
            //                    }
            //                    else
            //                    {
            //                        if (e.SourceNodeArg.MyNode.Parent == null)
            //                        {
            //                            ++prevNodeInfo.ActivityData.ActivityItemContextId.ActivityPlanSequenceNumber;
            //                            --e.SourceNodeArg.ActivityData.ActivityItemContextId.ActivityPlanSequenceNumber;
            //                        }
            //                        else
            //                        {
            //                            ++prevNodeInfo.ActivityData.ActivityItemContextId.NestingSequenceNumber;
            //                            --e.SourceNodeArg.ActivityData.ActivityItemContextId.NestingSequenceNumber;
            //                        }
            //                    }
            //                }
            //            }
            //            break;
            //        case MoveDirectionEnum.Down:
            //            {
            //                TreeNodeInfo nextNodeInfo = (TreeNodeInfo)e.SourceNodeArg.MyNode.NextNode?.Tag;
            //                if (nextNodeInfo != null && nextNodeInfo.NodeType == TreeNodeTypeEnum.Activity)
            //                {
            //                    if (nextNodeInfo.ActivityData.OriginalActivityItemContextId == null)
            //                    {
            //                        nextNodeInfo.ActivityData.OriginalActivityItemContextId = new ActivityItemContextIdentifier()
            //                        {
            //                            ActivityId = nextNodeInfo.ActivityData.ActivityItemContextId.ActivityId,
            //                            ActivityPlanId = nextNodeInfo.ActivityData.ActivityItemContextId.ActivityPlanId,
            //                            ActivityPlanSequenceNumber = nextNodeInfo.ActivityData.ActivityItemContextId.ActivityPlanSequenceNumber,
            //                            NestingSequenceNumber = nextNodeInfo.ActivityData.ActivityItemContextId.NestingSequenceNumber,
            //                            ParentActivityId = nextNodeInfo.ActivityData.ActivityItemContextId.ParentActivityId
            //                        };
            //                    }
            //                    if ((e.SourceNodeArg.MyNode.Parent == null && nextNodeInfo.ActivityData.ActivityItemContextId.ActivityPlanSequenceNumber == null)
            //                       || (e.SourceNodeArg.MyNode.Parent != null && nextNodeInfo.ActivityData.ActivityItemContextId.NestingSequenceNumber == null))
            //                    {
            //                        var currentNode = e.SourceNodeArg.MyNode.NextNode.NextNode;
            //                        TreeNode lastGoodNode = null;
            //                        while (currentNode != null)
            //                        {
            //                            if (currentNode.Parent == null)
            //                            {
            //                                if (((TreeNodeInfo)currentNode.Tag).ActivityData?.ActivityItemContextId?.ActivityPlanSequenceNumber != null)
            //                                {
            //                                    break;
            //                                }
            //                            }
            //                            else
            //                            {
            //                                if (((TreeNodeInfo)currentNode.Tag).ActivityData?.ActivityItemContextId?.NestingSequenceNumber != null)
            //                                {
            //                                    break;
            //                                }
            //                            }
            //                            lastGoodNode = currentNode;
            //                            currentNode = currentNode.NextNode;

            //                        }
            //                        int sequenceNumber = currentNode == null ? 100 : e.SourceNodeArg.MyNode.Parent == null
            //                            ? ((TreeNodeInfo)currentNode.Tag).ActivityData.ActivityItemContextId.ActivityPlanSequenceNumber.Value
            //                            : ((TreeNodeInfo)currentNode.Tag).ActivityData.ActivityItemContextId.NestingSequenceNumber.Value;
            //                        currentNode = currentNode ?? lastGoodNode;
            //                        while (currentNode != e.SourceNodeArg.MyNode.NextNode)
            //                        {
            //                            TreeNodeInfo currentNodeInfo = (TreeNodeInfo)currentNode.Tag;

            //                            if (currentNodeInfo.ActivityData.OriginalActivityItemContextId == null)
            //                            {
            //                                currentNodeInfo.ActivityData.OriginalActivityItemContextId = new ActivityItemContextIdentifier()
            //                                {
            //                                    ActivityId = currentNodeInfo.ActivityData.ActivityItemContextId.ActivityId,
            //                                    ActivityPlanId = currentNodeInfo.ActivityData.ActivityItemContextId.ActivityPlanId,
            //                                    ActivityPlanSequenceNumber = currentNodeInfo.ActivityData.ActivityItemContextId.ActivityPlanSequenceNumber,
            //                                    NestingSequenceNumber = currentNodeInfo.ActivityData.ActivityItemContextId.NestingSequenceNumber,
            //                                    ParentActivityId = currentNodeInfo.ActivityData.ActivityItemContextId.ParentActivityId
            //                                };
            //                            }
            //                            if (currentNode.Parent == null)
            //                            {
            //                                currentNodeInfo.ActivityData.ActivityItemContextId.ActivityPlanSequenceNumber = sequenceNumber--;
            //                            }
            //                            else
            //                            {
            //                                currentNodeInfo.ActivityData.ActivityItemContextId.NestingSequenceNumber = sequenceNumber--;
            //                            }
            //                            currentNode = currentNode.NextNode;

            //                        }
            //                        if (e.SourceNodeArg.MyNode.Parent == null)
            //                        {
            //                            ((TreeNodeInfo)currentNode.Tag).ActivityData.ActivityItemContextId.ActivityPlanSequenceNumber = sequenceNumber--;
            //                            e.SourceNodeArg.ActivityData.ActivityItemContextId.ActivityPlanSequenceNumber = sequenceNumber;
            //                        }
            //                        else
            //                        {
            //                            ((TreeNodeInfo)currentNode.Tag).ActivityData.ActivityItemContextId.NestingSequenceNumber = sequenceNumber--;
            //                            e.SourceNodeArg.ActivityData.ActivityItemContextId.NestingSequenceNumber = sequenceNumber;
            //                        }
            //                    }
            //                    else
            //                    {
            //                        if (e.SourceNodeArg.MyNode.Parent == null)
            //                        {
            //                            --nextNodeInfo.ActivityData.ActivityItemContextId.ActivityPlanSequenceNumber;
            //                            ++e.SourceNodeArg.ActivityData.ActivityItemContextId.ActivityPlanSequenceNumber;
            //                        }
            //                        else
            //                        {
            //                            --nextNodeInfo.ActivityData.ActivityItemContextId.NestingSequenceNumber;
            //                            ++e.SourceNodeArg.ActivityData.ActivityItemContextId.NestingSequenceNumber;
            //                        }
            //                    }
            //                }
            //            }
            //            break;
            //    }
            //}
            //PopulateActivityListControls();
        }


        private void ShowCurrentExecutingActivityItem(ActivityItem p_ActivityItem)
        {
            cctvActivityList.ShowActiveActivity(p_ActivityItem.ActivityItemContextId);
            if (_CurrentActivity == null || _CurrentActivity.ActivityItemContextId != p_ActivityItem.ActivityItemContextId)
            {
                _CurrentActivity = p_ActivityItem;
                ucacActivity.Initialise(p_ActivityItem);
            }

        }


        private void CctvActivityList_DragDropOccurred(object sender, CustomTreeViewEventArgs e)
        {
            if (e.SourceNodeArg != null && e.TargetNodeArg != null)
            {
                if (e.SourceNodeArg?.ActivityData?.OriginalActivityItemContextId == null)
                {
                    e.SourceNodeArg.ActivityData.OriginalActivityItemContextId = new ActivityItemContextIdentifier()
                    {
                        ActivityId = e.SourceNodeArg.ActivityData.ActivityItemContextId.ActivityId,
                        ActivityPlanId = e.SourceNodeArg.ActivityData.ActivityItemContextId.ActivityPlanId,
                        ActivityPlanSequenceNumber = e.SourceNodeArg.ActivityData.ActivityItemContextId.ActivityPlanSequenceNumber,
                        NestingSequenceNumber = e.SourceNodeArg.ActivityData.ActivityItemContextId.NestingSequenceNumber,
                        ParentActivityId = e.SourceNodeArg.ActivityData.ActivityItemContextId.ParentActivityId
                    };
                }
                e.SourceNodeArg.ActivityData.ActivityItemContextId.ParentActivityId = e.TargetNodeArg.ActivityData.ActivityId;
                long nestingSequenceNumber = 100;
                if (((TreeNodeInfo)e.TargetNodeArg.MyNode?.LastNode?.Tag)?.ActivityData?.ActivityItemContextId?.NestingSequenceNumber != null)
                {
                    nestingSequenceNumber = ((TreeNodeInfo)e.TargetNodeArg.MyNode.LastNode.Tag).ActivityData.ActivityItemContextId.NestingSequenceNumber.Value + 1;
                }
                e.SourceNodeArg.ActivityData.ActivityItemContextId.NestingSequenceNumber = nestingSequenceNumber;
                e.SourceNodeArg.ActivityData.ActivityItemContextId.ActivityPlanSequenceNumber = e.TargetNodeArg.ActivityData.ActivityItemContextId.ActivityPlanSequenceNumber;
            }
            PopulateActivityListControls();
        }

        private void CctvActivityList_TreeItemSelected(object sender, CustomTreeViewEventArgs e)
        {
            _CurrentActivity = e.SourceNodeArg.ActivityData;
            ucacActivity.Initialise(_CurrentActivity);
        }

        private void CctvActivityList_CustomMenuItemSelected(object sender, CustomTreeViewEventArgs e)
        {
            ToolStripMenuItem sourceMenuItem = (ToolStripMenuItem)sender;
            CustomContextMenuItemTag myTag = (CustomContextMenuItemTag)sourceMenuItem.Tag;

            switch (sourceMenuItem.Text)
            {
                case "Set Breakpoint":
                    {
                        if (myTag?.TargetNodeInfo?.ActivityData != null)
                        {
                            myTag.TargetNodeInfo.ActivityData.IsBreakpoint = true;
                            AddBreakpoint(myTag.TargetNodeInfo.ActivityData.ActivityItemContextId, null);
                            cctvActivityList.ToggleBreakpoint(myTag.TargetNodeInfo.MyNode, true);
                        }
                    }
                    break;
                case "Remove Breakpoint":
                    {
                        if (myTag?.TargetNodeInfo?.ActivityData != null)
                        {
                            myTag.TargetNodeInfo.ActivityData.IsBreakpoint = false;
                            RemoveBreakpoint(myTag.TargetNodeInfo.ActivityData.ActivityItemContextId, null);
                            cctvActivityList.ToggleBreakpoint(myTag.TargetNodeInfo.MyNode, false);
                        }
                    }
                    break;
                case "Delete":
                    {
                        if (myTag?.TargetNodeInfo?.ActivityData != null)
                        {
                            myTag.TargetNodeInfo.ActivityData.IsMarkedForDeletion = true;
                            PopulateActivityListControls();
                        }
                    }
                    break;

                default:
                    {
                        switch (myTag.TargetNodeInfo.NodeType)
                        {
                            case TreeNodeTypeEnum.ActivityPlan:
                                {
                                    switch (sourceMenuItem.Text)
                                    {
                                        case "Run":
                                            {
                                                ExecuteActivityPlan();
                                            }
                                            break;
                                        default:
                                            {
                                                switch (myTag.SourceNodeInfo.NodeType)
                                                {
                                                    case TreeNodeTypeEnum.Activity:
                                                        {
                                                            ActivityItem mySourceActivityItem = myTag.SourceNodeInfo.ActivityData;

                                                            mySourceActivityItem.ActivityItemContextId = new ActivityItemContextIdentifier()
                                                            {
                                                                ActivityId = mySourceActivityItem.ActivityItemContextId.ActivityId,
                                                                ActivityPlanId = _CurrentPlan.Id,
                                                                ActivityPlanSequenceNumber = _CurrentPlan.ActivityList.Count == 0 ? 1 : _CurrentPlan.ActivityList.Max(x => x.ActivityItemContextId.ActivityPlanSequenceNumber) + 1,
                                                            };
                                                            _CurrentActivity = ActivityIM.GetActivity(mySourceActivityItem.ActivityItemContextId);
                                                            _CurrentPlan.ActivityList.Add(_CurrentActivity);
                                                            PopulateActivityListControls();
                                                            ucacActivity.Initialise(_CurrentActivity);
                                                        }
                                                        break;

                                                    case TreeNodeTypeEnum.ActivitySwitch:
                                                        {
                                                            ActivityItem mySourceActivityItem = new ActivityItem()
                                                            {
                                                                EffectiveActivitySwitch = new ActivitySwitch() { Title = "New Activity Switch" },
                                                            };

                                                            mySourceActivityItem.ActivityItemContextId = new ActivityItemContextIdentifier()
                                                            {
                                                                ActivityPlanId = _CurrentPlan.Id,
                                                                ActivityPlanSequenceNumber = myTag.TargetNodeInfo.MyNode.Nodes.Count + 1,
                                                            };
                                                            _CurrentPlan.ActivityList.Add(mySourceActivityItem);
                                                            PopulateActivityListControls();
                                                        }
                                                        break;
                                                }
                                            }
                                            break;
                                    }
                                }
                                break;
                            case TreeNodeTypeEnum.Activity:
                                {
                                    ActivityItem myTargetActivityItem = myTag.TargetNodeInfo.ActivityData;
                                    ActivityItem mySourceActivityItem = new ActivityItem()
                                    {
                                        ActivityItemContextId = new ActivityItemContextIdentifier()
                                        {
                                            ActivityId = myTag.SourceNodeInfo.ActivityData.ActivityId,
                                            ActivityPlanId = myTargetActivityItem.ActivityItemContextId.ActivityPlanId,
                                            ActivityPlanSequenceNumber = myTargetActivityItem.ActivityItemContextId.ActivityPlanSequenceNumber,
                                            ParentActivityId = myTargetActivityItem.ActivityItemContextId.ActivityId,
                                            NestingSequenceNumber = myTag.TargetNodeInfo.MyNode.Nodes.Count + 1,
                                        },
                                        EffectiveActivity = myTag.SourceNodeInfo.ActivityData.EffectiveActivity
                                    };

                                    switch (sourceMenuItem.Text)
                                    {
                                        case "Run":
                                            {
                                                ExecuteActivity(myTargetActivityItem);
                                            }
                                            break;
                                        default:
                                            {
                                                switch (myTag.SourceNodeInfo.NodeType)
                                                {
                                                    case TreeNodeTypeEnum.Activity:
                                                        {
                                                            _CurrentPlan.ActivityList.Add(mySourceActivityItem);
                                                            PopulateActivityListControls();
                                                        }
                                                        break;

                                                    case TreeNodeTypeEnum.ActivitySwitch:
                                                        {
                                                        }
                                                        break;
                                                }
                                            }
                                            break;
                                    }
                                }
                                break;

                            case TreeNodeTypeEnum.ActivitySwitch_ConditionalActivity:
                                {
                                    switch (myTag.SourceNodeInfo.NodeType)
                                    {
                                        case TreeNodeTypeEnum.ActivitySwitch_ConditionalActivity:
                                            {
                                                TreeNodeInfo myTargetParentNodeInfo = ((TreeNodeInfo)myTag.TargetNodeInfo.MyNode.Parent.Tag);
                                                ActivityItem myTargetActivityItem = myTargetParentNodeInfo.ActivityData;
                                                ActivityItem mySourceActivityItem = myTag.SourceNodeInfo.ActivityData;

                                                mySourceActivityItem.ActivityItemContextId = new ActivityItemContextIdentifier()
                                                {
                                                    ActivityId = mySourceActivityItem.ActivityItemContextId.ActivityId,
                                                    ActivityPlanId = myTargetActivityItem.ActivityItemContextId.ActivityPlanId,
                                                    ActivityPlanSequenceNumber = myTargetActivityItem.ActivityItemContextId.ActivityPlanSequenceNumber,
                                                    ParentActivityId = myTargetActivityItem.ActivityItemContextId.ActivityId,
                                                    NestingSequenceNumber = myTag.TargetNodeInfo.MyNode.Nodes.Count + 1,
                                                };
                                                myTargetParentNodeInfo.ActivityData.EffectiveActivitySwitch.ValidatingActivity = mySourceActivityItem;
                                                PopulateActivityListControls();
                                            }
                                            break;

                                        case TreeNodeTypeEnum.ActivitySwitch:
                                            {
                                                ActivityItem myTargetActivityItem = myTag.TargetNodeInfo.ActivityData;
                                                ActivityItem mySourceActivityItem = new ActivityItem()
                                                {
                                                    EffectiveActivitySwitch = new ActivitySwitch(),
                                                };

                                                mySourceActivityItem.ActivityItemContextId = new ActivityItemContextIdentifier()
                                                {
                                                    ActivityPlanId = myTargetActivityItem.ActivityItemContextId.ActivityPlanId,
                                                    ActivityPlanSequenceNumber = myTargetActivityItem.ActivityItemContextId.ActivityPlanSequenceNumber,
                                                    ParentActivityId = myTargetActivityItem.ActivityItemContextId.ActivityId,
                                                    NestingSequenceNumber = myTag.TargetNodeInfo.MyNode.Nodes.Count + 1,
                                                };
                                                _CurrentPlan.ActivityList.Add(mySourceActivityItem);
                                                PopulateActivityListControls();
                                            }
                                            break;
                                    }
                                }
                                break;
                            case TreeNodeTypeEnum.ActivitySwitch_TruePath:
                                {
                                    switch (myTag.SourceNodeInfo.NodeType)
                                    {
                                        case TreeNodeTypeEnum.Activity:
                                            {
                                                ActivityItem mySourceActivityItem = myTag.SourceNodeInfo.ActivityData;
                                                TreeNodeInfo myTargetParentInfo = (TreeNodeInfo)(myTag.TargetNodeInfo.MyNode.Parent.Tag);

                                                mySourceActivityItem.ActivityItemContextId = new ActivityItemContextIdentifier()
                                                {
                                                    ActivityId = mySourceActivityItem.ActivityItemContextId.ActivityId,
                                                    ActivityPlanId = myTargetParentInfo.ActivityData.ActivityItemContextId.ActivityPlanId,
                                                    ActivityPlanSequenceNumber = myTargetParentInfo.ActivityData.ActivityItemContextId.ActivityPlanSequenceNumber,
                                                    ParentActivitySwitchId = myTargetParentInfo.ActivityData.ActivitySwitchId,
                                                    ActivitySwitchConditional = true,
                                                    NestingSequenceNumber = myTargetParentInfo.ActivityData.EffectiveActivitySwitch.TruePath.Count + 1,
                                                };
                                                myTargetParentInfo.ActivityData.EffectiveActivitySwitch.TruePath.Add
                                                    (mySourceActivityItem.ActivityItemContextId.NestingSequenceNumber.Value, mySourceActivityItem);
                                                PopulateActivityListControls();
                                            }
                                            break;

                                        case TreeNodeTypeEnum.ActivitySwitch:
                                            {
                                            }
                                            break;
                                    }
                                }
                                break;


                        }

                    }
                    break;
            }
        }

        private void AddBreakpoint(ActivityItemContextIdentifier p_activityItemContextId, long? sequenceNumber)
        {
            if (_OperationConfig.DebugDetail == null)
            {
                _OperationConfig.DebugDetail = new List<BreakpointSetting>();
            }
            if (_OperationConfig.DebugDetail.FirstOrDefault(x => x.ContextId != null
                 && x.ContextId == p_activityItemContextId && x.ActivityActionSequenceNumber == sequenceNumber) == null)
            {
                _OperationConfig.DebugDetail.Add(new BreakpointSetting()
                {
                    ContextId = p_activityItemContextId,
                    ActivityActionSequenceNumber = sequenceNumber
                });
            }
        }


        private void RemoveBreakpoint(ActivityItemContextIdentifier p_activityItemContextId, long? sequenceNumber)
        {
            if (_OperationConfig.DebugDetail != null)
            {
                var index = _OperationConfig.DebugDetail.FindIndex(x => x.ContextId != null
                && x.ContextId == p_activityItemContextId && x.ActivityActionSequenceNumber == sequenceNumber);
                if (index >= 0 && index < _OperationConfig.DebugDetail.Count)
                {
                    _OperationConfig.DebugDetail.RemoveAt(index);
                }
            }
        }


        private void PopulateControls()
        {
            PopulateActivityPlanTab();
            PopulateActivityManagementTab();
            PopulateDebugControls();
        }


        private void PopulateActivityManagementTab()
        {
        }


        private void PopulateActivityPlanTab()
        {
            PopulateActivityPlanControls();
            EnableDisableLiveExecutionControls();
        }

        private void PopulateActivityPlanControls()
        {
            PopulateActivityPlanDropDown();
            ucecExecutionConfig.Initialise(_CurrentPlan?.ExecutionConfig);
            PopulateActivityListControls();

            //ucacActivity.EffectiveActivityPlanId = _CurrentPlan.Id;
            //ucacActivity.Initialise(_CurrentActivity);

            ValidateDisplay();
        }


        private void PopulateActivityPlanDropDown()
        {
            cmbActivityPlan.DataSource = null;
            var activityPlanList = ActivityPlanIM.GetActivityPlanList(EnvironmentVariables.ProjectId, PopulationSchemeEnum.Shallow);
            cmbActivityPlan.DataSource = activityPlanList;
            cmbActivityPlan.DisplayMember = "Title";
            cmbActivityPlan.ValueMember = "Id";

            if (_CurrentPlan != null)
            {
                cmbActivityPlan.SelectedValue = _CurrentPlan.Id;
            }
        }


        private void InitialiseProjectDropDown()
        {
            cmbProject.DataSource = null;
            var proejctList = AdminIM.GetProjectList();
            cmbProject.DataSource = proejctList;
            cmbProject.DisplayMember = "ProjectTitle";
            cmbProject.ValueMember = "ProjectId";

            cmbProject.SelectedValue = EnvironmentVariables.ProjectId;
        }


        private void PopulateActivityListControls()
        {
            cctvActivityList.InitialiseActivityTree(_CurrentPlan);
            if (_OperationConfig.DebugDetail == null)
            {
                _OperationConfig.DebugDetail = cctvActivityList.BreakpointSettings;
            }

        }


        private void EnableDisableLiveExecutionControls()
        {
        }

        private void ValidateDisplay()
        {
            pnlActivityPlanConfig.Visible = _CurrentPlan != null;
            pnlActivityList.Visible = _CurrentPlan != null;
            tbcOptions.Visible = _CurrentPlan != null;
            pnlDebugToolbar.Visible = _CurrentPlan != null;
        }


        private void TbcMain_SelectedIndexChanged(object sender, EventArgs e)
        {
            switch (tbcMain.SelectedIndex)
            {

            }
        }


        private void ShowErrorMessage(string messageText)
        {
            this.Invoke(new Action(() => lblNormalMessage.Visible = false));
            this.Invoke(new Action(() => lblErrorMessage.Text = messageText));
            this.Invoke(new Action(() => lblErrorMessage.Visible = true));
        }


        private void ShowNormalMessage(string messageText)
        {
            this.Invoke(new Action(() => lblErrorMessage.Visible = false));
            this.Invoke(new Action(() => lblNormalMessage.Text = messageText));
            this.Invoke(new Action(() => lblNormalMessage.Visible = true));
        }


        private void FrmForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (AutomationManager._ProcessManager != null)
            {
                AutomationManager._ProcessManager.StopExecutingProcess();
                AutomationManager._ProcessManager.Quit();
            }
        }


        private void CustomHandler_ActivityUpdated(object sender, CustomEventArgs e)
        {

        }

        private void CustomHandler_OnError(object sender, MessagingEventArgs e)
        {
            ShowErrorMessage(e.ErrorMessage);
        }

        private void StartToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void SaveToolStripMenuItem_Click(object sender, EventArgs e)
        {
            try
            {
                SaveActivityPlan();
            }
            catch (Exception ex)
            {
                ShowErrorMessage(ex.Message);
            }

        }

        private void SaveActivityPlan()
        {
            UpdateActiveActivityFromUI();
            UpdateActiveExecutionFromUI();
            ActivityPlanIM.UpdateActivityPlan(_CurrentPlan, EnvironmentVariables.ProjectId.Value);
            _CurrentPlan = ActivityPlanIM.GetActivityPlan(ConversionHelper.ObjToInteger(cmbActivityPlan.SelectedValue));
            PopulateControls();

        }

        private void UpdateActiveActivityFromUI()
        {
            _CurrentActivity = ucacActivity.ResultingActivity;
            PopulateActivityListControls();
        }


        private void UpdateActiveExecutionFromUI()
        {
            _CurrentPlan.Title = cmbActivityPlan.Text;
            _CurrentPlan.ExecutionConfig = ucecExecutionConfig.ResultingConfig;

            _CurrentPlan.ActivityList = GetExecutionActivityList();
        }

        private List<ActivityItem> GetExecutionActivityList()
        {
            List<ActivityItem> activityList = cctvActivityList.ActivityData;

            return activityList;

        }


        private void CmbActivityPlan_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (_LiveExecutionInitialized)
            {
                _CurrentPlan = ActivityPlanIM.GetActivityPlan(ConversionHelper.ObjToInteger(cmbActivityPlan.SelectedValue));
                PopulateControls();
            }
        }

        private void CmdActivityPlan_Refresh_Click(object sender, EventArgs e)
        {
            _CurrentPlan = ActivityPlanIM.GetActivityPlan(ConversionHelper.ObjToInteger(cmbActivityPlan.SelectedValue));
            PopulateControls();

        }


        private void NewActivityPlanToolStripMenuItem_Click(object sender, EventArgs e)
        {
            _CurrentPlan = new ActivityPlan() { Title = "<new plan>", ActivityList = new List<ActivityItem>() };
            _CurrentActivity = null;
            AutomationManager._ProcessManager?.Quit();
            InitializeControls();
            PopulateControls();
            ValidateDisplay();
        }


        private void Generic_TestRuleRequested(object sender, CustomProcessRequestEventArgs e)
        {
            RuleTestResultDetail myTestResult = null;
            try
            {
                if (AutomationManager._ProcessManager == null)
                {
                    throw new Exception("Still on the ground, Captain!");
                }
                else
                {
                    switch (e.TestTypeRequested)
                    {
                        case TestTypeEnum.ActivityScope:
                            {
                                AutomationManager._ProcessManager.Invoke_TestActivityRule(e.TestingActivityRule, OnTestActivityRuleCompleted);


                            }
                            break;
                        case TestTypeEnum.ElementRule:
                            {
                                AutomationManager._ProcessManager.Invoke_TestActivityRuleIdentifier(e.TestingActivityRule, e.EffectiveIdentifier, OnTestElementRuleCompleted);

                            }
                            break;
                    }
                }
            }
            catch (Exception ex)
            {
                if (myTestResult == null)
                {
                    myTestResult = new RuleTestResultDetail() { errorMsg = ex.Message };
                }
            }


        }

        public void OnTestActivityRuleCompleted(object sender, CustomAutomationEventArgs e)
        {
            var myTestResult = new RuleTestResultDetail();
            List<string> identfierList = null;

            if (e.ExecutionResult.IsSuccess)
            {
                if (e.ExecutionResult.DataListResult != null)
                {
                    identfierList = new List<string>();
                    foreach (var thisDataItem in e.ExecutionResult.DataListResult)
                    {
                        identfierList.Add(thisDataItem.ElementIdentifierDetail.ElementIdentifier);
                    }
                    myTestResult.ElementList = e.ExecutionResult.DataListResult;
                }
                else
                {
                    identfierList = e.ExecutionResult.IdentifierListResult;
                }
            }
            else
            {
                myTestResult.errorMsg = e.ExecutionResult.ErrorMessage;
            }
            if (identfierList == null)
            {
                myTestResult.ScopeIsValid = false;
            }
            else
            {
                myTestResult.ScopeIsValid = true;
                myTestResult.ActivityRuleIdentifierList = identfierList;
            }
            myTestResult.TestType = TestTypeEnum.ActivityScope;
            if (myTestResult != null)
            {
                var myRuleTest = new dlgRuleTestResult(myTestResult);
                myRuleTest.ShowDialog();
            }
        }


        public void OnTestElementRuleCompleted(object sender, CustomAutomationEventArgs e)
        {
            var myTestResult = new RuleTestResultDetail();
            if (e.ExecutionResult.IsSuccess)
            {
                myTestResult.ElementList = e.ExecutionResult.DataListResult;

            }
            else
            {
                myTestResult.errorMsg = e.ExecutionResult.ErrorMessage;
            }
            myTestResult.TestType = TestTypeEnum.ElementRule;
            if (myTestResult != null)
            {
                var myRuleTest = new dlgRuleTestResult(myTestResult);
                myRuleTest.ShowDialog();
            }
        }

        private void CmdLaunch_Click(object sender, EventArgs e)
        {
            ValidateProcessManager();

            AutomationManager._ProcessManager.ProcessActivityPlanConfig(_CurrentPlan.ExecutionConfig);
        }


        private void ExecuteActivity(ActivityItem p_activityItemToRun = null)
        {
            ValidateProcessManager();
            ValidateControlsForExecutionStatus(ExecutionStatus.Started);
            AutomationManager._ProcessManager.Invoke_PerformActivity(p_activityItemToRun == null ? _CurrentActivity : p_activityItemToRun,
                _OperationConfig, OnPerformActivityCompleted);

        }


        private void ExecuteActivityPlan()
        {
            ValidateProcessManager();
            ValidateControlsForExecutionStatus(ExecutionStatus.Started);
            AutomationManager._ProcessManager.Invoke_PerformActivityPlan(_CurrentPlan, _OperationConfig, OnPerformActivityCompleted);

        }

        private void ValidateProcessManager()
        {
            if (AutomationManager._ProcessManager == null)
            {
                AutomationManager._ProcessManager = new ProcessThis();
                AutomationManager._ProcessManager.ActionCompleted += _ProcessManager_ActionCompleted;
                AutomationManager._ProcessManager.ItemProcessingStarted += _ProcessManager_ItemProcessingStarted;
                AutomationManager._ProcessManager.BreakpointHit += _ProcessManager_BreakpointHit;
                AutomationManager._ProcessManager.TripPaused += _ProcessManager_TripPaused;
                AutomationManager._ProcessManager.TripResumed += _ProcessManager_TripResumed;
                AutomationManager._ProcessManager.OnError += _ProcessManager_OnError;
            }
        }

        private void _ProcessManager_OnError(object sender, MessagingEventArgs e)
        {
            ShowErrorMessage(e.ErrorMessage);
        }

        private void _ProcessManager_ActionCompleted(object sender, CustomAutomationEventArgs e)
        {
            ShowActionCompletion(e.ExecutionResult.StepExecutionDetail);
        }

        private void _ProcessManager_ItemProcessingStarted(object sender, CustomAutomationEventArgs e)
        {
            switch (e.ExecutingItem)
            {
                case ExecutionItemEnum.Activity:
                    {
                        if (e.ProcessingActivityItem.ActivityItemContextId.ParentActionSequenceNumber == null)
                        {
                            ShowCurrentExecutingActivityItem(e.ProcessingActivityItem);
                        }

                    }
                    break;
                case ExecutionItemEnum.ActivityAction:
                    {

                    }
                    break;
                case ExecutionItemEnum.Breakpoint:
                    {
                        ucacActivity.ShowActiveBreakpoint(e.Breakpoint);

                    }
                    break;
            }
        }

        private void _ProcessManager_BreakpointHit(object sender, CustomAutomationEventArgs e)
        {
            ucacActivity.ShowActiveBreakpoint(e.Breakpoint);
            ShowNormalMessage(string.Format("Execution paused at Breakpoint. Execution Sequence#: {0}, Activity Id: {1}, Action Sequence#: {2}",
                e.Breakpoint.ContextId.ActivityPlanSequenceNumber, e.Breakpoint.ContextId.ActivityId, e.Breakpoint.ActivityActionSequenceNumber));

        }

        private void _ProcessManager_TripPaused(object sender, CustomAutomationEventArgs e)
        {
            ToggleProcessDriverPaused(true, e.HaltJourneyReason);
            this.Invoke(new Action(() => ValidateControlsForExecutionStatus(ExecutionStatus.Paused)));

        }

        private void _ProcessManager_TripResumed(object sender, CustomAutomationEventArgs e)
        {
            ToggleProcessDriverPaused(false);
            this.Invoke(new Action(() => ValidateControlsForExecutionStatus(ExecutionStatus.Started)));

        }



        private void ValidateControlsForExecutionStatus(ExecutionStatus p_status)
        {
            switch (p_status)
            {
                case ExecutionStatus.Paused:
                    {
                        cmdDebug_Pause.Enabled = false;
                        cmdDebug_Resume.Enabled = true;
                        cmdDebug_Stop.Enabled = true;

                    }
                    break;
                case ExecutionStatus.Started:
                    {
                        cmdDebug_Pause.Enabled = true;
                        cmdDebug_Resume.Enabled = false;
                        cmdDebug_Stop.Enabled = true;
                    }
                    break;
                case ExecutionStatus.Stopped:
                    {
                        cmdDebug_Pause.Enabled = false;
                        cmdDebug_Resume.Enabled = false;
                        cmdDebug_Stop.Enabled = false;
                    }
                    break;
            }
        }


        private void ToggleProcessDriverPaused(bool p_isPaused, HaltJourneyReasonEnum? p_haltJourneyReason = null)
        {
            if (p_isPaused)
            {
                switch (p_haltJourneyReason)
                {
                    case HaltJourneyReasonEnum.Breakpoint:
                        {
                            this.Invoke(new Action(() => ucacActivity.SetHeaderBackColor(Color.FromArgb(254, 216, 177))));
                        }
                        break;
                    case HaltJourneyReasonEnum.StartActions:
                        {
                            this.Invoke(new Action(() => ucacActivity.SetHeaderBackColor(Color.FromArgb(173, 216, 230))));

                        }
                        break;
                    case HaltJourneyReasonEnum.LastAction:
                        {
                            this.Invoke(new Action(() => ucacActivity.SetHeaderBackColor(Color.FromArgb(177, 156, 217))));
                        }
                        break;
                    case HaltJourneyReasonEnum.Error:
                        {
                            this.Invoke(new Action(() => ucacActivity.SetHeaderBackColor(Color.FromArgb(200, 0, 0))));
                        }
                        break;
                }
            }
            else
            {
                this.Invoke(new Action(() => ucacActivity.SetHeaderBackColor(Color.Transparent)));
            }
        }


        private void ShowActionCompletion(ExecutionActionStep p_stepExecutionDetail)
        {
            try
            {
                this.Invoke(new MethodInvoker(delegate ()
                {

                    ExecutionTraceIM.CreateExecutionTraceStep(p_stepExecutionDetail);

                }));
            }
            catch { }
        }

        private void OnPerformActivityCompleted(object sender, CustomAutomationEventArgs e)
        {
            if (e.ExecutionResult != null && e.ExecutionResult.IsAborted)
            {
                AutomationManager._ProcessManager.StopExecutingProcess();
            }
        }


        private void CmdDebug_Pause_Click(object sender, EventArgs e)
        {
            if (AutomationManager._ProcessManager != null)
            {
                AutomationManager._ProcessManager.PauseExecutingProcess();

                ValidateControlsForExecutionStatus(ExecutionStatus.Paused);
            }
        }


        private void cmdDebug_Stop_Click(object sender, EventArgs e)
        {
            if (AutomationManager._ProcessManager != null)
            {
                AutomationManager._ProcessManager.StopExecutingProcess();

                ValidateControlsForExecutionStatus(ExecutionStatus.Stopped);
                ToggleProcessDriverPaused(false);
            }
        }


        private void CmdDebug_Resume_Click(object sender, EventArgs e)
        {
            _CurrentActivity.EffectiveActivity.MergeActionList(ucacActivity.ResultingActivity?.EffectiveActivity?.FunctionalData,
                ucacActivity.ExecutingActionSequenceNumber);
            if (AutomationManager._ProcessManager != null)
            {
                AutomationManager._ProcessManager.ResumeExecutingProcess();

                ValidateControlsForExecutionStatus(ExecutionStatus.Started);
            }
        }

        private void Generic_TestAlgorithmRequested(object sender, CustomProcessRequestEventArgs e)
        {
            if (AutomationManager._ProcessManager != null)
            {
                _CurrentActivity.EffectiveActivity.MyFunctionUsage.MyFunction = e.DefinedFunction;

                AutomationManager._ProcessManager.Invoke_TestFunctionBasedActivity(_CurrentActivity.EffectiveActivity, e.CustomEventHandler);

            }
        }


        private void Generic_HighlightElementSelected(object sender, CustomProcessRequestEventArgs e)
        {
            AutomationManager._ProcessManager.HighlightElement(e.TestingElementRule.HowToFindElement.FindingProcedure.LocateElementDetail.Locator);
        }

        private void Generic_AbortAutomationRequested(object sender, CustomProcessRequestEventArgs e)
        {
            AutomationManager._ProcessManager.StopExecutingProcess();
        }

        private void Generic_RediscoverRequested(object sender, CustomProcessRequestEventArgs e)
        {
            var myArgs = new CustomAutomationEventArgs()
            {
                ExecutionResult = AutomationManager._ProcessManager.GetPageSource(),
            };
            e.CustomEventHandler(sender, myArgs);
        }



        private void Generic_TestActivityRuleRequested(object sender, CustomProcessRequestEventArgs e)
        {
            if (AutomationManager._ProcessManager != null)
            {
                AutomationManager._ProcessManager.Invoke_TestActivityRule(e.TestingActivityRule, e.CustomEventHandler ?? OnTestActivityRuleCompleted);
            }
            else
            {
                ShowErrorMessage("Process driver not initialised");
            }
        }


        private void Generic_TestActivityRuleIdentifierRequested(object sender, CustomProcessRequestEventArgs e)
        {
            if (AutomationManager._ProcessManager != null)
            {
                AutomationManager._ProcessManager.Invoke_TestActivityRuleIdentifier(e.TestingActivityRule, e.EffectiveIdentifier, e.CustomEventHandler ?? OnTestActivityRuleCompleted);

            }
            else
            {
                ShowErrorMessage("Process driver not initialised");
            }
        }

        private void Generic_TestTabularRuleIdentifierRequested(object sender, CustomProcessRequestEventArgs e)
        {
            if (AutomationManager._ProcessManager != null)
            {
                AutomationManager._ProcessManager.Invoke_TestTabularRuleIdentifier(e.TestingElementRule, e.EffectiveIdentifier, e.CustomEventHandler);

            }
            else
            {
                ShowErrorMessage("Process driver not initialised");
            }
        }

        private void Generic_TestTabularRuleTableInputRequested(object sender, CustomProcessRequestEventArgs e)
        {
            if (AutomationManager._ProcessManager != null)
            {
                AutomationManager._ProcessManager.Invoke_TestTabularRuleTableInput(e.TestingElementRule, e.EffectiveIdentifier, e.TabularActionTestActionConfig, e.CustomEventHandler);

            }
            else
            {
                ShowErrorMessage("Process driver not initialised");
            }
        }
        


        private void Generic_TestElementRuleRequested(object sender, CustomProcessRequestEventArgs e)
        {
            if (AutomationManager._ProcessManager != null)
            {
                AutomationManager._ProcessManager.Invoke_TestActivityRuleIdentifier(e.TestingActivityRule, e.EffectiveIdentifier, e.CustomEventHandler ?? OnTestElementRuleCompleted);

            }
            else
            {
                ShowErrorMessage("Process driver not initialised");
            }
        }


        private void Generic_ShowErrorRequested(object sender, MessagingEventArgs e)
        {
            ShowErrorMessage(e.ErrorMessage);
        }


        private void cmdIncreaseLatency_Click(object sender, EventArgs e)
        {
            if (_OperationConfig != null)
            {
                if (_OperationConfig.OperationLatencyInSeconds == null)
                {
                    _OperationConfig.OperationLatencyInSeconds = 1;
                }
                else
                {
                    ++_OperationConfig.OperationLatencyInSeconds;
                }
                PopulateDebugControls();

            }
        }


        private void cmdDecreaseLatency_Click(object sender, EventArgs e)
        {
            if (_OperationConfig != null)
            {
                if (_OperationConfig.OperationLatencyInSeconds != null)
                {
                    --_OperationConfig.OperationLatencyInSeconds;
                }
                PopulateDebugControls();

            }
        }



        private void PopulateDebugControls()
        {
            if (_OperationConfig.OperationLatencyInSeconds == null || _OperationConfig.OperationLatencyInSeconds == 0)
            {
                lblDebug_Latency.Text = "0 Secs";
                cmdDebug_ResetLatency.Enabled = false;
                cmdDebug_DecreaseLatency.Enabled = false;
                cmdDebug_IncreaseLatency.Enabled = true;
            }
            else
            {
                lblDebug_Latency.Text = string.Format("{0} Sec(s)", _OperationConfig.OperationLatencyInSeconds);
                cmdDebug_ResetLatency.Enabled = true;
                cmdDebug_DecreaseLatency.Enabled = true;
                cmdDebug_IncreaseLatency.Enabled = true;
            }
        }

        private void chkStrategicPause_CheckedChanged(object sender, EventArgs e)
        {
            _OperationConfig.IsStrategicPauseEnabled = chkDebug_StrategicPause.Checked;
        }

        private void cmdDebug_ResetLatency_Click(object sender, EventArgs e)
        {
            _OperationConfig.OperationLatencyInSeconds = null;

            PopulateDebugControls();

        }

        private void cmbProject_SelectionChangeCommitted(object sender, EventArgs e)
        {
            if (cmbProject.SelectedValue != null)
            {
                EnvironmentVariables.ProjectId = (int?)cmbProject.SelectedValue;
                if (AutomationManager._ProcessManager != null)
                {
                    AutomationManager._ProcessManager.Quit();
                }
                _CurrentActivity = null;
                _CurrentPlan = null;
                InitializeConfig();
                InitializeControls();
                PopulateControls();
            }
        }

        //private void InitializeComponent()
        //{

        //}

        private void ucacActivity_Load(object sender, EventArgs e)
        {

        }
    }

    internal enum ExecutionStatus
    {
        Stopped = 0,
        Started,
        Paused

    }
}

