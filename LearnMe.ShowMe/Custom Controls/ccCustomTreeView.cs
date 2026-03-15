using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Data;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using LearnMe.DefineMe;
using LearnMe.HepMe;
using LearnMe.ShowMe.Properties;
using LearnMe.InformMe;
using LearnMe.User_Controls;

namespace LearnMe.Custom_Controls
{
    public partial class ccCustomTreeView : UserControl
    {
        public event ProcessRequestHandler HighlightElementSelected;
        public event CaptureHandler ContextMenuItemSelected;
        public event CaptureHandler TreeItemSelected;
        public event CaptureHandler DragDropOccurred;
        public event ProcessRequestHandler RedefineSelected;
        public event CaptureHandler BranchMoveOccurred;

        private int _width = 0;
        private int _height = 0;
        private ElementBranch _TreeElementData;
        private int? _TargetBranchId;
        ActivityPlan _TreeActivityPlanData;
        List<ActivityItem> _DeletedActivities;
        private TreeNode _TargetNode;
        private bool _IsInitialised = false;

        public ContextMenuTypeEnum ActiveContextMenu = ContextMenuTypeEnum.Element;
        private static TreeNode _CopiedTreeNode;
        private TreeNode _FocalNode;
        private TreeNode _ActiveBreakpointNode;
        private TreeNode _CurrentExecutionNode;


