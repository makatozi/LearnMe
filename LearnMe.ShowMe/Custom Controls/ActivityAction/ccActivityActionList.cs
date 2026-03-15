using LearnMe.DefineMe;
using LearnMe.User_Controls;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace LearnMe.Custom_Controls
{
    public partial class ccActivityActionList : UserControl
    {
       // public event MessagingHandler ShowMessageRequested;
        public event ErrorHandler ShowErrorRequested;
        public event IsUpdatedHandler ReloadActionListRequested;
        public event IsUpdatedHandler BreakpointUpdated;
        public event IsUpdatedHandler ActionDisabled;
        public event IsUpdatedHandler ResizeOccured;
        public event ProcessRequestHandler TestActivityRuleRequested;
        public event ProcessRequestHandler TestActivityRuleIdentifierRequested;
        public event ProcessRequestHandler TestTabularRuleIdentifierRequested;
        public event ProcessRequestHandler TestTabularRuleTableInputRequested;

        public event IsUpdatedHandler EnsureVisibleRequested;

        private long? _executingActionSequenceNumber;
        private long? _selectedActionSequenceNumber;
        private bool _isInitialising;
        private SortedDictionary<long, Control> _ActionControlList;
        private ActivityItemContextIdentifier _ActivityContext { get; set; }

        private SortedDictionary<long, ActivityAction> _CurrentActivityActionList;

        public long? ExecutingActionSequenceNumber
        {
            get
            {
                return _executingActionSequenceNumber;
            }
        }

        //@18/01/2021 19:44
        //- after adding control to pnlmain
        //1. resize height = calculated height + 3
        //2. invoke resize occured event
        //3. repositioning controls
        //ccActivityActionItem responds by:
        //2. resize height = calculated height + 3
        //3. invoke resize occured event
        // parent ccActivityActionList responds and bubbles process back up to root

        public int CalculatedControlListHeight
        {
            get
            {
                int r_Height = 0;
                foreach (Control myControl in pnlMain.Controls)
                {
                    if (myControl is ccScalarDataAction)
                    {
                        r_Height += ((ccScalarDataAction)myControl).CalculatedHeight;
                    }
                    else if (myControl is ccActivityActionItem)
                    {
                        r_Height += ((ccActivityActionItem)myControl).CalculatedHeight;
                    }
                }
                return r_Height < 125 ? 125 : r_Height;
            }
        }


        public SortedDictionary<long, ActivityAction> ResultingActivityActionList
        {
            get
            {
                return UpdateListFromUI();
            }
        }


        public ccActivityActionList()
        {
            InitializeComponent();
        }

        public void Initialise(ActivityItemContextIdentifier p_activityContext, SortedDictionary<long, ActivityAction> p_activityActionList = null)
        {
            InitialiseControls();
            _ActivityContext = p_activityContext;
            _CurrentActivityActionList = p_activityActionList;
            if (_CurrentActivityActionList == null)
            {
                _CurrentActivityActionList = new SortedDictionary<long, ActivityAction>();
            }
            _ActionControlList = new SortedDictionary<long, Control>();
            PopulateControls();
        }

        private void InitialiseControls()
        {
            ClearControlList();
        }

        private void PopulateControls()
        {
            if (InvokeRequired)
            {
                this.Invoke(new Action(() => PopulateControls_InvokeFree()));
            }
            else
            {
                PopulateControls_InvokeFree();
            }
        }

        private void PopulateControls_InvokeFree()
        {
            ClearControlList();
            if (_CurrentActivityActionList != null && _CurrentActivityActionList.Count > 0)
            {
                int YPos = 2;

                foreach (var myActivityAction in _CurrentActivityActionList)
                {
                    if (myActivityAction.Value is ActivityScalarDataAction)
                    {
                        ccScalarDataAction ccsdDataAction = new ccScalarDataAction();
                        ccsdDataAction.Initialise(myActivityAction.Value);
                        ccsdDataAction.RemoveActionRequested += Generic_RemoveActionRequested;
                        ccsdDataAction.PositionUpdateRequested += Generic_PositionUpdateRequested;
                        ccsdDataAction.BreakpointUpdated += Generic_BreakpointUpdated;
                        ccsdDataAction.ActionDisabled += Generic_ActionDisabled;
                        ccsdDataAction.EnsureVisibleRequested += CcsdDataAction_EnsureVisibleRequested;
                        ccsdDataAction.RightMouseClicked += CcsdDataAction_RightMouseClicked;
                        pnlMain.Controls.Add(ccsdDataAction);
                        _ActionControlList.Add(myActivityAction.Key, ccsdDataAction);
                        ccsdDataAction.Height = ccsdDataAction.CalculatedHeight;
                        ccsdDataAction.Width = pnlMain.Width - 3;
                        ccsdDataAction.Location = new Point(3, YPos);
                        YPos += ccsdDataAction.Height + 3;
                    }
                    else if (myActivityAction.Value is ActivityTabularDataAction)
                    {
                        ccTabularDataActionItem cctdDataAction = new ccTabularDataActionItem();
                        cctdDataAction.Initialise(myActivityAction.Value);
                        cctdDataAction.RemoveActionRequested += Generic_RemoveActionRequested;
                        cctdDataAction.PositionUpdateRequested += Generic_PositionUpdateRequested;
                        cctdDataAction.BreakpointUpdated += Generic_BreakpointUpdated;
                        cctdDataAction.ActionDisabled += Generic_ActionDisabled;
                        cctdDataAction.EnsureVisibleRequested += CcsdDataAction_EnsureVisibleRequested;
                        cctdDataAction.RightMouseClicked += CcsdDataAction_RightMouseClicked;
                        cctdDataAction.TestTabularRuleIdentifierRequested += Generic_TestTabularRuleIdentifierRequested;
                        cctdDataAction.TestTableInputRequested += Generic_TestTabularRuleTableInputRequested;

                        pnlMain.Controls.Add(cctdDataAction);
                        _ActionControlList.Add(myActivityAction.Key, cctdDataAction);
                        cctdDataAction.Height = cctdDataAction.CalculatedHeight;
                        cctdDataAction.Width = pnlMain.Width - 3;
                        cctdDataAction.Location = new Point(3, YPos);
                        YPos += cctdDataAction.Height + 3;
                    }
                    else if (myActivityAction.Value is ActivityActionItem)
                    {
                        ccActivityActionItem ccaaActivityActionItem = new ccActivityActionItem();
                        ccaaActivityActionItem.Initialise(myActivityAction.Value);
                        ccaaActivityActionItem.RemoveActionRequested += Generic_RemoveActionRequested;
                        ccaaActivityActionItem.PositionUpdateRequested += Generic_PositionUpdateRequested;
                        ccaaActivityActionItem.BreakpointUpdated += Generic_BreakpointUpdated;
                        ccaaActivityActionItem.TestActivityRuleRequested += Generic_TestActivityRuleRequested;
                        ccaaActivityActionItem.TestActivityRuleIdentifierRequested += Generic_TestActivityRuleIdentifierRequested;
                        ccaaActivityActionItem.ResizeOccured += CcaaActivityActionItem_ResizeOccured;
                        ccaaActivityActionItem.EnsureVisibleRequested += CcaaActivityActionItem_EnsureVisibleRequested;
                        pnlMain.Controls.Add(ccaaActivityActionItem);
                        _ActionControlList.Add(myActivityAction.Key, ccaaActivityActionItem);
                        ccaaActivityActionItem.Height = ccaaActivityActionItem.CalculatedHeight;
                        ccaaActivityActionItem.Width = pnlMain.Width - 3;
                        ccaaActivityActionItem.Location = new Point(3, YPos);
                        YPos += ccaaActivityActionItem.Height + 3;
                    }
                }
            }
            if (Parent == null || Parent.Name != "tbpActivityData_ActionList")
            {
                this.Height = CalculatedControlListHeight + 3;
                ResizeOccured?.Invoke(this, null);
            }
        }

        private void CcaaActivityActionItem_ResizeOccured(object sender, CustomEventArgs e)
        {

            if (Parent == null || Parent.Name != "tbpActivityData_ActionList")
            {
                this.Height = CalculatedControlListHeight + 3;
                AdjustActionControlsPositions();
                ResizeOccured?.Invoke(sender, e);
            }
        }

        private void CcaaActivityActionItem_EnsureVisibleRequested(object sender, CustomEventArgs e)
        {
            EnsureVisibleRequested?.Invoke(sender, e);
        }

        private void CcsdDataAction_EnsureVisibleRequested(object sender, CustomEventArgs e)
        {
            if (Parent != null && Parent.Name == "tbpActivityData_ActionList")
            {
                EnsureControlVisiblity(e.ControlList);
            }
            else
            {
                EnsureVisibleRequested?.Invoke(sender, e);
            }
        }

        private void CcsdDataAction_RightMouseClicked(object sender, CustomEventArgs e)
        {
            if (EventSourceIsActionable(sender))
            {
                InitialiseActionListContextMenu();

                var eventSourceLocation = ((Control)sender).Location;

                ctxmContextMenu.Show(pnlMain, eventSourceLocation);
                _selectedActionSequenceNumber = e.Key;
            }
        }


        private bool EventSourceIsActionable(object p_sourceObject)
        {
            bool r_result = false;
            if (p_sourceObject != null)
            {
                foreach (Control thisControl in pnlMain.Controls)
                {
                    if (p_sourceObject == thisControl)
                    {
                        r_result = true;
                    }
                }
            }
            return r_result;
        }


        private void InitialiseActionListContextMenu()
        {
            tsmiMove_Position.Items.Clear();
            if (_CurrentActivityActionList != null && _CurrentActivityActionList.Count > 0)
            {
                tsmiMove_Position.Items.Add(string.Empty);
                _isInitialising = true;
                foreach (var currentKey in _CurrentActivityActionList.Keys)
                {
                    tsmiMove_Position.Items.Add(currentKey);
                }
                tsmiMove_Position.SelectedIndex = 0;
                _isInitialising = false;
            }

        }


        public void EnsureControlVisiblity(List<Control> p_controlList)
        {
            if (p_controlList != null && p_controlList.Count > 0)
            {
                var myControl = p_controlList[0];
                this.Invoke(new Action(() => Application.DoEvents()));
                this.Invoke(new Action(() => pnlMain.ScrollControlIntoView(myControl)));
                if (myControl is ccActivityActionItem)
                {
                    p_controlList.Remove(myControl);
                    ((ccActivityActionItem)myControl).EnsureControlVisiblity(p_controlList);
                }
            }
        }


        private void Generic_TestTabularRuleIdentifierRequested(object sender, CustomProcessRequestEventArgs e)
        {
            TestTabularRuleIdentifierRequested?.Invoke(sender, e);
        }

        private void Generic_TestTabularRuleTableInputRequested(object sender, CustomProcessRequestEventArgs e)
        {
            TestTabularRuleTableInputRequested?.Invoke(sender, e);
        }



        private void Generic_TestActivityRuleIdentifierRequested(object sender, CustomProcessRequestEventArgs e)
        {
            TestActivityRuleIdentifierRequested?.Invoke(sender, e);
        }

        private void Generic_TestActivityRuleRequested(object sender, CustomProcessRequestEventArgs e)
        {
            TestActivityRuleRequested?.Invoke(sender, e);
        }

        private void Generic_BreakpointUpdated(object sender, CustomEventArgs e)
        {
            BreakpointUpdated?.Invoke(sender, e);
        }
        private void Generic_ActionDisabled(object sender, CustomEventArgs e)
        {
            ActionDisabled?.Invoke(sender, e);
        }


        private void ClearControlList()
        {
            if (InvokeRequired)
            {
                this.Invoke(new Action(() => ClearControlList_InvokeFree()));
            }
            else
            {
                ClearControlList_InvokeFree();
            }
        }


        private void ClearControlList_InvokeFree()
        {
            if (_ActionControlList != null)
            {
                _ActionControlList.Clear();
            }
            foreach (Control myControl in pnlMain.Controls)
            {
                myControl.Dispose();
                pnlMain.Controls.Remove(myControl);
            }
            pnlMain.Controls.Clear();


            if (Parent == null || Parent.Name != "tbpActivityData_ActionList")
            {
                this.Height = CalculatedControlListHeight + 3;
                ResizeOccured?.Invoke(this, null);
            }
        }


        //@09:40 sun 29/11 Tyson comeback fight @ 12:30 - who won??
        //.. ind v aus odi @11:50 -who won?? (do you even remember?!?!)
        //.. at least you blew your $$ yesterday - just so you wont be distracted!!
        private SortedDictionary<long, ActivityAction> UpdateListFromUI()
        {
            SortedDictionary<long, ActivityAction> r_list = null;

            if (pnlMain.Controls.Count > 0)
            {
                r_list = new SortedDictionary<long, ActivityAction>();
                int key = 1;
                foreach (Control myControl in pnlMain.Controls)
                {
                    if (myControl is ccScalarDataAction)
                    {
                        r_list.Add(key++, ((ccScalarDataAction)myControl).ResultingActivityAction);
                    }
                    else if (myControl is ccTabularDataActionItem)
                    {
                        r_list.Add(key++, ((ccTabularDataActionItem)myControl).ResultingActivityAction);
                    }
                    else if (myControl is ccActivityActionItem)
                    {
                        r_list.Add(key++, ((ccActivityActionItem)myControl).ResultingActivityAction);
                    }
                }
            }
            return r_list;
        }

        private void Generic_PositionUpdateRequested(object sender, CustomEventArgs e)
        {
            if (InvokeRequired)
            {
                this.Invoke(new Action(() => Generic_PositionUpdateRequested_InvokeFree(sender, e)));
            }
            else
            {
                Generic_PositionUpdateRequested_InvokeFree(sender, e);
            }
        }

        private void Generic_PositionUpdateRequested_InvokeFree(object sender, CustomEventArgs e)
        {
            long? fromKey = null;
            long? toKey = null;
            switch (e.PositionUpdate)
            {
                case PositionUpdateEnum.Up:
                    {
                        if (e.Key > 1 && _CurrentActivityActionList.Count > 1 && e.Key > _CurrentActivityActionList.Keys.Min())
                        {
                            fromKey = e.Key;
                            toKey = _CurrentActivityActionList.Keys.LastOrDefault(x => x < e.Key);
                        }
                    }
                    break;
                case PositionUpdateEnum.Down:
                    {
                        if (_CurrentActivityActionList.Count > 1 && e.Key < _CurrentActivityActionList.Keys.Max())
                        {
                            fromKey = e.Key;
                            toKey = _CurrentActivityActionList.Keys.FirstOrDefault(x => x > e.Key);
                        }
                    }
                    break;
            }
            if (fromKey.HasValue && toKey.HasValue && _CurrentActivityActionList.Keys.Contains(fromKey.Value)
                && _CurrentActivityActionList.Keys.Contains(toKey.Value))
            {
                int controlFromIndex = pnlMain.Controls.IndexOf(_ActionControlList[fromKey.Value]);
                int controlToIndex = pnlMain.Controls.IndexOf(_ActionControlList[toKey.Value]);
                var saveTargetAction = _CurrentActivityActionList[fromKey.Value];
                _CurrentActivityActionList[fromKey.Value] = _CurrentActivityActionList[toKey.Value];
                _CurrentActivityActionList[toKey.Value] = saveTargetAction;
                _CurrentActivityActionList[toKey.Value].SequenceNumber = toKey.Value;
                _CurrentActivityActionList[fromKey.Value].SequenceNumber = fromKey.Value;

                Control saveTargetControl = _ActionControlList[fromKey.Value];
                _ActionControlList[fromKey.Value] = _ActionControlList[toKey.Value];
                _ActionControlList[toKey.Value] = saveTargetControl;

                pnlMain.Controls.SetChildIndex(_ActionControlList[fromKey.Value], controlFromIndex);
                pnlMain.Controls.SetChildIndex(_ActionControlList[toKey.Value], controlToIndex);
                if (_ActionControlList[fromKey.Value] is ccScalarDataAction)
                {
                    ((ccScalarDataAction)_ActionControlList[fromKey.Value]).UpdateSequenceNumber(fromKey.Value);
                }
                else if (_ActionControlList[fromKey.Value] is ccActivityActionItem)
                {
                    ((ccActivityActionItem)_ActionControlList[fromKey.Value]).UpdateSequenceNumber(fromKey.Value);
                }

                if (_ActionControlList[toKey.Value] is ccScalarDataAction)
                {
                    ((ccScalarDataAction)_ActionControlList[toKey.Value]).UpdateSequenceNumber(toKey.Value);
                }
                else if (_ActionControlList[toKey.Value] is ccActivityActionItem)
                {
                    ((ccActivityActionItem)_ActionControlList[toKey.Value]).UpdateSequenceNumber(toKey.Value);
                }
                AdjustActionControlsPositions();
            }
        }


        private void Generic_RemoveActionRequested(object sender, DefineMe.CustomEventArgs e)
        {
            if (InvokeRequired)
            {
                this.Invoke(new Action(() => Generic_RemoveActionRequested_InvokeFree(sender, e)));
            }
            else
            {
                Generic_RemoveActionRequested_InvokeFree(sender, e);
            }
        }


        private void Generic_RemoveActionRequested_InvokeFree(object sender, DefineMe.CustomEventArgs e)
        {
            if (e.Key.HasValue)
            {
                _CurrentActivityActionList.Remove(e.Key.Value);
                pnlMain.Controls.Remove(_ActionControlList[e.Key.Value]);
                _ActionControlList.Remove(e.Key.Value);
                AdjustActionControlsPositions();

                if (Parent == null || Parent.Name != "tbpActivityData_ActionList")
                {
                    this.Height = CalculatedControlListHeight + 3;
                    ResizeOccured?.Invoke(this, null);
                }
            }
        }



        private void cmdNewActivityAction_Click(object sender, EventArgs e)
        {
            ActivityItem newActivityItem = new ActivityItem()
            {
                ActivityItemContextId = new ActivityItemContextIdentifier()
            };
            long nextKey = 1;
            if (_CurrentActivityActionList.Count > 0)
            {
                nextKey = _CurrentActivityActionList.Keys.Max() + 1;
            }
            newActivityItem.ActivityItemContextId.ActivityPlanId = _ActivityContext.ActivityPlanId;
            newActivityItem.ActivityItemContextId.ActivityPlanSequenceNumber = _ActivityContext.ActivityPlanSequenceNumber;
            newActivityItem.ActivityItemContextId.ParentNestingSequenceNumber = _ActivityContext.NestingSequenceNumber;
            newActivityItem.ActivityItemContextId.ParentActionSequenceNumber = nextKey;
            newActivityItem.ActivityItemContextId.ParentActivityId = _ActivityContext.ActivityId;
            newActivityItem.ActivityItemContextId.BranchLevel = _ActivityContext.BranchLevel.HasValue
                ? _ActivityContext.BranchLevel + 1
                : 1;

            _CurrentActivityActionList.Add(nextKey, new ActivityActionItem()
            {
                ActionType = ActivityActionTypeEnum.SubActivity,
                SequenceNumber = nextKey,
                ActionActivity = newActivityItem
            });
            PopulateControls();

        }


        private void AdjustActionControlsPositions()
        {
            if (InvokeRequired)
            {
                this.Invoke(new Action(() => AdjustActionControlsPositions_InvokeFree()));
            }
            else
            {
                AdjustActionControlsPositions_InvokeFree();
            }
        }

        private void AdjustActionControlsPositions_InvokeFree()
        {
            int YPos = 2;
            foreach (Control myControl in pnlMain.Controls)
            {
                myControl.Location = new Point(3, YPos);

                if (myControl is ccScalarDataAction)
                {
                    myControl.Height = ((ccScalarDataAction)myControl).CalculatedHeight;
                }
                else if (myControl is ccActivityActionItem)
                {
                    myControl.Height = ((ccActivityActionItem)myControl).CalculatedHeight;
                }
                YPos += myControl.Height + 3;

            }
        }


        private void cmdClearActions_Click(object sender, EventArgs e)
        {
            _CurrentActivityActionList.Clear();
            PopulateControls();
        }


        internal void ShowActiveBreakpoint(BreakpointSetting p_breakpoint)
        {


        }

        private void ccActivityActionList_Resize(object sender, EventArgs e)
        {
            Application.DoEvents();
            pnlMain.Width = Width - (pnlMain.Left + 2);

            int bottomPadding = 3;
            pnlMain.Height = Height - bottomPadding - mnsMain.Height - bottomPadding;

        }

        private void tsmiInsert_ScalarAction_Click(object sender, EventArgs e)
        {
            if (_selectedActionSequenceNumber.HasValue)
            {
                long nextKey = 1;
                if (_CurrentActivityActionList.Count > 0)
                {
                    nextKey = _CurrentActivityActionList.Keys.Max() + 1;
                }

                _CurrentActivityActionList.Add(nextKey, null);

                ShiftActionListSequenceNumbers(_selectedActionSequenceNumber.Value);
                _CurrentActivityActionList[_selectedActionSequenceNumber.Value] =
                new ActivityScalarDataAction()
                {
                    ActionType = ActivityActionTypeEnum.ScalarData,
                    SequenceNumber = _selectedActionSequenceNumber.Value
                };
                PopulateControls();
            }
        }


        private void ShiftActionListSequenceNumbers(long p_selectedActionSequenceNumber, bool p_shiftOut = true)
        {
            long currentKey = p_selectedActionSequenceNumber;

            ActivityAction prevItem = null;
            while (currentKey <= _CurrentActivityActionList.Keys.Max())
            {
                if (_CurrentActivityActionList.Keys.Contains(currentKey))
                {
                    if (prevItem == null)
                    {
                        prevItem = _CurrentActivityActionList[currentKey];
                    }
                    else
                    {
                        var savedCurrentItem = _CurrentActivityActionList[currentKey];
                        prevItem.SequenceNumber = currentKey;
                        _CurrentActivityActionList[currentKey] = prevItem;
                        prevItem = savedCurrentItem;
                    }
                }
                ++currentKey;
            }

        }

        private void tsmiInsert_ActivityAction_Click(object sender, EventArgs e)
        {
            if (_selectedActionSequenceNumber.HasValue)
            {
                long nextKey = 1;
                if (_CurrentActivityActionList.Count > 0)
                {
                    nextKey = _CurrentActivityActionList.Keys.Max() + 1;
                }

                _CurrentActivityActionList.Add(nextKey, null);

                ShiftActionListSequenceNumbers(_selectedActionSequenceNumber.Value);

                ActivityItem newActivityItem = new ActivityItem()
                {
                    ActivityItemContextId = new ActivityItemContextIdentifier()
                };

                newActivityItem.ActivityItemContextId.ActivityPlanId = _ActivityContext.ActivityPlanId;
                newActivityItem.ActivityItemContextId.ActivityPlanSequenceNumber = _ActivityContext.ActivityPlanSequenceNumber;
                newActivityItem.ActivityItemContextId.ParentNestingSequenceNumber = _ActivityContext.NestingSequenceNumber;
                newActivityItem.ActivityItemContextId.ParentActionSequenceNumber = _selectedActionSequenceNumber.Value;
                newActivityItem.ActivityItemContextId.ParentActivityId = _ActivityContext.ActivityId;
                newActivityItem.ActivityItemContextId.BranchLevel = _ActivityContext.BranchLevel.HasValue
                    ? _ActivityContext.BranchLevel + 1
                    : 1;

                _CurrentActivityActionList[_selectedActionSequenceNumber.Value] = new ActivityActionItem()
                {
                    ActionType = ActivityActionTypeEnum.SubActivity,
                    SequenceNumber = _selectedActionSequenceNumber.Value,
                    ActionActivity = newActivityItem
                };
                PopulateControls();
            }
        }

        private void tsmiMove_Top_Click(object sender, EventArgs e)
        {
            if (_selectedActionSequenceNumber.HasValue)
            {
                MoveListItem(_selectedActionSequenceNumber.Value, _CurrentActivityActionList.Keys.Min());
            }
        }


        private void MoveListItem(long p_fromKey, long p_toKey)
        {
            var savedFromItem = _CurrentActivityActionList[p_fromKey];
            if (p_fromKey < p_toKey)
            {
                long currentKey = p_fromKey;

                long? prevKey = null;
                while (currentKey <= p_toKey)
                {
                    if (_CurrentActivityActionList.Keys.Contains(currentKey))
                    {
                        if (prevKey != null)
                        {
                            _CurrentActivityActionList[prevKey.Value] = _CurrentActivityActionList[currentKey];
                            _CurrentActivityActionList[prevKey.Value].SequenceNumber = prevKey.Value;
                        }
                        prevKey = currentKey;
                    }
                    ++currentKey;
                }
            }
            else
            {
                long currentKey = p_fromKey;

                long? prevKey = null;
                while (currentKey >= p_toKey)
                {
                    if (_CurrentActivityActionList.Keys.Contains(currentKey))
                    {
                        if (prevKey != null)
                        {
                            _CurrentActivityActionList[prevKey.Value] = _CurrentActivityActionList[currentKey];
                            _CurrentActivityActionList[prevKey.Value].SequenceNumber = prevKey.Value;
                        }
                        prevKey = currentKey;
                    }
                    --currentKey;
                }
            }
            _CurrentActivityActionList[p_toKey] = savedFromItem;
            savedFromItem.SequenceNumber = p_toKey;

            PopulateControls();
        }

        private void tsmiMove_Bottom_Click(object sender, EventArgs e)
        {
            if (_selectedActionSequenceNumber.HasValue)
            {
                MoveListItem(_selectedActionSequenceNumber.Value, _CurrentActivityActionList.Keys.Max());
            }
        }

        private void tsmiMove_Position_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (!_isInitialising && _selectedActionSequenceNumber.HasValue && !string.IsNullOrEmpty(tsmiMove_Position.SelectedItem.ToString()))
            {
                MoveListItem(_selectedActionSequenceNumber.Value, (int)tsmiMove_Position.SelectedItem);
                ctxmContextMenu.Hide();
            }
        }

        private void tsmiReload_Click(object sender, EventArgs e)
        {
            ReloadActionListRequested?.Invoke(sender, null);

        }

        private void tsmiClear_Click(object sender, EventArgs e)
        {
            _CurrentActivityActionList.Clear();
            PopulateControls();

        }

        private void tsmiActionList_Add_ScalarAction_Click(object sender, EventArgs e)
        {
            long nextKey = 1;
            if (_CurrentActivityActionList.Count > 0)
            {
                nextKey = _CurrentActivityActionList.Keys.Max() + 1;
            }

            _CurrentActivityActionList.Add(nextKey,
                new ActivityScalarDataAction()
                {
                    ActionType = ActivityActionTypeEnum.ScalarData,
                    SequenceNumber = nextKey
                });
            PopulateControls();
        }

        private void tsmiActionList_Add_ActivityAction_Click(object sender, EventArgs e)
        {
            ActivityItem newActivityItem = new ActivityItem()
            {
                ActivityItemContextId = new ActivityItemContextIdentifier()
            };
            long nextKey = 1;
            if (_CurrentActivityActionList.Count > 0)
            {
                nextKey = _CurrentActivityActionList.Keys.Max() + 1;
            }
            newActivityItem.ActivityItemContextId.ActivityPlanId = _ActivityContext.ActivityPlanId;
            newActivityItem.ActivityItemContextId.ActivityPlanSequenceNumber = _ActivityContext.ActivityPlanSequenceNumber;
            newActivityItem.ActivityItemContextId.ParentNestingSequenceNumber = _ActivityContext.NestingSequenceNumber;
            newActivityItem.ActivityItemContextId.ParentActionSequenceNumber = nextKey;
            newActivityItem.ActivityItemContextId.ParentActivityId = _ActivityContext.ActivityId;
            newActivityItem.ActivityItemContextId.BranchLevel = _ActivityContext.BranchLevel.HasValue
                ? _ActivityContext.BranchLevel + 1
                : 1;

            _CurrentActivityActionList.Add(nextKey, new ActivityActionItem()
            {
                ActionType = ActivityActionTypeEnum.SubActivity,
                SequenceNumber = nextKey,
                ActionActivity = newActivityItem
            });
            PopulateControls();
        }

        private void tsmiDelete_Click(object sender, EventArgs e)
        {
            if (_selectedActionSequenceNumber.HasValue)
            {
                Generic_RemoveActionRequested(sender, new CustomEventArgs() { Key = _selectedActionSequenceNumber });
            }
        }

        private void ctxmContextMenu_Opening(object sender, CancelEventArgs e)
        {

        }

        private void tsmiInsert_TabularAction_Click(object sender, EventArgs e)
        {
            if (_selectedActionSequenceNumber.HasValue)
            {
                long nextKey = 1;
                if (_CurrentActivityActionList.Count > 0)
                {
                    nextKey = _CurrentActivityActionList.Keys.Max() + 1;
                }

                _CurrentActivityActionList.Add(nextKey, null);

                ShiftActionListSequenceNumbers(_selectedActionSequenceNumber.Value);
                _CurrentActivityActionList[_selectedActionSequenceNumber.Value] =
                new ActivityTabularDataAction()
                {
                    ActionType = ActivityActionTypeEnum.TabularData,
                    SequenceNumber = _selectedActionSequenceNumber.Value
                };
                PopulateControls();
            }
        }
    }
}