        [DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
        [Description("Set the width of the custom control")]
        [Browsable(true)]
        public new int Width
        {
            set
            {
                _width = value;
                this.Size = new Size(value, this.Height);
                int horizontalPadding = 3;
                int leftMargin = 4;
                txtSearch.Width = value - leftMargin - (cmdReDefine.Width + horizontalPadding + cmdSearch.Width + horizontalPadding + cmdReset.Width + horizontalPadding);
                cmdSearch.Left = leftMargin + cmdReDefine.Width + horizontalPadding + txtSearch.Width + horizontalPadding;
                cmdReset.Left = cmdSearch.Left + cmdSearch.Width + horizontalPadding;
                tvMain.Width = value - leftMargin - horizontalPadding;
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
                this.Size = new Size(this.Width, value);
                int verticalPadding = 2;
                int topMargin = 3;

                tvMain.Height = value - topMargin - (txtSearch.Height + verticalPadding);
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
                tvMain.CheckBoxes = value.HasValue ? value.Value : false;
            }
            get
            {
                return tvMain.CheckBoxes;
            }
        }

        public ElementBranch TreeData
        {
            get
            {
                return GetTreeData(tvMain.Nodes != null && tvMain.Nodes.Count > 0 ? tvMain.Nodes[0] : null);
            }
        }

        public List<ActivityItem> ActivityData
        {
            get
            {
                var activityList = GetActivityData(tvMain.Nodes != null && tvMain.Nodes.Count > 0 ? tvMain.Nodes[0] : null);

                activityList.AddRange(_DeletedActivities);
                return activityList;
            }
        }


        public List<BreakpointSetting> BreakpointSettings
        {
            get
            {
                List<BreakpointSetting> r_breakpointList = GetBreakPointsForNode(tvMain.Nodes[0]);

                return r_breakpointList;
            }
        }

        public void ToggleBreakpoint(TreeNode p_targetNode, bool p_isBreakpoint)
        {
            if (p_isBreakpoint)
            {
                p_targetNode.NodeFont = null;
                p_targetNode.BackColor = Color.LightSalmon;
            }
            else
            {
                p_targetNode.NodeFont = null;
                p_targetNode.BackColor = Color.White;
            }
        }

        public ccCustomTreeView()
        {
            InitializeComponent();
        }


        private List<BreakpointSetting> GetBreakPointsForNode(TreeNode treeNode)
        {
            List<BreakpointSetting> r_List = new List<BreakpointSetting>();
            if (treeNode?.Tag != null)
            {
                TreeNodeInfo myNodeInfo = (TreeNodeInfo)treeNode.Tag;
                if (myNodeInfo.ActivityData != null && myNodeInfo.ActivityData.IsBreakpoint)
                {
                    r_List.Add(new BreakpointSetting()
                    {
                        ContextId = myNodeInfo.ActivityData.ActivityItemContextId
                    });
                }
                foreach (TreeNode myChildNode in treeNode.Nodes)
                {
                    r_List.AddRange(GetBreakPointsForNode(myChildNode));
                }
            }
            return r_List;
        }


        public void InitialiseElementTree(ElementBranch p_treeData = null, int? p_targetBranchId = null, bool isMinimiseAroundTarget = false)
        {
            _TreeElementData = p_treeData;
            _TargetBranchId = p_targetBranchId;
            _TargetNode = null;
            _TreeActivityPlanData = null;
            _DeletedActivities = new List<ActivityItem>();

            InitialiseControls();
            PopulateControls();
        }

        public void InitialiseActivityTree(ActivityPlan p_activityPlan)
        {
            _TreeActivityPlanData = p_activityPlan;
            _TreeElementData = null;
            _TargetBranchId = null;
            _TargetNode = null;
            _CurrentExecutionNode = null;
            _ActiveBreakpointNode = null;
            _DeletedActivities = new List<ActivityItem>();
            tvMain.ImageList = GetActivityImageList();

            InitialiseControls();
            PopulateControls();
        }

        private void InitialiseControls()
        {
            if (!_IsInitialised)
            {
                _IsInitialised = true;
            }

        }


        private void PopulateControls()
        {
            PopulateElementTree();
            tvMain.TopNode?.TreeView.Select();
            tvMain.ExpandAll();
            tvMain.TopNode?.EnsureVisible();

        }

        private void PopulateElementTree()
        {
            tvMain.Nodes.Clear();

            if (_TreeActivityPlanData != null)
            {
                DrawActivityItemDataTree();

            }
            else
            {
                ProcessSearchCriteria(_TreeElementData);
                DrawBranch(_TreeElementData);
            }

        }


        private bool ProcessSearchCriteria(ElementBranch p_elementBranch)
        {
            bool r_IsValid = false;
            if (p_elementBranch != null)
            {
                r_IsValid = ValidateElementAgainstSearchCriteria(p_elementBranch);
                if (r_IsValid)
                {
                    SetElementToDisplay(p_elementBranch);
                }
                else
                {
                    if (p_elementBranch.ChildElementList != null)
                    {
                        foreach (var currentBranch in p_elementBranch.ChildElementList.Values)
                        {
                            currentBranch.IsDisplayed = ProcessSearchCriteria(currentBranch);
                            r_IsValid = r_IsValid || currentBranch.IsDisplayed;
                        }
                    }
                }
            }
            return r_IsValid;
        }

        private void SetElementToDisplay(ElementBranch p_elementBranch)
        {
            if (p_elementBranch != null)
            {
                p_elementBranch.IsDisplayed = true;
                if (p_elementBranch.ChildElementList != null)
                {
                    foreach (var currentBranch in p_elementBranch.ChildElementList.Values)
                    {
                        SetElementToDisplay(currentBranch);
                    }
                }
            }
        }

        private bool ValidateElementAgainstSearchCriteria(ElementBranch p_elementBranch)
        {
            bool r_IsValid = false;
            p_elementBranch.IsHighlighted = false;

            if (txtSearch.Text.Length == 0)
            {
                r_IsValid = true;
            }
            else
            {
                string searchText = txtSearch.Text.Trim().ToLower();
                if (p_elementBranch.ElementName.Contains(searchText) || (p_elementBranch.InnerText != null && p_elementBranch.InnerText.Contains(searchText))
                    || (p_elementBranch.AttributeList != null
                        && p_elementBranch.AttributeList.Values
                        .FirstOrDefault(w => w != null && ((w.Name != null && w.Name.Contains(searchText)) || (w.Value != null && w.Value.Contains(searchText)))) != null))
                {
                    p_elementBranch.IsHighlighted = true;
                    r_IsValid = true;
                }
            }

            return r_IsValid;

        }

        private void DrawBranch(ElementBranch p_treeData, TreeNode p_activeNode = null, bool ignoreSearchResults = false)
        {
            if (p_treeData == null)
            {
                tvMain.Nodes.Add(new TreeNode() { Text = "Empty List" });
            }
            else
            {
                if (p_activeNode == null)
                {
                    p_activeNode = new TreeNode(p_treeData.ElementName);
                    tvMain.Nodes.Add(p_activeNode);
                }
                else
                {
                    p_activeNode = p_activeNode.Nodes.Add(p_treeData.ElementName);
                }
                p_activeNode.Checked = true;
                p_activeNode.Tag = new TreeNodeInfo { BranchData = p_treeData, NodeType = TreeNodeTypeEnum.Element };
                if (p_treeData.BranchId == _TargetBranchId || p_treeData.IsHighlighted)
                {
                    MarkTargetBranch(p_activeNode);
                    _TargetNode = p_activeNode;
                }
                if (p_treeData.IsFocalElement)
                {
                    ToggleFocalNode(p_activeNode, true);
                    _FocalNode = p_activeNode;
                }
                AddElementAttributes(p_treeData.AttributeList, p_treeData.InnerText, p_activeNode);
                if (p_treeData.ChildElementList != null)
                {
                    foreach (var currentBranch in p_treeData.ChildElementList.Values.Where(e => ignoreSearchResults || e.IsDisplayed).ToList())
                    {
                        DrawBranch(currentBranch, p_activeNode);
                    }
                }
            }
        }


        private void DrawActivityItemDataTree()
        {
            TreeNode myTreeNode = new TreeNode(_TreeActivityPlanData.Title) { ImageKey = "ActivityPlan", SelectedImageKey = "ActivityPlan" };
            myTreeNode.Tag = new TreeNodeInfo { NodeType = TreeNodeTypeEnum.ActivityPlan, MyNode = myTreeNode };

            tvMain.Nodes.Add(myTreeNode);

            if (_TreeActivityPlanData.ActivityList != null && _TreeActivityPlanData.ActivityList.Count > 0)
            {
                foreach (var myActivityItem in _TreeActivityPlanData.ActivityList.Where(x => x.ActivityItemContextId.ParentActivityId == null
                && x.ActivityItemContextId.ParentActivitySwitchId == null)
                    .OrderBy(x => x.ActivityItemContextId.ActivityPlanSequenceNumber)
                    .ToList())
                {
                    myTreeNode.Nodes.Add(GetActivityItemNode(myActivityItem, _TreeActivityPlanData.ActivityList
                        .Where(x => (x.ActivityItemContextId.ParentActivityId.HasValue || x.ActivityItemContextId.ParentActivitySwitchId.HasValue)
                        && x.ActivityItemContextId.ActivityPlanSequenceNumber == myActivityItem.ActivityItemContextId.ActivityPlanSequenceNumber).ToList()));
                }
            }
        }


        private TreeNode GetActivityItemNode(ActivityItem p_activityItem, List<ActivityItem> p_sourceList,
            Dictionary<long, ActivityItem> sourceDictionary = null, long? itemKey = null)
        {
            TreeNode r_treeNode = null;
            if (p_activityItem.ActivityItemType == ActivityItemTypeEnum.ActivitySwitch)
            {
                r_treeNode = GetActivitySwitchNode(ref p_activityItem, p_sourceList);
            }
            else
            {
                r_treeNode = GetActivityNode(p_activityItem, p_sourceList);
            }
            if (sourceDictionary != null && itemKey.HasValue)
            {
                sourceDictionary[itemKey.Value] = p_activityItem;
            }
            return r_treeNode;
        }


        private TreeNode GetActivityNode(ActivityItem p_activityItem, List<ActivityItem> p_sourceList)
        {
            if (p_activityItem.ActivityItemType == ActivityItemTypeEnum.Activity_Unresolved)
            {
                p_activityItem = ActivityIM.GetActivity(p_activityItem.ActivityItemContextId);
            }
            TreeNode r_treeNode = new TreeNode(p_activityItem.EffectiveActivity.ActivityName) { ImageKey = "Activity", SelectedImageKey = "Activity" };
            r_treeNode.Tag = new TreeNodeInfo { ActivityData = p_activityItem, NodeType = TreeNodeTypeEnum.Activity, MyNode = r_treeNode };
            if (p_activityItem.IsBreakpoint)
            {
                r_treeNode.NodeFont = new Font(new FontFamily("Arial"), 8, FontStyle.Bold, GraphicsUnit.Point);
                r_treeNode.BackColor = Color.LightSalmon;
            }

            if (p_sourceList != null)
            {
                var myActivityId = p_activityItem.ActivityId;
                foreach (var childActivityItem in p_sourceList.Where(x => x.ActivityItemContextId.ParentActivityId == myActivityId)
                    .OrderBy(x => x.ActivityItemContextId.NestingSequenceNumber).ToList())
                {
                    r_treeNode.Nodes.Add(GetActivityItemNode(childActivityItem, p_sourceList));
                }
            }

            return r_treeNode;
        }

        private ImageList GetActivityImageList()
        {
            ImageList r_imageList = new ImageList();
            r_imageList.ImageSize = new Size(15, 15);

            r_imageList.Images.Add("ActivityPlan", Resources.activity_plan);
            r_imageList.Images.Add("Activity", Resources.activty_icon);
            r_imageList.Images.Add("ActivitySwitch", Resources.activty_switch);
            r_imageList.Images.Add("ConditionalActivity", Resources.conditional_activity);
            r_imageList.Images.Add("ConditionTrue", Resources.condition_true);
            r_imageList.Images.Add("ConditionFalse", Resources.condition_false);
            r_imageList.Images.Add("Unconditional", Resources.no_condition);

            return r_imageList;
        }

        private TreeNode GetActivitySwitchNode(ref ActivityItem p_activityItem, List<ActivityItem> p_sourceList)
        {
            TreeNode r_treeNode = new TreeNode(p_activityItem.EffectiveActivitySwitch.Title) { ImageKey = "ActivitySwitch", SelectedImageKey = "ActivitySwitch" };
            r_treeNode.Tag = new TreeNodeInfo { ActivityData = p_activityItem, NodeType = TreeNodeTypeEnum.ActivitySwitch, MyNode = r_treeNode };

            TreeNode myNode = null;
            if (p_activityItem.EffectiveActivitySwitch.ValidatingActivity == null)
            {
                myNode = new TreeNode("{Undefined}") { ImageKey = "ConditionalActivity", SelectedImageKey = "ConditionalActivity" };
                myNode.Tag = new TreeNodeInfo
                {
                    NodeType = TreeNodeTypeEnum.ActivitySwitch_ConditionalActivity,
                    MyNode = myNode
                };
                r_treeNode.Nodes.Add(myNode);
            }
            else
            {
                if (p_activityItem.EffectiveActivitySwitch.ValidatingActivity.EffectiveActivity == null)
                {
                    p_activityItem.EffectiveActivitySwitch.ValidatingActivity
                        = ActivityIM.GetActivity(p_activityItem.EffectiveActivitySwitch.ValidatingActivity.ActivityItemContextId);
                }
                myNode = new TreeNode(p_activityItem.EffectiveActivitySwitch.ValidatingActivity.EffectiveActivity.ActivityName)
                { ImageKey = "ConditionalActivity", SelectedImageKey = "ConditionalActivity" };
                myNode.Tag = new TreeNodeInfo
                {
                    ActivityData = p_activityItem.EffectiveActivitySwitch.ValidatingActivity,
                    NodeType = TreeNodeTypeEnum.ActivitySwitch_ConditionalActivity,
                    MyNode = myNode
                };
                r_treeNode.Nodes.Add(myNode);
            }
            var myTrueNode = new TreeNode("True Path") { ImageKey = "ConditionTrue", SelectedImageKey = "ConditionTrue" };
            myTrueNode.Tag = new TreeNodeInfo
            {
                NodeType = TreeNodeTypeEnum.ActivitySwitch_TruePath,
                MyNode = myTrueNode
            };
            r_treeNode.Nodes.Add(myTrueNode);

            if (p_activityItem.EffectiveActivitySwitch.TruePath != null)
            {
                for (int keyIndex = 0; keyIndex < p_activityItem.EffectiveActivitySwitch.TruePath.Count; ++keyIndex)
                {
                    long myKey = p_activityItem.EffectiveActivitySwitch.TruePath.Keys.ElementAt(keyIndex);
                    myTrueNode.Nodes.Add(GetActivityItemNode(p_activityItem.EffectiveActivitySwitch.TruePath[myKey], p_sourceList,
                        p_activityItem.EffectiveActivitySwitch.TruePath, myKey));
                }
            }

            var myFalseNode = new TreeNode("False Path") { ImageKey = "ConditionFalse", SelectedImageKey = "ConditionFalse" };
            myFalseNode.Tag = new TreeNodeInfo
            {
                NodeType = TreeNodeTypeEnum.ActivitySwitch_FalsePath,
                MyNode = myFalseNode

            };
            r_treeNode.Nodes.Add(myFalseNode);
            if (p_activityItem.EffectiveActivitySwitch.FalsePath != null)
            {
                foreach (var falseChildActivityItem in p_activityItem.EffectiveActivitySwitch.FalsePath.Values)
                {
                    myFalseNode.Nodes.Add(GetActivityItemNode(falseChildActivityItem, p_sourceList));
                }
            }

            var myUnconditionalNode = new TreeNode("Unconditional Path") { ImageKey = "Unconditional", SelectedImageKey = "Unconditional" };
            myUnconditionalNode.Tag = new TreeNodeInfo
            {
                NodeType = TreeNodeTypeEnum.ActivitySwitch_Unconditional,
                MyNode = myUnconditionalNode
            };
            r_treeNode.Nodes.Add(myUnconditionalNode);
            if (p_activityItem.EffectiveActivitySwitch.UnconditionalPath != null)
            {
                foreach (var unconditionalChildActivityItem in p_activityItem.EffectiveActivitySwitch.UnconditionalPath.Values)
                {
                    myUnconditionalNode.Nodes.Add(GetActivityItemNode(unconditionalChildActivityItem, p_sourceList));
                }
            }

            return r_treeNode;

        }


        private void ExpandForTargetNode(TreeNode p_targetNode)
        {
            p_targetNode.ExpandAll();
            ExpandParentNode(p_targetNode.Parent);
        }

        private void ExpandParentNode(TreeNode p_node)
        {
            if (p_node != null)
            {
                ExpandParentNode(p_node.Parent);
                p_node.Expand();
            }
        }

        private void MarkTargetBranch(TreeNode p_targetNode)
        {
            p_targetNode.NodeFont = new Font(new FontFamily("Arial"), 8, FontStyle.Bold, GraphicsUnit.Point);
            p_targetNode.BackColor = Color.Yellow;

        }

        private void ToggleFocalNode(TreeNode p_targetNode, bool isFocalNode)
        {
            if (isFocalNode)
            {
                p_targetNode.NodeFont = new Font(new FontFamily("Arial"), 8, FontStyle.Italic, GraphicsUnit.Point);
                p_targetNode.BackColor = Color.LightGreen;
            }
            else
            {
                p_targetNode.NodeFont = new Font(new FontFamily("Arial"), 8, FontStyle.Regular, GraphicsUnit.Point);
                p_targetNode.BackColor = Color.White;

            }

        }

        private void ToggleTargetAttribute(TreeNode p_targetNode, bool isTargetAttribute)
        {
            if (isTargetAttribute)
            {
                p_targetNode.NodeFont = new Font(new FontFamily("Arial"), 8, FontStyle.Italic, GraphicsUnit.Point);
                p_targetNode.BackColor = Color.LightBlue;
            }
            else
            {
                p_targetNode.NodeFont = new Font(new FontFamily("Arial"), 8, FontStyle.Regular, GraphicsUnit.Point);
                p_targetNode.BackColor = Color.White;
            }
        }

        private void AddElementAttributes(Dictionary<string, ElementAttribute> p_attributeList, string p_innerText, TreeNode p_activeNode)
        {
            TreeNode attributeFolderNode = null;
            TreeNode innerTextFolderNode = null;
            if (p_attributeList == null || p_attributeList.Count == 0)
            {
                p_activeNode.Nodes.Add("No Attributes");
            }
            else
            {
                attributeFolderNode = p_activeNode.Nodes.Add("Attributes");
                attributeFolderNode.Tag = new TreeNodeInfo { NodeType = TreeNodeTypeEnum.AttributeFolder };
                attributeFolderNode.Checked = true;
                StringBuilder nodeAppendText = new StringBuilder();
                foreach (var currentAttribute in p_attributeList.Values)
                {
                    attributeFolderNode.Nodes.Add(string.Format("{0}: {1}", currentAttribute.Name, string.IsNullOrEmpty(currentAttribute.Value) ? "<empty>" : currentAttribute.Value));
                    attributeFolderNode.Nodes[attributeFolderNode.Nodes.Count - 1].Tag = new TreeNodeInfo { NodeType = TreeNodeTypeEnum.Attribute, IsTargetItem = currentAttribute.IsTargetAttribute };
                    attributeFolderNode.Nodes[attributeFolderNode.Nodes.Count - 1].Checked = true;

                    if (currentAttribute.Name.ToLower() == "class")
                    {
                        nodeAppendText.AppendFormat("{0} ", currentAttribute.Value);
                    }
                    if (currentAttribute.IsTargetAttribute)
                    {
                        ToggleTargetAttribute(attributeFolderNode.Nodes[attributeFolderNode.Nodes.Count - 1], true);
                    }

                }
                if (nodeAppendText.Length > 0)
                {
                    p_activeNode.Text += string.Format(" {{class: {0}}}", nodeAppendText.ToString().Trim());
                }
            }
            if (!string.IsNullOrEmpty(p_innerText))
            {
                innerTextFolderNode = p_activeNode.Nodes.Add("Inner Text");
                innerTextFolderNode.Nodes.Add(p_innerText);
                innerTextFolderNode.Checked = true;
            }
            p_activeNode.ExpandAll();
            if (attributeFolderNode != null)
            {
                attributeFolderNode.Collapse();
            }
            if (innerTextFolderNode != null)
            {
                innerTextFolderNode.Collapse();
            }
        }

        private ElementBranch GetTreeData(TreeNode p_targetNode)
        {
            ElementBranch r_treeData = null;

            if (p_targetNode != null)
            {
                if (tvMain.CheckBoxes)
                {
                    var checkedNode = LocateNextCheckedNode(p_targetNode);
                    if (checkedNode != null)
                    {
                        TreeNodeInfo nodeInfo = (TreeNodeInfo)checkedNode.Tag;
                        if (nodeInfo != null)
                        {

                            r_treeData = new ElementBranch(nodeInfo.BranchData.BranchId)
                            {
                                ElementName = checkedNode.Text,
                                ElementType = nodeInfo.BranchData.ElementType,
                                IsFocalElement = nodeInfo.BranchData.IsFocalElement
                            };
                            if (r_treeData.ElementName.Contains(" "))
                            {
                                r_treeData.ElementName = r_treeData.ElementName.Substring(0, r_treeData.ElementName.IndexOf(" "));
                            }
                        }
                        if (checkedNode.Nodes != null)
                        {
                            foreach (TreeNode childNode in checkedNode.Nodes)
                            {
                                if (childNode.Text == "Inner Text")
                                {
                                    if (!tvMain.CheckBoxes || childNode.Checked)
                                    {
                                        r_treeData.InnerText = childNode.Nodes[0].Text;
                                    }
                                }
                                else
                                {
                                    nodeInfo = (TreeNodeInfo)childNode.Tag;
                                    if (nodeInfo != null && nodeInfo.NodeType == TreeNodeTypeEnum.AttributeFolder)
                                    {
                                        r_treeData.AttributeList = GetAttributeListFromNode(childNode);
                                    }
                                    else
                                    {
                                        var nextCheckedElement = GetTreeData(childNode);
                                        if (nextCheckedElement != null)
                                        {
                                            r_treeData.ChildElementList = new SortedDictionary<int, ElementBranch>();
                                            r_treeData.ChildElementList.Add(1, nextCheckedElement);
                                            break;
                                        }
                                    }
                                }
                            }
                        }
                    }
                }
                else
                {
                    TreeNodeInfo nodeInfo = (TreeNodeInfo)p_targetNode.Tag;
                    r_treeData = new ElementBranch(nodeInfo.BranchData.BranchId) { ElementName = p_targetNode.Text, ElementType = nodeInfo.BranchData.ElementType };
                    if (p_targetNode.Nodes != null)
                    {
                        r_treeData.ChildElementList = new SortedDictionary<int, ElementBranch>();
                        int itemCount = 0;
                        foreach (TreeNode currNode in p_targetNode.Nodes)
                        {
                            if (!tvMain.CheckBoxes || currNode.Checked)
                            {
                                if (currNode.Text == "Inner Text")
                                {
                                    r_treeData.InnerText = currNode.Nodes[0].Text;
                                }
                                else
                                {
                                    nodeInfo = (TreeNodeInfo)currNode.Tag;
                                    if (nodeInfo.NodeType == TreeNodeTypeEnum.AttributeFolder)
                                    {
                                        r_treeData.AttributeList = GetAttributeListFromNode(currNode);
                                    }
                                    else
                                    {
                                        r_treeData.ChildElementList.Add(++itemCount, GetTreeData(currNode));
                                        r_treeData.ChildElementList[itemCount].ParentElement = r_treeData;
                                    }
                                }
                            }
                        }
                    }

                }
            }

            return r_treeData;

        }


        private List<ActivityItem> GetActivityData(TreeNode p_targetNode)
        {
            List<ActivityItem> r_activityList = new List<ActivityItem>();
            if (p_targetNode?.Tag != null)
            {
                while (p_targetNode?.Tag != null)
                {
                    var myTargetNodeInfo = ((TreeNodeInfo)p_targetNode.Tag);
                    if (((TreeNodeInfo)p_targetNode.Tag).ActivityData != null)
                    {
                        r_activityList.Add(myTargetNodeInfo.ActivityData);
                    }
                    if ((myTargetNodeInfo.NodeType == TreeNodeTypeEnum.ActivityPlan || myTargetNodeInfo.NodeType == TreeNodeTypeEnum.Activity)
                        && p_targetNode.Nodes != null)
                    {
                        foreach (TreeNode myNode in p_targetNode.Nodes)
                        {
                            var myChildActivities = GetActivityData(myNode);
                            foreach (var childActivity in myChildActivities)
                            {
                                if (!r_activityList.Contains(childActivity))
                                {
                                    r_activityList.Add(childActivity);
                                }
                            }
                        }
                    }
                    p_targetNode = p_targetNode.NextNode;

                }
            }
            return r_activityList;
        }


        private TreeNode LocateNextCheckedNode(TreeNode p_node)
        {
            if (p_node != null)
            {
                if (p_node.Checked)
                {
                    return p_node;
                }
                else
                {
                    if (p_node.Nodes != null)
                    {
                        foreach (TreeNode childNode in p_node.Nodes)
                        {
                            TreeNode nextCheckedNode = LocateNextCheckedNode(childNode);
                            if (nextCheckedNode != null)
                            {
                                return nextCheckedNode;
                            }
                        }
                    }
                }
            }
            return null;
        }

        private Dictionary<string, ElementAttribute> GetAttributeListFromNode(TreeNode p_sourceNode)
        {
            Dictionary<string, ElementAttribute> r_attributeList = null;

            if (p_sourceNode != null && p_sourceNode.Nodes != null && p_sourceNode.Nodes.Count > 0)
            {
                r_attributeList = new Dictionary<string, ElementAttribute>();
                foreach (TreeNode attributeNode in p_sourceNode.Nodes)
                {
                    if (!tvMain.CheckBoxes || attributeNode.Checked)
                    {
                        bool isTargetAttribute = false;
                        var nodeTextArr = attributeNode.Text.Split(':');
                        if (nodeTextArr.Length > 1)
                        {
                            TreeNodeInfo nodeInfo = (TreeNodeInfo)attributeNode.Tag;

                            if(nodeInfo != null)
                            {
                                isTargetAttribute = nodeInfo.IsTargetItem;
                            }
                            r_attributeList.Add(nodeTextArr[0].Trim(), new ElementAttribute() { Name = nodeTextArr[0].Trim(), Value = nodeTextArr[1].Trim(), IsTargetAttribute = isTargetAttribute });
                        }
                    }
                }
            }
            return r_attributeList;
        }

        private void CmdSearch_Click(object sender, EventArgs e)
        {
            PopulateElementTree();
        }

        private void CmdReset_Click(object sender, EventArgs e)
        {
            txtSearch.Text = string.Empty;
            PopulateElementTree();

        }

        private void TvMain_MouseUp(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Right)
            {
                Point p = new Point(e.X, e.Y);
                TreeNode selectedNode = tvMain.GetNodeAt(p);
                if (selectedNode != null)
                {
                    switch (ActiveContextMenu)
                    {
                        case ContextMenuTypeEnum.Element:
                            cmsElementOptions.Show(tvMain, p);
                            break;

                        case ContextMenuTypeEnum.Activity:
                            TreeNodeInfo myNodeInfo = (TreeNodeInfo)selectedNode.Tag;
                            if (myNodeInfo != null)
                            {
                                switch (myNodeInfo.NodeType)
                                {
                                    case TreeNodeTypeEnum.ActivityPlan:
                                    case TreeNodeTypeEnum.Activity:
                                    case TreeNodeTypeEnum.ActivitySwitch_TruePath:
                                    case TreeNodeTypeEnum.ActivitySwitch_FalsePath:
                                    case TreeNodeTypeEnum.ActivitySwitch_Unconditional:
                                        {
                                            // TODO MenuItem is no longer supported. Use ToolStripMenuItem instead. For more details see https://docs.microsoft.com/en-us/dotnet/core/compatibility/winforms#removed-controls
                                            ToolStripMenuItem myTopMenuItem = null;
                                            // TODO ContextMenu is no longer supported. Use ContextMenuStrip instead. For more details see https://docs.microsoft.com/en-us/dotnet/core/compatibility/winforms#removed-controls
                                            ContextMenuStrip myMenu = new ContextMenuStrip();
                                            if (myNodeInfo.NodeType == TreeNodeTypeEnum.ActivityPlan || myNodeInfo.NodeType == TreeNodeTypeEnum.Activity)
                                            {
                                                // TODO MenuItem is no longer supported. Use ToolStripMenuItem instead. For more details see https://docs.microsoft.com/en-us/dotnet/core/compatibility/winforms#removed-controls
                                                myTopMenuItem = new ToolStripMenuItem("Run");
                                                myTopMenuItem.Tag = new CustomContextMenuItemTag()
                                                {
                                                    SourceNodeInfo = new TreeNodeInfo() { NodeType = myNodeInfo.NodeType, ActivityData = myNodeInfo.ActivityData },
                                                    TargetNodeInfo = myNodeInfo
                                                };

                                                myTopMenuItem.Click += OnContextMenuItemClick;
                                                myMenu.Items.Add(myTopMenuItem);
                                            }
                                            // TODO MenuItem is no longer supported. Use ToolStripMenuItem instead. For more details see https://docs.microsoft.com/en-us/dotnet/core/compatibility/winforms#removed-controls
                                            myTopMenuItem = new ToolStripMenuItem("Add");
                                            myMenu.Items.Add(myTopMenuItem);

                                            // TODO MenuItem is no longer supported. Use ToolStripMenuItem instead. For more details see https://docs.microsoft.com/en-us/dotnet/core/compatibility/winforms#removed-controls
                                            ToolStripMenuItem myActivitySwitchMenuItem = new ToolStripMenuItem("Activity Switch");

                                            // TODO MenuItem is no longer supported. Use ToolStripMenuItem instead. For more details see https://docs.microsoft.com/en-us/dotnet/core/compatibility/winforms#removed-controls
                                            ToolStripMenuItem myMenuItem = new ToolStripMenuItem("New");
                                            myMenuItem.Tag = new CustomContextMenuItemTag()
                                            {
                                                SourceNodeInfo = new TreeNodeInfo() { NodeType = TreeNodeTypeEnum.ActivitySwitch },
                                                TargetNodeInfo = myNodeInfo
                                            };
                                            myMenuItem.Click += OnContextMenuItemClick;
                                            myActivitySwitchMenuItem.DropDownItems.Add(myMenuItem);

                                            myTopMenuItem.DropDownItems.Add(myActivitySwitchMenuItem);

                                            // TODO MenuItem is no longer supported. Use ToolStripMenuItem instead. For more details see https://docs.microsoft.com/en-us/dotnet/core/compatibility/winforms#removed-controls
                                            ToolStripMenuItem myActivityMenuItem = new ToolStripMenuItem("Activity");
                                            List<ActivityItem> activityList = ActivityIM.GetActivityList(EnvironmentVariables.ProjectId.Value, ActivityItemTypeEnum.Activity);
                                            if (activityList != null)
                                            {
                                                foreach (ActivityItem myItem in activityList)
                                                {
                                                    // TODO MenuItem is no longer supported. Use ToolStripMenuItem instead. For more details see https://docs.microsoft.com/en-us/dotnet/core/compatibility/winforms#removed-controls
                                                    myMenuItem = new ToolStripMenuItem(myItem.EffectiveActivity.ActivityName);
                                                    myMenuItem.Tag = new CustomContextMenuItemTag()
                                                    {
                                                        SourceNodeInfo = new TreeNodeInfo() { ActivityData = myItem, NodeType = TreeNodeTypeEnum.Activity },
                                                        TargetNodeInfo = myNodeInfo
                                                    };
                                                    myMenuItem.Click += OnContextMenuItemClick;
                                                    myActivityMenuItem.DropDownItems.Add(myMenuItem);
                                                }
                                            }
                                            myTopMenuItem.DropDownItems.Add(myActivityMenuItem);
                                            if (myNodeInfo.NodeType == TreeNodeTypeEnum.Activity)
                                            {
                                                if (myNodeInfo.ActivityData.IsBreakpoint)
                                                {
                                                    // TODO MenuItem is no longer supported. Use ToolStripMenuItem instead. For more details see https://docs.microsoft.com/en-us/dotnet/core/compatibility/winforms#removed-controls
                                                    myTopMenuItem = new ToolStripMenuItem("Remove Breakpoint");
                                                }
                                                else
                                                {
                                                    // TODO MenuItem is no longer supported. Use ToolStripMenuItem instead. For more details see https://docs.microsoft.com/en-us/dotnet/core/compatibility/winforms#removed-controls
                                                    myTopMenuItem = new ToolStripMenuItem("Set Breakpoint");
                                                }
                                                myTopMenuItem.Tag = new CustomContextMenuItemTag()
                                                {
                                                    TargetNodeInfo = myNodeInfo
                                                };
                                                myTopMenuItem.Click += OnContextMenuItemClick;
                                                myMenu.Items.Add(myTopMenuItem);

                                                myTopMenuItem = new ToolStripMenuItem("Delete");
                                                myTopMenuItem.Tag = new CustomContextMenuItemTag()
                                                {
                                                    TargetNodeInfo = myNodeInfo
                                                };
                                                myTopMenuItem.Click += OnContextMenuItemClick;
                                                myMenu.Items.Add(myTopMenuItem);

                                            }
                                            myMenu.Show(tvMain, p);
                                        }
                                        break;
                                    case TreeNodeTypeEnum.ActivitySwitch_ConditionalActivity:
                                        {
                                            // TODO ContextMenu is no longer supported. Use ContextMenuStrip instead. For more details see https://docs.microsoft.com/en-us/dotnet/core/compatibility/winforms#removed-controls
                                            ContextMenuStrip myMenu = new ContextMenuStrip();
                                            // TODO MenuItem is no longer supported. Use ToolStripMenuItem instead. For more details see https://docs.microsoft.com/en-us/dotnet/core/compatibility/winforms#removed-controls
                                            ToolStripMenuItem myTopMenuItem = new ToolStripMenuItem("Set");
                                            myMenu.Items.Add(myTopMenuItem);

                                            List<ActivityItem> switchList = ActivityIM.GetActivityList(EnvironmentVariables.ProjectId.Value, ActivityItemTypeEnum.Activity_Verification);
                                            if (switchList != null)
                                            {
                                                foreach (ActivityItem myItem in switchList)
                                                {
                                                    // TODO MenuItem is no longer supported. Use ToolStripMenuItem instead. For more details see https://docs.microsoft.com/en-us/dotnet/core/compatibility/winforms#removed-controls
                                                    ToolStripMenuItem myMenuItem = new ToolStripMenuItem(myItem.EffectiveActivity.ActivityName);
                                                    myMenuItem.Tag = new CustomContextMenuItemTag()
                                                    {
                                                        SourceNodeInfo = new TreeNodeInfo() { ActivityData = myItem, NodeType = TreeNodeTypeEnum.ActivitySwitch_ConditionalActivity },
                                                        TargetNodeInfo = myNodeInfo
                                                    };
                                                    myMenuItem.Click += OnContextMenuItemClick;
                                                    myTopMenuItem.DropDownItems.Add(myMenuItem);
                                                }
                                            }
                                            myMenu.Show(tvMain, p);
                                        }
                                        break;

                                    case TreeNodeTypeEnum.ActivitySwitch:
                                        {
                                            // TODO MenuItem is no longer supported. Use ToolStripMenuItem instead. For more details see https://docs.microsoft.com/en-us/dotnet/core/compatibility/winforms#removed-controls
                                            ToolStripMenuItem myTopMenuItem = null;
                                            // TODO ContextMenu is no longer supported. Use ContextMenuStrip instead. For more details see https://docs.microsoft.com/en-us/dotnet/core/compatibility/winforms#removed-controls
                                            ContextMenuStrip myMenu = new ContextMenuStrip();

                                            // TODO MenuItem is no longer supported. Use ToolStripMenuItem instead. For more details see https://docs.microsoft.com/en-us/dotnet/core/compatibility/winforms#removed-controls
                                            myTopMenuItem = new ToolStripMenuItem("Run");
                                            myTopMenuItem.Tag = new CustomContextMenuItemTag()
                                            {
                                                SourceNodeInfo = new TreeNodeInfo() { ActivityData = myNodeInfo.ActivityData, NodeType = myNodeInfo.NodeType },
                                                TargetNodeInfo = myNodeInfo
                                            };

                                            myTopMenuItem.Click += OnContextMenuItemClick;
                                            myMenu.Items.Add(myTopMenuItem);


                                        }
                                        break;
                                }
                            }
                            break;
                    }
                }
            }
        }

        private void OnContextMenuItemClick(object sender, EventArgs e)
        {
            ContextMenuItemSelected?.Invoke(sender, null);
        }


        private void HighlightToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (tvMain.SelectedNode != null && tvMain.SelectedNode.Tag != null)
            {
                TreeNodeInfo nodeData = (TreeNodeInfo)tvMain.SelectedNode.Tag;

                CustomProcessRequestEventArgs myArgs = new CustomProcessRequestEventArgs()
                {
                    TestingElementRule = new ElementRule()
                    {
                        HowToFindElement = new FindElementRule()
                        {
                            FindingProcedure = new InteractWithElement()
                            {
                                LocateElementDetail = new LocateElement()
                                { Locator = nodeData.BranchData }
                            }
                        }
                    }
                };

                HighlightElementSelected?.Invoke(this, myArgs);
            }
        }


        private static DialogResult InputBox(string title, string promptText, ref string value)
        {
            Form form = new Form();
            Label label = new Label();
            TextBox textBox = new TextBox();
            Button buttonOk = new Button();
            Button buttonCancel = new Button();

            form.Text = title;
            label.Text = promptText;
            textBox.Text = value;

            buttonOk.Text = "OK";
            buttonCancel.Text = "Cancel";
            buttonOk.DialogResult = DialogResult.OK;
            buttonCancel.DialogResult = DialogResult.Cancel;

            label.SetBounds(9, 20, 372, 13);
            textBox.SetBounds(12, 36, 372, 20);
            buttonOk.SetBounds(228, 72, 75, 23);
            buttonCancel.SetBounds(309, 72, 75, 23);

            label.AutoSize = true;
            textBox.Anchor = textBox.Anchor | AnchorStyles.Right;
            buttonOk.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            buttonCancel.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;

            form.ClientSize = new Size(396, 107);
            form.Controls.AddRange(new Control[] { label, textBox, buttonOk, buttonCancel });
            form.ClientSize = new Size(Math.Max(300, label.Right + 10), form.ClientSize.Height);
            form.FormBorderStyle = FormBorderStyle.FixedDialog;
            form.StartPosition = FormStartPosition.CenterScreen;
            form.MinimizeBox = false;
            form.MaximizeBox = false;
            form.AcceptButton = buttonOk;
            form.CancelButton = buttonCancel;

            DialogResult dialogResult = form.ShowDialog();
            value = textBox.Text;
            return dialogResult;
        }

        private void TvMain_NodeMouseDoubleClick(object sender, TreeNodeMouseClickEventArgs e)
        {
            if (e.Node != null && e.Node.Tag != null)
            {
                TreeNodeInfo nodeData = (TreeNodeInfo)e.Node.Tag;

                CustomTreeViewEventArgs myArgs = new CustomTreeViewEventArgs();
                myArgs.SourceNodeArg = nodeData;
                myArgs.SourceNodeArg.MyNode = e.Node;

                TreeItemSelected?.Invoke(this, myArgs);
            }
        }

        private void TvMain_KeyUp(object sender, KeyEventArgs e)
        {
            if (tvMain.SelectedNode != null && tvMain.SelectedNode.Tag != null)
            {
                TreeNodeInfo nodeInfo = (TreeNodeInfo)tvMain.SelectedNode.Tag;
                switch (e.KeyCode)
                {
                    case Keys.Delete:
                        if (nodeInfo.NodeType == TreeNodeTypeEnum.Activity || nodeInfo.NodeType == TreeNodeTypeEnum.ActivitySwitch
                            || nodeInfo.NodeType == TreeNodeTypeEnum.ActivitySwitch_ConditionalActivity)
                        {
                            nodeInfo.ActivityData.IsMarkedForDeletion = true;
                            _DeletedActivities.Add(nodeInfo.ActivityData);
                        }
                        if (tvMain.SelectedNode.Parent == null)
                        {
                            tvMain.Nodes.Remove(tvMain.SelectedNode);
                        }
                        else
                        {
                            tvMain.SelectedNode.Parent.Nodes.Remove(tvMain.SelectedNode);
                        }

                        break;

                    case Keys.Insert:
                        TreeNodeInfo newNodeInfo = null;
                        TreeNode newNode = null;
                        switch (nodeInfo.NodeType)
                        {
                            case TreeNodeTypeEnum.Element:
                                newNodeInfo = new TreeNodeInfo() { NodeType = TreeNodeTypeEnum.Element };
                                newNode = new TreeNode() { Text = "New Element", Tag = newNodeInfo };
                                tvMain.SelectedNode.Nodes.Add(newNode);

                                break;

                            case TreeNodeTypeEnum.AttributeFolder:
                                newNodeInfo = new TreeNodeInfo() { NodeType = TreeNodeTypeEnum.Attribute };
                                newNode = new TreeNode() { Text = "New Attribute", Tag = newNodeInfo };
                                tvMain.SelectedNode.Nodes.Add(newNode);

                                break;

                        }
                        break;
                    case Keys.Add:
                        {
                            TreeNode sourceNode = tvMain.SelectedNode;

                            CustomTreeViewEventArgs myEventArgs = new CustomTreeViewEventArgs() { SourceNodeArg = new TreeNodeInfo() };

                            myEventArgs.SourceNodeArg.MyNode = sourceNode;
                            myEventArgs.SourceNodeArg.ActivityData = ((TreeNodeInfo)sourceNode.Tag).ActivityData;
                            myEventArgs.SourceNodeArg.NodeType = ((TreeNodeInfo)sourceNode.Tag).NodeType;
                            myEventArgs.MoveDirection = MoveDirectionEnum.Up;
                            BranchMoveOccurred?.Invoke(this, myEventArgs);
                        }
                        break;
                    case Keys.Subtract:
                        {
                            TreeNode sourceNode = tvMain.SelectedNode;

                            CustomTreeViewEventArgs myEventArgs = new CustomTreeViewEventArgs() { SourceNodeArg = new TreeNodeInfo() };

                            myEventArgs.SourceNodeArg.MyNode = sourceNode;
                            myEventArgs.SourceNodeArg.ActivityData = ((TreeNodeInfo)sourceNode.Tag).ActivityData;
                            myEventArgs.SourceNodeArg.NodeType = ((TreeNodeInfo)sourceNode.Tag).NodeType;
                            myEventArgs.MoveDirection = MoveDirectionEnum.Down;
                            BranchMoveOccurred?.Invoke(this, myEventArgs);
                        }
                        break;

                }

            }
        }

        private void tvMain_ItemDrag(object sender, ItemDragEventArgs e)
        {
            // Set the drag node and initiate the DragDrop
            DoDragDrop(e.Item, DragDropEffects.Move);
        }


        private void tvMain_DragOver(object sender, DragEventArgs e)
        {

            // Check that there is a TreeNode being dragged
            if (e.Data.GetDataPresent("System.Windows.Forms.TreeNode", true) == false)
                return;

            // Get the TreeView raising the event (incase multiple on form)
            TreeView selectedTreeview = (TreeView)sender;

            // As the mouse moves over nodes, provide feedback to
            // the user by highlighting the node that is the
            // current drop target
            Point pt = ((TreeView)sender).PointToClient(new Point(e.X, e.Y));
            TreeNode targetNode = selectedTreeview.GetNodeAt(pt);

            if (sender is TreeView)
            {
                int delta = selectedTreeview.Height - pt.Y;
                if (delta < selectedTreeview.Height / (double)2 & delta > 0)
                {
                    TreeNode tn = selectedTreeview.GetNodeAt(pt.X, pt.Y);
                    if (tn != null && tn.NextVisibleNode != null)
                        tn.NextVisibleNode.EnsureVisible();
                }
                if (delta > selectedTreeview.Height / (double)2 & delta < selectedTreeview.Height)
                {
                    TreeNode tn = selectedTreeview.GetNodeAt(pt.X, pt.Y);
                    if (tn != null && tn.PrevVisibleNode != null)
                        tn.PrevVisibleNode.EnsureVisible();
                }
            }

            // See if the targetNode is currently selected,
            // if so no need to validate again
            if (!(selectedTreeview.SelectedNode == targetNode))
            {
                // Select the    node currently under the cursor
                selectedTreeview.SelectedNode = targetNode;

                // Check that the selected node is not the dropNode and
                // also that it is not a child of the dropNode and
                // therefore an invalid target
                TreeNode dropNode = (TreeNode)e.Data.GetData("System.Windows.Forms.TreeNode");

                while (targetNode != null)
                {
                    if (targetNode == dropNode)
                    {
                        e.Effect = DragDropEffects.None;
                        return;
                    }
                    targetNode = targetNode.Parent;
                }
            }

            // Currently selected node is a suitable target
            e.Effect = DragDropEffects.Move;
        }


        private void tvMain_DragDrop(object sender, DragEventArgs e)
        {
            // Check that there is a TreeNode being dragged
            if (e.Data.GetDataPresent("System.Windows.Forms.TreeNode", true) == false)
                return;

            // Get the TreeView raising the event (incase multiple on form)
            TreeView selectedTreeview = (TreeView)sender;

            // Get the TreeNode being dragged
            TreeNode dropNode = (TreeNode)e.Data.GetData("System.Windows.Forms.TreeNode");
            TreeNode targetNode = selectedTreeview.SelectedNode;
            if (dropNode != null && targetNode != null)
            {
                var sourceTag = (TreeNodeInfo)(dropNode.Tag);
                var targetTag = (TreeNodeInfo)(targetNode.Tag);
                if (sourceTag != null && targetTag != null)
                {
                    if (sourceTag.NodeType == TreeNodeTypeEnum.Activity && targetTag.NodeType == TreeNodeTypeEnum.Activity)
                    {
                        CustomTreeViewEventArgs myEventArgs = new CustomTreeViewEventArgs();
                        myEventArgs.SourceNodeArg = sourceTag;
                        myEventArgs.TargetNodeArg = targetTag;
                        myEventArgs.SourceNodeArg.MyNode = dropNode;
                        myEventArgs.TargetNodeArg.MyNode = targetNode;

                        DragDropOccurred?.Invoke(this, myEventArgs);
                    }
                    else
                    {
                        if (sourceTag.NodeType == TreeNodeTypeEnum.Element && targetTag.NodeType == TreeNodeTypeEnum.Element)
                        {
                            dropNode.Parent.Nodes.Remove(dropNode);
                            targetNode.Nodes.Add(dropNode);
                        }
                    }
                }
            }
        }


        private void CheckAllChildNodes(TreeNode treeNode, bool nodeChecked)
        {
            foreach (TreeNode node in treeNode.Nodes)
            {
                node.Checked = nodeChecked;
                if (node.Nodes.Count > 0)
                {
                    // If the current node has child nodes, call the CheckAllChildsNodes method recursively.
                    this.CheckAllChildNodes(node, nodeChecked);
                }
            }
        }

        private void node_AfterCheck(object sender, TreeViewEventArgs e)
        {
            if (e.Action != TreeViewAction.Unknown)
            {
                if (e.Node.Nodes.Count > 0)
                {
                    this.CheckAllChildNodes(e.Node, e.Node.Checked);
                }
            }
        }


        private void Re_PopulateToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (tvMain.SelectedNode != null && tvMain.SelectedNode.Tag != null && tvMain.SelectedNode.Nodes == null)
            {
                TreeNodeInfo nodeInfo = (TreeNodeInfo)tvMain.SelectedNode.Tag;
                if (nodeInfo != null && nodeInfo.BranchData != null && nodeInfo.BranchData.ChildElementList != null)
                {
                    foreach (var childBranchData in nodeInfo.BranchData.ChildElementList.Values)
                    {
                        DrawBranch(childBranchData, tvMain.SelectedNode, true);
                    }
                }

            }
        }

        private void BtnReDefine_Click(object sender, EventArgs e)
        {
            try
            {
                Cursor = Cursors.WaitCursor;
                var myParent = this.Parent;
                while (myParent != null && !myParent.Name.Contains("ElementLocator"))
                {
                    myParent = myParent.Parent;
                }
                var myArgs = new CustomProcessRequestEventArgs()
                {
                    CustomEventHandler = OnRedefineCompleted
                };

                RedefineSelected?.Invoke(myParent, myArgs);
            }
            catch
            {

            }
        }


        private void OnRedefineCompleted(object sender, CustomAutomationEventArgs e)
        {
            if (e.ExecutionResult != null)
            {
                InitialiseElementTree(e.ExecutionResult.ElementStructure);
            }
            Cursor = Cursors.Default;
        }


        private void TsmElement_Copy_Click(object sender, EventArgs e)
        {
            _CopiedTreeNode = (TreeNode)tvMain.SelectedNode.Clone();
        }

        private void TsmElement_Paste_Click(object sender, EventArgs e)
        {
            if (_CopiedTreeNode != null)
            {
                if (tvMain.Nodes == null || (tvMain.Nodes.Count == 1 && tvMain.Nodes[0].Text == "Empty List"))
                {
                    tvMain.Nodes.Clear();
                    tvMain.Nodes.Add(_CopiedTreeNode);
                }
                else
                {
                    if (tvMain.SelectedNode != null)
                    {
                        tvMain.SelectedNode.Nodes.Insert(0, _CopiedTreeNode);
                    }
                }
            }
        }

        private void SetAsTargetToolStripMenuItem_Click(object sender, EventArgs e)
        {
            TreeNode myNode = tvMain.SelectedNode;
            TreeNodeInfo myInfo = (TreeNodeInfo)myNode?.Tag;
            if (myInfo != null)
            {
                myInfo.BranchData.IsFocalElement = true;
                if (_FocalNode != null)
                {
                    ((TreeNodeInfo)(_FocalNode.Tag)).BranchData.IsFocalElement = false;
                    ToggleFocalNode(_FocalNode, false);
                }
                _FocalNode = myNode;
                ToggleFocalNode(_FocalNode, true);
            }

        }


        private void UnselectChildrenToolStripMenuItem_Click(object sender, EventArgs e)
        {
            TreeNode myNode = tvMain.SelectedNode;

            if (myNode != null && myNode.Nodes != null && myNode.Nodes.Count > 0)
            {
                this.CheckAllChildNodes(myNode, false);
            }

        }

        private void TxtSearch_KeyUp(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                PopulateElementTree();
            }
        }

        private void showAllChildrenToolStripMenuItem_Click(object sender, EventArgs e)
        {
            TreeNode myNode = tvMain.SelectedNode;
            TreeNodeInfo myInfo = (TreeNodeInfo)myNode?.Tag;
            if (myInfo?.BranchData != null)
            {
                tvMain.Nodes.Clear();

                SetElementToDisplay(myInfo.BranchData);
                DrawBranch(_TreeElementData);
            }

        }

        internal void ShowActiveActivity(ActivityItemContextIdentifier p_contextId)
        {
            if (p_contextId != null)
            {
                if (_CurrentExecutionNode != null)
                {
                    _CurrentExecutionNode.BackColor = Color.White;
                }
                TreeNode myNode = SearchTreeForActivity(p_contextId);
                if (myNode != null)
                {
                    myNode.BackColor = Color.LightCyan;
                    _CurrentExecutionNode = myNode;
                }
            }
        }

        internal void ShowActiveBreakpoint(ActivityItemContextIdentifier p_contextId)
        {
            if (p_contextId != null)
            {
                if (_ActiveBreakpointNode != null)
                {
                    _ActiveBreakpointNode.BackColor = Color.White;
                }
                TreeNode myNode = SearchTreeForActivity(p_contextId);
                if (myNode != null)
                {
                    myNode.BackColor = Color.LightPink;
                    _ActiveBreakpointNode = myNode;
                }
            }
        }

        private TreeNode SearchTreeForActivity(ActivityItemContextIdentifier p_targetContextId, TreeNode p_parentNode = null)
        {
            TreeNodeCollection myNodeList = null;
            if (p_parentNode == null)
            {
                myNodeList = tvMain.Nodes;
            }
            else
            {
                myNodeList = p_parentNode.Nodes;
            }
            if (myNodeList != null)
            {
                foreach (TreeNode myNode in myNodeList)
                {
                    if (myNode != null)
                    {
                        if (myNode.Tag != null)
                        {
                            TreeNodeInfo myTag = (TreeNodeInfo)(myNode.Tag);
                            if (myTag.ActivityData != null && myTag.ActivityData.ActivityItemContextId == p_targetContextId)
                            {
                                return myNode;

                            }
                            else
                            {
                                return SearchTreeForActivity(p_targetContextId, myNode);
                            }
                        }
                        else
                        {
                            return SearchTreeForActivity(p_targetContextId, myNode);
                        }
                    }
                }
            }
            return null;
        }



        private void ChangeToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (tvMain.SelectedNode != null)
            {
                string nodeText = tvMain.SelectedNode.Text;
                if (InputBox("Change Node Text", "New text", ref nodeText) == DialogResult.OK)
                {
                    tvMain.SelectedNode.Text = nodeText;
                }
            }
        }


        private void InsertToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (tvMain.SelectedNode != null)
            {
                string insertText = string.Empty;

                TreeNodeInfo selectedNodeInfo = (TreeNodeInfo)(tvMain.SelectedNode.Tag);

                if ((selectedNodeInfo == null && tvMain.SelectedNode.Text == "Empty List")
                    || selectedNodeInfo.NodeType == TreeNodeTypeEnum.AttributeFolder
                    || selectedNodeInfo.NodeType == TreeNodeTypeEnum.Element)
                {
                    if (InputBox("Insert Node Text", "New text", ref insertText) == DialogResult.OK)
                    {
                        if (selectedNodeInfo == null && tvMain.SelectedNode.Text == "Empty List")
                        {
                            TreeNode newNode = GetElementNodeForXPath(insertText);
                            if (newNode != null)
                            {
                                tvMain.Nodes.Clear();
                                tvMain.Nodes.Add(newNode);
                            }
                        }
                        else if (selectedNodeInfo.NodeType == TreeNodeTypeEnum.AttributeFolder)
                        {
                            tvMain.SelectedNode.Nodes.Add(new TreeNode(insertText)
                            { Tag = new TreeNodeInfo() { NodeType = TreeNodeTypeEnum.Attribute } });
                        }
                        else
                        {
                            TreeNode newNode = GetElementNodeForXPath(insertText);
                            if (newNode != null)
                            {
                                tvMain.SelectedNode.Nodes.Add(newNode);
                            }
                        }
                    }
                }

            }
        }


        private TreeNode GetElementNodeForXPath(string p_sourceText)
        {
            TreeNode r_node = null;

            if (!string.IsNullOrEmpty(p_sourceText))
            {
                p_sourceText = p_sourceText.Trim().ToLower();

                var elementArr = p_sourceText.Split(new[] { "//" }, StringSplitOptions.None);
                TreeNode prevNode = null;
                foreach (var thisElement in elementArr)
                {
                    if (thisElement.Trim().Length > 0)
                    {
                        var elementTagArr = thisElement.Split(new[] { "[" }, StringSplitOptions.None);
                        string elementTagName = elementTagArr[0];
                        TreeNode thisElementNode = new TreeNode(elementTagName)
                        {
                            Tag = new TreeNodeInfo()
                            {
                                NodeType = TreeNodeTypeEnum.Element,
                                BranchData = new ElementBranch()
                                {
                                    ElementName = elementTagName,
                                    ElementType = ElementTypeEnum.Unknown
                                }
                            },
                            Checked = true

                        };
                        if (prevNode == null)
                        {
                            r_node = thisElementNode;
                        }
                        else
                        {
                            prevNode.Nodes.Add(thisElementNode);
                        }
                        if (elementTagArr.Length > 1)
                        {
                            TreeNode attributeFolderNode = new TreeNode("Attributes")
                            {
                                Tag = new TreeNodeInfo()
                                {
                                    NodeType = TreeNodeTypeEnum.AttributeFolder,
                                    BranchData = new ElementBranch()
                                    {
                                        ElementName = "Attributes",
                                        ElementType = ElementTypeEnum.Unknown
                                    }
                                },
                                Checked = true
                            };
                            thisElementNode.Nodes.Add(attributeFolderNode);

                            var attributeGroupText = elementTagArr[1].Replace("]", "").Trim();
                            var attributeGroupArr = attributeGroupText.Split(new[] { "and" }, StringSplitOptions.None);
                            foreach (var thisAttribute in attributeGroupArr)
                            {
                                var attributeArr = thisAttribute.Split(new[] { "=" }, StringSplitOptions.None);
                                if (attributeArr.Length == 2)
                                {
                                    attributeFolderNode.Nodes.Add(new TreeNode(string.Format("{0}: {1}",
                                        attributeArr[0].Replace("@", string.Empty).Trim(), attributeArr[1].Replace("'", string.Empty).Trim()))
                                    {
                                        Tag = new TreeNodeInfo()
                                        {
                                            NodeType = TreeNodeTypeEnum.Attribute,
                                            BranchData = new ElementBranch()
                                            {
                                                ElementName = "Attributes",
                                                ElementType = ElementTypeEnum.Unknown
                                            }
                                        },
                                        Checked = true
                                    });

                                }
                            }
                            prevNode = thisElementNode;
                        }
                    }
                }
            }

            return r_node;
        }
    }
}

public class CustomContextMenuItemTag
{
    public TreeNodeInfo TargetNodeInfo { get; set; }

    public TreeNodeInfo SourceNodeInfo { get; set; }

    public DataGridViewRow TargetDataRowItem { get; set; }

}

