using LearnMe.DefineMe;
using LearnMe.DefineMe.AlgorithmBuilder;
using LearnMe.DefineMe.Data;
using LearnMe.DefineMe.Execution_Trace;
using LearnMe.DefineMe.Rule;
using LearnMe.DriveMe.Betting;
using LearnMe.HepMe;
using LearnMe.InformMe;
using LearnMe.PersistMe;
using OpenQA.Selenium;
using OpenQA.Selenium.DevTools.V143.Debugger;
using OpenQA.Selenium.Interactions;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Xml;
using System.Xml.Linq;


namespace LearnMe.DriveMe
{

    public class InteractionCapsule
    {
        public string ContextId { get; set; }

        public dynamic TargetWebElement { get; set; }
        public string WebElementId { get; set; }

        public string AttributeValue { get; set; }

        public GeneralAlert AssociatedAlert { get; set; }

        public PostAlertReactionEnum AlertReaction { get; set; }

        public ElementTypeEnum ElementType { get; set; }

    }

    internal class InteractionRequest
    {
        public DataItem TargetItem { get; set; }
        public InteractionRequestTypeEnum RequestType { get; set; }

        public ElementAttributeSpecification AttributeRequested { get; set; }
        public ElementPropertyEnum PropertyRequested { get; set; }

        public string XPathSearchText { get; set; }
        public string TextToSetOrSelect { get; set; }

        public SpecialKeysEnum SpecialKeyToSend { get; set; }

        public int? SecondsToWait { get; set; }

        public int? InteractionLatencyInSeconds { get; set; }

        public bool CheckForAlerts = true;

        public Guid? ActivityExecutionContextId { get; set; }

    }

    public class JourneyResumption
    {
        internal InteractionCapsule ScopeDefinition { get; set; }
    }

    internal enum InteractionRequestTypeEnum
    {
        ClickToSelect,
        FindSingleElement,
        FindElements,
        SendText,
        SelectBeforeSendText,
        SendSpecialKeys,
        SendClick,
        GetAttribute,
        GetProperty,
        SelectDropDownItem,
        ReadStandardSelectBoxSelectedValue,
        ReadStandardTextAreaValue,
        RefreshPage
    }

    public enum JourneyDirectiveEnum
    {
        Unset,
        Proceed,
        Halt,
        Exit
    }

    public enum DriverStatusEnum
    {
        Processing,
        Paused,
        Idle
    }


    internal class InteractionResult
    {
        public bool IsSuccess { get; set; }
        public string ErrorMessage { get; set; }

        public bool IsTimeout { get; set; }

        public List<InteractionCapsule> CapsuleList { get; set; }

        public string PageElementAttributeValue { get; set; }

        public dynamic PageElementPropertyValue { get; set; }

        public InteractionResult()
        {
            IsSuccess = true;
        }

    }

    public class ActivityPath
    {
        public string PageURL { get; set; }

        public string ActivityXPath { get; set; }

        public ActivityRule ActvityRuleDetail { get; set; }
    }


    public abstract class BabyDriver
    {
        public event ErrorHandler ErrorOccured;
        public event ThreadProcessingCompleteHandler TripAborted;
        public event AutomationHandler ActionCompleted;
        public event AutomationHandler ItemProcessingStarted;
        public event AutomationHandler BreakpointHit;
        public event AutomationHandler TripPaused;
        public event AutomationHandler TripResumed;

        private delegate List<DataItem> GetInputIdentifiers();

        public JourneyDirectiveEnum _JourneyDirective = JourneyDirectiveEnum.Unset;

        public DriverStatusEnum _DriverStatus = DriverStatusEnum.Idle;

        protected InteractionCapsule _CurrentEffectiveScope = null;

        protected Stack<ActivityPath> _ActivityPathHistory = new Stack<ActivityPath>();

        public InteractionCapsule CurrentEffectiveScope
        {
            get
            {
                return _CurrentEffectiveScope;
            }
        }
        public abstract DriverResult Navigate(string p_path);


        public abstract DriverResult Close();


        public abstract DriverResult ProcessNavigation(Navigation p_navigation);

        
        public abstract DriverResult GetScreenshot();


        public abstract DriverResult GetPageSource();


        public abstract DriverResult GetCurrentURL();



        public abstract DriverResult HighlightElement(ElementBranch p_elementBranch);


        public abstract DriverResult Quit();


        internal abstract InteractionResult FindPageElements(InteractionRequest p_requestDetails);

        internal abstract InteractionResult FindSinglePageElement(InteractionRequest p_requestDetails);

        internal abstract InteractionResult ProcessInteractionRequest(InteractionRequest p_requestDetails, bool IsRetry = false);

        internal abstract void UpdateWebElement(InteractionCapsule p_webElement);

        internal abstract void ScrollElementIntoView(InteractionCapsule p_webElement);

        public abstract InteractionCapsule GetLastValidActivityScope();

        internal void NotifyActionCompleted(DriverResult p_stepResult)
        {
            ActionCompleted?.Invoke(this, new CustomAutomationEventArgs() { ExecutionResult = p_stepResult });
        }

        internal void CheckJourneyFlags()
        {
            switch (_JourneyDirective)
            {
                case JourneyDirectiveEnum.Halt:
                    {
                        throw new HaltJourneyException();
                    }
                    break;
                case JourneyDirectiveEnum.Exit:
                    {
                        throw new ExitJourneyException();
                    }
                    break;
            }
        }


        public DriverResult PerformActivityPlan(ActivityPlan p_activityPlan, ExecutionModeEnum p_executionMode, OperationConfig p_operationConfig)
        {
            DriverResult r_result = new DriverResult();
            ProcessingActionStep myTraceInfo = new ProcessingActionStep()
            {
                MethodName = string.Format("PerformActivityPlan (activity plan={0})", p_activityPlan.Title),
            };
            try
            {

                ExecutionTraceIM.CreateProcessingTraceStep(myTraceInfo, string.Format("Start"));

                if (p_activityPlan.ActivityList != null)
                {
                    p_operationConfig.DataTagList = GetActivityPlanTagList(p_activityPlan);
                    DriverResult myResult = null;
                    ActivityItem myResolvedActivityItem = null;
                    foreach (var myActivityItem in p_activityPlan.ActivityList.OrderBy(x => x.ActivityItemContextId.ActivityPlanSequenceNumber))
                    {
                        myResolvedActivityItem = myActivityItem;
                        if (myActivityItem.ActivityItemType == ActivityItemTypeEnum.Activity_Unresolved)
                        {
                            myResolvedActivityItem = ActivityIM.GetActivity(myActivityItem.ActivityItemContextId);
                        }
                        else if (myActivityItem.ActivityItemType == ActivityItemTypeEnum.ActivitySwitch_Unresolved)
                        {
                            myResolvedActivityItem = ActivityIM.GetActivitySwitch(myActivityItem.ActivityItemContextId);
                            myResolvedActivityItem.ExecutionContextId = ExecutionTraceIM.CreateExecutionTraceContext(myActivityItem.ActivityItemContextId);
                        }
                        if (myResolvedActivityItem.ActivityItemType == ActivityItemTypeEnum.ActivitySwitch)
                        {
                            myResult = PerformActivitySwitch(null, myResolvedActivityItem.EffectiveActivitySwitch,
                                p_executionMode, p_operationConfig, myResolvedActivityItem.ExecutionContextId);
                        }
                        else
                        {
                            myResult = PerformActivity(null, myActivityItem, null, new ExecutionDetail { ExecutionMode = p_executionMode }, p_operationConfig);
                        }
                        if (myResult == null || !myResult.IsSuccess)
                        {
                            r_result.IsSuccess = false;
                            r_result.ErrorMessage = myResult.ErrorMessage;

                            break;
                        }
                    }
                    //if only login is performed then commence manual automation [21/04/24]
                    if (p_activityPlan.ActivityList.Count == 2 && p_activityPlan.ActivityList[0].Title == "Home Page")
                    {
                        //PerformRacingStrategy(p_operationConfig);
                        PerformSportBettingStrategy(p_operationConfig);
                    }

                }
            }
            catch (HaltJourneyException ex)
            {
                r_result.IsSuccess = false;
                r_result.ErrorMessage = ex.Message;
                ExecutionTraceIM.CreateProcessingTraceStep(myTraceInfo, string.Format("Exception thrown: {0}", ex.Message));
            }
            catch (Exception ex)
            {
                r_result.IsSuccess = false;
                r_result.ErrorMessage = ex.Message;
                ExecutionTraceIM.CreateProcessingTraceStep(myTraceInfo, string.Format("Exception thrown: {0}", ex.Message));

            }
            ExecutionTraceIM.CreateProcessingTraceStep(myTraceInfo, string.Format("End"));

            return r_result;
        }


        private void PerformRacingStrategy(OperationConfig p_operationConfig)
        {
            /* while true
             * if current balance is < min bet
             * wait for 5 mins
             * else
             * get next race
             * determine bet to be placed
             * if we do then place the bet and record it
             * end if
             * return to home page
             * loop
             */
            const double _MinBalanceForBetting = 1;
            const double _MaxAllowanceForBetting = 30;

            const int _maxBalanceRetry = 5;
            const int _MinEmailUpdateInterval = 1;
            List<string> processedEventIds = new List<string>();
            double? openingBalance = null;

            p_operationConfig.IsStrategicPauseEnabled = false;
            var homePageActivity = ActivityIM.GetActivity(new ActivityItemContextIdentifier { ActivityId = 41 });
            var accountInformationActivity = ActivityIM.GetActivity(new ActivityItemContextIdentifier { ActivityId = 46 });
            var selectRacingEventActivity = ActivityIM.GetActivity(new ActivityItemContextIdentifier { ActivityId = 43 });
            var placeBetActivity = ActivityIM.GetActivity(new ActivityItemContextIdentifier { ActivityId = 44 });
            var confirmRacingBetActivity = ActivityIM.GetActivity(new ActivityItemContextIdentifier { ActivityId = 45 });

            homePageActivity.EffectiveActivity.FunctionalData = new ActivityFunctionalData();

            accountInformationActivity.EffectiveActivity.FunctionalData = new ActivityFunctionalData();
            ActivityScalarDataAction getCurrentBalanceAction = new ActivityScalarDataAction();
            getCurrentBalanceAction.ActionType = ActivityActionTypeEnum.ScalarData;
            getCurrentBalanceAction.ProcessMode = ProcessModeEnum.Read;
            getCurrentBalanceAction.SequenceNumber = 1;
            getCurrentBalanceAction.IsEnabled = true;
            getCurrentBalanceAction.ActionDataTag = new DataItemTag()
            {
                MyDataItem = new DataItem()
                {
                    ElementIdentifierDetail = new ElementIdentifierKey()
                    {
                        ElementIdentifier = "current balance"
                    }
                }
            };
            getCurrentBalanceAction.DataRequested.Add(new DataItemTag()
            {
                ElementRequestType = ElementRequestTypeEnum.Value,
                TagName = "AccountInformation.CurrentBalance",
                MyDataItem = new DataItem()
                {
                    ElementIdentifierDetail = new ElementIdentifierKey()
                    {
                        ElementIdentifier = "current balance"
                    }

                }
            });
            accountInformationActivity.EffectiveActivity.FunctionalData.ActionList = new SortedDictionary<long, ActivityAction>
                        {
                            { 1, getCurrentBalanceAction }
                        };

            selectRacingEventActivity.EffectiveActivity.FunctionalData = new ActivityFunctionalData();
            //setup racing event activity
            ActivityTabularDataAction racingEventTabularDataAction = new ActivityTabularDataAction();
            racingEventTabularDataAction.ActionType = ActivityActionTypeEnum.TabularData;
            racingEventTabularDataAction.ProcessMode = ProcessModeEnum.Read;
            racingEventTabularDataAction.SequenceNumber = 1;
            racingEventTabularDataAction.IsEnabled = true;
            racingEventTabularDataAction.TabularActionConfigInfo = new TabularActionConfig()
            {
                TableIdentifier = "next-to-jump"
            };
            racingEventTabularDataAction.DataRequested.Add(new DataItemTag()
            {
                ElementRequestType = ElementRequestTypeEnum.Value,
                TagName = "RacingEvent.NextToJump",
                MyDataItem = new DataItem()
                {
                    ElementIdentifierDetail = new ElementIdentifierKey()
                    {
                        ElementIdentifier = "next-to-jump"
                    }

                }
            });
            selectRacingEventActivity.EffectiveActivity.FunctionalData.ActionList = new SortedDictionary<long, ActivityAction>
                        {
                            { 1, racingEventTabularDataAction }
                        };

            placeBetActivity.EffectiveActivity.FunctionalData = new ActivityFunctionalData();
            //setup place bet activity
            ActivityTabularDataAction placeBetTabularDataAction_default = new ActivityTabularDataAction();
            placeBetTabularDataAction_default.ActionType = ActivityActionTypeEnum.TabularData;
            placeBetTabularDataAction_default.ProcessMode = ProcessModeEnum.Read;
            placeBetTabularDataAction_default.SequenceNumber = 1;
            placeBetTabularDataAction_default.IsEnabled = true;
            placeBetTabularDataAction_default.TabularActionConfigInfo = new TabularActionConfig()
            {
                TableIdentifier = "race"
            };
            ActivityScalarDataAction selectViewOptionAction = new ActivityScalarDataAction();
            selectViewOptionAction.ActionType = ActivityActionTypeEnum.ScalarData;
            selectViewOptionAction.SequenceNumber = 2;
            selectViewOptionAction.IsEnabled = true;
            selectViewOptionAction.ActionDataTag = new DataItemTag()
            {
                MyDataItem = new DataItem()
                {
                    ElementIdentifierDetail = new ElementIdentifierKey()
                    {
                        ElementIdentifier = "racing view options"
                    }
                }
            };
            ActivityTabularDataAction placeBetTabularDataAction_AlteredView = new ActivityTabularDataAction();
            placeBetTabularDataAction_AlteredView.ActionType = ActivityActionTypeEnum.TabularData;
            placeBetTabularDataAction_AlteredView.ProcessMode = ProcessModeEnum.Read;
            placeBetTabularDataAction_AlteredView.SequenceNumber = 3;
            placeBetTabularDataAction_AlteredView.IsEnabled = true;
            placeBetTabularDataAction_AlteredView.TabularActionConfigInfo = new TabularActionConfig()
            {
                TableIdentifier = ""
            };
            placeBetActivity.EffectiveActivity.FunctionalData.ActionList = new SortedDictionary<long, ActivityAction>
                        {
                            { 1, placeBetTabularDataAction_default },  { 2, selectViewOptionAction },  { 3, placeBetTabularDataAction_AlteredView }
                        };



            ActivityScalarDataAction inputStakeAction = new ActivityScalarDataAction();
            inputStakeAction.ActionType = ActivityActionTypeEnum.ScalarData;
            inputStakeAction.SequenceNumber = 1;
            inputStakeAction.IsEnabled = true;
            inputStakeAction.ActionDataTag = new DataItemTag()
            {
                MyDataItem = new DataItem()
                {
                    ElementIdentifierDetail = new ElementIdentifierKey()
                }
            };
            inputStakeAction.DataRequested.Add(new DataItemTag()
            {
                ElementRequestType = ElementRequestTypeEnum.IsExists,
                TagName = "PlaceBet.BetOffer_WinBoost",
                MyDataItem = new DataItem()
                {
                    ElementIdentifierDetail = new ElementIdentifierKey()
                    {
                        ElementIdentifier = "win boost"
                    }
                }
            });
            inputStakeAction.DataRequested.Add(new DataItemTag()
            {
                ElementRequestType = ElementRequestTypeEnum.IsExists,
                TagName = "PlaceBet.BetOffer_MoneyBackRun2nd",
                MyDataItem = new DataItem()
                {
                    ElementIdentifierDetail = new ElementIdentifierKey()
                    {
                        ElementIdentifier = "money back - run 2nd"
                    }

                }
            });
            inputStakeAction.DataRequested.Add(new DataItemTag()
            {
                ElementRequestType = ElementRequestTypeEnum.IsExists,
                TagName = "PlaceBet.BetOffer_PlaceBoost",
                MyDataItem = new DataItem()
                {
                    ElementIdentifierDetail = new ElementIdentifierKey()
                    {
                        ElementIdentifier = "place boost"
                    }
                }
            });

            ActivityActionSwitchingAction bettingWinOfferConditionalAction = new ActivityActionSwitchingAction();
            bettingWinOfferConditionalAction.ActionType = ActivityActionTypeEnum.Switch;
            bettingWinOfferConditionalAction.SequenceNumber = 2;
            bettingWinOfferConditionalAction.IsEnabled = true;
            bettingWinOfferConditionalAction.ValidatingCriteria = new Condition
            {

                LeftOperand = new Operand
                {
                    MyDataTag = new DataItemTag
                    {
                        TagName = "BetSelection.BetType"
                    },
                    OperandType = OperandTypeEnum.GlobalDataItem
                },
                Operator = LogicalOperatorEnum.Contains,
                RightOperand = new Operand
                {
                    MyDataTag = new DataItemTag
                    {
                        MyDataItem = new DataItem
                        {
                            ScalarValue = new ScalarData
                            {
                                TextValue = "win"
                            }
                        }
                    },
                    OperandType = OperandTypeEnum.Literal
                }
            };

            ActivityActionSwitchingAction bettingWinBoostOfferConditionalAction = new ActivityActionSwitchingAction();
            bettingWinBoostOfferConditionalAction.ActionType = ActivityActionTypeEnum.Switch;
            bettingWinBoostOfferConditionalAction.SequenceNumber = 4;
            bettingWinBoostOfferConditionalAction.IsEnabled = true;
            bettingWinBoostOfferConditionalAction.ValidatingCriteria = new Condition
            {
                LeftOperand = new Operand
                {
                    MyDataTag = new DataItemTag
                    {
                        TagName = "PlaceBet.BetOffer_WinBoost"
                    },
                    OperandType = OperandTypeEnum.GlobalDataItem
                },
                Operator = LogicalOperatorEnum.Exists,
            };


            ActivityScalarDataAction clickWinBoostOfferAction = new ActivityScalarDataAction();
            clickWinBoostOfferAction.ActionType = ActivityActionTypeEnum.ScalarData;
            clickWinBoostOfferAction.SequenceNumber = 2;
            clickWinBoostOfferAction.IsEnabled = true;
            clickWinBoostOfferAction.ActionDataTag = new DataItemTag()
            {
                TagName = "PlaceBet.BetOffer_WinBoost"
            };


            ActivityActionSwitchingAction bettingWinMoneyBackRun2ndOfferConditionalAction = new ActivityActionSwitchingAction();
            bettingWinMoneyBackRun2ndOfferConditionalAction.ActionType = ActivityActionTypeEnum.Switch;
            bettingWinMoneyBackRun2ndOfferConditionalAction.SequenceNumber = 4;
            bettingWinMoneyBackRun2ndOfferConditionalAction.IsEnabled = true;
            bettingWinMoneyBackRun2ndOfferConditionalAction.ValidatingCriteria = new Condition
            {
                LeftOperand = new Operand
                {
                    MyDataTag = new DataItemTag
                    {
                        TagName = "PlaceBet.BetOffer_MoneyBackRun2nd"
                    },
                    OperandType = OperandTypeEnum.GlobalDataItem
                },
                Operator = LogicalOperatorEnum.Exists,
            };

            ActivityScalarDataAction clickWinMoneyBack2ndBettingOfferAction = new ActivityScalarDataAction();
            clickWinMoneyBack2ndBettingOfferAction.ActionType = ActivityActionTypeEnum.ScalarData;
            clickWinMoneyBack2ndBettingOfferAction.SequenceNumber = 2;
            clickWinMoneyBack2ndBettingOfferAction.IsEnabled = true;
            clickWinMoneyBack2ndBettingOfferAction.ActionDataTag = new DataItemTag()
            {
                TagName = "PlaceBet.BetOffer_MoneyBackRun2nd"
            };

            bettingWinBoostOfferConditionalAction.TruePath = new SortedDictionary<int, ActivityAction>
                        {
                            {1, clickWinBoostOfferAction }
                        };
            bettingWinBoostOfferConditionalAction.FalsePath = new SortedDictionary<int, ActivityAction>
                        {
                            {1, bettingWinMoneyBackRun2ndOfferConditionalAction }
                        };

            bettingWinMoneyBackRun2ndOfferConditionalAction.TruePath = new SortedDictionary<int, ActivityAction>
                        {
                            {1, clickWinMoneyBack2ndBettingOfferAction }
                        };

            ActivityActionSwitchingAction bettingPlaceOfferConditionalAction = new ActivityActionSwitchingAction();
            bettingPlaceOfferConditionalAction.ActionType = ActivityActionTypeEnum.Switch;
            bettingPlaceOfferConditionalAction.SequenceNumber = 4;
            bettingPlaceOfferConditionalAction.IsEnabled = true;
            bettingPlaceOfferConditionalAction.ValidatingCriteria = new Condition
            {
                LeftOperand = new Operand
                {
                    OperandType = OperandTypeEnum.Condition,
                    MyCondition = new Condition
                    {
                        LeftOperand = new Operand
                        {
                            MyDataTag = new DataItemTag
                            {
                                TagName = "BetSelection.BetType"
                            },
                            OperandType = OperandTypeEnum.GlobalDataItem
                        },
                        Operator = LogicalOperatorEnum.Contains,
                        RightOperand = new Operand
                        {
                            MyDataTag = new DataItemTag
                            {
                                MyDataItem = new DataItem
                                {
                                    ScalarValue = new ScalarData
                                    {
                                        TextValue = "place"
                                    }
                                }
                            },
                            OperandType = OperandTypeEnum.Literal
                        }
                    }
                },
                Operator = LogicalOperatorEnum.And,
                RightOperand = new Operand
                {
                    OperandType = OperandTypeEnum.Condition,
                    MyCondition = new Condition
                    {
                        LeftOperand = new Operand
                        {
                            MyDataTag = new DataItemTag
                            {
                                TagName = "PlaceBet.BetOffer_PlaceBoost"
                            },
                            OperandType = OperandTypeEnum.GlobalDataItem
                        },
                        Operator = LogicalOperatorEnum.Exists,
                    }
                }
            };

            ActivityScalarDataAction clickPlaceBettingOfferAction = new ActivityScalarDataAction();
            clickPlaceBettingOfferAction.ActionType = ActivityActionTypeEnum.ScalarData;
            clickPlaceBettingOfferAction.SequenceNumber = 2;
            clickPlaceBettingOfferAction.IsEnabled = true;
            clickPlaceBettingOfferAction.ActionDataTag = new DataItemTag()
            {
                TagName = "PlaceBet.BetOffer_PlaceBoost"
            };

            bettingPlaceOfferConditionalAction.TruePath = new SortedDictionary<int, ActivityAction>
                        {
                            {1, clickPlaceBettingOfferAction }
                        };

            bettingWinOfferConditionalAction.TruePath = new SortedDictionary<int, ActivityAction>
                        {
                            {1, bettingWinBoostOfferConditionalAction }
                        };
            bettingWinOfferConditionalAction.FalsePath = new SortedDictionary<int, ActivityAction>
                        {
                            {1, bettingPlaceOfferConditionalAction }
                        };

            ActivityScalarDataAction clickContinueAction = new ActivityScalarDataAction();
            clickContinueAction.ActionType = ActivityActionTypeEnum.ScalarData;
            clickContinueAction.SequenceNumber = 3;
            clickContinueAction.IsEnabled = true;
            clickContinueAction.ActionDataTag = new DataItemTag()
            {
                MyDataItem = new DataItem()
                {
                    ElementIdentifierDetail = new ElementIdentifierKey()
                    {
                        ElementIdentifier = "continue"
                    }
                }
            };


            ActivityScalarDataAction readErrorMessageAction = new ActivityScalarDataAction();
            readErrorMessageAction.ActionType = ActivityActionTypeEnum.ScalarData;
            readErrorMessageAction.SequenceNumber = 4;
            readErrorMessageAction.IsEnabled = true;
            readErrorMessageAction.ActionDataTag = new DataItemTag()
            {
                MyDataItem = new DataItem()
                {
                    ElementIdentifierDetail = new ElementIdentifierKey()
                    {
                        ElementIdentifier = "error message"
                    }
                }
            };
            readErrorMessageAction.DataRequested.Add(new DataItemTag()
            {
                ElementRequestType = ElementRequestTypeEnum.Value,
                TagName = "PlaceBet.ErrorMessage",
                MyDataItem = new DataItem()
                {
                    ElementIdentifierDetail = new ElementIdentifierKey()
                    {
                        ElementIdentifier = "error message"
                    }

                }
            });

            ActivityActionSwitchingAction eventClosedConditionalAction = new ActivityActionSwitchingAction();
            eventClosedConditionalAction.ActionType = ActivityActionTypeEnum.Switch;
            eventClosedConditionalAction.SequenceNumber = 5;
            eventClosedConditionalAction.IsEnabled = true;
            eventClosedConditionalAction.ValidatingCriteria = new Condition
            {
                LeftOperand = new Operand
                {
                    MyDataTag = new DataItemTag
                    {
                        TagName = "PlaceBet.ErrorMessage"
                    },
                    OperandType = OperandTypeEnum.GlobalDataItem
                },
                Operator = LogicalOperatorEnum.Contains,
                RightOperand = new Operand
                {
                    MyDataTag = new DataItemTag
                    {
                        MyDataItem = new DataItem
                        {
                            ScalarValue = new ScalarData
                            {
                                TextValue = "closed"
                            }
                        }
                    },
                    OperandType = OperandTypeEnum.Literal
                }
            };

            ActivityScalarDataAction clickCancelBets = new ActivityScalarDataAction();
            clickCancelBets.ActionType = ActivityActionTypeEnum.ScalarData;
            clickCancelBets.ProcessMode = ProcessModeEnum.Input;
            clickCancelBets.SequenceNumber = 1;
            clickCancelBets.IsEnabled = true;
            clickCancelBets.ActionDataTag = new DataItemTag()
            {
                MyDataItem = new DataItem()
                {
                    ElementIdentifierDetail = new ElementIdentifierKey()
                    {
                        ElementIdentifier = "clear bets"
                    }
                }
            };
            ActivityScalarDataAction clickConfirmBetsAction = new ActivityScalarDataAction();
            clickConfirmBetsAction.ActionType = ActivityActionTypeEnum.ScalarData;
            clickConfirmBetsAction.SequenceNumber = 1;
            clickConfirmBetsAction.IsEnabled = true;
            clickConfirmBetsAction.ActionDataTag = new DataItemTag()
            {
                MyDataItem = new DataItem()
                {
                    ElementIdentifierDetail = new ElementIdentifierKey()
                    {
                        ElementIdentifier = "confirm bets"
                    }
                }
            };
            ActivityScalarDataAction clickDoneAction = new ActivityScalarDataAction();
            clickDoneAction.ActionType = ActivityActionTypeEnum.ScalarData;
            clickDoneAction.SequenceNumber = 2;
            clickDoneAction.IsEnabled = true;
            clickDoneAction.ActionDataTag = new DataItemTag()
            {
                MyDataItem = new DataItem()
                {
                    ElementIdentifierDetail = new ElementIdentifierKey()
                    {
                        ElementIdentifier = "done"
                    }
                }
            };

            eventClosedConditionalAction.TruePath = new SortedDictionary<int, ActivityAction>
                        {
                            {1, clickCancelBets }
                        };

            eventClosedConditionalAction.FalsePath = new SortedDictionary<int, ActivityAction>
                        {
                            {1, clickConfirmBetsAction },  {2, clickDoneAction }
                        };

            confirmRacingBetActivity.EffectiveActivity.FunctionalData = new ActivityFunctionalData()
            {
                ActionList = new SortedDictionary<long, ActivityAction>()
                            {
                                { 1, inputStakeAction }, {2, bettingWinOfferConditionalAction }, { 3, clickContinueAction }, { 4, readErrorMessageAction }, { 5, eventClosedConditionalAction }
                            }
            };

            var genericExecutionDetail = new ExecutionDetail() { ExecutionMode = ExecutionModeEnum.Normal };

            double currentBalance = 0;
            bool okToProceed = true;
            DateTime? lastEmailTimeStamp = null;
            decimal betFactor = 0.05m;
            while (okToProceed)
            {
                if (lastEmailTimeStamp == null)
                {
                    EmailHelper.SendEmail("Activities have commenced", "Commenced Activities");
                }
                else
                {
                    if ((DateTime.Now - lastEmailTimeStamp.Value).TotalMinutes >= _MinEmailUpdateInterval)
                    {
                        EmailHelper.SendEmail($"Current balance : ${currentBalance}\nTotal bets placed : {processedEventIds.Count}");
                    }
                }

                //refresh home page element
                homePageActivity.InitialiseActions();
                PerformActivity(null, homePageActivity, null, genericExecutionDetail, p_operationConfig);

                //get current balance
                int balanceRetry = 0;
                do
                {
                    //refresh the page before getting current balance

                    ProcessInteractionRequest(new InteractionRequest()
                    {
                        RequestType = InteractionRequestTypeEnum.RefreshPage
                    });

                    accountInformationActivity.InitialiseActions();
                    PerformActivity(null, accountInformationActivity, null, genericExecutionDetail, p_operationConfig);
                    ScalarData accountBalanceData = null;
                    var accountBalancetDataRequest = p_operationConfig.DataTagList.FirstOrDefault(x => x.TagName == "AccountInformation.CurrentBalance");
                    if (accountBalancetDataRequest != null && accountBalancetDataRequest.ElementResponseType == ElementResponseTypeEnum.ValueResolved)
                    {
                        accountBalanceData = accountBalancetDataRequest.MyDataItem.DynamicDataValue;
                    }
                    if (accountBalanceData != null)
                    {
                        string currentBalanceText = accountBalanceData.TextValue;
                        if (!string.IsNullOrEmpty(currentBalanceText))
                        {
                            if (currentBalanceText.StartsWith("$"))
                            {
                                currentBalanceText = currentBalanceText.Substring(1);
                            }
                            currentBalance = ConversionHelper.ObjToDouble(currentBalanceText);
                            if (currentBalance < _MinBalanceForBetting)
                            {
                                if (balanceRetry++ >= _maxBalanceRetry)
                                {
                                    okToProceed = false;
                                    break;
                                }
                                Thread.Sleep(120000);

                            }
                        }
                    }
                }
                while (currentBalance < _MinBalanceForBetting);

                if (openingBalance == null)
                {
                    openingBalance = currentBalance;
                }
                if (currentBalance < openingBalance && openingBalance - currentBalance > _MaxAllowanceForBetting)
                {
                    okToProceed = false;
                    break;
                }
                if (currentBalance > _MaxAllowanceForBetting)
                {
                    currentBalance = _MaxAllowanceForBetting;
                }
                selectRacingEventActivity.InitialiseActions();
                PerformActivity(null, selectRacingEventActivity, null, genericExecutionDetail, p_operationConfig);
                TabularData upcomingRacesData = null;
                var nextToJumpDataRequest = p_operationConfig.DataTagList.FirstOrDefault(x => x.TagName == "RacingEvent.NextToJump");
                if (nextToJumpDataRequest != null && nextToJumpDataRequest.ElementResponseType == ElementResponseTypeEnum.ValueResolved)
                {
                    upcomingRacesData = nextToJumpDataRequest.MyDataItem.DynamicDataValue;
                }
                if (upcomingRacesData != null)
                {
                    var targetRaceEventItem = GetTargetRaceEvent(upcomingRacesData, processedEventIds);
                    if (targetRaceEventItem != null)
                    {
                        if (targetRaceEventItem is double)
                        {
                            if (targetRaceEventItem > 1)
                            {
                                if (targetRaceEventItem > 10)
                                {
                                    targetRaceEventItem = 10;
                                }
                                Thread.Sleep((int)((targetRaceEventItem - 1) * 60 * 1000));
                            }
                        }
                        else
                        {
                            processedEventIds.Add(targetRaceEventItem.DisplayValue);

                            ProcessInteractionRequest(new InteractionRequest()
                            {
                                TargetItem = targetRaceEventItem,
                                RequestType = InteractionRequestTypeEnum.SendClick
                            });
                            placeBetActivity.InitialiseActions();
                            selectViewOptionAction.ActionDataTag.MyDataItem.ScalarValueList = new List<ScalarData>()
                                        {
                                            {new ScalarData() { TextValue = "Fixed Flucs" } }
                                        };
                            placeBetTabularDataAction_AlteredView.TabularActionConfigInfo.TableIdentifier = "fixed flucs grid";
                            if (!placeBetTabularDataAction_AlteredView.DataRequested.Any(x => x.TagName == "PlaceBet.FixedFlucsGrid"))
                            {
                                placeBetTabularDataAction_AlteredView.DataRequested.Add(new DataItemTag()
                                {
                                    ElementRequestType = ElementRequestTypeEnum.Value,
                                    TagName = "PlaceBet.FixedFlucsGrid",
                                    MyDataItem = new DataItem()
                                    {
                                        ElementIdentifierDetail = new ElementIdentifierKey()
                                        {
                                            ElementIdentifier = "fixed flucs grid"
                                        }

                                    }
                                });
                            }
                            PerformActivity(null, placeBetActivity, null, genericExecutionDetail, p_operationConfig);

                            TabularData raceEventData = null;
                            var placeBetDataRequest = p_operationConfig.DataTagList.FirstOrDefault(x => x.TagName == "PlaceBet.FixedFlucsGrid");
                            if (placeBetDataRequest != null && placeBetDataRequest.ElementResponseType == ElementResponseTypeEnum.ValueResolved)
                            {
                                raceEventData = placeBetDataRequest.MyDataItem.DynamicDataValue;
                            }
                            if (raceEventData != null)
                            {
                                DataItem selectedBetItem = GetBetItem(raceEventData, p_operationConfig.DataTagList);
                                if (selectedBetItem != null)
                                {
                                    ProcessInteractionRequest(new InteractionRequest()
                                    {
                                        TargetItem = selectedBetItem,
                                        RequestType = InteractionRequestTypeEnum.SendClick
                                    });
                                    if (selectedBetItem.ElementIdentifierDetail.ElementIdentifier == "fixed-price win")
                                    {
                                        inputStakeAction.ActionDataTag.MyDataItem.ElementIdentifierDetail.ElementIdentifier = "fixed win";
                                    }
                                    else if (selectedBetItem.ElementIdentifierDetail.ElementIdentifier == "fixed-price place")
                                    {
                                        inputStakeAction.ActionDataTag.MyDataItem.ElementIdentifierDetail.ElementIdentifier = "fixed place";
                                    }
                                    if (betFactor >= 0.5m)
                                    {
                                        betFactor = 0.05m;
                                    }
                                    else
                                    {
                                        betFactor *= 1.34m;
                                    }
                                    inputStakeAction.ActionDataTag.MyDataItem.ScalarValue = new ScalarData()
                                    {
                                        TextValue = currentBalance <= 10 ? "1" : ((int)currentBalance * betFactor) < 1 ? "1" : ((int)currentBalance * betFactor).ToString()
                                    };

                                    //confirm the selected bet
                                    confirmRacingBetActivity.InitialiseActions();
                                    PerformActivity(null, confirmRacingBetActivity, null, genericExecutionDetail, p_operationConfig);
                                }
                            }
                        }
                    }
                }
            }
        }


        private void PerformSportBettingStrategy(OperationConfig p_operationConfig)
        {
            var myOrchestrator = new BettingOrchestrator(this);
            myOrchestrator.PerformMainJob(p_operationConfig);
        }


        private DataItem GetBetItem(TabularData p_raceEventData, List<DataItemTag> p_operationalDataTagList)
        {
            const double _RequiredGapForWinDivi = 4;
            const double _MaxValueForWinDivi = 1.5;
            const double _MaxValueForPlaceDivi = 4;
            const int _minStartersForPlaceBet = 8;
            const int _maxStartersForAnyBet = 13;
            const double _requiredFluctuationPercentage = 200;
            const double _maxWinDiviForFluctuationConsideration = 15;

            var betTypeDataTagItem = p_operationalDataTagList.FirstOrDefault(x => x.TagName == "BetSelection.BetType");
            if (betTypeDataTagItem != null)
            {
                p_operationalDataTagList.Remove(betTypeDataTagItem);
            }
            if (p_raceEventData?.Rows?.Count > 0)
            {
                double minFixedWinDivi = 99;
                double min2FixedWinDivi = 99;
                double minFixedPlaceDivi = 99;
                double maxFixedWinFluctuation = 0;

                DataItem minFixedWinDataItem = null;
                DataItem minFixedPlaceItem = null;
                DataItem maxFixedWinFluctuationDataItem = null;

                int starterCount = 0;
                foreach (var rowItem in p_raceEventData.Rows.Values)
                {
                    var row_FixedWinCol = rowItem.FirstOrDefault(x => x.Identity.ColumnName == "fixed-price win" && x.Data.DriverElement != null);
                    if (!string.IsNullOrEmpty(row_FixedWinCol?.Data?.DisplayValue) && row_FixedWinCol.Data.DisplayValue.ToLower() != "scratched")
                    {
                        ++starterCount;
                        var winDivi = ConversionHelper.ObjToDoubleNullable(row_FixedWinCol?.Data?.DisplayValue);

                        if (winDivi < minFixedWinDivi)
                        {
                            min2FixedWinDivi = minFixedWinDivi;
                            minFixedWinDivi = winDivi.Value;
                            minFixedWinDataItem = row_FixedWinCol.Data;
                        }
                        else if (winDivi < min2FixedWinDivi)
                        {
                            min2FixedWinDivi = winDivi.Value;
                        }

                        var row_FixedPlaceCol = rowItem.FirstOrDefault(x => x.Identity.ColumnName == "fixed-price place" && x.Data.DriverElement != null);
                        var divi = ConversionHelper.ObjToDoubleNullable(row_FixedPlaceCol?.Data?.DisplayValue);
                        if (divi != null && divi > 0)
                        {
                            if (divi < minFixedPlaceDivi)
                            {
                                minFixedPlaceDivi = divi.Value;
                                minFixedPlaceItem = row_FixedPlaceCol.Data;
                            }
                        }
                        var row_FixedPriceFlucCol = rowItem.FirstOrDefault(x => x.Identity.ColumnName == "fixed flucs - opening win");
                        var opening_divi = ConversionHelper.ObjToDouble(row_FixedPriceFlucCol?.Data?.DisplayValue);
                        if (winDivi != null && winDivi > 0 && winDivi <= _maxWinDiviForFluctuationConsideration && opening_divi > 0)
                        {
                            var thisfluc = (opening_divi / winDivi.Value) * 100.0;
                            if (thisfluc >= _requiredFluctuationPercentage && thisfluc > maxFixedWinFluctuation)
                            {
                                maxFixedWinFluctuation = thisfluc;
                                maxFixedWinFluctuationDataItem = row_FixedWinCol.Data;
                            }
                        }
                    }
                }
                if (starterCount <= _maxStartersForAnyBet)
                {
                    DataItemTag betTypeDataTag = new DataItemTag
                    {
                        TagName = "BetSelection.BetType",
                        ElementResponseType = ElementResponseTypeEnum.ValueResolved
                    };
                    p_operationalDataTagList.Add(betTypeDataTag);

                    if (starterCount >= _minStartersForPlaceBet && maxFixedWinFluctuationDataItem != null && maxFixedWinFluctuation >= _requiredFluctuationPercentage)
                    {
                        maxFixedWinFluctuationDataItem.ElementIdentifierDetail = new ElementIdentifierKey()
                        {
                            ElementIdentifier = "fixed-price place"
                        };
                        betTypeDataTag.MyDataItem = new DataItem { DynamicDataValue = "place" };
                        return maxFixedWinFluctuationDataItem;
                    }
                    if (minFixedWinDivi > 0 && minFixedWinDivi <= _MaxValueForWinDivi && min2FixedWinDivi - minFixedWinDivi >= _RequiredGapForWinDivi)
                    {
                        minFixedWinDataItem.ElementIdentifierDetail = new ElementIdentifierKey()
                        {
                            ElementIdentifier = "fixed-price win"
                        };
                        betTypeDataTag.MyDataItem = new DataItem { DynamicDataValue = "win" };
                        return minFixedWinDataItem;
                    }
                    if (starterCount >= _minStartersForPlaceBet && minFixedPlaceDivi <= _MaxValueForPlaceDivi)
                    {
                        minFixedPlaceItem.ElementIdentifierDetail = new ElementIdentifierKey()
                        {
                            ElementIdentifier = "fixed-price place"
                        };
                        betTypeDataTag.MyDataItem = new DataItem { DynamicDataValue = "place" };
                        return minFixedPlaceItem;
                    }

                }
            }
            return null;
        }



        private dynamic GetTargetRaceEvent(TabularData p_upcomingRacesData, List<string> placedEventIds)
        {

            if (p_upcomingRacesData?.Rows?.Count > 0)
            {
                foreach (var myRowColumnData in p_upcomingRacesData.Rows.Values)
                {
                    if (myRowColumnData.Any(x => x.Identity.ColumnName == "race desc" && !placedEventIds.Any(y => y == x.Data.DisplayValue)))
                    {
                        var raceTimeColumn = myRowColumnData.FirstOrDefault(x => x.Identity.ColumnName == "race time");
                        if (!string.IsNullOrEmpty(raceTimeColumn?.Data?.DisplayValue))
                        {
                            DateTime raceTime = DateTime.ParseExact(raceTimeColumn.Data.DisplayValue, "HH:mm", CultureInfo.InvariantCulture);
                            if ((raceTime - DateTime.Now).TotalMinutes <= 10)
                            {
                                var selectedItem = myRowColumnData.FirstOrDefault(x => x.Identity.ColumnName == "race link");
                                if (selectedItem != null)
                                {
                                    return new DataItem
                                    {
                                        DriverElement = selectedItem.Data.DriverElement,
                                        AssociatedElementRule = selectedItem.Data.AssociatedElementRule,
                                        ScalarValue = myRowColumnData.FirstOrDefault(x => x.Identity.ColumnName == "race desc").Data.ScalarValue,
                                    };
                                }
                            }
                            else
                            {
                                return (raceTime - DateTime.Now).TotalMinutes;
                            }
                        }
                    }
                }
            }
            return null;
        }



        private List<DataItemTag> GetActivityPlanTagList(ActivityPlan p_activityPlan)
        {
            List<DataItemTag> r_dataTagList = new List<DataItemTag>();

            return r_dataTagList;
        }


        public InteractionCapsule ProcessActivityRuleScope(InteractionCapsule p_parentScope, ActivityRule p_activityRule,
            string p_activityIdentifier, Guid? p_activityExecutionContextId = null, int p_preTimeOut = 0)
        {
            InteractionCapsule r_scopeElement = null;

            ProcessingActionStep myTraceInfo = new ProcessingActionStep()
            {
                MethodName = string.Format("ProcessActivityRuleScope (activity title = {0}, identifier = {1})",
                    p_activityRule.Title, p_activityIdentifier),
                ActivityExecutionContextId = p_activityExecutionContextId

            };
            ExecutionTraceIM.CreateProcessingTraceStep(myTraceInfo, string.Format("Start"));

            var scopeElementList = GetActivityRuleScopeWebElementList(p_parentScope, p_activityRule, p_activityIdentifier, p_activityExecutionContextId, p_preTimeOut);
            if (scopeElementList != null && scopeElementList.Count > 0)
            {
                r_scopeElement = scopeElementList[0];
                ExecutionTraceIM.CreateProcessingTraceStep(myTraceInfo, string.Format("Scope found"));
            }

            ExecutionTraceIM.CreateProcessingTraceStep(myTraceInfo, string.Format("End"));

            _CurrentEffectiveScope = r_scopeElement;

            return r_scopeElement;
        }

        private InteractionCapsule ProcessTabularRuleScope(InteractionCapsule p_parentScope, ElementRule p_elementRule,
    string p_Identifier, Guid? p_activityExecutionContextId = null)
        {
            InteractionCapsule r_scopeElement = null;

            ProcessingActionStep myTraceInfo = new ProcessingActionStep()
            {
                MethodName = string.Format("ProcessTabularRuleScope (id = {0}, identifier = {1})", p_elementRule.RuleName, p_Identifier),
                ActivityExecutionContextId = p_activityExecutionContextId

            };
            ExecutionTraceIM.CreateProcessingTraceStep(myTraceInfo, string.Format("Start"));

            var scopeElementList = GetTabularRuleScopeWebElementList(p_parentScope, p_elementRule, p_Identifier, p_activityExecutionContextId);

            if (scopeElementList != null && scopeElementList.Count > 0)
            {
                r_scopeElement = scopeElementList[0];
                ExecutionTraceIM.CreateProcessingTraceStep(myTraceInfo, string.Format("Scope found"));
            }

            ExecutionTraceIM.CreateProcessingTraceStep(myTraceInfo, string.Format("End"));

            return r_scopeElement;
        }


        public List<InteractionCapsule> GetActivityRuleScopeWebElementList(InteractionCapsule p_parentScope, ActivityRule p_activityRule,
            string p_activityIdentifier = null, Guid? p_activityExecutionContextId = null, int? secsToWait = null)
        {
            List<InteractionCapsule> r_scopeElementList = null;
            ProcessingActionStep myTraceInfo = new ProcessingActionStep()
            {
                MethodName = string.Format("GetActivityRuleScopeWebElementList (p_activityRule = {0}, p_activityIdentifier = {1})",
                p_activityRule == null ? "null" : p_activityRule.Title, p_activityIdentifier),
                ActivityExecutionContextId = p_activityExecutionContextId
            };
            ExecutionTraceIM.CreateProcessingTraceStep(myTraceInfo, string.Format("Start"));

            if (p_activityRule != null)
            {
                string xPathScope = BuildXPathForScopeWithIdentifier(p_activityRule.HowToScope.FindingProcedure.LocateElementDetail.Locator,
                        p_activityRule.HowToIdentify?.IdentifyingProcedure?.LocateElementDetail?.Locator,
                        p_activityRule.HowToIdentify?.IdentifyingProcedure == null ? p_activityRule.HowToScope?.FindingProcedure?.LocateElementDetail?.TargetAttributeDetail :
                        p_activityRule.HowToIdentify?.IdentifyingProcedure?.LocateElementDetail?.TargetAttributeDetail,
                         p_activityRule.HowToIdentify?.IdentifyingProcedure?.LocateElementDetail?.LocatorDirection == null
                        ? ElementPathDirectionEnum.Descendant : p_activityRule.HowToIdentify.IdentifyingProcedure.LocateElementDetail.LocatorDirection.Value, p_activityIdentifier);
                ExecutionTraceIM.CreateProcessingTraceStep(myTraceInfo, string.Format("xPathScope = {0}", xPathScope));
                if (!string.IsNullOrEmpty(xPathScope))
                {
                    ElementPathDirectionEnum scopeDirection = ElementPathDirectionEnum.Descendant;
                    if (p_activityRule.HowToIdentify?.IdentifyingProcedure?.LocateElementDetail.LocatorDirection != null)
                    {
                        scopeDirection = p_activityRule.HowToIdentify.IdentifyingProcedure.LocateElementDetail.LocatorDirection.Value;
                    }
                    InteractionResult myResult = ProcessInteractionRequest(new InteractionRequest()
                    {
                        RequestType = InteractionRequestTypeEnum.FindElements,
                        TargetItem = xPathScope == "//html" || p_parentScope == null || scopeDirection == ElementPathDirectionEnum.Ancestor
                        ? null : new DataItem() { DriverElement = p_parentScope },
                        XPathSearchText = xPathScope.StartsWith(".") ? xPathScope : string.Format(".{0}", xPathScope),
                        SecondsToWait = secsToWait
                    });

                    ExecutionTraceIM.CreateProcessingTraceStep(myTraceInfo, string.Format("myResult.IsSuccess = {0}, myResult.CapsuleList.Count = {1}",
                        myResult.IsSuccess, myResult.CapsuleList != null ? myResult.CapsuleList.Count.ToString() : "null"));
                    if (myResult.IsSuccess)
                    {
                        r_scopeElementList = myResult.CapsuleList;
                    }
                    else
                    {
                        if (myResult.IsTimeout)
                        {
                            throw new ElementTimeoutException(myResult.ErrorMessage);
                        }
                        else
                        {
                            throw new Exception(myResult.ErrorMessage);
                        }
                    }
                }
            }
            ExecutionTraceIM.CreateProcessingTraceStep(myTraceInfo, string.Format("End"));

            return r_scopeElementList;
        }


        public List<InteractionCapsule> GetActivityRuleScopeWebElementList_NoIdentifier(InteractionCapsule p_parentScope, ActivityRule p_activityRule,
             Guid? p_activityExecutionContextId = null, int? p_preWaitSecs = null)
        {
            List<InteractionCapsule> r_scopeElementList = null;
            ProcessingActionStep myTraceInfo = new ProcessingActionStep()
            {
                MethodName = string.Format("GetActivityRuleScopeWebElementList_NoIdentifier (p_activityRule = {0})",
                p_activityRule == null ? "null" : p_activityRule.Title),
                ActivityExecutionContextId = p_activityExecutionContextId
            };
            ExecutionTraceIM.CreateProcessingTraceStep(myTraceInfo, string.Format("Start"));

            if (p_activityRule != null)
            {
                var effectiveLocator = p_activityRule.HowToScope.FindingProcedure.LocateElementDetail.Locator;
                string xPathScope = BuildXPathForElement(effectiveLocator, false);
                while (!effectiveLocator.IsFocalElement && effectiveLocator.ChildElementList?.Count() > 0)
                {
                    effectiveLocator = effectiveLocator.ChildElementList[1];
                }
                if (effectiveLocator.AttributeList.Values.Any(x => x.IsTargetAttribute) && !xPathScope.EndsWith("]"))
                {
                    var targetAttribute = effectiveLocator.AttributeList.Values.FirstOrDefault(x => x.IsTargetAttribute);
                    xPathScope += $"[string(@{targetAttribute.Name})]";
                }
                ExecutionTraceIM.CreateProcessingTraceStep(myTraceInfo, string.Format("xPathScope = {0}", xPathScope));
                if (!string.IsNullOrEmpty(xPathScope))
                {
                    InteractionResult myResult = ProcessInteractionRequest(new InteractionRequest()
                    {
                        RequestType = InteractionRequestTypeEnum.FindElements,
                        TargetItem = xPathScope == "//html" || p_parentScope == null ? null : new DataItem() { DriverElement = p_parentScope },
                        XPathSearchText = xPathScope.StartsWith(".") ? xPathScope : string.Format(".{0}", xPathScope),
                        SecondsToWait = p_preWaitSecs
                    });

                    ExecutionTraceIM.CreateProcessingTraceStep(myTraceInfo, string.Format("myResult.IsSuccess = {0}, myResult.CapsuleList.Count = {1}",
                        myResult.IsSuccess, myResult.CapsuleList != null ? myResult.CapsuleList.Count.ToString() : "null"));
                    if (myResult.IsSuccess)
                    {
                        r_scopeElementList = myResult.CapsuleList;
                    }
                    else
                    {
                        if (myResult.IsTimeout)
                        {
                            throw new ElementTimeoutException(myResult.ErrorMessage);
                        }
                        else
                        {
                            throw new Exception(myResult.ErrorMessage);
                        }
                    }
                }
            }
            ExecutionTraceIM.CreateProcessingTraceStep(myTraceInfo, string.Format("End"));

            return r_scopeElementList;
        }


        private List<InteractionCapsule> GetTabularRuleScopeWebElementList(InteractionCapsule p_parentScope, ElementRule p_elementRule,
            string p_Identifier = null, Guid? p_activityExecutionContextId = null)
        {
            List<InteractionCapsule> r_scopeElementList = null;
            ProcessingActionStep myTraceInfo = new ProcessingActionStep()
            {
                MethodName = string.Format("GetTabularRuleScopeWebElementList (p_tabularRule = {0}, p_Identifier = {1})",
                p_elementRule?.RuleName == null ? "null" : p_elementRule.RuleName, p_Identifier),
                ActivityExecutionContextId = p_activityExecutionContextId
            };
            ExecutionTraceIM.CreateProcessingTraceStep(myTraceInfo, string.Format("Start"));

            if (p_elementRule != null)
            {
                ElementPathDirectionEnum identifyingScopeDirection = ElementPathDirectionEnum.Descendant;

                if (p_elementRule.HowToIdentifyElementList[0].HowToIdentifyElement?.IdentifyingProcedure?.LocateElementDetail.LocatorDirection != null)
                {
                    identifyingScopeDirection = p_elementRule.HowToIdentifyElementList[0].HowToIdentifyElement.IdentifyingProcedure.LocateElementDetail.LocatorDirection.Value;
                }
                string xPathScope = BuildXPathForScopeWithIdentifier(p_elementRule.HowToFindElement?.FindingProcedure?.LocateElementDetail?.Locator,
                        p_elementRule.HowToIdentifyElementList[0].HowToIdentifyElement.IdentifyingProcedure?.LocateElementDetail?.Locator,
                        p_elementRule.HowToIdentifyElementList[0].HowToIdentifyElement.IdentifyingProcedure?.LocateElementDetail?.TargetAttributeDetail,
                        identifyingScopeDirection, p_Identifier);
                ExecutionTraceIM.CreateProcessingTraceStep(myTraceInfo, string.Format("xPathScope = {0}", xPathScope));
                if (!string.IsNullOrEmpty(xPathScope))
                {
                    InteractionResult myResult = new InteractionResult();
                    int secondsToWait = 10;
                    while (!(myResult.CapsuleList?.Count > 0) && secondsToWait > 0)
                    {
                        Thread.Sleep(1000);
                        --secondsToWait;
                        myResult = ProcessInteractionRequest(new InteractionRequest()
                        {
                            RequestType = InteractionRequestTypeEnum.FindElements,
                            TargetItem = new DataItem() { DriverElement = p_parentScope },
                            XPathSearchText = xPathScope.StartsWith(".") ? xPathScope : string.Format(".{0}", xPathScope),
                            SecondsToWait = 10
                        });
                        if (!myResult.IsSuccess)
                        {
                            break;
                        }
                    }
                    ExecutionTraceIM.CreateProcessingTraceStep(myTraceInfo, string.Format("myResult.IsSuccess = {0}, myResult.CapsuleList.Count = {1}",
                        myResult.IsSuccess, myResult.CapsuleList != null ? myResult.CapsuleList.Count.ToString() : "null"));
                    if (myResult.IsSuccess)
                    {
                        r_scopeElementList = myResult.CapsuleList;
                    }
                    else
                    {
                        if (myResult.IsTimeout)
                        {
                            throw new ElementTimeoutException(myResult.ErrorMessage);
                        }
                        else
                        {
                            throw new Exception(myResult.ErrorMessage);
                        }
                    }
                }
            }
            ExecutionTraceIM.CreateProcessingTraceStep(myTraceInfo, string.Format("End"));

            return r_scopeElementList;
        }



        private DataItem ResolveElementContention(DataItem p_targetElement, DataItem p_sourceElement)
        {
            DataItem r_resolvedDataItem = p_sourceElement;

            if (p_targetElement != null && p_sourceElement != null)
            {
                List<DataItem> compareList = new List<DataItem>();
                compareList.Add(p_targetElement);
                compareList.Add(p_sourceElement);

                r_resolvedDataItem = compareList.FirstOrDefault(x => x.AssociatedElementRule.HowToUseElementList != null &&
                               x.AssociatedElementRule.HowToUseElementList.FirstOrDefault(z => z.HowToUseElement?.InputRule != null &&
                               z.HowToUseElement.InputRule.CustomValueFindAndSetRule != null) != null);
                if (r_resolvedDataItem == null)
                {
                    r_resolvedDataItem = compareList.FirstOrDefault(x => x.AssociatedElementRule.HowToUseElementList != null &&
                        x.AssociatedElementRule.HowToUseElementList.FirstOrDefault(z => z.HowToUseElement?.InputRule?.
                        StandardValueFindAndSetRule?.FindRule?.HowToFindValue != null) != null);

                    if (r_resolvedDataItem == null)
                    {
                        r_resolvedDataItem = compareList.FirstOrDefault(x => x.AssociatedElementRule.HowToUseElementList != null &&
                            x.AssociatedElementRule.HowToUseElementList.FirstOrDefault(z => z.HowToUseElement?.InputRule?.
                            ElementGroupType != InputGroupTypeEnum.TextEntry) != null);

                        if (r_resolvedDataItem == null)
                        {
                            r_resolvedDataItem = compareList[0];
                        }
                    }
                }
            }
            return r_resolvedDataItem;
        }

        private DriverResult PerformActivitySwitch(InteractionCapsule p_parentScope, ActivitySwitch p_ActivitySwitch,
            ExecutionModeEnum p_executionMode, OperationConfig p_operationConfig, Guid? p_activityExecutionContextId)
        {
            DriverResult r_result = new DriverResult();
            ProcessingActionStep myTraceInfo = new ProcessingActionStep()
            {
                MethodName = string.Format("PerformActivitySwitch(activity={0})", p_ActivitySwitch.Title),
                ActivityExecutionContextId = p_activityExecutionContextId
            };
            try
            {
                ExecutionTraceIM.CreateProcessingTraceStep(myTraceInfo, string.Format("Start"));

                if (p_ActivitySwitch.EffectiveIteration != null)
                {
                    if (p_ActivitySwitch.EffectiveIteration.Repetition.HasValue)
                    {

                    }

                }
                else
                {
                    if (p_ActivitySwitch.ValidatingActivity != null)
                    {
                        DataItem myResult = ProcessResultBasedActivity(p_parentScope, p_ActivitySwitch.ValidatingActivity, p_executionMode, p_operationConfig);
                        if (myResult?.ScalarValue != null)
                        {
                            if (myResult.ScalarValue.BooleanValue.HasValue && myResult.ScalarValue.BooleanValue.Value)
                            {
                                ProcessActivityItemSeries(p_parentScope, p_ActivitySwitch.TruePath, p_executionMode, p_operationConfig);
                            }
                            else
                            {
                                ProcessActivityItemSeries(p_parentScope, p_ActivitySwitch.FalsePath, p_executionMode, p_operationConfig);
                            }
                        }
                    }
                    ProcessActivityItemSeries(p_parentScope, p_ActivitySwitch.UnconditionalPath, p_executionMode, p_operationConfig);
                }
            }
            catch (HaltJourneyException ex)
            {
                r_result.IsSuccess = false;
                r_result.ErrorMessage = ex.Message;
                ExecutionTraceIM.CreateProcessingTraceStep(myTraceInfo, string.Format("Exception thrown: {0}", ex.Message));
            }
            catch (Exception ex)
            {
                r_result.IsSuccess = false;
                r_result.ErrorMessage = ex.Message;
                ExecutionTraceIM.CreateProcessingTraceStep(myTraceInfo, string.Format("Exception thrown: {0}", ex.Message));

            }
            ExecutionTraceIM.CreateProcessingTraceStep(myTraceInfo, string.Format("End"));

            return r_result;
        }



        private dynamic ProcessResultBasedActivity(InteractionCapsule p_parentScope, ActivityItem p_ResultDefiningActivityItem,
            ExecutionModeEnum p_executionMode, OperationConfig p_operationConfig)
        {
            dynamic r_result = null;

            if (p_ResultDefiningActivityItem.EffectiveActivity.MyFunctionUsage != null)
            {
                p_ResultDefiningActivityItem.EffectiveActivity.ExecutionMode = ExecutionModeEnum.Recon;
                PerformActivity(p_parentScope, p_ResultDefiningActivityItem, null,
                    new ExecutionDetail { ExecutionMode = p_executionMode }, p_operationConfig);

                //ProcessElementSourceParameterMapping
                //    (p_ResultDefiningActivityItem.EffectiveActivity.EffectiveFunction.InputParameters,
                //    p_ResultDefiningActivityItem.EffectiveActivity.FunctionalData?.DataList);

                r_result = InbuiltFunctionHelper.SolveFunction(p_ResultDefiningActivityItem.EffectiveActivity.MyFunctionUsage, p_operationConfig.DataTagList);

            }
            return r_result;
        }


        //private void ProcessElementSourceParameterMapping(List<FunctionParameterMapping> p_parameterList, List<DataItem> p_dataList)
        //{

        //    if (p_parameterList != null && p_dataList != null)
        //    {
        //        foreach (var param in p_parameterList)
        //        {
        //            if (param.ParameterValue.DataType == DataTypeEnum.Tabular)
        //            {
        //                var myItem = p_dataList.FirstOrDefault(x => x.TabularValue.TableName == param.ParameterValue.TabularValue.TableName);
        //                if (myItem != null)
        //                {
        //                    param.ParameterValue.TabularValue = myItem.TabularValue;
        //                }
        //            }
        //            else
        //            {
        //                var myItem = p_dataList.FirstOrDefault(x => x.ElementIdentifier == param.ParameterValue.ElementIdentifier);
        //                if (myItem != null)
        //                {
        //                    param.ParameterValue.ScalarValue = myItem.ScalarValue;
        //                }
        //            }
        //        }
        //    }
        //}


        private void ProcessActivityItemSeries(InteractionCapsule p_parentScope, Dictionary<long, ActivityItem> p_activityItemList,
            ExecutionModeEnum p_executionMode, OperationConfig p_operationConfig)
        {
            if (p_activityItemList != null)
            {
                for (int i = 0; i < p_activityItemList.Count; ++i)
                {
                    var myKey = p_activityItemList.Keys.ElementAt(i);
                    var myItem = p_activityItemList[myKey];
                    if (myItem != null)
                    {
                        if (myItem.ActivityItemType == ActivityItemTypeEnum.Activity_Unresolved)
                        {
                            myItem = ActivityIM.GetActivity(myItem.ActivityItemContextId);
                        }
                        else if (myItem.ActivityItemType == ActivityItemTypeEnum.ActivitySwitch_Unresolved)
                        {
                            myItem = ActivityIM.GetActivitySwitch(myItem.ActivityItemContextId);
                            myItem.ExecutionContextId = ExecutionTraceIM.CreateExecutionTraceContext(myItem.ActivityItemContextId);
                        }
                        if (myItem.ActivityItemType == ActivityItemTypeEnum.ActivitySwitch)
                        {
                            if (myItem.ActivityItemType == ActivityItemTypeEnum.ActivitySwitch)
                                PerformActivitySwitch(p_parentScope, myItem.EffectiveActivitySwitch, p_executionMode, p_operationConfig, myItem.ExecutionContextId);
                        }
                        else
                        {
                            PerformActivity(p_parentScope, myItem, null, new ExecutionDetail() { ExecutionMode = p_executionMode }, p_operationConfig);
                        }
                    }
                }
            }
        }

        public DriverResult PerformActivity(InteractionCapsule p_parentScope, ActivityItem p_activityItem, List<DataItem> p_activityElementList, ExecutionDetail p_executionDetail,
            OperationConfig p_operationConfig, JourneyResumption p_resumptionData = null)
        {
            DriverResult r_result = new DriverResult();
            InteractionCapsule effectiveScopeElement = null;
            ProcessingActionStep myTraceInfo = null;
            bool wePushed = false;
            try
            {

                if (p_activityItem.EffectiveActivity == null)
                {
                    p_activityItem = ActivityIM.GetActivity(p_activityItem.ActivityItemContextId);
                }
                if (p_activityItem.ExecutionContextId == null)
                {
                    p_activityItem.ExecutionContextId = ExecutionTraceIM.CreateExecutionTraceContext(p_activityItem.ActivityItemContextId);
                }

                myTraceInfo = new ProcessingActionStep()
                {
                    MethodName = string.Format("PerformActivity (activity={0})", p_activityItem.EffectiveActivity.ActivityName),
                    ActivityExecutionContextId = p_activityItem.ExecutionContextId
                };

                int processStage = 0; //0 = run for 1st time, 1 = get scope, 2 = commence, 3 = process elements, 4 = conclude, 5 = post-conclusion

                p_operationConfig.ExecutingActivity = p_activityItem;
                if (p_operationConfig.ProcessingLogHistory != null)
                {
                    switch (p_operationConfig.ProcessingLogHistory.StageProcessed)
                    {
                        case ActivityProcessStage.Started:
                            {
                                processStage = 1;
                            }
                            break;
                        case ActivityProcessStage.ScopeDefined:
                            {
                                processStage = 2;
                            }
                            break;
                        case ActivityProcessStage.Commenced:
                            {
                                processStage = 3;
                            }
                            break;
                        case ActivityProcessStage.ElementProcessingCompleted:
                            {
                                processStage = 4;
                            }
                            break;
                        default:
                            processStage = 5;
                            break;
                    }
                }
                if (p_operationConfig.ProcessingLogHistory == null
                    || p_operationConfig.ProcessingLogHistory.StageProcessed == ActivityProcessStage.Concluded)
                {
                    p_operationConfig.ProcessingLogHistory = new ProcessingLog()
                    {
                        StageProcessed = ActivityProcessStage.Started,
                        ProcessedActionSequenceNumbers = new List<long>()
                    };
                    processStage = 0;
                }
                else
                {
                    p_operationConfig.ProcessingLogHistory.StageProcessed = ActivityProcessStage.Started;
                }
                if (processStage <= 1)
                {
                    ExecutionTraceIM.CreateProcessingTraceStep(myTraceInfo, string.Format("Start"));

                    p_operationConfig.ProcessingLogHistory.ProcessedActionSequenceNumbers = new List<long>();

                    ItemProcessingStarted?.Invoke(this, new CustomAutomationEventArgs()
                    {
                        ExecutingItem = ExecutionItemEnum.Activity,
                        ProcessingActivityItem = p_activityItem
                    });

                    BreakpointSetting myBreakpoint = LocateBreakpoint(p_operationConfig?.DebugDetail, p_activityItem.ActivityItemContextId);
                    if (myBreakpoint != null)
                    {
                        BreakpointHit?.Invoke(this, new CustomAutomationEventArgs()
                        {
                            ExecutingItem = ExecutionItemEnum.Breakpoint,
                            Breakpoint = myBreakpoint
                        });
                        myBreakpoint.IsProcessed = true;
                        throw new HaltJourneyException()
                        {
                            HaltJourneyReason = HaltJourneyReasonEnum.Breakpoint
                        };
                    }

                    if (p_activityItem.EffectiveActivity.EffectiveRule.RuleId.HasValue
                        && p_activityItem.EffectiveActivity.EffectiveRule.HowToScope == null)
                    {
                        p_activityItem.EffectiveActivity.EffectiveRule =
                            ActivityRuleIM.ReadRule(p_activityItem.EffectiveActivity.EffectiveRule.RuleId);
                    }
                    effectiveScopeElement = ProcessActivityRuleScope(p_parentScope, p_activityItem.EffectiveActivity.EffectiveRule,
                        p_activityItem.EffectiveActivity.OperationalData?.ActivityRuleIdentifier, p_activityItem.ExecutionContextId, 10);
                    if (effectiveScopeElement == null)
                    {
                        throw new Exception("Activity scope not found");
                    }
                    _CurrentEffectiveScope = effectiveScopeElement;
                    _ActivityPathHistory.Push(new ActivityPath
                    {
                        PageURL = GetCurrentURL().FeedbackMessage,
                        ActivityXPath = BuildXPathForScopeWithIdentifier(p_activityItem.EffectiveActivity.EffectiveRule.HowToScope.FindingProcedure.LocateElementDetail.Locator,
                        p_activityItem.EffectiveActivity.EffectiveRule.HowToIdentify?.IdentifyingProcedure?.LocateElementDetail?.Locator,
                        p_activityItem.EffectiveActivity.EffectiveRule.HowToIdentify?.IdentifyingProcedure == null ? p_activityItem.EffectiveActivity.EffectiveRule.HowToScope?.FindingProcedure?.LocateElementDetail?.TargetAttributeDetail :
                        p_activityItem.EffectiveActivity.EffectiveRule.HowToIdentify?.IdentifyingProcedure?.LocateElementDetail?.TargetAttributeDetail,
                         p_activityItem.EffectiveActivity.EffectiveRule.HowToIdentify?.IdentifyingProcedure?.LocateElementDetail?.LocatorDirection == null
                        ? ElementPathDirectionEnum.Descendant : p_activityItem.EffectiveActivity.EffectiveRule.HowToIdentify.IdentifyingProcedure.LocateElementDetail.LocatorDirection.Value, p_activityItem.EffectiveActivity.OperationalData?.ActivityRuleIdentifier),
                        ActvityRuleDetail = p_activityItem.EffectiveActivity.EffectiveRule

                    });
                    wePushed = true;

                    ScrollElementIntoView(effectiveScopeElement);

                    if (p_activityElementList == null)
                    {
                        p_activityElementList = GetInputIdentifiersForElementRuleList(effectiveScopeElement,
                            p_activityItem.EffectiveActivity.EffectiveRule.HowToImplement.ElementRuleList,
                            BuildXPathForScopeWithIdentifier(p_activityItem.EffectiveActivity.EffectiveRule.HowToScope.FindingProcedure.LocateElementDetail.Locator,
                            p_activityItem.EffectiveActivity.EffectiveRule.HowToIdentify?.IdentifyingProcedure?.LocateElementDetail?.Locator,
                            p_activityItem.EffectiveActivity.EffectiveRule.HowToIdentify?.IdentifyingProcedure == null ? p_activityItem.EffectiveActivity.EffectiveRule.HowToScope?.FindingProcedure?.LocateElementDetail?.TargetAttributeDetail :
                            p_activityItem.EffectiveActivity.EffectiveRule.HowToIdentify?.IdentifyingProcedure?.LocateElementDetail?.TargetAttributeDetail,
                            p_activityItem.EffectiveActivity.EffectiveRule.HowToIdentify?.IdentifyingProcedure?.LocateElementDetail?.LocatorDirection == null
                            ? ElementPathDirectionEnum.Descendant : p_activityItem.EffectiveActivity.EffectiveRule.HowToIdentify.IdentifyingProcedure.LocateElementDetail.LocatorDirection.Value, p_activityItem.EffectiveActivity.OperationalData?.ActivityRuleIdentifier),
                            p_activityItem.ExecutionContextId);
                    }
                    p_operationConfig.ProcessingLogHistory.StageProcessed = ActivityProcessStage.ScopeDefined;

                }
                else
                {
                    effectiveScopeElement = p_resumptionData.ScopeDefinition;
                    p_operationConfig.ProcessingLogHistory.StageProcessed = ActivityProcessStage.ScopeDefined;

                    ScrollElementIntoView(effectiveScopeElement);
                }

                if (processStage <= 2)
                {
                    CommenceActivity(effectiveScopeElement, p_activityItem.EffectiveActivity.EffectiveRule.HowToImplement.HowToCommence,
                        p_operationConfig, p_activityItem.ExecutionContextId);
                    p_operationConfig.ProcessingLogHistory.StageProcessed = ActivityProcessStage.Commenced;
                }
                if (processStage <= 3)
                {
                    if (p_activityItem.EffectiveActivity.FunctionalData?.ActionList != null)
                    {
                        if (p_operationConfig.IsStrategicPauseEnabled
                            && (p_executionDetail.StrategicPauseStageProcessed == null || p_executionDetail.StrategicPauseStageProcessed.Value < 1))
                        {
                            p_executionDetail.StrategicPauseStageProcessed = 1;
                            throw new HaltJourneyException()
                            {
                                HaltJourneyReason = HaltJourneyReasonEnum.StartActions
                            };
                        }
                        foreach (var thisAction in p_activityItem.EffectiveActivity.FunctionalData.ActionList.Values
                            .Where(x => (p_operationConfig.ProcessingLogHistory.ProcessedActionSequenceNumbers == null
                            || !p_operationConfig.ProcessingLogHistory.ProcessedActionSequenceNumbers.Contains(x.SequenceNumber))
                            &&
                            (x.ActionResultDetail == null || x.ActionResultDetail.ResultStatus == ActionResultEnum.NotRun)).ToList())
                        {
                            var myBreakpoint = LocateBreakpoint(p_operationConfig?.DebugDetail,
                                p_activityItem.ActivityItemContextId, thisAction.SequenceNumber);
                            if (myBreakpoint != null)
                            {
                                BreakpointHit?.Invoke(this, new CustomAutomationEventArgs()
                                {
                                    ExecutingItem = ExecutionItemEnum.Breakpoint,
                                    Breakpoint = myBreakpoint
                                });
                                myBreakpoint.IsProcessed = true;
                                throw new HaltJourneyException()
                                {
                                    HaltJourneyReason = HaltJourneyReasonEnum.Breakpoint
                                };
                            }

                            var elementRuleIdentifyingXPath = BuildXPathForScopeWithIdentifier(p_activityItem.EffectiveActivity.EffectiveRule.HowToScope.FindingProcedure.LocateElementDetail.Locator,
                                        p_activityItem.EffectiveActivity.EffectiveRule.HowToIdentify?.IdentifyingProcedure?.LocateElementDetail?.Locator,
                                        p_activityItem.EffectiveActivity.EffectiveRule.HowToIdentify?.IdentifyingProcedure == null ? p_activityItem.EffectiveActivity.EffectiveRule.HowToScope?.FindingProcedure?.LocateElementDetail?.TargetAttributeDetail :
                                        p_activityItem.EffectiveActivity.EffectiveRule.HowToIdentify?.IdentifyingProcedure?.LocateElementDetail?.TargetAttributeDetail,
                                         p_activityItem.EffectiveActivity.EffectiveRule.HowToIdentify?.IdentifyingProcedure?.LocateElementDetail?.LocatorDirection == null
                                        ? ElementPathDirectionEnum.Descendant : p_activityItem.EffectiveActivity.EffectiveRule.HowToIdentify.IdentifyingProcedure.LocateElementDetail.LocatorDirection.Value,
                                         p_activityItem.EffectiveActivity.OperationalData?.ActivityRuleIdentifier);

                            var del_GetInputIdentifiersForThisRule = new GetInputIdentifiers(() => GetInputIdentifiersForElementRuleList(effectiveScopeElement, p_activityItem.EffectiveActivity.EffectiveRule.HowToImplement.ElementRuleList,
                                elementRuleIdentifyingXPath, p_activityItem.ExecutionContextId));

                            ProcessActivityAction(effectiveScopeElement, thisAction, p_activityElementList, p_executionDetail.ExecutionMode, p_operationConfig, p_activityItem.ExecutionContextId, del_GetInputIdentifiersForThisRule);

                            if (thisAction.ActionResultDetail.ResultStatus == ActionResultEnum.Passed
                                || thisAction.ActionResultDetail.ResultStatus == ActionResultEnum.Skipped)
                            {
                                p_operationConfig.ProcessingLogHistory.ProcessedActionSequenceNumbers.Add(thisAction.SequenceNumber);
                            }
                            else
                            {
                                if (p_operationConfig.IsStrategicPauseEnabled)
                                {
                                    throw new HaltJourneyException()
                                    {
                                        HaltJourneyReason = HaltJourneyReasonEnum.Error
                                    };
                                }
                            }
                        }
                        if (p_operationConfig.IsStrategicPauseEnabled
                         && (p_executionDetail.StrategicPauseStageProcessed == null || p_executionDetail.StrategicPauseStageProcessed.Value < 2))
                        {
                            p_executionDetail.StrategicPauseStageProcessed = 2;
                            throw new HaltJourneyException()
                            {
                                HaltJourneyReason = HaltJourneyReasonEnum.LastAction
                            };
                        }
                        p_operationConfig.ProcessingLogHistory.StageProcessed = ActivityProcessStage.ElementProcessingCompleted;

                    }
                }
                if (processStage <= 4)
                {
                    ConcludeActivity(effectiveScopeElement, p_activityItem.EffectiveActivity.EffectiveRule.HowToImplement.HowToComplete,
                        p_operationConfig, p_activityItem.ExecutionContextId);
                    p_operationConfig.ProcessingLogHistory.StageProcessed = ActivityProcessStage.Concluded;
                }

            }
            catch (HaltJourneyException ex)
            {
                TripPaused?.Invoke(this, new CustomAutomationEventArgs()
                {
                    ExecutingItem = ExecutionItemEnum.Activity,
                    HaltJourneyReason = ex.HaltJourneyReason
                });

                _DriverStatus = DriverStatusEnum.Paused;
                _CurrentEffectiveScope = effectiveScopeElement;
                _JourneyDirective = JourneyDirectiveEnum.Unset;
                while (_DriverStatus == DriverStatusEnum.Paused)
                {
                    Thread.Sleep(5000);
                    if (_JourneyDirective == JourneyDirectiveEnum.Proceed)
                    {
                        _DriverStatus = DriverStatusEnum.Processing;
                    }
                }
                TripResumed?.Invoke(this, null);
                //TODO: better handling of resumption to factor in edits made during the break
                //p_activityItem = ActivityIM.GetActivity(p_activityItem.ActivityItemContextId);
                //                if (p_activityItem.EffectiveActivity.EffectiveRule.HowToScope == null)
                //              {
                p_activityItem.EffectiveActivity.EffectiveRule = ActivityRuleIM.ReadRule(p_activityItem.EffectiveActivity.EffectiveRule.RuleId);
                //            }
                p_activityElementList = GetInputIdentifiersForElementRuleList(effectiveScopeElement,
                            p_activityItem.EffectiveActivity.EffectiveRule.HowToImplement.ElementRuleList,
                            BuildXPathForScopeWithIdentifier(p_activityItem.EffectiveActivity.EffectiveRule.HowToScope.FindingProcedure.LocateElementDetail.Locator,
                        p_activityItem.EffectiveActivity.EffectiveRule.HowToIdentify?.IdentifyingProcedure?.LocateElementDetail?.Locator,
                        p_activityItem.EffectiveActivity.EffectiveRule.HowToIdentify?.IdentifyingProcedure == null ? p_activityItem.EffectiveActivity.EffectiveRule.HowToScope?.FindingProcedure?.LocateElementDetail?.TargetAttributeDetail :
                        p_activityItem.EffectiveActivity.EffectiveRule.HowToIdentify?.IdentifyingProcedure?.LocateElementDetail?.TargetAttributeDetail,
                         p_activityItem.EffectiveActivity.EffectiveRule.HowToIdentify?.IdentifyingProcedure?.LocateElementDetail?.LocatorDirection == null
                        ? ElementPathDirectionEnum.Descendant : p_activityItem.EffectiveActivity.EffectiveRule.HowToIdentify.IdentifyingProcedure.LocateElementDetail.LocatorDirection.Value, p_activityItem.EffectiveActivity.OperationalData?.ActivityRuleIdentifier),
                            p_activityItem.ExecutionContextId);

                PerformActivity(p_parentScope, p_activityItem, p_activityElementList, p_executionDetail, p_operationConfig,
                    new JourneyResumption() { ScopeDefinition = effectiveScopeElement });
            }

            catch (ExitJourneyException ex)
            {
                r_result.IsSuccess = false;
                r_result.ErrorMessage = ex.Message;
                ExecutionTraceIM.CreateProcessingTraceStep(myTraceInfo, string.Format("Exception thrown: {0}", ex.Message));
            }
            catch (Exception ex)
            {
                r_result.IsSuccess = false;
                r_result.ErrorMessage = ex.Message;
                ExecutionTraceIM.CreateProcessingTraceStep(myTraceInfo, string.Format("Exception thrown: {0}", ex.Message));

            }
            p_operationConfig.ProcessingLogHistory = null;

            ExecutionTraceIM.CreateProcessingTraceStep(myTraceInfo, string.Format("End"));

            if (wePushed)
            {
                _ActivityPathHistory.Pop();
            }

            return r_result;
        }


        private void ProcessActivityAction(InteractionCapsule p_effectiveScopeElement, ActivityAction p_action, List<DataItem> p_activityElementList,
            ExecutionModeEnum? p_executionMode, OperationConfig p_operationConfig, Guid? p_activityExecutionContextId, GetInputIdentifiers del_GetInputIdentifiersForElementRule)
        {
            if (p_action != null)
            {
                try
                {
                    p_action.IsExecuting = true;
                    if (p_action.ActionResultDetail == null)
                    {
                        p_action.ActionResultDetail = new ActionResult();
                    }
                    ItemProcessingStarted?.Invoke(this, new CustomAutomationEventArgs()
                    {
                        ExecutingItem = ExecutionItemEnum.ActivityAction,
                        ProcessingActivityAction = p_action
                    });

                    if (p_action.IsEnabled)
                    {
                        switch (p_action.ActionType)
                        {
                            case ActivityActionTypeEnum.ScalarData:
                                {
                                    ProcessScalarDataActivityAction(p_effectiveScopeElement, (ActivityScalarDataAction)p_action,
                                        p_activityElementList, p_operationConfig, p_activityExecutionContextId, del_GetInputIdentifiersForElementRule);
                                }
                                break;
                            case ActivityActionTypeEnum.TabularData:
                                {
                                    ProcessTabularDataActivityAction(p_effectiveScopeElement, (ActivityTabularDataAction)p_action, p_activityElementList, p_operationConfig, del_GetInputIdentifiersForElementRule);

                                }
                                break;
                            case ActivityActionTypeEnum.SubActivity:
                                {
                                    ProcessSubActivityActivityAction(p_effectiveScopeElement, (ActivityActionItem)p_action, p_executionMode, p_operationConfig);
                                    _CurrentEffectiveScope = p_effectiveScopeElement;

                                }
                                break;
                            case ActivityActionTypeEnum.Switch:
                                {
                                    ProcessSwitchActivityAction(p_effectiveScopeElement, (ActivityActionSwitchingAction)p_action, p_activityElementList, p_operationConfig, p_activityExecutionContextId, del_GetInputIdentifiersForElementRule);

                                }
                                break;
                        }

                    }
                    else
                    {
                        p_action.ActionResultDetail.ActionMessage = "Action skipped(disabled)";
                        p_action.ActionResultDetail.ResultStatus = ActionResultEnum.Skipped;
                    }
                }
                catch (Exception ex)
                {
                    p_action.ActionResultDetail.ResultStatus = ActionResultEnum.Error;
                    p_action.ActionResultDetail.ActionMessage = ex.Message;
                }
                finally
                {
                    p_action.IsExecuting = false;
                }
            }

        }

        private void ProcessScalarDataActivityAction(InteractionCapsule p_effectiveScopeElement, ActivityScalarDataAction p_action,
            List<DataItem> p_activityElementList, OperationConfig p_operationConfig,
            Guid? p_activityExecutionContextId, GetInputIdentifiers del_GetInputIdentifiersForElementRule)
        {

            int retryCount = 0;
            DataItem targetItem = null;
            if (!string.IsNullOrEmpty(p_action.ActionDataTag.TagName))
            {
                targetItem = p_operationConfig.DataTagList.FirstOrDefault(x => x.TagName == p_action.ActionDataTag.TagName)?.MyDataItem;
            }
            else
            {
                targetItem = p_activityElementList.FirstOrDefault(x => x.ElementIdentifierDetail
                   == p_action.ActionDataTag.MyDataItem.ElementIdentifierDetail
                   || (x.ElementIdentifierDetail.ElementIdentifier.Length > 50
                   && x.ElementIdentifierDetail.ElementIdentifier.Contains(p_action.ActionDataTag.MyDataItem.ElementIdentifierDetail.ElementIdentifier)));
                while (targetItem == null && ++retryCount < 3)
                {
                    SuspendTillTimeout(2);
                    p_activityElementList = del_GetInputIdentifiersForElementRule();
                    targetItem = p_activityElementList.FirstOrDefault(x => x.ElementIdentifierDetail
                    == p_action.ActionDataTag.MyDataItem.ElementIdentifierDetail
                    || (x.ElementIdentifierDetail.ElementIdentifier.Length > 50
                    && x.ElementIdentifierDetail.ElementIdentifier.Contains(p_action.ActionDataTag.MyDataItem.ElementIdentifierDetail.ElementIdentifier)));
                }
            }
            if (targetItem == null)
            {
                p_action.ActionResultDetail.ResultStatus = ActionResultEnum.IdentifierNotFound;
            }
            else
            {
                ProcessElementForScalarDataActivityAction(p_effectiveScopeElement, targetItem, p_action,
                    p_operationConfig, p_activityExecutionContextId);
            }
            if (p_action.DataRequested?.Count > 0)
            {
                foreach (var requestedItem in p_action.DataRequested)
                {
                    var existingItem = p_operationConfig.DataTagList.FirstOrDefault(x => x?.MyDataItem?.ElementIdentifierDetail == requestedItem.MyDataItem.ElementIdentifierDetail);
                    if (existingItem != null)
                    {
                        p_operationConfig.DataTagList.Remove(existingItem);
                    }

                    targetItem = p_activityElementList.FirstOrDefault(x => x.ElementIdentifierDetail == requestedItem.MyDataItem.ElementIdentifierDetail);
                    if (targetItem == null)
                    {
                        retryCount = 0;
                        while (targetItem == null && ++retryCount < 3)
                        {
                            SuspendTillTimeout(2);
                            p_activityElementList = del_GetInputIdentifiersForElementRule();
                            targetItem = p_activityElementList.FirstOrDefault(x => x.ElementIdentifierDetail == requestedItem.MyDataItem.ElementIdentifierDetail);
                        }
                    }
                    if (targetItem == null)
                    {
                        requestedItem.ElementResponseType = ElementResponseTypeEnum.ElementNotFound;
                    }
                    else
                    {
                        if (requestedItem.ElementRequestType == ElementRequestTypeEnum.IsExists)
                        {
                            requestedItem.ElementResponseType = ElementResponseTypeEnum.ElementFound;
                            requestedItem.MyDataItem = targetItem;
                        }
                        else
                        {
                            var elementTabularRule = targetItem.AssociatedElementRule.HowToUseElementList.FirstOrDefault(x => x.HowToUseElement?.TabularRule != null);
                            if (elementTabularRule != null)
                            {

                                var tableData = GetTableDataForTabularRule(new InteractionCapsule() { TargetWebElement = targetItem }, elementTabularRule.HowToUseElement.TabularRule);
                                if (tableData == null)
                                {
                                    requestedItem.ElementResponseType = ElementResponseTypeEnum.ValueUnResolved;
                                }
                                else
                                {
                                    requestedItem.ElementResponseType = ElementResponseTypeEnum.ValueResolved;
                                    requestedItem.MyDataItem.DynamicDataValue = tableData;
                                }

                            }
                            else
                            {
                                ActivityScalarDataAction itemAction = new ActivityScalarDataAction
                                {
                                    IsEnabled = true,
                                    ProcessMode = ProcessModeEnum.Read

                                };
                                ProcessElementReadForAction(targetItem, itemAction);
                                if (itemAction.ActionResultDetail.ResultStatus == ActionResultEnum.Passed)
                                {
                                    if (itemAction.ActionResultDetail.ResultValue == null)
                                    {
                                        requestedItem.ElementResponseType = ElementResponseTypeEnum.ValueUnResolved;
                                    }
                                    else
                                    {
                                        requestedItem.ElementResponseType = ElementResponseTypeEnum.ValueResolved;
                                        requestedItem.MyDataItem.DynamicDataValue = itemAction.ActionResultDetail.ResultValue;
                                    }
                                }
                                else
                                {
                                    requestedItem.ElementResponseType = ElementResponseTypeEnum.ValueUnResolved;
                                }
                            }
                        }
                    }
                    p_operationConfig.DataTagList.Add(requestedItem);
                }
            }
        }


        private void ProcessTabularDataActivityAction(InteractionCapsule p_effectiveScopeElement, ActivityTabularDataAction p_action,
            List<DataItem> p_activityElementList, OperationConfig p_operationConfig, GetInputIdentifiers del_GetInputIdentifiersForElementRule)
        {
            try
            {
                if (p_action?.TabularActionConfigInfo != null)
                {
                    DataItem targetDataItem = null;
                    int retryCount = 0;
                    targetDataItem = p_activityElementList.FirstOrDefault(x => x.ElementIdentifierDetail.ElementIdentifier == p_action.TabularActionConfigInfo.TableIdentifier);
                    while (targetDataItem == null && ++retryCount < 3)
                    {
                        SuspendTillTimeout(2);
                        p_activityElementList = del_GetInputIdentifiersForElementRule();
                        targetDataItem = p_activityElementList.FirstOrDefault(x => x.ElementIdentifierDetail.ElementIdentifier == p_action.TabularActionConfigInfo.TableIdentifier);
                    }
                    if (targetDataItem == null)
                    {
                        p_action.ActionResultDetail.ResultStatus = ActionResultEnum.IdentifierNotFound;
                    }
                    else
                    {
                        var associatedElementRule = targetDataItem.AssociatedElementRule;

                        if (p_effectiveScopeElement != null && associatedElementRule != null)
                        {
                            if (associatedElementRule.RuleId.HasValue && associatedElementRule.HowToFindElement == null)
                            {
                                associatedElementRule = ElementRuleIM.ReadRule(associatedElementRule.RuleId);
                            }
                            InteractionCapsule effectiveScopeElement = ProcessTabularRuleScope(p_effectiveScopeElement, associatedElementRule, p_action.TabularActionConfigInfo.TableIdentifier);

                            if (effectiveScopeElement != null)
                            {
                                var tableData = GetTableDataForTabularRule(effectiveScopeElement, associatedElementRule.HowToUseElementList.Select(x => x.HowToUseElement.TabularRule).ToList()[0]);

                                if (p_action.ProcessMode == ProcessModeEnum.Read)
                                {
                                    p_action.ActionResultDetail = new ActionResult()
                                    {
                                        ResultStatus = ActionResultEnum.Passed,
                                        ResultValue = new DataItem() { TabularValue = tableData }
                                    };
                                    var existingItem = p_operationConfig.DataTagList.FirstOrDefault(x => x?.MyDataItem?.ElementIdentifierDetail?.ElementIdentifier == p_action.TabularActionConfigInfo.TableIdentifier);
                                    if (existingItem != null)
                                    {
                                        p_operationConfig.DataTagList.Remove(existingItem);
                                    }
                                    var dataRequestedItem = p_action.DataRequested?.FirstOrDefault(x => x?.MyDataItem?.ElementIdentifierDetail?.ElementIdentifier == p_action.TabularActionConfigInfo.TableIdentifier);
                                    if (dataRequestedItem != null)
                                    {
                                        if (dataRequestedItem.ElementRequestType == ElementRequestTypeEnum.IsExists)
                                        {
                                            dataRequestedItem.ElementResponseType = ElementResponseTypeEnum.ElementFound;
                                        }
                                        else if (dataRequestedItem.ElementRequestType == ElementRequestTypeEnum.Value)
                                        {
                                            dataRequestedItem.ElementResponseType = ElementResponseTypeEnum.ValueResolved;
                                            dataRequestedItem.MyDataItem.DynamicDataValue = tableData;
                                        }
                                        p_operationConfig.DataTagList.Add(dataRequestedItem);
                                    }
                                    return;
                                }
                                else
                                {
                                    if (tableData?.Rows?.Count > 0)
                                    {
                                        List<ColumnData> targetRowData = null;
                                        foreach (var rowColumnData in tableData.Rows.Values)
                                        {
                                            var targetColumn = rowColumnData.FirstOrDefault(x => ((p_action.TabularActionConfigInfo.SelectByColumnNumber != null && x.Identity.ColumnNumber == p_action.TabularActionConfigInfo.SelectByColumnNumber)
                                            || (!string.IsNullOrEmpty(p_action.TabularActionConfigInfo.SelectByColumnName) && x.Identity?.ColumnName != null && x.Identity.ColumnName.Trim().ToLower() == p_action.TabularActionConfigInfo.SelectByColumnName.Trim().ToLower()))
                                                && x?.Data?.ScalarValue?.TextValue != null && p_action.TabularActionConfigInfo.RowColumnValue != null && p_action.TabularActionConfigInfo.RowColumnValue.Trim().ToLower() == x.Data.ScalarValue.TextValue.Trim().ToLower());
                                            if (targetColumn != null)
                                            {
                                                targetRowData = rowColumnData;
                                                break;
                                            }
                                        }
                                        if (targetRowData != null)
                                        {
                                            var targetColumn = targetRowData.FirstOrDefault(x => x.Identity?.ColumnName != null && p_action.TabularActionConfigInfo.TargetColumn != null && x.Identity.ColumnName.Trim().ToLower() == p_action.TabularActionConfigInfo.TargetColumn.Trim().ToLower());
                                            if (targetColumn?.Data?.AssociatedUsageElementRule != null && targetColumn?.Data?.DriverElement != null)
                                            {
                                                ProcessInteractionRequest(new InteractionRequest()
                                                {
                                                    TargetItem = targetColumn.Data,
                                                    RequestType = InteractionRequestTypeEnum.SendClick
                                                });
                                            }
                                        }
                                    }
                                }
                            }
                        }
                    }
                }
                p_action.ActionResultDetail = new ActionResult()
                {
                    ResultStatus = ActionResultEnum.IdentifierNotFound,
                };
            }
            catch (Exception ex)
            {
                p_action.ActionResultDetail = new ActionResult()
                {
                    ResultStatus = ActionResultEnum.Error,
                    ActionMessage = ex.Message
                };

            }

        }


        private void ProcessSubActivityActivityAction(InteractionCapsule p_effectiveScopeElement, ActivityActionItem p_action,
            ExecutionModeEnum? p_executionMode, OperationConfig p_operationConfig)
        {
            PerformActivity(p_effectiveScopeElement, p_action.ActionActivity, null, new ExecutionDetail() { ExecutionMode = p_executionMode },
                 new OperationConfig()
                 {
                     AlertDefinitionList = p_operationConfig.AlertDefinitionList,
                     DebugDetail = p_operationConfig.DebugDetail,
                     OperationLatencyInSeconds = p_operationConfig.OperationLatencyInSeconds,
                     IsStrategicPauseEnabled = p_operationConfig.IsStrategicPauseEnabled,
                     AlertReaction = p_operationConfig.AlertReaction,
                     RetryLimit = p_operationConfig.RetryLimit
                 });
        }


        private void ProcessSwitchActivityAction(InteractionCapsule p_effectiveScopeElement, ActivityActionSwitchingAction p_action,
            List<DataItem> p_activityElementList, OperationConfig p_operationConfig, Guid? p_activityExecutionContextId, GetInputIdentifiers del_GetInputIdentifiersForElementRule)
        {
            try
            {
                if (p_action?.EffectiveIteration?.RepeatWhileTrue != null && p_action.EffectiveIteration.RepeatWhileTrue.Value)
                {
                    var criteriaResult = AlgorithmHelper.ValidateCondition(p_action.ValidatingCriteria, null, null, p_operationConfig.DataTagList);
                    while (criteriaResult.HasValue && criteriaResult.Value)
                    {
                        foreach (var actionInTruePath in p_action.TruePath.Values)
                        {
                            ProcessActivityAction(p_effectiveScopeElement, actionInTruePath, p_activityElementList, null, p_operationConfig, p_activityExecutionContextId, del_GetInputIdentifiersForElementRule);
                            criteriaResult = AlgorithmHelper.ValidateCondition(p_action.ValidatingCriteria, null, null, p_operationConfig.DataTagList);
                        }
                    }
                }
                else
                {
                    var criteriaResult = AlgorithmHelper.ValidateCondition(p_action.ValidatingCriteria, null, null, p_operationConfig.DataTagList);
                    if (!criteriaResult.HasValue)
                    {
                        p_action.ActionResultDetail = new ActionResult()
                        {
                            ResultStatus = ActionResultEnum.Error,
                            ActionMessage = "could not resolve criteria"
                        };
                    }
                    else
                    {
                        if (criteriaResult.Value)
                        {
                            foreach (var actionInTruePath in p_action.TruePath.Values)
                            {
                                ProcessActivityAction(p_effectiveScopeElement, actionInTruePath, p_activityElementList, null, p_operationConfig, p_activityExecutionContextId, del_GetInputIdentifiersForElementRule);
                            }

                        }
                        else if (p_action?.FalsePath?.Count > 0)
                        {
                            foreach (var actionInFalsePath in p_action.FalsePath.Values)
                            {
                                ProcessActivityAction(p_effectiveScopeElement, actionInFalsePath, p_activityElementList, null, p_operationConfig, p_activityExecutionContextId, del_GetInputIdentifiersForElementRule);
                            }
                        }
                    }
                }

            }
            catch (Exception ex)
            {
                p_action.ActionResultDetail = new ActionResult()
                {
                    ResultStatus = ActionResultEnum.Error,
                    ActionMessage = ex.Message
                };

            }

        }




        private void ProcessElementForScalarDataActivityAction(InteractionCapsule p_ScopeElement, DataItem p_targetItem, ActivityScalarDataAction p_action,
            OperationConfig p_operationConfig, Guid? p_activityExecutionContextId)
        {
            ProcessingActionStep myTraceInfo = new ProcessingActionStep()
            {
                MethodName = string.Format("ProcessElementForScalarDataActivityAction (p_ElementIdentifier={0})",
                p_action.ActionDataTag.MyDataItem == null ? p_action.ActionDataTag.TagName :
                p_action.ActionDataTag.MyDataItem.ElementIdentifierDetail?.ElementIdentifier == null ? "null" : p_action.ActionDataTag.MyDataItem.ElementIdentifierDetail.ElementIdentifier),
                ActivityExecutionContextId = p_activityExecutionContextId
            };

            ExecutionTraceIM.CreateProcessingTraceStep(myTraceInfo, string.Format("Start"));
            if (p_operationConfig.DataTagList == null)
            {
                p_operationConfig.DataTagList = new List<DataItemTag>();
            }

            switch (p_action.ProcessMode)
            {
                case ProcessModeEnum.Verify:
                    {
                        ProcessElementVerificationForAction(p_targetItem, p_action);
                    }
                    break;
                case ProcessModeEnum.Read:
                    {
                        ProcessElementReadForAction(p_targetItem, p_action);
                    }
                    break;
                case ProcessModeEnum.Input:
                    {
                        ProcessElementInputForAction(p_ScopeElement, p_targetItem, p_action, p_operationConfig, p_activityExecutionContextId);
                    }
                    break;
            }

            ExecutionTraceIM.CreateProcessingTraceStep(myTraceInfo, string.Format("End"));

        }

        private void ProcessElementReadForAction(DataItem p_targetItem, ActivityScalarDataAction p_action)
        {
            if (p_targetItem?.AssociatedElementRule?.HowToUseElementList?.Count(x => x.HowToUseElement.ReadRule != null) > 0)
            {
                UseElementRule nominatedUsageRule = GetElementNominatedUsageRuleForDataItem(p_action.NominatedElementRuleUsageRuleAlias,
                    p_targetItem.AssociatedElementRule.HowToUseElementList);
                if (nominatedUsageRule != null)
                {
                    DataItem resultValue = ProcessReadRuleForDataItem(p_targetItem, null, nominatedUsageRule.ReadRule);
                    if (resultValue != null)
                    {
                        p_action.ActionResultDetail = new ActionResult()
                        {
                            ResultStatus = ActionResultEnum.Passed,
                            ResultValue = resultValue.ScalarValue
                        };
                    }
                }
            }
            else if (p_targetItem?.AssociatedElementRule?.HowToFindElement?.FindingProcedure?.LocateElementDetail?.TargetAttributeDetail != null)
            {
                var myAttributeResult = ProcessInteractionRequest(new InteractionRequest
                {
                    RequestType = InteractionRequestTypeEnum.GetAttribute,
                    TargetItem = p_targetItem,
                    AttributeRequested = p_targetItem.AssociatedElementRule.HowToFindElement.FindingProcedure.LocateElementDetail.TargetAttributeDetail
                });
                p_action.ActionResultDetail = new ActionResult
                {
                    ResultStatus = ActionResultEnum.Passed,
                    ResultValue = new ScalarData
                    {
                        TextValue = myAttributeResult.PageElementAttributeValue
                    }
                };
            }

        }


        private void ProcessElementInputForAction(InteractionCapsule p_ScopeElement, DataItem p_targetItem, ActivityScalarDataAction p_action,
            OperationConfig p_operationConfig, Guid? p_activityExecutionContextId)
        {
            if (p_targetItem?.AssociatedElementRule?.HowToUseElementList != null && p_targetItem != null)
            {
                if (string.IsNullOrEmpty(p_action.NominatedElementRuleUsageRuleAlias))
                {
                    for (int i = 0; i < p_targetItem.AssociatedElementRule.HowToUseElementList.Count; ++i)
                    {
                        InteractionResult myInputResult = ProcessInputRuleForDataItem(p_ScopeElement, p_targetItem, 
                            i == p_targetItem.AssociatedElementRule.HowToUseElementList.Count - 1 ? p_action.ActionDataTag.MyDataItem : null,
                            p_targetItem.AssociatedElementRule.HowToUseElementList[i].HowToUseElement.InputRule, p_operationConfig, p_activityExecutionContextId);
                        if (!myInputResult.IsSuccess)
                        {
                            p_action.ActionResultDetail = new ActionResult()
                            {
                                ResultStatus = ActionResultEnum.Error,
                                ActionMessage = myInputResult.ErrorMessage
                            };
                            break;
                        }
                    }
                    p_action.ActionResultDetail = new ActionResult()
                    {
                        ResultStatus = ActionResultEnum.Passed,
                    };
                }
                else
                {
                    UseElementRule nominatedUsageRule = GetElementNominatedUsageRuleForDataItem(p_action.NominatedElementRuleUsageRuleAlias,
                        p_targetItem.AssociatedElementRule.HowToUseElementList);
                    if (nominatedUsageRule != null)
                    {
                        InteractionResult myInputResult = ProcessInputRuleForDataItem(p_ScopeElement, p_targetItem, p_action.ActionDataTag.MyDataItem,
                            nominatedUsageRule.InputRule, p_operationConfig, p_activityExecutionContextId);
                        if (myInputResult.IsSuccess)
                        {

                            //TODO* why did we do this?
                            //InteractionResult myVerifyResult = VerifyInputResultForDataItem(p_ScopeElement, p_targetItem, p_action.ActionDataTag.MyDataItem,
                            //    nominatedUsageRule, p_operationConfig);
                            //if (myVerifyResult.IsSuccess)
                            //{
                            //    p_action.ActionResultDetail = new ActionResult()
                            //    {
                            //        ResultStatus = ActionResultEnum.Passed,
                            //    };
                            //}
                            //else
                            //{
                            //    p_action.ActionResultDetail = new ActionResult()
                            //    {
                            //        ResultStatus = ActionResultEnum.Error,
                            //        ActionMessage = myVerifyResult.ErrorMessage
                            //    };
                            //}
                            p_action.ActionResultDetail = new ActionResult()
                            {
                                ResultStatus = ActionResultEnum.Passed,
                            };
                        }
                        else
                        {
                            p_action.ActionResultDetail = new ActionResult()
                            {
                                ResultStatus = ActionResultEnum.Error,
                                ActionMessage = myInputResult.ErrorMessage
                            };
                        }
                    }
                }
            }
        }

        private InteractionResult VerifyInputResultForDataItem(InteractionCapsule p_scopeElement, DataItem p_targetItem,
            DataItem p_inputDataItem, UseElementRule p_inputUsageRule, OperationConfig p_operationConfig)
        {
            InteractionResult r_result = new InteractionResult();

            try
            {
                if (p_inputDataItem != null && p_inputUsageRule != null)
                {
                    if (p_inputUsageRule.InputRule.ElementGroupType != InputGroupTypeEnum.Click
                         && !Enum.GetName(typeof(InputGroupTypeEnum), p_inputUsageRule.InputRule.ElementGroupType).Contains("Multi")
                         && p_inputDataItem.ScalarValue != null)
                    {
                        DataItem readResult = ProcessReadRuleForDataItem(p_targetItem, p_inputDataItem, p_inputUsageRule.ReadRule);
                        if (readResult == null || readResult == p_inputDataItem)
                        {
                            r_result.IsSuccess = true;
                        }
                        else
                        {
                            r_result.IsSuccess = false;
                            r_result.ErrorMessage = "Failed to verify input";
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                r_result.IsSuccess = false;
                r_result.ErrorMessage = ex.Message;
            }
            return r_result;
        }



        private void ProcessElementVerificationForAction(DataItem p_targetItem, ActivityScalarDataAction p_action)
        {
            if (p_targetItem != null && p_action.VerificationDetail != null)
            {
                if (p_action.VerificationDetail.ValueAgainst != null)
                {
                    if (p_action.ActionDataTag.MyDataItem.ScalarValue == p_action.VerificationDetail.ValueAgainst)
                    {
                        p_action.VerificationDetail.VerificationResult = new ScalarData()
                        {
                            BooleanValue = true
                        };
                        p_action.ActionResultDetail = new ActionResult()
                        {
                            ResultStatus = ActionResultEnum.Passed
                        };
                    }
                    else
                    {
                        p_action.VerificationDetail.VerificationResult = new ScalarData()
                        {
                            BooleanValue = false
                        };
                        p_action.ActionResultDetail = new ActionResult()
                        {
                            ResultStatus = ActionResultEnum.VerifyFailed
                        };
                    }
                }
                else
                {

                }

            }
        }




        private UseElementRule GetElementNominatedUsageRuleForDataItem(string p_nominatedUsageRuleAlias, List<ElementUsageDetail> p_useElementList)
        {
            UseElementRule r_usageRule = null;

            if (p_useElementList != null)
            {
                if (p_useElementList.Count > 1)
                {
                    if (string.IsNullOrEmpty(p_nominatedUsageRuleAlias))
                    {
                        r_usageRule = p_useElementList[0].HowToUseElement;
                    }
                    else
                    {
                        var myItem = p_useElementList.FirstOrDefault(x => x.Alias == p_nominatedUsageRuleAlias);
                        if (myItem != null)
                        {
                            r_usageRule = myItem.HowToUseElement;
                        }
                    }
                }
                else
                {
                    r_usageRule = p_useElementList[0].HowToUseElement;
                }
            }

            return r_usageRule;
        }



        private DataItem ProcessReadRuleForDataItem(DataItem p_targetItem, DataItem p_inputDataItem, ElementReadRule p_ReadRule)
        {
            DataItem r_result = new DataItem()
            {
                ScalarValue = new ScalarData()
            };

            if (p_targetItem != null && p_targetItem.ElementType == ElementTypeEnum.Select)
            {
                var myResult = ProcessInteractionRequest(new InteractionRequest()
                {
                    RequestType = InteractionRequestTypeEnum.ReadStandardSelectBoxSelectedValue,
                    TargetItem = p_targetItem,
                });
                if (myResult != null)
                {
                    r_result.ScalarValue.TextValue = myResult.PageElementAttributeValue;
                }
            }
            else if (p_targetItem != null && p_targetItem.ElementType == ElementTypeEnum.TextArea)
            {
                var myResult = ProcessInteractionRequest(new InteractionRequest()
                {
                    RequestType = InteractionRequestTypeEnum.ReadStandardTextAreaValue,
                    TargetItem = p_targetItem,
                });
                if (myResult != null)
                {
                    r_result.ScalarValue.TextValue = myResult.PageElementAttributeValue;
                }
            }
            else if (p_ReadRule?.HowToReadElement?.LocateElementDetail != null)
            {
                if (p_ReadRule.HowToReadElement.LocateElementDetail.Locator != null)
                {
                    var readElementXPath = BuildXPathForElement(p_ReadRule.HowToReadElement.LocateElementDetail.Locator, false);

                    if (p_ReadRule.HowToReadElement.LocateElementDetail.LocatorDirection == ElementPathDirectionEnum.Ancestor)
                    {
                        readElementXPath = FormatXPathForAncestor(readElementXPath);
                    }
                    var foundElements = ProcessInteractionRequest(new InteractionRequest()
                    {
                        RequestType = InteractionRequestTypeEnum.FindElements,
                        TargetItem = p_targetItem,
                        XPathSearchText = readElementXPath.StartsWith(".") ? readElementXPath : string.Format(".{0}", readElementXPath),
                    }).CapsuleList;
                    if (foundElements != null && foundElements.Count > 0)
                    {
                        r_result.ScalarValue.TextValue = GetElementAttribute(foundElements[0], p_ReadRule.HowToReadElement.LocateElementDetail.TargetAttributeDetail);
                    }
                }
                else
                {
                    r_result.ScalarValue.TextValue = GetElementAttribute(p_targetItem.DriverElement, p_ReadRule.HowToReadElement.LocateElementDetail.TargetAttributeDetail);

                }
            }
            return r_result;
        }


        private void ProcessTabularRuleForDataItem(InteractionCapsule p_ScopeElement, DataItem p_targetItem, UseTabularElementRule p_tabularRule,
            DataItem p_dataInputAndResult, ExecutionModeEnum p_executionMode, OperationConfig p_operationConfig)
        {
            //if (p_dataInputAndResult.DataType == DataTypeEnum.Tabular)
            //{
            //    // @02/08/20 10:40am
            //    // get rows, then for each row
            //    // build identifying cell
            //    // process other columns
            //    // next
            //    if (p_dataInputAndResult.TabularValue == null)
            //    {
            //        p_dataInputAndResult.TabularValue = new TabularData();
            //    }
            //    List<TabularColumn> columns = GetTableColumns(p_targetItem, p_tabularRule);
            //    if (columns != null && columns.Count == p_tabularRule.CellRuleList.Count)
            //    {
            //        int columnKey = 1;
            //        foreach (var column in columns)
            //        {
            //            var targetColumn = p_dataInputAndResult.TabularValue.GetColumn(columnKey);
            //            if (targetColumn == null)
            //            {
            //                p_dataInputAndResult.TabularValue.AddColumn(column.ColumnName, column.DataType);
            //            }
            //            ++columnKey;
            //        }
            //        var myRows = GetElementsInScope(p_targetItem.DriverElement, p_tabularRule.RowIdentifier.Locator);
            //        if (myRows != null)
            //        {
            //            foreach (var myRowElement in myRows)
            //            {
            //                var myTableRow = new Dictionary<int, DataItem>();
            //                p_dataInputAndResult.TabularValue.AddRow(myTableRow);
            //                for (int i = 0; i < p_dataInputAndResult.TabularValue.ColumnCount; ++i)
            //                {
            //                    string columnName = p_dataInputAndResult.TabularValue.GetColumn(i + 1).ColumnName;

            //                    if (p_tabularRule.CellRuleList[columnName].UsageRule.ReadRule != null)
            //                    {
            //                        DataItem myResult = new DataItem() { ScalarValue = new ScalarData() };
            //                        ProcessReadRulesForDataItem(new DataItem() { DriverElement = myRowElement },
            //                            p_tabularRule.CellRuleList[columnName].UsageRule.ReadRule,
            //                            myResult, p_operationConfig, p_ActivityTrace);
            //                        myTableRow.Add(i + 1, myResult);
            //                    }
            //                    else if (p_tabularRule.CellRuleList[columnName].UsageRule.InputRule != null)
            //                    {
            //                        DataItem myResult = new DataItem() { ScalarValue = new ScalarData() };
            //                        ProcessInputRulesForDataItem(p_ScopeElement, new DataItem() { DriverElement = myRowElement },
            //                            p_tabularRule.CellRuleList[columnName].UsageRule.InputRule,
            //                            myResult, p_operationConfig, p_ActivityTrace);
            //                        myTableRow.Add(i + 1, myResult);
            //                    }
            //                    else if (p_tabularRule.CellRuleList[columnName].UsageRule.TabularRule != null)
            //                    {
            //                        DataItem myResult = new DataItem() { ScalarValue = new ScalarData() };
            //                        ProcessTabularRuleForDataItem(p_ScopeElement, new DataItem() { DriverElement = myRowElement },
            //                            p_tabularRule.CellRuleList[columnName].UsageRule.TabularRule,
            //                            myResult, p_operationConfig, p_ActivityTrace);
            //                        myTableRow.Add(i + 1, myResult);
            //                    }
            //                }

            //            }
            //        }
            //    }
            //}
        }

        private List<TabularColumn> GetTableColumns(DataItem p_targetItem, UseTabularElementRule p_tabularRule)
        {
            List<TabularColumn> r_columnList = null;

            //List<InteractionCapsule> myRows = null;
            //if (p_tabularRule.IsFirstRowHeader)
            //{
            //    myRows = GetElementsInScope(p_targetItem.DriverElement, p_tabularRule.RowIdentifier.Locator);
            //}
            //else
            //{
            //    myRows = GetElementsInScope(p_targetItem.DriverElement, p_tabularRule.ColumnHeaderIdentifier.Locator);
            //}
            //if (myRows != null)
            //{
            //    r_columnList = new List<TabularColumn>();
            //    foreach (var myRowElement in myRows)
            //    {
            //        string columnHeader = GetElementAttribute(myRowElement, p_tabularRule.RowIdentifier.TargetProperty);
            //        if (!string.IsNullOrEmpty(columnHeader))
            //        {
            //            var myColumn = new TabularColumn() { ColumnName = columnHeader, DataType = DataTypeEnum.Text };
            //            r_columnList.Add(myColumn);
            //        }
            //    }
            //}

            return r_columnList;
        }

        private InteractionResult ProcessInputRuleForDataItem(InteractionCapsule p_ScopeElement, DataItem p_targetItem,
            DataItem p_dataItem, ElementInputRule p_InputRule, OperationConfig p_operationConfig, Guid? p_activityExecutionContextId)
        {
            InteractionResult r_result = new InteractionResult();
            if (p_InputRule != null)
            {
                if (p_InputRule.CustomValueFindAndSetRule != null)
                {
                    r_result = ProcessCustomValueFindAndSetRule(p_ScopeElement, p_targetItem, p_InputRule.CustomValueFindAndSetRule,
                            p_dataItem, p_operationConfig, p_activityExecutionContextId);
                }
                else
                {
                    if (Enum.GetName(typeof(InputGroupTypeEnum), p_InputRule.ElementGroupType).Contains("Select"))
                    {
                        r_result = ProcessSelectionBasedFindAndSetRule(p_ScopeElement, p_targetItem, p_dataItem, p_InputRule.StandardValueFindAndSetRule,
                            p_InputRule.ElementGroupType, p_operationConfig, p_activityExecutionContextId);

                    }
                    else
                    {
                        r_result = ProcessStandardValueFindAndSetRule(p_ScopeElement, p_targetItem, p_InputRule.StandardValueFindAndSetRule,
                            p_dataItem, p_operationConfig, p_activityExecutionContextId);
                    }
                }
            }
            return r_result;
        }

        private InteractionResult ProcessSelectionBasedFindAndSetRule(InteractionCapsule p_parentScope, DataItem p_targetItem, DataItem p_dataItem, StandardInputValueFindAndSetRule p_standardValueFindAndSetRule,
            InputGroupTypeEnum p_elementGroupType, OperationConfig p_operationConfig, Guid? p_activityExecutionContextId)
        {
            InteractionResult r_result = new InteractionResult();

            if (p_targetItem != null && p_standardValueFindAndSetRule?.SetRule?.HowToSetValue != null)
            {
                if (p_elementGroupType == InputGroupTypeEnum.SingleSelect)
                {
                    if (p_standardValueFindAndSetRule?.FindRule != null)
                    {
                        if (p_standardValueFindAndSetRule.FindRule.HowToFindValue?.LocateElementDetail?.SelectionActivity != null)
                        {
                            p_targetItem = ProcessResultBasedActivity(p_parentScope, p_standardValueFindAndSetRule.FindRule.HowToFindValue.LocateElementDetail.SelectionActivity,
                                ExecutionModeEnum.Recon, p_operationConfig);
                            PerformElementInteraction(new InteractionCapsule() { TargetWebElement = p_targetItem },
                                p_standardValueFindAndSetRule.SetRule.HowToSetValue, p_operationConfig, false, p_activityExecutionContextId);
                        }
                        else
                        {
                            if (p_standardValueFindAndSetRule.FindRule.HowToFindValue.LocateElementDetail.TargetAttributeDetail != null)
                            {
                                if (p_standardValueFindAndSetRule.FindRule.HowToFindValue.LocateElementDetail.Locator != null)
                                {
                                    string elementWithValueLocator = BuildXPathForScopeWithIdentifier(p_standardValueFindAndSetRule.FindRule.HowToFindValue.LocateElementDetail.Locator,
                                                  null, p_standardValueFindAndSetRule.FindRule.HowToFindValue.LocateElementDetail.TargetAttributeDetail,
                                                  p_standardValueFindAndSetRule.FindRule.HowToFindValue.LocateElementDetail.LocatorDirection.Value,
                                                  p_dataItem.ScalarValue.TextValue);
                                    if (elementWithValueLocator.Contains("//option"))
                                    {
                                        ProcessInteractionRequest(new InteractionRequest()
                                        {
                                            RequestType = InteractionRequestTypeEnum.SelectDropDownItem,
                                            TargetItem = p_targetItem,
                                            TextToSetOrSelect = p_dataItem.ScalarValue.TextValue,
                                            InteractionLatencyInSeconds = p_operationConfig.OperationLatencyInSeconds
                                        });
                                        p_dataItem.ElementType = ElementTypeEnum.Select;
                                    }
                                    else
                                    {
                                        var foundElements = ProcessInteractionRequest(new InteractionRequest()
                                        {
                                            RequestType = InteractionRequestTypeEnum.FindElements,
                                            TargetItem = p_targetItem,
                                            XPathSearchText = elementWithValueLocator.StartsWith(".") ? elementWithValueLocator : string.Format(".{0}", elementWithValueLocator),
                                        }).CapsuleList;
                                        if (foundElements != null && foundElements.Count > 0)
                                        {
                                            PerformElementInteraction(foundElements[0], p_standardValueFindAndSetRule.SetRule.HowToSetValue,
                                                p_operationConfig, false, p_activityExecutionContextId);

                                        }
                                        else
                                        {
                                            ProcessInteractionRequest(new InteractionRequest()
                                            {
                                                RequestType = InteractionRequestTypeEnum.SelectDropDownItem,
                                                TargetItem = p_targetItem,
                                                TextToSetOrSelect = p_dataItem.ScalarValue.TextValue,
                                                InteractionLatencyInSeconds = p_operationConfig.OperationLatencyInSeconds
                                            });
                                        }
                                    }
                                }
                                else
                                {
                                    string elementAttributeValue = GetElementAttribute(new InteractionCapsule() { TargetWebElement = p_targetItem },
                                        p_standardValueFindAndSetRule.FindRule.HowToFindValue.LocateElementDetail.TargetAttributeDetail);
                                    if (elementAttributeValue == p_dataItem.ScalarValue.TextValue)
                                    {
                                        PerformElementInteraction(new InteractionCapsule() { TargetWebElement = p_targetItem },
                                            p_standardValueFindAndSetRule.SetRule.HowToSetValue, p_operationConfig, false, p_activityExecutionContextId);
                                    }
                                }
                            }
                        }

                    }

                }
            }
            return r_result;
        }


        // @ 07/08/20 12:59pm
        //enemy identified - zombie mode!
        private InteractionResult ProcessStandardValueFindAndSetRule(InteractionCapsule p_parentScope, DataItem p_targetItem, StandardInputValueFindAndSetRule p_standardValueFindAndSetRule,
            DataItem p_dataItem, OperationConfig p_operationConfig, Guid? p_activityExecutionContextId)
        {
            InteractionResult r_result = new InteractionResult();

            if (p_standardValueFindAndSetRule?.FindRule != null && !p_standardValueFindAndSetRule.FindRule.HowToFindValue.IsEmpty)
            {
                p_targetItem = GetTargetItemForInputFindRule(p_parentScope, p_targetItem, p_dataItem, p_standardValueFindAndSetRule.FindRule, p_operationConfig);
            }

            if (p_targetItem != null && p_standardValueFindAndSetRule?.SetRule?.HowToSetValue?.InputDetail != null)
            {
                if (p_standardValueFindAndSetRule.SetRule.HowToSetValue.InputDetail.IsUseDataValue)
                {
                    p_standardValueFindAndSetRule.SetRule.HowToSetValue.InputDetail.InputText = p_dataItem.ScalarValue.TextValue;
                }
                r_result = PerformElementInteraction(p_targetItem.DriverElement, p_standardValueFindAndSetRule.SetRule.HowToSetValue,
                    p_operationConfig, false, p_activityExecutionContextId);

            }
            return r_result;

        }


        private DataItem GetTargetItemForInputFindRule(InteractionCapsule p_parentScope, DataItem p_targetItem, DataItem p_dataItem, InputValueFindRule findRule,
            OperationConfig p_operationConfig)
        {
            DataItem r_targetItem = null;

            if (findRule != null)
            {
                if (findRule.HowToFindValue?.LocateElementDetail?.SelectionActivity != null)
                {
                    r_targetItem = ProcessResultBasedActivity(p_parentScope, findRule.HowToFindValue.LocateElementDetail.SelectionActivity, ExecutionModeEnum.Recon, p_operationConfig);
                }
                else if (findRule.HowToFindValue?.LocateElementDetail?.Locator != null)
                {
                    string locatorXPath = BuildXPathForElement(findRule.HowToFindValue.LocateElementDetail.Locator, false);
                    if (findRule.HowToFindValue.LocateElementDetail.LocatorDirection == ElementPathDirectionEnum.Ancestor)
                    {
                        locatorXPath = FormatXPathForAncestor(locatorXPath);
                    }
                    var myResult = ProcessInteractionRequest(new InteractionRequest()
                    {
                        RequestType = InteractionRequestTypeEnum.FindElements,
                        TargetItem = p_targetItem,
                        XPathSearchText = locatorXPath.StartsWith(".") ? locatorXPath : string.Format(".{0}", locatorXPath),
                    }).CapsuleList;
                    if (myResult != null && findRule.HowToFindValue.LocateElementDetail.TargetAttributeDetail != null)
                    {
                        foreach (var candidateElement in myResult)
                        {
                            var attributeValue = GetElementAttribute(candidateElement,
                                findRule.HowToFindValue.LocateElementDetail.TargetAttributeDetail);
                            if (p_dataItem.ScalarValueList?.Count > 0)
                            {
                                if (p_dataItem.ScalarValueList.Any(x => x.TextValue.Trim().ToLower() == attributeValue.Trim().ToLower()))
                                {
                                    r_targetItem = new DataItem()
                                    {
                                        DriverElement = candidateElement
                                    };
                                    break;
                                }
                            }
                            else if (attributeValue.Trim().ToLower() == p_dataItem.ScalarValue.TextValue.Trim().ToLower())
                            {
                                r_targetItem = new DataItem()
                                {
                                    DriverElement = candidateElement
                                };
                                break;
                            }
                        }
                    }
                }
            }
            return r_targetItem ?? p_targetItem;
        }


        private InteractionResult ProcessCustomValueFindAndSetRule(InteractionCapsule p_parentScope, DataItem p_targetItem,
            CustomInputValueFindAndSetRule p_customValueFindAndSetRule, DataItem p_dataItem,
            OperationConfig p_operationConfig, Guid? p_activityExecutionContextId)
        {
            InteractionResult r_result = new InteractionResult();

            if (p_customValueFindAndSetRule.HowToInvokeSelector?.InputDetail != null)
            {
                p_dataItem.DriverElement = p_targetItem.DriverElement;
                if (p_customValueFindAndSetRule.HowToInvokeSelector.InputDetail.InputType == InputTypeEnum.Keyboard)
                {
                    string inputText = p_customValueFindAndSetRule.HowToInvokeSelector.InputDetail.InputText;

                    if (p_customValueFindAndSetRule.HowToInvokeSelector.InputDetail.IsUseDataValue)
                    {
                        inputText = p_dataItem.ScalarValue.TextValue.Trim().ToLower();
                    }
                    DataItem inputElement = p_targetItem;
                    if (p_customValueFindAndSetRule.HowToInvokeSelector.LocateElementDetail.Locator != null)
                    {
                        var targetItemList = GetElementsInScope(p_targetItem.DriverElement,
                            p_customValueFindAndSetRule.HowToInvokeSelector.LocateElementDetail.Locator,
                            p_customValueFindAndSetRule.HowToInvokeSelector.LocateElementDetail.LocatorDirection, false);
                        if (targetItemList != null)
                        {
                            inputElement = new DataItem() { DriverElement = targetItemList[0] };
                        }
                    }

                    r_result = SetCustomInputValue(p_targetItem, inputElement, inputText, p_customValueFindAndSetRule.FindAndSetRule, p_operationConfig);

                    p_dataItem.VerifiedValue = VerifyInput(p_dataItem, inputText, p_customValueFindAndSetRule.FindAndSetRule.VerifyRule);

                }

                else if (p_customValueFindAndSetRule.HowToInvokeSelector.InputDetail.InputType == InputTypeEnum.MouseClick)
                {
                    DataItem itemToClick = p_targetItem;

                    if (p_customValueFindAndSetRule.HowToInvokeSelector.LocateElementDetail != null)
                    {
                        if (p_customValueFindAndSetRule.HowToInvokeSelector.LocateElementDetail.Locator != null)
                        {
                            string locatorXPath = BuildXPathForElement(p_customValueFindAndSetRule.HowToInvokeSelector.LocateElementDetail.Locator, false);
                            if (p_customValueFindAndSetRule.HowToInvokeSelector.LocateElementDetail.LocatorDirection == ElementPathDirectionEnum.Ancestor)
                            {
                                locatorXPath = FormatXPathForAncestor(locatorXPath);
                            }
                            var myResult = ProcessInteractionRequest(new InteractionRequest()
                            {
                                RequestType = InteractionRequestTypeEnum.FindElements,
                                TargetItem = p_targetItem,
                                XPathSearchText = locatorXPath.StartsWith(".") ? locatorXPath : string.Format(".{0}", locatorXPath),
                            }).CapsuleList;

                            if (myResult != null)
                            {
                                itemToClick = new DataItem()
                                {
                                    DriverElement = myResult[0]
                                };
                            }
                        }

                    }
                    if (itemToClick != null)
                    {
                        ProcessInteractionRequest(new InteractionRequest()
                        {
                            RequestType = InteractionRequestTypeEnum.SendClick,
                            TargetItem = itemToClick,
                            InteractionLatencyInSeconds = p_operationConfig.OperationLatencyInSeconds
                        });
                    }
                }
            }
            if (p_customValueFindAndSetRule.FindAndSetRule != null)
            {
                r_result = ProcessStandardValueFindAndSetRule(p_parentScope, p_targetItem, p_customValueFindAndSetRule.FindAndSetRule,
                                               p_dataItem, p_operationConfig, p_activityExecutionContextId);
            }
            return r_result;

        }


        private InteractionResult SetCustomInputValue(DataItem p_targetScopeItem, DataItem p_targetInputItem,
            string p_inputValue, StandardInputValueFindAndSetRule p_findAndSetRule,
           OperationConfig p_operationConfig)
        {
            InteractionResult r_result = new InteractionResult();

            if (p_findAndSetRule?.SetRule?.HowToSetValue?.InputDetail != null &&
                p_findAndSetRule.SetRule.HowToSetValue.InputDetail.InputType == InputTypeEnum.MouseClick)
            {
                if (p_findAndSetRule.FindRule?.HowToFindValue?.LocateElementDetail.Locator != null)
                {
                    string xPathScope = BuildXPathForElement(p_findAndSetRule.FindRule.HowToFindValue.LocateElementDetail.Locator, false);
                    if (!string.IsNullOrEmpty(xPathScope))
                    {
                        var inputText = p_inputValue.EndsWith("*") ? p_inputValue.Substring(0, p_inputValue.Length - 1) : p_inputValue;
                        DataItem matchedElement = GetMatchedCustomSetElement(p_targetScopeItem, p_targetInputItem, p_findAndSetRule, inputText);

                        if (matchedElement != null)
                        {
                            r_result = ProcessInteractionRequest(new InteractionRequest()
                            {
                                RequestType = InteractionRequestTypeEnum.ClickToSelect,
                                TargetItem = matchedElement,
                                InteractionLatencyInSeconds = p_operationConfig.OperationLatencyInSeconds
                            });
                        }
                    }
                }
                else
                {
                    ProcessInteractionRequest(new InteractionRequest()
                    {
                        RequestType = InteractionRequestTypeEnum.SendText,
                        TargetItem = p_targetInputItem,
                        TextToSetOrSelect = p_inputValue,
                    });

                    SuspendTillTimeout(2);

                    var valueXPath = BuildXPathForElement(p_findAndSetRule.SetRule.HowToSetValue.LocateElementDetail.Locator, false);

                    if (p_findAndSetRule.SetRule.HowToSetValue.LocateElementDetail.LocatorDirection.HasValue
                        && p_findAndSetRule.SetRule.HowToSetValue.LocateElementDetail.LocatorDirection == ElementPathDirectionEnum.Ancestor)
                    {
                        valueXPath = FormatXPathForAncestor(valueXPath);
                    }
                    var myResult = ProcessInteractionRequest(new InteractionRequest()
                    {
                        RequestType = InteractionRequestTypeEnum.FindElements,
                        TargetItem = p_targetScopeItem,
                        XPathSearchText = valueXPath.StartsWith(".") ? valueXPath : string.Format(".{0}", valueXPath),
                    });
                    if (myResult.IsSuccess)
                    {
                        var srcElements = myResult.CapsuleList;

                        if (srcElements != null && srcElements.Count > 0)
                        {
                            r_result = ProcessInteractionRequest(new InteractionRequest()
                            {
                                RequestType = InteractionRequestTypeEnum.ClickToSelect,
                                TargetItem = new DataItem() { DriverElement = srcElements[0] },
                            });
                        }

                    }

                }

            }
            return r_result;
        }


        private DataItem GetMatchedCustomSetElement(DataItem p_targetScopeItem, DataItem p_targetInputItem,
            StandardInputValueFindAndSetRule p_findAndSetRule, string p_inputText)
        {
            DataItem r_matchedElement = null;

            int attemptLimit = 3;
            int attemptCount = 0;
            while (r_matchedElement == null && attemptCount-- < attemptLimit)
            {
                int inputLength = 1;
                while (inputLength <= p_inputText.Length)
                {
                    var valueToUse = p_inputText.Substring(0, inputLength++);
                    ProcessInteractionRequest(new InteractionRequest()
                    {
                        RequestType = InteractionRequestTypeEnum.SendText,
                        TargetItem = p_targetInputItem,
                        TextToSetOrSelect = valueToUse,
                    });

                    SuspendTillTimeout(2);

                    var valueXPath = BuildXPathForScopeWithIdentifier(null, p_findAndSetRule.FindRule.HowToFindValue.LocateElementDetail.Locator,
                        p_findAndSetRule.FindRule.HowToFindValue.LocateElementDetail.TargetAttributeDetail,
                        p_findAndSetRule.FindRule.HowToFindValue.LocateElementDetail.LocatorDirection, p_inputText);

                    var myResult = ProcessInteractionRequest(new InteractionRequest()
                    {
                        RequestType = InteractionRequestTypeEnum.FindElements,
                        TargetItem = p_targetScopeItem,
                        XPathSearchText = valueXPath.StartsWith(".") ? valueXPath : string.Format(".{0}", valueXPath),
                    });
                    if (myResult.IsSuccess)
                    {
                        var srcElements = myResult.CapsuleList;

                        if (srcElements != null && srcElements.Count > 0)
                        {
                            r_matchedElement = new DataItem() { DriverElement = srcElements[0] };
                            break;
                        }

                    }
                }
            }
            return r_matchedElement;
        }


        private PostAlertReactionEnum CommenceActivity(InteractionCapsule p_scopeElement, InteractWithElement p_howToCommenceRule,
            OperationConfig p_operationConfig, Guid? p_activityExecutionContextId = null)
        {
            PostAlertReactionEnum r_alertReaction = PostAlertReactionEnum.NoAlert;
            if (p_scopeElement != null && p_howToCommenceRule != null && p_howToCommenceRule.InputDetail != null)
            {
                r_alertReaction = PerformElementInteractionForAlerts(p_scopeElement, p_howToCommenceRule, p_operationConfig, p_activityExecutionContextId);
            }
            return r_alertReaction;
        }


        private PostAlertReactionEnum ConcludeActivity(InteractionCapsule p_scopeElement, InteractWithElement p_howToCompleteRule,
            OperationConfig p_operationConfig, Guid? p_activityExecutionContextId)
        {
            PostAlertReactionEnum r_alertReaction = PostAlertReactionEnum.NoAlert;

            ProcessingActionStep myTraceInfo = new ProcessingActionStep()
            {
                MethodName = "ConcludeActivity",
                ActivityExecutionContextId = p_activityExecutionContextId
            };

            ExecutionTraceIM.CreateProcessingTraceStep(myTraceInfo, string.Format("Start"));

            if (p_scopeElement != null && p_howToCompleteRule != null && p_howToCompleteRule.InputDetail != null)
            {
                r_alertReaction = PerformElementInteractionForAlerts(p_scopeElement, p_howToCompleteRule, p_operationConfig, p_activityExecutionContextId);
            }
            else
            {
                ExecutionTraceIM.CreateProcessingTraceStep(myTraceInfo, string.Format("Activity conclusion not defined"));

            }
            ExecutionTraceIM.CreateProcessingTraceStep(myTraceInfo, string.Format("End"));
            return r_alertReaction;

        }



        private List<InteractionCapsule> GetElementsInScope(InteractionCapsule p_scopeElement, ElementBranch p_locator,
            ElementPathDirectionEnum? p_locatorDirection = null, bool p_checkForAlerts = true)
        {
            List<InteractionCapsule> r_ItemList = null;

            if (p_scopeElement != null && p_locator != null)
            {
                string itemXPath = BuildXPathForElement(p_locator, false);
                if (p_locatorDirection.HasValue && p_locatorDirection == ElementPathDirectionEnum.Ancestor)
                {
                    itemXPath = FormatXPathForAncestor(itemXPath);
                }
                if (!string.IsNullOrEmpty(itemXPath))
                {
                    r_ItemList = ProcessInteractionRequest(new InteractionRequest()
                    {
                        RequestType = InteractionRequestTypeEnum.FindElements,
                        TargetItem = new DataItem() { DriverElement = p_scopeElement },
                        XPathSearchText = itemXPath.StartsWith(".") ? itemXPath : string.Format(".{0}", itemXPath),
                        CheckForAlerts = p_checkForAlerts
                    }).CapsuleList;

                }
            }
            return r_ItemList;
        }


        private PostAlertReactionEnum PerformElementInteractionForAlerts(InteractionCapsule p_scopeElement, InteractWithElement p_interactionDetail,
            OperationConfig p_operationConfig, Guid? p_activityExecutionContextId)
        {
            PostAlertReactionEnum r_alertReaction = PostAlertReactionEnum.NoAlert;

            PerformElementInteraction(p_scopeElement, p_interactionDetail, p_operationConfig, false, p_activityExecutionContextId);

            var effectiveReaction = ProcessAlertConfig(p_operationConfig, p_activityExecutionContextId);
            if (effectiveReaction != null)
            {
                switch (effectiveReaction.AlertReaction)
                {
                    case PostAlertReactionEnum.RetryInteraction:
                        if (effectiveReaction.AssociatedAlert._RetryCount_++ < p_operationConfig.RetryLimit)
                        {
                            PerformElementInteraction(p_scopeElement, p_interactionDetail, p_operationConfig, false, p_activityExecutionContextId);
                        }
                        break;
                    case PostAlertReactionEnum.Break:
                        throw new ExitJourneyException();

                    default:
                        r_alertReaction = effectiveReaction.AlertReaction;
                        break;
                }
            }
            return r_alertReaction;
        }


        private InteractionResult PerformElementInteraction(InteractionCapsule p_scopeElement, InteractWithElement p_interactionDetail,
            OperationConfig p_operationConfig, bool p_checkForAlerts, Guid? p_activityExecutionContextId)
        {
            InteractionResult r_result = new InteractionResult();

            ProcessingActionStep myTraceInfo = new ProcessingActionStep()
            {
                MethodName = string.Format("PerformElementInteraction (p_scopeElement.WebElementId={0})", p_scopeElement.WebElementId),
                ActivityExecutionContextId = p_activityExecutionContextId
            };

            ExecutionTraceIM.CreateProcessingTraceStep(myTraceInfo, string.Format("Start"));
            InteractionCapsule myTargetElement = null;
            if (p_interactionDetail?.LocateElementDetail?.Locator != null)
            {
                var foundElements = GetElementsInScope(p_scopeElement, p_interactionDetail.LocateElementDetail.Locator,
                    p_interactionDetail.LocateElementDetail.LocatorDirection, p_checkForAlerts);
                if (foundElements != null && foundElements.Count > 0)
                {
                    ExecutionTraceIM.CreateProcessingTraceStep(myTraceInfo, string.Format("Found {0} element(s)", foundElements.Count));

                    myTargetElement = foundElements[0];
                }
            }
            else
            {
                myTargetElement = p_scopeElement;
            }
            if (myTargetElement != null && p_interactionDetail != null && p_interactionDetail.InputDetail != null)
            {
                if (p_interactionDetail.InputDetail.InputType == InputTypeEnum.MouseClick)
                {
                    ExecutionTraceIM.CreateProcessingTraceStep(myTraceInfo, string.Format("Sending mouse click"));
                    r_result = ProcessInteractionRequest(new InteractionRequest()
                    {
                        RequestType = InteractionRequestTypeEnum.SendClick,
                        TargetItem = new DataItem() { DriverElement = myTargetElement },
                        CheckForAlerts = p_checkForAlerts,
                        InteractionLatencyInSeconds = p_operationConfig?.OperationLatencyInSeconds
                    });
                }
                else if (p_interactionDetail.InputDetail.InputType == InputTypeEnum.Keyboard)
                {

                    if (!string.IsNullOrEmpty(p_interactionDetail.InputDetail.InputText))
                    {
                        r_result = ProcessInteractionRequest(new InteractionRequest()
                        {
                            RequestType = p_interactionDetail.InputDetail.IsSelectBeforeInput
                                ? InteractionRequestTypeEnum.SelectBeforeSendText : InteractionRequestTypeEnum.SendText,
                            TargetItem = new DataItem() { DriverElement = myTargetElement },
                            TextToSetOrSelect = p_interactionDetail.InputDetail.InputText,
                            InteractionLatencyInSeconds = p_operationConfig?.OperationLatencyInSeconds
                        });
                    }
                    if (p_interactionDetail.InputDetail.SpecialKey != SpecialKeysEnum.None)
                    {
                        r_result = ProcessInteractionRequest(new InteractionRequest()
                        {
                            RequestType = InteractionRequestTypeEnum.SendSpecialKeys,
                            TargetItem = new DataItem() { DriverElement = myTargetElement },
                            SpecialKeyToSend = p_interactionDetail.InputDetail.SpecialKey,
                            CheckForAlerts = p_checkForAlerts,
                            InteractionLatencyInSeconds = p_operationConfig?.OperationLatencyInSeconds
                        });
                    }

                }
                if (p_interactionDetail.NextStep != null)
                {
                    r_result = PerformElementInteraction(p_scopeElement, p_interactionDetail.NextStep, p_operationConfig, p_checkForAlerts, p_activityExecutionContextId);
                }
            }
            else
            {
                ExecutionTraceIM.CreateProcessingTraceStep(myTraceInfo, string.Format("Target element not found/set"));

            }
            return r_result;
        }

        private string GetElementAttribute(InteractionCapsule p_targetElement, ElementAttributeSpecification p_attributeRequested)
        {
            string r_attributeValue = ProcessInteractionRequest(new InteractionRequest()
            {
                RequestType = InteractionRequestTypeEnum.GetAttribute,
                TargetItem = new DataItem() { DriverElement = p_targetElement },
                AttributeRequested = p_attributeRequested
            }).PageElementAttributeValue;

            return r_attributeValue;
        }


        internal InteractionCapsule ProcessAlertConfig(OperationConfig p_operationConfig, Guid? p_activityExecutionContextId)
        {
            InteractionCapsule r_targetAlertCapsule = FindActiveAlert(p_operationConfig);
            if (r_targetAlertCapsule != null && p_operationConfig.AlertReaction != null)
            {
                if (r_targetAlertCapsule.AssociatedAlert.ResponseList != null && r_targetAlertCapsule.AssociatedAlert.ResponseList.ContainsKey(AlertResponseTypeEnum.Cancel))
                {
                    PerformElementInteraction(r_targetAlertCapsule,
                        r_targetAlertCapsule.AssociatedAlert.ResponseList[AlertResponseTypeEnum.Cancel].ResponseMethod,
                        p_operationConfig, false, p_activityExecutionContextId);
                }
                r_targetAlertCapsule.AlertReaction = p_operationConfig.AlertReaction[r_targetAlertCapsule.AssociatedAlert.AlertType];

            }
            return r_targetAlertCapsule;
        }


        private InteractionCapsule FindActiveAlert(OperationConfig p_operationConfig)
        {
            InteractionCapsule r_targetElementCapsule = null;

            if (p_operationConfig != null && p_operationConfig.AlertDefinitionList != null)
            {
                foreach (var alertDefinition in p_operationConfig.AlertDefinitionList)
                {
                    if (alertDefinition.AlertLocator != null)
                    {
                        string itemXPath = BuildXPathForElement(alertDefinition.AlertLocator, false);

                        if (!string.IsNullOrEmpty(itemXPath))
                        {
                            var myResult = FindSinglePageElement(new InteractionRequest() { RequestType = InteractionRequestTypeEnum.FindSingleElement, XPathSearchText = itemXPath, SecondsToWait = 0 });

                            if (myResult != null && myResult.CapsuleList != null)
                            {
                                foreach (var myElementCapsule in myResult.CapsuleList)
                                {
                                    bool isVisible = false;
                                    var propertyResult = ProcessInteractionRequest(new InteractionRequest()
                                    {
                                        RequestType = InteractionRequestTypeEnum.GetProperty,
                                        TargetItem = new DataItem() { DriverElement = myElementCapsule },
                                        PropertyRequested = ElementPropertyEnum.Visible,
                                        CheckForAlerts = false
                                    }
                                    );
                                    if (propertyResult.IsSuccess && propertyResult.PageElementPropertyValue != null)
                                    {
                                        isVisible = propertyResult.PageElementPropertyValue;
                                    }
                                    if (isVisible)
                                    {
                                        r_targetElementCapsule = myElementCapsule;
                                        r_targetElementCapsule.AssociatedAlert = alertDefinition;
                                        break;
                                    }
                                }

                            }
                        }
                    }
                }
            }

            return r_targetElementCapsule;
        }

        internal bool CheckBusySignal(Guid? p_activityExecutionContextId)
        {
            var alertReaction = ProcessAlertConfig(ConfigIM.GetSystemConfigurationSettings(), p_activityExecutionContextId);
            if (alertReaction != null && alertReaction.AssociatedAlert.AlertType == AlertTypeEnum.Busy)
            {
                SuspendTillTimeout(1);
                if (!CheckBusySignal(p_activityExecutionContextId))
                {
                    return false;
                }
            }
            return false;
        }


        public List<string> GetIdentifiersForActivityRule(InteractionCapsule p_parentScope, ActivityRule p_activityRule)
        {
            List<string> r_identifierList = null;

            List<InteractionCapsule> p_scopeElementList = GetActivityRuleScopeWebElementList_NoIdentifier(p_parentScope, p_activityRule);
            if (p_activityRule.HowToIdentify?.IdentifyingProcedure == null)
            {
                if (p_scopeElementList?.Count() > 0)
                {
                    r_identifierList = new List<string>();
                    foreach (var myElement in p_scopeElementList)
                    {
                        if (myElement != null)
                        {
                            var attributeValue = ProcessInteractionRequest(new InteractionRequest()
                            {
                                RequestType = InteractionRequestTypeEnum.GetAttribute,
                                TargetItem = new DataItem() { DriverElement = myElement },
                                AttributeRequested = p_activityRule.HowToScope.FindingProcedure.LocateElementDetail.TargetAttributeDetail

                            }).PageElementAttributeValue;
                            if (!string.IsNullOrEmpty(attributeValue))
                            {
                                r_identifierList.Add(attributeValue);
                            }
                        }
                    }
                }
            }
            else
            {
                if (p_activityRule.HowToIdentify.IdentifyingProcedure.LocateElementDetail?.Locator != null)
                {
                    string xPathIdentifierScope = BuildXPathForElement(p_activityRule.HowToIdentify.IdentifyingProcedure.LocateElementDetail.Locator, false);
                    if (p_activityRule.HowToIdentify.IdentifyingProcedure.LocateElementDetail.LocatorDirection == ElementPathDirectionEnum.Ancestor)
                    {
                        xPathIdentifierScope = FormatXPathForAncestor(xPathIdentifierScope);
                    }
                    else
                    {
                        xPathIdentifierScope = string.Format(".{0}", xPathIdentifierScope);
                    }
                    r_identifierList = new List<string>();
                    if (p_scopeElementList?.Count() > 0)
                    {
                        foreach (var myElement in p_scopeElementList)
                        {
                            var idfElements = ProcessInteractionRequest(new InteractionRequest()
                            {
                                RequestType = InteractionRequestTypeEnum.FindElements,
                                TargetItem = new DataItem() { DriverElement = myElement },
                                XPathSearchText = xPathIdentifierScope
                            }).CapsuleList;

                            if (idfElements != null)
                            {
                                foreach (var myidfElement in idfElements)
                                {
                                    if (myidfElement != null)
                                    {
                                        var attributeValue = ProcessInteractionRequest(new InteractionRequest()
                                        {
                                            RequestType = InteractionRequestTypeEnum.GetAttribute,
                                            TargetItem = new DataItem() { DriverElement = myidfElement },
                                            AttributeRequested = p_activityRule.HowToIdentify.IdentifyingProcedure.LocateElementDetail.TargetAttributeDetail

                                        }).PageElementAttributeValue;

                                        if (!string.IsNullOrEmpty(attributeValue))
                                        {
                                            r_identifierList.Add(attributeValue);
                                        }
                                    }
                                }
                            }
                        }
                    }
                    else
                    {
                        var idfElements = ProcessInteractionRequest(new InteractionRequest()
                        {
                            RequestType = InteractionRequestTypeEnum.FindElements,
                            XPathSearchText = xPathIdentifierScope
                        }).CapsuleList;

                        if (idfElements != null)
                        {
                            foreach (var myidfElement in idfElements)
                            {
                                if (myidfElement != null)
                                {
                                    var attributeValue = ProcessInteractionRequest(new InteractionRequest()
                                    {
                                        RequestType = InteractionRequestTypeEnum.GetAttribute,
                                        TargetItem = new DataItem() { DriverElement = myidfElement },
                                        AttributeRequested = p_activityRule.HowToIdentify.IdentifyingProcedure.LocateElementDetail.TargetAttributeDetail

                                    }).PageElementAttributeValue;

                                    if (!string.IsNullOrEmpty(attributeValue))
                                    {
                                        r_identifierList.Add(attributeValue);
                                    }
                                }
                            }
                        }
                    }
                }
            }
            return r_identifierList;
        }


        private bool ActivityRuleHasIdentifier(IdentifyElementRule identifyingRule)
        {
            return identifyingRule?.IdentifyingProcedure?.LocateElementDetail?.Locator != null;
        }


        private List<DataItem> GetInputIdentifiersForElementRuleList(InteractionCapsule p_scopeElement,
            SortedDictionary<int, ElementRule> p_elementRuleList,
            string parentScopeXPath, Guid? p_activityExecutionContextId = null)
        {
            ProcessingActionStep myTraceInfo = new ProcessingActionStep()
            {
                MethodName = string.Format("GetInputIdentifiersForElementRuleList (p_scopeElement.WebElementId={0})", p_scopeElement?.WebElementId),
                ActivityExecutionContextId = p_activityExecutionContextId
            };

            ExecutionTraceIM.CreateProcessingTraceStep(myTraceInfo, string.Format("Start"));
            List<DataItem> r_dataList = new List<DataItem>();

            if (p_scopeElement != null && p_elementRuleList != null && p_elementRuleList.Count > 0)
            {
                ExecutionTraceIM.CreateProcessingTraceStep(myTraceInfo, string.Format("p_elementRuleList.Count : {0}", p_elementRuleList.Count));
                foreach (var myElementRule in p_elementRuleList.Values.Where(x => !x.IsExclusion).ToList())
                {
                    var elementRule = myElementRule;
                    if (elementRule != null)
                    {
                        if (elementRule.HowToFindElement == null)
                        {
                            elementRule = ElementRuleIM.ReadRule(elementRule.RuleId);
                        }
                        if (elementRule.HowToFindElement?.FindingProcedure != null)
                        {
                            string xPathFinder = BuildXPathForElement(elementRule.HowToFindElement.FindingProcedure.LocateElementDetail.Locator, false);
                            ExecutionTraceIM.CreateProcessingTraceStep(myTraceInfo, string.Format("elementRule.Name : {0}\nxPathFinder : {1}", elementRule.RuleName, xPathFinder));

                            var foundElements = ProcessInteractionRequest(new InteractionRequest()
                            {
                                RequestType = InteractionRequestTypeEnum.FindElements,
                                TargetItem = new DataItem() { DriverElement = p_scopeElement },
                                XPathSearchText = xPathFinder.StartsWith(".") ? xPathFinder : string.Format(".{0}", xPathFinder),
                            }).CapsuleList;

                            ExecutionTraceIM.CreateProcessingTraceStep(myTraceInfo, string.Format("foundElements.Count : {0}", foundElements == null ? "null" : foundElements.Count.ToString()));
                            var validatedElements = ValidateWebElementsAgainstSubScopes(foundElements, parentScopeXPath);
                            ExecutionTraceIM.CreateProcessingTraceStep(myTraceInfo, string.Format("validatedElements.Count : {0}", validatedElements == null ? "null" : validatedElements.Count.ToString()));
                            if (validatedElements != null && validatedElements.Count > 0)
                            {
                                PopulateInputIdentifiersByElementRule(elementRule, r_dataList, validatedElements, p_activityExecutionContextId);

                            }
                        }
                    }
                }
            }
            ExecutionTraceIM.CreateProcessingTraceStep(myTraceInfo, string.Format("End"));

            return r_dataList;
        }

        private TabularData GetTableDataForTabularRule(InteractionCapsule p_scopeElement, UseTabularElementRule p_tabularRule, Guid? p_activityExecutionContextId = null)
        {
            ProcessingActionStep myTraceInfo = new ProcessingActionStep()
            {
                MethodName = string.Format("GetTableDataForTabularRule (p_scopeElement.WebElementId={0})", p_scopeElement?.WebElementId),
                ActivityExecutionContextId = p_activityExecutionContextId
            };

            ExecutionTraceIM.CreateProcessingTraceStep(myTraceInfo, string.Format("Start"));
            TabularData r_tableData = null;

            try
            {
                if (p_scopeElement != null && p_tabularRule?.CellRuleList?.Count > 0)
                {
                    r_tableData = new TabularData();

                    bool isDataColumnLocatorDefined = false;
                    //get columns
                    //for each column, set row data
                    string xPathScope = BuildXPathForElement(p_tabularRule.DataRowLocator.LocateElementDetail.Locator, false);

                    ExecutionTraceIM.CreateProcessingTraceStep(myTraceInfo, string.Format("xPathScope = {0}", xPathScope));
                    if (!string.IsNullOrEmpty(xPathScope))
                    {
                        InteractionResult myResult = ProcessInteractionRequest(new InteractionRequest()
                        {
                            RequestType = InteractionRequestTypeEnum.FindElements,
                            TargetItem = new DataItem() { DriverElement = p_scopeElement },
                            XPathSearchText = xPathScope.StartsWith(".") ? xPathScope : string.Format(".{0}", xPathScope),
                            SecondsToWait = 10
                        });

                        ExecutionTraceIM.CreateProcessingTraceStep(myTraceInfo, string.Format("myResult.IsSuccess = {0}, myResult.CapsuleList.Count = {1}",
                            myResult.IsSuccess, myResult.CapsuleList != null ? myResult.CapsuleList.Count.ToString() : "null"));
                        if (myResult.IsSuccess && myResult.CapsuleList?.Count > 0)
                        {
                            var dataRowElements = myResult.CapsuleList;

                            //we have the data rows, now get the columns

                            List<InteractionCapsule> rowHeaderElements = null;
                            for (int dataRowIndex = 0; dataRowIndex < dataRowElements.Count; ++dataRowIndex)
                            {
                                var currentDataRowElement = dataRowElements[dataRowIndex];

                                List<ColumnData> currentRowTableItem = new List<ColumnData>();

                                //get the column elements for current row. If we have a data column locator defined then use it, otherwise use definition of each cell.
                                Dictionary<int, InteractionCapsule> currentRowColumnElementContainer = null;
                                if (p_tabularRule.DataColumnLocator?.LocateElementDetail?.Locator == null)
                                {
                                    if (p_tabularRule.CellRuleList?.Count > 0)
                                    {
                                        currentRowColumnElementContainer = new Dictionary<int, InteractionCapsule>();
                                        int? maxColumnNumber = p_tabularRule.CellRuleList.Select(x => x.PositionalIdentifier_End).Max();
                                        if (maxColumnNumber != null)
                                        {
                                            for (int i = 1; i <= maxColumnNumber; ++i)
                                            {
                                                foreach (var validCellRule in p_tabularRule.CellRuleList.Where(x => x.PositionalIdentifier_Start <= i && x.PositionalIdentifier_End >= i).ToList())
                                                {
                                                    xPathScope = BuildXPathForElement(validCellRule?.HowToFindCellItem?.LocateElementDetail?.Locator, false);

                                                    ExecutionTraceIM.CreateProcessingTraceStep(myTraceInfo, string.Format("xPathScope = {0}", xPathScope));
                                                    if (!string.IsNullOrEmpty(xPathScope))
                                                    {
                                                        myResult = ProcessInteractionRequest(new InteractionRequest()
                                                        {
                                                            RequestType = InteractionRequestTypeEnum.FindElements,
                                                            TargetItem = new DataItem() { DriverElement = currentDataRowElement },
                                                            XPathSearchText = xPathScope.StartsWith(".") ? xPathScope : string.Format(".{0}", xPathScope),
                                                            SecondsToWait = 10
                                                        });

                                                        ExecutionTraceIM.CreateProcessingTraceStep(myTraceInfo, string.Format("myResult.IsSuccess = {0}, myResult.CapsuleList.Count = {1}",
                                                            myResult.IsSuccess, myResult.CapsuleList != null ? myResult.CapsuleList.Count.ToString() : "null"));

                                                        if (myResult.IsSuccess && myResult.CapsuleList?.Count > 0)
                                                        {
                                                            currentRowColumnElementContainer.Add(i, myResult.CapsuleList[0]);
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
                                    isDataColumnLocatorDefined = true;
                                    xPathScope = BuildXPathForElement(p_tabularRule.DataColumnLocator.LocateElementDetail.Locator, false);

                                    ExecutionTraceIM.CreateProcessingTraceStep(myTraceInfo, string.Format("xPathScope = {0}", xPathScope));
                                    if (!string.IsNullOrEmpty(xPathScope))
                                    {
                                        myResult = ProcessInteractionRequest(new InteractionRequest()
                                        {
                                            RequestType = InteractionRequestTypeEnum.FindElements,
                                            TargetItem = new DataItem() { DriverElement = currentDataRowElement },
                                            XPathSearchText = xPathScope.StartsWith(".") ? xPathScope : string.Format(".{0}", xPathScope),
                                            SecondsToWait = 10
                                        });

                                        ExecutionTraceIM.CreateProcessingTraceStep(myTraceInfo, string.Format("myResult.IsSuccess = {0}, myResult.CapsuleList.Count = {1}",
                                            myResult.IsSuccess, myResult.CapsuleList != null ? myResult.CapsuleList.Count.ToString() : "null"));

                                        if (myResult.IsSuccess && myResult.CapsuleList?.Count > 0)
                                        {
                                            currentRowColumnElementContainer = new Dictionary<int, InteractionCapsule>();
                                            for (int i = 0; i < myResult.CapsuleList.Count; ++i)
                                            {
                                                currentRowColumnElementContainer.Add(i + 1, myResult.CapsuleList[i]);
                                            }
                                        }
                                    }
                                }
                                if (currentRowColumnElementContainer?.Count > 0)
                                {
                                    foreach (var currentRowColumnItem in currentRowColumnElementContainer.OrderBy(x => x.Key))
                                    {
                                        ColumnIdentity currentColumnIdentity = new ColumnIdentity();

                                        // determine valid cell rules for current column
                                        List<TableCellRule> cellRulesForColumn = p_tabularRule.CellRuleList.Where(x => x.PositionalIdentifier_Start <= currentRowColumnItem.Key
                                        && (x.PositionalIdentifier_End == null || x.PositionalIdentifier_End >= currentRowColumnItem.Key)).ToList();
                                        if (isDataColumnLocatorDefined)
                                        {
                                            for (int i = 0; i < cellRulesForColumn.Count;)
                                            {
                                                var curCellRule = cellRulesForColumn[i];
                                                xPathScope = BuildXPathForElement(curCellRule?.HowToFindCellItem?.LocateElementDetail?.Locator, false);

                                                ExecutionTraceIM.CreateProcessingTraceStep(myTraceInfo, string.Format("xPathScope = {0}", xPathScope));
                                                if (!string.IsNullOrEmpty(xPathScope))
                                                {
                                                    myResult = ProcessInteractionRequest(new InteractionRequest()
                                                    {
                                                        RequestType = InteractionRequestTypeEnum.FindElements,
                                                        TargetItem = new DataItem() { DriverElement = currentRowColumnItem.Value },
                                                        XPathSearchText = xPathScope.StartsWith(".") ? xPathScope : string.Format(".{0}", xPathScope),
                                                        SecondsToWait = 10
                                                    });
                                                    if (!(myResult?.CapsuleList?.Count > 0))
                                                    {
                                                        cellRulesForColumn.Remove(curCellRule);
                                                    }
                                                    else
                                                    {
                                                        ++i;
                                                    }
                                                }
                                            }
                                        }

                                        if (cellRulesForColumn?.Count > 0)
                                        {
                                            // if this is the first row, we need to setup the column identifier for current column
                                            if (dataRowIndex == 0)
                                            {
                                                //initialise the row header element collection
                                                if (currentRowColumnItem.Key == 1)
                                                {
                                                    xPathScope = BuildXPathForElement(p_tabularRule.RowHeaderLocator?.LocateElementDetail?.Locator, false);

                                                    ExecutionTraceIM.CreateProcessingTraceStep(myTraceInfo, string.Format("xPathScope = {0}", xPathScope));
                                                    if (!string.IsNullOrEmpty(xPathScope))
                                                    {
                                                        myResult = ProcessInteractionRequest(new InteractionRequest()
                                                        {
                                                            RequestType = InteractionRequestTypeEnum.FindElements,
                                                            TargetItem = new DataItem() { DriverElement = p_scopeElement },
                                                            XPathSearchText = xPathScope.StartsWith(".") ? xPathScope : string.Format(".{0}", xPathScope),
                                                            SecondsToWait = 10
                                                        });
                                                        rowHeaderElements = myResult?.CapsuleList;
                                                    }
                                                }

                                                //search cell rules for one that applies to the current column index
                                                var cellIdentificationForColumnIndex = cellRulesForColumn?.Count > 0 ? cellRulesForColumn[0] : null;
                                                //if there  are no cell rules for the current column index or the text identifier for the rule is empty, then try to get the text identifier from the row header rules
                                                if (cellIdentificationForColumnIndex == null || string.IsNullOrEmpty(cellIdentificationForColumnIndex.TextIdentifier))
                                                {
                                                    if (rowHeaderElements?.Count > 0)
                                                    {
                                                        int headerColumnPosition = 0;
                                                        foreach (var rowHeaderElement in rowHeaderElements)
                                                        {
                                                            int currentColumnSpan = 1;
                                                            myResult = ProcessInteractionRequest(new InteractionRequest()
                                                            {
                                                                RequestType = InteractionRequestTypeEnum.GetAttribute,
                                                                TargetItem = new DataItem() { DriverElement = rowHeaderElement },
                                                                AttributeRequested = new ElementAttributeSpecification() { AttributeName = "colspan" },
                                                                SecondsToWait = 10
                                                            });

                                                            if (!string.IsNullOrEmpty(myResult.PageElementAttributeValue))
                                                            {
                                                                currentColumnSpan = ConversionHelper.ObjToInteger(myResult.PageElementAttributeValue);
                                                            }
                                                            headerColumnPosition += currentColumnSpan;
                                                            if (headerColumnPosition >= currentRowColumnItem.Key)
                                                            {
                                                                myResult = ProcessInteractionRequest(new InteractionRequest()
                                                                {
                                                                    RequestType = InteractionRequestTypeEnum.GetAttribute,
                                                                    TargetItem = new DataItem() { DriverElement = rowHeaderElement },
                                                                    AttributeRequested = p_tabularRule.RowHeaderLocator.LocateElementDetail?.TargetAttributeDetail,
                                                                    SecondsToWait = 10
                                                                });

                                                                currentColumnIdentity.ColumnName = myResult?.PageElementAttributeValue;
                                                                break;
                                                            }
                                                        }
                                                    }
                                                }
                                                else
                                                {
                                                    currentColumnIdentity.ColumnName = cellIdentificationForColumnIndex?.TextIdentifier;
                                                }
                                                // we have determined the text identifier, now add it to the returned table data
                                                currentColumnIdentity.ColumnNumber = currentRowColumnItem.Key;
                                                r_tableData.AddColumn(currentColumnIdentity, DataTypeEnum.Text);
                                            }
                                            else
                                            {
                                                var col = r_tableData.Columns.FirstOrDefault(x => x.ColumnIdentifier.ColumnNumber == currentRowColumnItem.Key);
                                                if (col != null)
                                                {
                                                    currentColumnIdentity = col.ColumnIdentifier;
                                                }
                                            }
                                            if (!string.IsNullOrEmpty(currentColumnIdentity.ColumnName))
                                            {
                                                // get the text and element for each cell and add it to the table
                                                var currentRowColumnElement = currentRowColumnItem.Value;

                                                //first we need to find the cell rule for the current column. This is based on the position or identifier

                                                List<TableCellRule> cellRuleListForCurrentColumn = null;

                                                if (r_tableData.Columns.Max(x => x.ColumnIdentifier.ColumnNumber) >= currentRowColumnItem.Key)
                                                {
                                                    cellRuleListForCurrentColumn = cellRulesForColumn.Where(x => ((!string.IsNullOrEmpty(x.TextIdentifier) && x.TextIdentifier.Trim().ToLower() == currentColumnIdentity.ColumnName)
                                                    || (!string.IsNullOrEmpty(x.DerivedTextIdentifier) && x.DerivedTextIdentifier.Trim().ToLower() == currentColumnIdentity.ColumnName))).ToList();

                                                    if (!(cellRuleListForCurrentColumn?.Count > 0))
                                                    {
                                                        cellRuleListForCurrentColumn = cellRulesForColumn;
                                                    }
                                                    if (cellRuleListForCurrentColumn?.Count > 0)
                                                    {
                                                        DataItem cellData = null;
                                                        InteractionCapsule targetCellElement = null;
                                                        if (isDataColumnLocatorDefined)
                                                        {
                                                            var xPathScopeForColumn = BuildXPathForElement(p_tabularRule.DataColumnLocator.LocateElementDetail.Locator, false);

                                                            if (!string.IsNullOrEmpty(xPathScopeForColumn))
                                                            {
                                                                targetCellElement = currentRowColumnElement;
                                                                if (xPathScopeForColumn.Length > 0)
                                                                {
                                                                    myResult = ProcessInteractionRequest(new InteractionRequest()
                                                                    {
                                                                        RequestType = InteractionRequestTypeEnum.FindElements,
                                                                        TargetItem = new DataItem() { DriverElement = currentRowColumnElement },
                                                                        XPathSearchText = xPathScopeForColumn.StartsWith(".") ? xPathScopeForColumn : string.Format(".{0}", xPathScopeForColumn),
                                                                        SecondsToWait = 10
                                                                    });

                                                                    if (myResult?.CapsuleList?.Count > 0)
                                                                    {
                                                                        targetCellElement = myResult.CapsuleList[0];
                                                                    }
                                                                }
                                                            }
                                                        }
                                                        else
                                                        {
                                                            targetCellElement = currentRowColumnElement;

                                                        }
                                                        if (targetCellElement != null)
                                                        {
                                                            cellData = new DataItem() { DriverElement = targetCellElement };
                                                            var readCellRule = cellRuleListForCurrentColumn.FirstOrDefault(x => x.HowToUseCellItem?.InputRule == null);
                                                            if (readCellRule != null)
                                                            {
                                                                if (readCellRule.HowToFindCellItem?.LocateElementDetail?.TargetAttributeDetail != null)
                                                                {
                                                                    var cellDataElement = targetCellElement;
                                                                    if (readCellRule.HowToFindCellItem.LocateElementDetail.Locator != null)
                                                                    {
                                                                        var xPathScopeForColumnData = BuildXPathForElement(readCellRule.HowToFindCellItem.LocateElementDetail.Locator, false);

                                                                        if (!string.IsNullOrEmpty(xPathScopeForColumnData))
                                                                        {
                                                                            if (xPathScopeForColumnData.Length > 0)
                                                                            {
                                                                                myResult = ProcessInteractionRequest(new InteractionRequest()
                                                                                {
                                                                                    RequestType = InteractionRequestTypeEnum.FindElements,
                                                                                    TargetItem = new DataItem() { DriverElement = targetCellElement },
                                                                                    XPathSearchText = xPathScopeForColumnData.StartsWith(".") ? xPathScopeForColumnData : string.Format(".{0}", xPathScopeForColumnData),
                                                                                    SecondsToWait = 10
                                                                                });

                                                                                if (myResult?.CapsuleList?.Count > 0)
                                                                                {
                                                                                    cellDataElement = myResult.CapsuleList[0];
                                                                                }
                                                                            }
                                                                        }
                                                                    }
                                                                    cellData.ScalarValue = new ScalarData();
                                                                    myResult = ProcessInteractionRequest(new InteractionRequest()
                                                                    {
                                                                        RequestType = InteractionRequestTypeEnum.GetAttribute,
                                                                        TargetItem = new DataItem() { DriverElement = cellDataElement },
                                                                        AttributeRequested = readCellRule.HowToFindCellItem.LocateElementDetail.TargetAttributeDetail,
                                                                        SecondsToWait = 10
                                                                    });
                                                                    cellData.ScalarValue.TextValue = myResult.PageElementAttributeValue;
                                                                    cellData.AssociatedUsageElementRule = null;
                                                                }
                                                            }
                                                            var inputCellRule = cellRuleListForCurrentColumn.FirstOrDefault(x => x.HowToUseCellItem?.InputRule != null);
                                                            if (inputCellRule != null)
                                                            {
                                                                if (string.IsNullOrEmpty(cellData?.ScalarValue?.TextValue) && inputCellRule.HowToFindCellItem?.LocateElementDetail?.TargetAttributeDetail != null)
                                                                {
                                                                    cellData.ScalarValue = new ScalarData();
                                                                    myResult = ProcessInteractionRequest(new InteractionRequest()
                                                                    {
                                                                        RequestType = InteractionRequestTypeEnum.GetAttribute,
                                                                        TargetItem = new DataItem() { DriverElement = targetCellElement },
                                                                        AttributeRequested = inputCellRule.HowToFindCellItem.LocateElementDetail.TargetAttributeDetail,
                                                                        SecondsToWait = 10
                                                                    });
                                                                    cellData.ScalarValue.TextValue = myResult.PageElementAttributeValue;
                                                                }
                                                                cellData.AssociatedUsageElementRule = inputCellRule.HowToUseCellItem;
                                                            }
                                                            currentRowTableItem.Add(new ColumnData() { Identity = currentColumnIdentity, Data = cellData });
                                                        }
                                                    }
                                                }
                                            }
                                        }
                                    }
                                    r_tableData.AddRow(currentRowTableItem);

                                }
                            }

                        }
                    }
                }
                ExecutionTraceIM.CreateProcessingTraceStep(myTraceInfo, string.Format("End"));
            }
            catch (Exception ex)
            {
                ExecutionTraceIM.CreateProcessingTraceStep(myTraceInfo, $"Exception: {ex.Message}");
            }

            return r_tableData;
        }


        private void PopulateInputIdentifiersByElementRule(ElementRule p_elementRule, List<DataItem> p_dataList,
            List<InteractionCapsule> p_validatedElements, Guid? p_activityExecutionContextId)
        {
            ProcessingActionStep myTraceInfo = new ProcessingActionStep()
            {
                MethodName = string.Format("PopulateInputIdentifiersByElementRule"),
                ActivityExecutionContextId = p_activityExecutionContextId
            };

            ExecutionTraceIM.CreateProcessingTraceStep(myTraceInfo, string.Format("Start"));

            if (p_elementRule.HowToIdentifyElementList != null)
            {
                foreach (var myElement in p_validatedElements)
                {
                    if (myElement != null)
                    {
                        DataItem myDataItem = null;
                        foreach (var myIdentifyingRule in p_elementRule.HowToIdentifyElementList)
                        {
                            if (myIdentifyingRule.HowToIdentifyElement.IsUseFindRule || !string.IsNullOrEmpty(myIdentifyingRule.HowToIdentifyElement.ConstantIdentifier))
                            {
                                string attributeValue;
                                if (myIdentifyingRule.HowToIdentifyElement.IsUseFindRule)
                                {
                                    ExecutionTraceIM.CreateProcessingTraceStep(myTraceInfo, string.Format("using locator for identification"));

                                    attributeValue = GetElementAttribute(myElement, p_elementRule?.HowToFindElement?.FindingProcedure?.LocateElementDetail?.TargetAttributeDetail);

                                    ExecutionTraceIM.CreateProcessingTraceStep(myTraceInfo, string.Format("identifier attributeValue : {0}", string.IsNullOrEmpty(attributeValue) ? "null/empty" : attributeValue));

                                }
                                else
                                {
                                    attributeValue = myIdentifyingRule.HowToIdentifyElement.ConstantIdentifier.ToLower();
                                }
                                if (!string.IsNullOrEmpty(attributeValue))
                                {
                                    if (myDataItem == null)
                                    {
                                        myDataItem = new DataItem()
                                        {
                                            ElementIdentifierDetail = new ElementIdentifierKey() { ElementIdentifier = attributeValue },
                                            DriverElement = myElement,
                                            ElementType = myElement.ElementType,
                                            AssociatedElementRule = p_elementRule,
                                            SourceElementId = myElement.AttributeValue,
                                            PotentialValueList = GetElementPotentialValueList(myElement, p_elementRule.HowToUseElementList)
                                        };
                                        if (p_elementRule.HowToUseElementList != null && p_elementRule.HowToUseElementList.Any(z => z.HowToUseElement?.TabularRule != null))
                                        {
                                            myDataItem.DataType = DataTypeEnum.Tabular;
                                            myDataItem.ControlType = InputGroupTypeEnum.Table;
                                        }
                                        else if (p_elementRule.HowToUseElementList != null && p_elementRule.HowToUseElementList.Any(z => z.HowToUseElement?.InputRule?.StandardValueFindAndSetRule?.SetRule?.HowToSetValue?.InputDetail != null
                                        && z.HowToUseElement?.InputRule.StandardValueFindAndSetRule.SetRule.HowToSetValue.InputDetail.InputType == InputTypeEnum.MouseClick))
                                        {
                                            myDataItem.DataType = DataTypeEnum.Clickable;
                                            myDataItem.ControlType = InputGroupTypeEnum.Click;
                                        }
                                        else
                                        {
                                            myDataItem.DataType = DataTypeEnum.Text;
                                            myDataItem.ControlType = InputGroupTypeEnum.TextEntry;
                                        }
                                    }
                                    else
                                    {
                                        if (myDataItem.ElementIdentifierDetail.ElementIdentifier != attributeValue
                                            && !myDataItem.ElementIdentifierDetail.AliasList.Contains(attributeValue))
                                        {
                                            myDataItem.ElementIdentifierDetail.AliasList.Add(attributeValue);
                                        }
                                    }

                                }
                            }
                            else if (myIdentifyingRule?.HowToIdentifyElement?.IdentifyingProcedure != null)
                            {
                                //string xPathIdentifierScope = "./ancestor::div[(contains(translate(@class, \"ABCDEFGHIJKLMNOPQRSTUVWXYZ\", \"abcdefghijklmnopqrstuvwxyz\"), \"row\"))][1]" +
                                //"//label[(contains(translate(@class, \"ABCDEFGHIJKLMNOPQRSTUVWXYZ\", \"abcdefghijklmnopqrstuvwxyz\"), \"col-form-label\"))]";
                                var attrName = ProcessInteractionRequest(new InteractionRequest()
                                {
                                    RequestType = InteractionRequestTypeEnum.GetAttribute,
                                    TargetItem = new DataItem() { DriverElement = myElement },
                                    AttributeRequested = new ElementAttributeSpecification() { AttributeName = "name" },
                                })?.PageElementAttributeValue;

                                string xPathIdentifierScope = BuildXPathForElement(myIdentifyingRule.HowToIdentifyElement.IdentifyingProcedure.LocateElementDetail?.Locator, false);
                                if (myIdentifyingRule.HowToIdentifyElement.IdentifyingProcedure.LocateElementDetail?.Locator != null && myIdentifyingRule.HowToIdentifyElement.IdentifyingProcedure.LocateElementDetail.LocatorDirection == ElementPathDirectionEnum.Ancestor)
                                {
                                    xPathIdentifierScope = FormatXPathForAncestor(xPathIdentifierScope);
                                }
                                else
                                {
                                    xPathIdentifierScope = string.Format("{0}", xPathIdentifierScope);
                                }
                                ExecutionTraceIM.CreateProcessingTraceStep(myTraceInfo, string.Format("xPathIdentifierScope : {0}", xPathIdentifierScope));



                                var idfElements = ProcessInteractionRequest(new InteractionRequest()
                                {
                                    RequestType = InteractionRequestTypeEnum.FindElements,
                                    TargetItem = new DataItem() { DriverElement = myElement },
                                    XPathSearchText = xPathIdentifierScope.StartsWith(".") ? xPathIdentifierScope : string.Format(".{0}", xPathIdentifierScope),
                                }).CapsuleList;

                                ExecutionTraceIM.CreateProcessingTraceStep(myTraceInfo, string.Format("idfElements.Count : {0}", idfElements == null ? "null" : idfElements.Count.ToString()));

                                if (idfElements != null)
                                {
                                    InteractionCapsule nominatedElement = null;
                                    string nominatedAttributeValue = string.Empty;
                                    foreach (var myidfElement in idfElements)
                                    {
                                        if (myidfElement != null)
                                        {
                                            var attributeValue = GetElementAttribute(myidfElement, myIdentifyingRule.HowToIdentifyElement.IdentifyingProcedure.LocateElementDetail.TargetAttributeDetail);

                                            //ExecutionTraceIM.CreateProcessingTraceStep(myTraceInfo, string.Format("identifier attribute requested : {0} attribute value : {1}",
                                            //    Enum.GetName(typeof(ElementAttributeEnum), myIdentifyingRule.HowToIdentifyElement.IdentifyingProcedure.LocateElementDetail.TargetPropertyDetail),
                                            //    string.IsNullOrEmpty(attributeValue) ? "null/empty" : attributeValue));

                                            if (!string.IsNullOrEmpty(attributeValue))

                                            {
                                                nominatedElement = myidfElement;
                                                nominatedAttributeValue = attributeValue;
                                            }
                                        }
                                    }
                                    if (nominatedElement != null)
                                    {
                                        if (myDataItem == null)
                                        {
                                            myDataItem = new DataItem()
                                            {
                                                ElementIdentifierDetail = new ElementIdentifierKey() { ElementIdentifier = nominatedAttributeValue, AliasList = new List<string>() },
                                                DriverElement = myElement,
                                                ElementType = myElement.ElementType,
                                                AssociatedElementRule = p_elementRule,
                                                SourceElementId = myElement.WebElementId,
                                                PotentialValueList = GetElementPotentialValueList(myElement, p_elementRule.HowToUseElementList),
                                            };
                                            if (p_elementRule.HowToUseElementList != null && p_elementRule.HowToUseElementList.Any(z => z.HowToUseElement?.TabularRule != null))
                                            {
                                                myDataItem.DataType = DataTypeEnum.Tabular;
                                                myDataItem.ControlType = InputGroupTypeEnum.Table;
                                            }
                                            else if (p_elementRule.HowToUseElementList != null && p_elementRule.HowToUseElementList.Any(z => z.HowToUseElement?.InputRule?.StandardValueFindAndSetRule?.SetRule?.HowToSetValue?.InputDetail != null
                                            && z.HowToUseElement?.InputRule.StandardValueFindAndSetRule.SetRule.HowToSetValue.InputDetail.InputType == InputTypeEnum.MouseClick))
                                            {
                                                myDataItem.DataType = DataTypeEnum.Clickable;
                                                myDataItem.ControlType = InputGroupTypeEnum.Click;
                                            }
                                            else
                                            {
                                                myDataItem.DataType = DataTypeEnum.Text;
                                                myDataItem.ControlType = InputGroupTypeEnum.TextEntry;
                                            }
                                            if (p_elementRule.HowToUseElementList != null && p_elementRule.HowToUseElementList.Count > 0
                                                && p_elementRule.HowToUseElementList[0].HowToUseElement?.InputRule != null)
                                            {
                                                myDataItem.ControlType = p_elementRule.HowToUseElementList[0].HowToUseElement.InputRule.ElementGroupType;
                                            }
                                        }
                                        else
                                        {
                                            if (myDataItem.ElementIdentifierDetail.ElementIdentifier != nominatedAttributeValue
                                                && !myDataItem.ElementIdentifierDetail.AliasList.Contains(nominatedAttributeValue))
                                            {
                                                myDataItem.ElementIdentifierDetail.AliasList.Add(nominatedAttributeValue);
                                            }
                                        }
                                    }

                                }
                            }
                            else
                            {
                                ExecutionTraceIM.CreateProcessingTraceStep(myTraceInfo, string.Format("identifier is not a locator"));


                                var attributeValue = GetElementAttribute(myElement, myIdentifyingRule?.HowToIdentifyElement?.IdentifyingProcedure?.LocateElementDetail?.TargetAttributeDetail);

                                ExecutionTraceIM.CreateProcessingTraceStep(myTraceInfo, string.Format("identifier attributeValue : {0}"
                                    , string.IsNullOrEmpty(attributeValue) ? "null/empty" : attributeValue));
                                if (!string.IsNullOrEmpty(attributeValue))
                                {
                                    if (myDataItem == null)
                                    {
                                        myDataItem = new DataItem()
                                        {
                                            ElementIdentifierDetail = new ElementIdentifierKey() { ElementIdentifier = attributeValue },
                                            DriverElement = myElement,
                                            ElementType = myElement.ElementType,
                                            AssociatedElementRule = p_elementRule,
                                            SourceElementId = myElement.AttributeValue,
                                            PotentialValueList = GetElementPotentialValueList(myElement, p_elementRule.HowToUseElementList)
                                        };
                                        if (p_elementRule.HowToUseElementList != null && p_elementRule.HowToUseElementList.Any(z => z.HowToUseElement?.TabularRule != null))
                                        {
                                            myDataItem.DataType = DataTypeEnum.Tabular;
                                            myDataItem.ControlType = InputGroupTypeEnum.Table;
                                        }
                                        else if (p_elementRule.HowToUseElementList != null && p_elementRule.HowToUseElementList.Any(z => z.HowToUseElement?.InputRule?.StandardValueFindAndSetRule?.SetRule?.HowToSetValue?.InputDetail != null
                                        && z.HowToUseElement?.InputRule.StandardValueFindAndSetRule.SetRule.HowToSetValue.InputDetail.InputType == InputTypeEnum.MouseClick))
                                        {
                                            myDataItem.DataType = DataTypeEnum.Clickable;
                                            myDataItem.ControlType = InputGroupTypeEnum.Click;
                                        }
                                        else
                                        {
                                            myDataItem.DataType = DataTypeEnum.Text;
                                            myDataItem.ControlType = InputGroupTypeEnum.TextEntry;
                                        }

                                    }
                                    else
                                    {
                                        if (myDataItem.ElementIdentifierDetail.ElementIdentifier != attributeValue
                                            && !myDataItem.ElementIdentifierDetail.AliasList.Contains(attributeValue))
                                        {
                                            myDataItem.ElementIdentifierDetail.AliasList.Add(attributeValue);
                                        }
                                    }

                                }
                            }
                        }
                        if (myDataItem != null)
                        {
                            var targetElement = p_dataList.FirstOrDefault(x => x.ElementIdentifierDetail == myDataItem.ElementIdentifierDetail);
                            if (targetElement != null && (targetElement.ElementIdentifierDetail.AliasList == null
                                || targetElement.ElementIdentifierDetail.AliasList.Count == 0))
                            {
                                var resolvedItem = ResolveElementContention(targetElement, myDataItem);
                                p_dataList.Remove(targetElement);
                                p_dataList.Add(resolvedItem);
                            }
                            else
                            {
                                p_dataList.Add(myDataItem);
                            }
                        }
                    }
                }
            }
            ExecutionTraceIM.CreateProcessingTraceStep(myTraceInfo, string.Format("End"));

        }


        private Dictionary<string, List<ScalarData>> GetElementPotentialValueList(InteractionCapsule p_targetElement, List<ElementUsageDetail> p_howToUseElementList)
        {
            Dictionary<string, List<ScalarData>> r_valueList = null;
            if (p_howToUseElementList != null && p_howToUseElementList.Count > 0)
            {
                r_valueList = new Dictionary<string, List<ScalarData>>();
                foreach (var thisUsageRule in p_howToUseElementList)
                {
                    var ruleValueList = GetElementPotentialValueListForelementRule(p_targetElement, thisUsageRule);
                    if (ruleValueList != null)
                    {
                        r_valueList.Add(thisUsageRule.Alias, ruleValueList);
                    }
                }
            }
            return r_valueList;
        }


        private List<ScalarData> GetElementPotentialValueListForelementRule(InteractionCapsule p_targetElement, ElementUsageDetail p_howToUseElement)
        {
            List<ScalarData> r_dataList = null;
            if (p_howToUseElement != null && p_howToUseElement.HowToUseElement?.InputRule != null)
            {
                var myInputRule = p_howToUseElement.HowToUseElement.InputRule;
                if (Enum.GetName(typeof(InputGroupTypeEnum), myInputRule.ElementGroupType).Contains("Select"))
                {
                    InputValueFindRule effectiveFindRule = null;

                    if (myInputRule.CustomValueFindAndSetRule != null)
                    {
                        effectiveFindRule = myInputRule.CustomValueFindAndSetRule.FindAndSetRule?.FindRule;
                    }
                    else
                    {
                        effectiveFindRule = myInputRule.StandardValueFindAndSetRule?.FindRule;
                    }
                    if (effectiveFindRule?.HowToFindValue?.LocateElementDetail?.Locator != null)
                    {
                        string valueLocator = BuildXPathForScopeWithIdentifier(effectiveFindRule.HowToFindValue.LocateElementDetail.Locator,
                                      null, effectiveFindRule.HowToFindValue.LocateElementDetail.TargetAttributeDetail,
                                      effectiveFindRule.HowToFindValue.LocateElementDetail.LocatorDirection.Value);

                        var foundElements = ProcessInteractionRequest(new InteractionRequest()
                        {
                            RequestType = InteractionRequestTypeEnum.FindElements,
                            TargetItem = new DataItem() { DriverElement = p_targetElement },
                            XPathSearchText = valueLocator.StartsWith(".") ? valueLocator : string.Format(".{0}", valueLocator),
                        }).CapsuleList;
                        if (foundElements != null && foundElements.Count > 0)
                        {
                            r_dataList = new List<ScalarData>();
                            foreach (var myElement in foundElements)
                            {
                                var myAttributeValue = GetElementAttribute(myElement,
                                    effectiveFindRule.HowToFindValue.LocateElementDetail.TargetAttributeDetail);
                                if (myAttributeValue != null)
                                {
                                    r_dataList.Add(new ScalarData() { TextValue = myAttributeValue });
                                }
                            }

                        }
                    }

                }
            }
            return r_dataList;
        }


        private List<InteractionCapsule> ValidateWebElementsAgainstSubScopes(List<InteractionCapsule> p_elementList, string parentScopeXPath)
        {
            List<InteractionCapsule> r_elementList = null;

            if (p_elementList != null && !string.IsNullOrEmpty(parentScopeXPath))
            {
                r_elementList = new List<InteractionCapsule>();
                List<ActivityRule> systemActivityRuleList = ActivityRuleIM.GetRuleList(EnvironmentVariables.ProjectId.Value);

                List<int> exclusionIndicies = new List<int>();
                int index = 0;
                if (parentScopeXPath.Length > 2)
                {
                    foreach (var systemActivityRule in systemActivityRuleList.Where(x => x.RuleId != _ActivityPathHistory.Peek().ActvityRuleDetail.RuleId))
                    {
                        index = 0;
                        ActivityRule currentSystemActivityRule = systemActivityRule;
                        if (currentSystemActivityRule.HowToScope == null)
                        {
                            currentSystemActivityRule = ActivityRuleIM.ReadRule(systemActivityRule.RuleId);
                        }
                        string exclusionXPath = BuildExclusionXPathForActivityRule(parentScopeXPath, currentSystemActivityRule);
                        foreach (var myWebElement in p_elementList)
                        {
                            if (!exclusionIndicies.Contains(index))
                            {
                                var myFoundExclusionElements = ProcessInteractionRequest(new InteractionRequest()
                                {
                                    RequestType = InteractionRequestTypeEnum.FindElements,
                                    TargetItem = new DataItem() { DriverElement = myWebElement },
                                    XPathSearchText = exclusionXPath.StartsWith(".") ? exclusionXPath : string.Format(".{0}", exclusionXPath),
                                }).CapsuleList;

                                if (myFoundExclusionElements != null && myFoundExclusionElements.Count > 0)
                                {
                                    exclusionIndicies.Add(index);
                                }
                            }
                            ++index;
                        }
                    }
                }
                index = 0;
                foreach (var myWebElement in p_elementList)
                {
                    if (!exclusionIndicies.Contains(index))
                    {
                        r_elementList.Add(myWebElement);
                    }
                    ++index;
                }

            }
            return r_elementList;
        }



        private string BuildExclusionXPathForActivityRule(string parentXPath, ActivityRule p_activityRule)
        {
            string r_xPath = BuildXPathForScopeWithIdentifier(p_activityRule.HowToScope?.FindingProcedure?.LocateElementDetail?.Locator,
                        p_activityRule.HowToIdentify?.IdentifyingProcedure?.LocateElementDetail?.Locator,
                        p_activityRule.HowToIdentify?.IdentifyingProcedure == null ? p_activityRule.HowToScope?.FindingProcedure?.LocateElementDetail?.TargetAttributeDetail :
                        p_activityRule.HowToIdentify?.IdentifyingProcedure?.LocateElementDetail?.TargetAttributeDetail,
                         p_activityRule.HowToIdentify?.IdentifyingProcedure?.LocateElementDetail?.LocatorDirection == null
                        ? ElementPathDirectionEnum.Descendant : p_activityRule.HowToIdentify.IdentifyingProcedure.LocateElementDetail.LocatorDirection.Value);


            if (!string.IsNullOrEmpty(r_xPath))
            {
                r_xPath = r_xPath.Substring(r_xPath.IndexOf("//") + 2);
                parentXPath = parentXPath.Substring(parentXPath.IndexOf("//") + 2);
                if (r_xPath.EndsWith("]"))
                {
                    r_xPath = string.Format("./ancestor::{0} and ancestor::{1}]", r_xPath.Substring(0, r_xPath.Length - 1), parentXPath);
                }
                else if (r_xPath.Length > 2)
                {
                    r_xPath = string.Format("./ancestor::{0}[ancestor::{1}]", r_xPath, parentXPath);
                }
                else
                {
                    r_xPath = "/*";
                }

            }

            return r_xPath;
        }

        public DriverResult PerformElementRule(InteractionCapsule p_scopeElement, ElementRule p_elementRule, string p_identifier, string p_parentScopeXPath,
            Guid? p_activityExecutionContextId = null, OperationConfig p_operationConfig = null, int? timeToSuspendBeforeFindingElements = null,
            SelectionTypeEnum p_selectionType = SelectionTypeEnum.MatchiingIdentifier)
        {
            DriverResult r_result = new DriverResult();
            try
            {
                ProcessingActionStep myTraceInfo = new ProcessingActionStep()
                {
                    MethodName = string.Format("PerformElementRule (p_scopeElement.WebElementId={0})", p_scopeElement?.WebElementId),
                };
                List<DataItem> dataList = new List<DataItem>();
                // find element
                if (p_elementRule != null)
                {
                    if (p_elementRule.HowToFindElement == null)
                    {
                        p_elementRule = ElementRuleIM.ReadRule(p_elementRule.RuleId);
                    }
                    if (p_elementRule.HowToFindElement?.FindingProcedure != null)
                    {
                        string xPathFinder = BuildXPathForElement(p_elementRule.HowToFindElement.FindingProcedure.LocateElementDetail.Locator, false);
                        ExecutionTraceIM.CreateProcessingTraceStep(myTraceInfo, string.Format("elementRule.Name : {0}\nxPathFinder : {1}", p_elementRule.RuleName, xPathFinder));

                        var foundElements = ProcessInteractionRequest(new InteractionRequest()
                        {
                            RequestType = InteractionRequestTypeEnum.FindElements,
                            TargetItem = new DataItem() { DriverElement = p_scopeElement },
                            XPathSearchText = xPathFinder.StartsWith(".") ? xPathFinder : string.Format(".{0}", xPathFinder),
                            SecondsToWait = timeToSuspendBeforeFindingElements
                        }).CapsuleList;

                        ExecutionTraceIM.CreateProcessingTraceStep(myTraceInfo, string.Format("foundElements.Count : {0}", foundElements == null ? "null" : foundElements.Count.ToString()));
                        //var validatedElements = ValidateWebElementsAgainstSubScopes(foundElements, p_parentScopeXPath);
                        //ExecutionTraceIM.CreateProcessingTraceStep(myTraceInfo, string.Format("validatedElements.Count : {0}", validatedElements == null ? "null" : validatedElements.Count.ToString()));
                        DataItem targetItem = null;
                        if (foundElements != null && foundElements.Count > 0)
                        {
                            if (p_selectionType == SelectionTypeEnum.All)
                            {
                                foreach (var element in foundElements)
                                {
                                    targetItem = new DataItem() 
                                    { 
                                        DriverElement = element,
                                        ElementType = element.ElementType,
                                        AssociatedElementRule = p_elementRule,
                                        SourceElementId = element.AttributeValue
                                    };
                                    ActivityScalarDataAction elementAction = new ActivityScalarDataAction
                                    {
                                        ActionType = ActivityActionTypeEnum.ScalarData,
                                        ActionDataTag = new DataItemTag()
                                        {
                                            MyDataItem = targetItem,

                                        },
                                        ProcessMode = p_elementRule.HowToUseElementList != null && p_elementRule.HowToUseElementList.Count > 0
                                    && p_elementRule.HowToUseElementList[0].HowToUseElement?.InputRule != null
                                    ? ProcessModeEnum.Input : ProcessModeEnum.Read
                                    };
                                    if (p_operationConfig?.DataTagList?.Count > 0)
                                    {
                                        elementAction.ActionDataTag.MyDataItem.ScalarValue = p_operationConfig.DataTagList[0].MyDataItem.ScalarValue;
                                    }
                                    ProcessElementForScalarDataActivityAction(p_scopeElement, targetItem, elementAction,
                                        p_operationConfig, p_activityExecutionContextId);
                                    r_result.DataListResult = new List<DataItem>() { new DataItem { DynamicDataValue = elementAction.ActionResultDetail } };
                                    SuspendTillTimeout(1);
                                }
                            }
                            else
                            {
                                PopulateInputIdentifiersByElementRule(p_elementRule, dataList, foundElements, p_activityExecutionContextId);

                                if (string.IsNullOrEmpty(p_identifier))
                                {
                                    if (p_selectionType == SelectionTypeEnum.Last)
                                    {
                                        targetItem = dataList.LastOrDefault();
                                    }
                                    else
                                    {
                                        targetItem = dataList.FirstOrDefault();
                                    }
                                }
                                else
                                {
                                    targetItem = dataList.FirstOrDefault(x => x.ElementIdentifierDetail.ElementIdentifier.ToLower() == p_identifier.ToLowerInvariant());
                                }
                                if (targetItem == null)
                                {
                                    r_result.IsSuccess = false;
                                    r_result.ErrorMessage = $"Element Identifier {p_identifier} not found";
                                }
                                else
                                {
                                    // perform action
                                    ActivityScalarDataAction elementAction = new ActivityScalarDataAction
                                    {
                                        ActionType = ActivityActionTypeEnum.ScalarData,
                                        ActionDataTag = new DataItemTag()
                                        {
                                            MyDataItem = targetItem,
                                        },
                                        ProcessMode = p_elementRule.HowToUseElementList != null && p_elementRule.HowToUseElementList.Count > 0
                                        && p_elementRule.HowToUseElementList[0].HowToUseElement?.InputRule != null
                                        ? ProcessModeEnum.Input : ProcessModeEnum.Read
                                    };
                                    if (p_operationConfig?.DataTagList?.Count > 0)
                                    {
                                        elementAction.ActionDataTag.MyDataItem.ScalarValue = p_operationConfig.DataTagList[0].MyDataItem.ScalarValue;
                                    }
                                    ProcessElementForScalarDataActivityAction(p_scopeElement, targetItem, elementAction,
                                        p_operationConfig, p_activityExecutionContextId);
                                    r_result.DataListResult = new List<DataItem>() { new DataItem { DynamicDataValue = elementAction.ActionResultDetail } };
                                }
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                r_result.ErrorMessage = ex.Message;
                r_result.IsSuccess = false;
            }
            //return result

            return r_result;
        }

        public DriverResult GetAllIdentifiersForElementRule(InteractionCapsule p_scopeElement, ElementRule p_elementRule, string p_parentScopeXPath,
            Guid? p_activityExecutionContextId = null, OperationConfig p_operationConfig = null, int? timeToSuspendBeforeFindingElements = null)
        {
            DriverResult r_result = new DriverResult();
            try
            {
                ProcessingActionStep myTraceInfo = new ProcessingActionStep()
                {
                    MethodName = string.Format("GetAllIdentifiersForElementRule (p_scopeElement.WebElementId={0})", p_scopeElement?.WebElementId),
                };
                List<DataItem> dataList = new List<DataItem>();
                // find element
                if (p_elementRule != null)
                {
                    if (p_elementRule.HowToFindElement == null)
                    {
                        p_elementRule = ElementRuleIM.ReadRule(p_elementRule.RuleId);
                    }
                    if (p_elementRule.HowToFindElement?.FindingProcedure != null)
                    {
                        string xPathFinder = BuildXPathForElement(p_elementRule.HowToFindElement.FindingProcedure.LocateElementDetail.Locator, false);
                        ExecutionTraceIM.CreateProcessingTraceStep(myTraceInfo, string.Format("elementRule.Name : {0}\nxPathFinder : {1}", p_elementRule.RuleName, xPathFinder));

                        var foundElements = ProcessInteractionRequest(new InteractionRequest()
                        {
                            RequestType = InteractionRequestTypeEnum.FindElements,
                            TargetItem = new DataItem() { DriverElement = p_scopeElement },
                            XPathSearchText = xPathFinder.StartsWith(".") ? xPathFinder : string.Format(".{0}", xPathFinder),
                            SecondsToWait = timeToSuspendBeforeFindingElements
                        }).CapsuleList;

                        ExecutionTraceIM.CreateProcessingTraceStep(myTraceInfo, string.Format("foundElements.Count : {0}", foundElements == null ? "null" : foundElements.Count.ToString()));
                        if (foundElements != null && foundElements.Count > 0)
                        {
                            PopulateInputIdentifiersByElementRule(p_elementRule, dataList, foundElements, p_activityExecutionContextId);
                            r_result.DataListResult = dataList;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                r_result.ErrorMessage = ex.Message;
                r_result.IsSuccess = false;
            }
            //return result

            return r_result;
        }

        public DriverResult GetTotalIdentifiersForElementRule(InteractionCapsule p_scopeElement, ElementRule p_elementRule, string p_parentScopeXPath,
            Guid? p_activityExecutionContextId = null, OperationConfig p_operationConfig = null, int? timeToSuspendBeforeFindingElements = null)
        {
            DriverResult r_result = new DriverResult();
            try
            {
                ProcessingActionStep myTraceInfo = new ProcessingActionStep()
                {
                    MethodName = string.Format("GetAllIdentifiersForElementRule (p_scopeElement.WebElementId={0})", p_scopeElement?.WebElementId),
                };
                List<DataItem> dataList = new List<DataItem>();
                // find element
                if (p_elementRule != null)
                {
                    if (p_elementRule.HowToFindElement == null)
                    {
                        p_elementRule = ElementRuleIM.ReadRule(p_elementRule.RuleId);
                    }
                    if (p_elementRule.HowToFindElement?.FindingProcedure != null)
                    {
                        string xPathFinder = BuildXPathForElement(p_elementRule.HowToFindElement.FindingProcedure.LocateElementDetail.Locator, false);
                        ExecutionTraceIM.CreateProcessingTraceStep(myTraceInfo, string.Format("elementRule.Name : {0}\nxPathFinder : {1}", p_elementRule.RuleName, xPathFinder));

                        var foundElements = ProcessInteractionRequest(new InteractionRequest()
                        {
                            RequestType = InteractionRequestTypeEnum.FindElements,
                            TargetItem = new DataItem() { DriverElement = p_scopeElement },
                            XPathSearchText = xPathFinder.StartsWith(".") ? xPathFinder : string.Format(".{0}", xPathFinder),
                            SecondsToWait = timeToSuspendBeforeFindingElements
                        }).CapsuleList;

                        ExecutionTraceIM.CreateProcessingTraceStep(myTraceInfo, string.Format("foundElements.Count : {0}", foundElements == null ? "null" : foundElements.Count.ToString()));
                        r_result.DataListResult = new List<DataItem>() { new DataItem { ScalarValue = new ScalarData() { NumericValue = foundElements?.Count() } } };
                    }
                }
            }
            catch (Exception ex)
            {
                r_result.ErrorMessage = ex.Message;
                r_result.IsSuccess = false;
            }
            //return result

            return r_result;
        }


        public DriverResult TestActivityRule(InteractionCapsule p_scopeElement, ActivityRule p_activityRule)
        {
            DriverResult r_result = new DriverResult();
            try
            {
                if (p_activityRule.RuleId.HasValue && p_activityRule.HowToScope == null)
                {
                    p_activityRule = ActivityRuleIM.ReadRule(p_activityRule.RuleId);
                }

                r_result.IdentifierListResult = GetIdentifiersForActivityRule(p_scopeElement, p_activityRule);

            }
            catch (Exception ex)
            {
                r_result.ErrorMessage = ex.Message;
                r_result.IsSuccess = false;
            }
            return r_result;
        }



        public DriverResult TestActivityRuleIdentifier(InteractionCapsule p_scopeElement, ActivityRule p_activityRule, string p_identifier)
        {
            DriverResult r_result = new DriverResult();
            try
            {
                if (p_activityRule != null)
                {
                    if (p_activityRule.RuleId.HasValue && p_activityRule.HowToScope == null)
                    {
                        p_activityRule = ActivityRuleIM.ReadRule(p_activityRule.RuleId);
                    }
                    InteractionCapsule effectiveScopeElement = ProcessActivityRuleScope(p_scopeElement, p_activityRule, p_identifier, null, 10);

                    _CurrentEffectiveScope = effectiveScopeElement;
                    //_ActivityPathHistory.Push(new ActivityPath { ActivityXPath = "1" });
                    //_ActivityPathHistory.Push(new ActivityPath { ActivityXPath = "2" });
                    //_ActivityPathHistory.Push(new ActivityPath { ActivityXPath = "3" });
                    //_ActivityPathHistory.Push(new ActivityPath { ActivityXPath = "4" });
                    //_ActivityPathHistory.Push(new ActivityPath { ActivityXPath = "5" });
                    //_ActivityPathHistory.Push(new ActivityPath { ActivityXPath = "6" });
                    //_ActivityPathHistory.Push(new ActivityPath { ActivityXPath = "7" });
                    //_ActivityPathHistory.Push(new ActivityPath { ActivityXPath = "8" });
                    //var myap = _ActivityPathHistory.ElementAt(1);
                    //var myap2 = _ActivityPathHistory.Peek();

                    //foreach (var activityPath in _ActivityPathHistory)
                    //{
                    //    var myvar = activityPath.ActivityXPath;
                    //}

                    //foreach (var activityPath in _ActivityPathHistory.Reverse())
                    //{
                    //    var myvar = activityPath.ActivityXPath;
                    //}

                    _ActivityPathHistory.Push(new ActivityPath
                    {
                        PageURL = GetCurrentURL().FeedbackMessage,
                        ActivityXPath = BuildXPathForScopeWithIdentifier(p_activityRule.HowToScope.FindingProcedure.LocateElementDetail.Locator,
                        p_activityRule.HowToIdentify?.IdentifyingProcedure?.LocateElementDetail?.Locator,
                        p_activityRule.HowToIdentify?.IdentifyingProcedure == null ? p_activityRule.HowToScope?.FindingProcedure?.LocateElementDetail?.TargetAttributeDetail :
                        p_activityRule.HowToIdentify?.IdentifyingProcedure?.LocateElementDetail?.TargetAttributeDetail,
                         p_activityRule.HowToIdentify?.IdentifyingProcedure?.LocateElementDetail?.LocatorDirection == null
                        ? ElementPathDirectionEnum.Descendant : p_activityRule.HowToIdentify.IdentifyingProcedure.LocateElementDetail.LocatorDirection.Value, p_identifier),
                        ActvityRuleDetail = p_activityRule
                    });
                    CommenceActivity(effectiveScopeElement, p_activityRule.HowToImplement?.HowToCommence, ConfigIM.GetSystemConfigurationSettings());

                    r_result.DataListResult = GetInputIdentifiersForElementRuleList(effectiveScopeElement, p_activityRule.HowToImplement.ElementRuleList,
                       _ActivityPathHistory.Count > 1 ? _ActivityPathHistory.ElementAt(1).ActivityXPath : null);
                    _ActivityPathHistory.Pop();
                }
            }
            catch (Exception ex)
            {
                r_result.ErrorMessage = ex.Message;
                r_result.IsSuccess = false;
            }

            return r_result;
        }



        public DriverResult TestTabularRuleIdentifier(InteractionCapsule p_scopeElement, ElementRule p_elementRule, string p_identifier)
        {
            DriverResult r_result = new DriverResult();
            try
            {
                if (p_scopeElement != null && p_elementRule != null)
                {
                    if (p_elementRule.RuleId.HasValue && p_elementRule.HowToFindElement == null)
                    {
                        p_elementRule = ElementRuleIM.ReadRule(p_elementRule.RuleId);
                    }
                    InteractionCapsule effectiveScopeElement = ProcessTabularRuleScope(p_scopeElement, p_elementRule, p_identifier);

                    if (effectiveScopeElement != null)
                    {
                        var tableData = GetTableDataForTabularRule(effectiveScopeElement, p_elementRule.HowToUseElementList.Select(x => x.HowToUseElement.TabularRule).ToList()[0]);
                        if (tableData != null)
                        {
                            r_result.DataListResult = new List<DataItem>() { new DataItem() { TabularValue = tableData } };
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                r_result.ErrorMessage = ex.Message;
                r_result.IsSuccess = false;
            }
            return r_result;
        }


        public DriverResult TestTabularRuleTableInput(InteractionCapsule p_scopeElement, ElementRule p_elementRule,
            string p_identifier, TabularActionConfig p_tabularTableActionConfig)
        {
            DriverResult r_result = new DriverResult();
            try
            {
                if (p_tabularTableActionConfig?.TargetTable != null)
                {
                    List<ColumnData> targetRowData = null;
                    foreach (var rowColumnData in p_tabularTableActionConfig.TargetTable.Rows.Values)
                    {
                        var targetColumn = rowColumnData.FirstOrDefault(x => ((p_tabularTableActionConfig.SelectByColumnNumber != null && x.Identity.ColumnNumber == p_tabularTableActionConfig.SelectByColumnNumber)
                        || (!string.IsNullOrEmpty(p_tabularTableActionConfig.SelectByColumnName) && x.Identity?.ColumnName != null && x.Identity.ColumnName.Trim().ToLower() == p_tabularTableActionConfig.SelectByColumnName.Trim().ToLower()))
                            && x?.Data?.ScalarValue?.TextValue != null && p_tabularTableActionConfig.RowColumnValue != null && p_tabularTableActionConfig.RowColumnValue.Trim().ToLower() == x.Data.ScalarValue.TextValue.Trim().ToLower());
                        if (targetColumn != null)
                        {
                            targetRowData = rowColumnData;
                            break;
                        }
                    }
                    if (targetRowData != null)
                    {
                        var targetColumn = targetRowData.FirstOrDefault(x => x.Identity?.ColumnName != null && p_tabularTableActionConfig.TargetColumn != null && x.Identity.ColumnName.Trim().ToLower() == p_tabularTableActionConfig.TargetColumn.Trim().ToLower());
                        if (targetColumn?.Data?.AssociatedUsageElementRule != null && targetColumn?.Data?.DriverElement != null)
                        {
                            ProcessInteractionRequest(new InteractionRequest()
                            {
                                TargetItem = targetColumn.Data,
                                RequestType = InteractionRequestTypeEnum.SendClick
                            });
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                r_result.ErrorMessage = ex.Message;
                r_result.IsSuccess = false;
            }
            return r_result;
        }



        private string BuildXPathForScopeWithIdentifier(ElementBranch p_scope, ElementBranch p_identifierLocator,
            ElementAttributeSpecification p_elementAttribute, ElementPathDirectionEnum? p_identifyingDirection,
            string p_Identifier = null)
        {
            if (string.IsNullOrEmpty(p_Identifier) && p_elementAttribute != null)
            {
                p_Identifier = p_elementAttribute.AttributeValue;
            }
            if (p_identifierLocator == null && p_elementAttribute != null)
            {
                p_identifierLocator = p_scope;
                p_scope = null;
            }

            string r_xPath = BuildXPathForElement(p_scope, false);
            if (p_elementAttribute != null)
            {
                string identifyingCondition = string.Empty;

                if (!string.IsNullOrEmpty(p_elementAttribute.AttributeName))
                {
                    if (string.IsNullOrEmpty(p_Identifier))
                    {
                        identifyingCondition = string.Format("string(@{0})", p_elementAttribute.AttributeName);
                    }
                    else
                    {
                        if (p_elementAttribute.AttributeName.ToLower() == "text()" || p_elementAttribute.AttributeName.ToLower() == "text(*)")
                        {
                            identifyingCondition = string.Format("translate(., \"ABCDEFGHIJKLMNOPQRSTUVWXYZ\", \"abcdefghijklmnopqrstuvwxyz\") = \"{0}\"",
                             p_Identifier.Trim().ToLower());
                        }
                        else
                        {
                            identifyingCondition = string.Format("translate(@{0}, \"ABCDEFGHIJKLMNOPQRSTUVWXYZ\", \"abcdefghijklmnopqrstuvwxyz\") = \"{1}\"",
                                p_elementAttribute.AttributeName, p_Identifier.Trim().ToLower());
                        }
                    }
                }

                string identifyingLocatorXPath = BuildXPathForElement(p_identifierLocator, false);
                if (!string.IsNullOrEmpty(identifyingLocatorXPath))
                {
                    if (p_identifyingDirection == ElementPathDirectionEnum.Ancestor)
                    {
                        identifyingLocatorXPath = FormatXPathForAncestor(identifyingLocatorXPath);
                    }
                    if (identifyingLocatorXPath.StartsWith("."))
                    {
                        identifyingLocatorXPath = identifyingLocatorXPath.Substring(1);
                    }
                    if (string.IsNullOrEmpty(identifyingCondition))
                    {

                        identifyingCondition = string.Format(".{0}", identifyingLocatorXPath);
                    }
                    else
                    {
                        if (identifyingLocatorXPath.EndsWith("]"))
                        {
                            if (p_scope == null)
                            {
                                int idx = identifyingLocatorXPath.LastIndexOf("//");
                                if (idx >= 0)
                                {
                                    int idx2 = identifyingLocatorXPath.IndexOf("[", idx);
                                    if (idx2 > 0)
                                    {
                                        //idx2 += idx;
                                        identifyingCondition = string.Format(".{0}{1} and {2}]",
                                            identifyingLocatorXPath.Substring(0, idx2 + 1), identifyingCondition,
                                            identifyingLocatorXPath.Substring(idx2 + 1));
                                    }
                                    else
                                    {
                                        idx2 = identifyingLocatorXPath.IndexOf("]", idx);
                                        if (idx2 > 0)
                                        {
                                            //idx2 += idx;
                                            identifyingCondition = string.Format(".{0}[{1}]{2}",
                                                identifyingLocatorXPath.Substring(0, idx2), identifyingCondition,
                                                identifyingLocatorXPath.Substring(idx2));
                                        }
                                    }
                                }
                            }
                            else
                            {
                                identifyingCondition = string.Format(".{0} and {1}]",
                                    identifyingLocatorXPath.Substring(0, identifyingLocatorXPath.Length - 1), identifyingCondition);
                            }
                        }
                        else
                        {
                            identifyingCondition = string.Format(".{0}[{1}]", identifyingLocatorXPath, identifyingCondition);
                        }
                    }

                }
                if (!string.IsNullOrEmpty(identifyingCondition))
                {
                    if (string.IsNullOrEmpty(r_xPath) || r_xPath.Length < 2)
                    {
                        r_xPath = identifyingCondition;
                    }
                    else
                    {
                        if (r_xPath.EndsWith("]"))
                        {
                            r_xPath = string.Format("{0} and {1}]", r_xPath.Substring(0, r_xPath.Length - 1), identifyingCondition);
                        }
                        else
                        {
                            r_xPath = string.Format("{0}[{1}]", r_xPath, identifyingCondition);
                        }
                    }
                }
            }
            return r_xPath;

        }


        protected string BuildXPathForElement(ElementBranch p_elementBranch, bool p_startInFocalMode, bool p_isFocalMode = false)
        {
            string r_xPath = string.Empty;

            if (p_elementBranch != null)
            {
                string attributeXPath = BuildXPathForAttributes(p_elementBranch.AttributeList, p_elementBranch.InnerText);

                r_xPath = string.Format("//{0}", p_elementBranch.ElementName);
                if ((p_elementBranch.IsFocalElement || p_startInFocalMode) && p_elementBranch.ChildElementList != null && p_elementBranch.ChildElementList.Count > 0)
                {
                    p_isFocalMode = true;
                    if (attributeXPath.Length > 0)
                    {
                        r_xPath = string.Format("{0}{1} and .", r_xPath, attributeXPath.Substring(0, attributeXPath.Length - 1));
                    }
                    else
                    {
                        r_xPath = string.Format("{0}[.", r_xPath);
                    }
                }
                else
                {
                    r_xPath = string.Format("{0}{1}", r_xPath, attributeXPath);
                }
                r_xPath = string.Format("{0}{1}", r_xPath, p_elementBranch.ChildElementList == null
                    ? string.Empty : BuildXPathForElement(p_elementBranch.ChildElementList[1], p_isFocalMode));
                if (p_isFocalMode && p_elementBranch.ChildElementList != null && p_elementBranch.ChildElementList.Count > 0)
                {
                    r_xPath = string.Format("{0}]", r_xPath);

                }
            }

            return string.IsNullOrEmpty(r_xPath) ? @"." : r_xPath;
        }


        private string BuildXPathForAttributes(Dictionary<string, ElementAttribute> p_attributeList, string p_innerText)
        {
            StringBuilder r_attributeXPath = new StringBuilder();

            if (p_attributeList?.Count(x => x.Value != null && !x.Value.IsTargetAttribute) > 0)
            {
                r_attributeXPath.Append("[");
                int cnt = 0;
                foreach (var myAttribute in p_attributeList.Values.Where(x => x.Value != null).ToList())
                {
                    bool canProceed = false;
                    if (myAttribute.IsTargetAttribute)
                    {
                        if (myAttribute.Name == "id")
                        {
                            canProceed = true;
                        }
                    }
                    else
                    {
                        canProceed = true;
                    }
                    if (canProceed)
                    {
                        if (cnt++ >= 1)
                        {
                            r_attributeXPath.Append(" and ");
                        }
                        if (myAttribute.Value.Trim().ToLower() == "!empty")
                        {
                            r_attributeXPath.AppendFormat("string(@{0})", myAttribute.Name);
                        }
                        else
                        {
                            var valOptionsArr = myAttribute.Value.Split(new string[] { "OR" }, StringSplitOptions.RemoveEmptyEntries);
                            if (valOptionsArr != null && valOptionsArr.Length > 0)
                            {
                                r_attributeXPath.Append("(");
                                int optionsCnt = 0;
                                foreach (var valOption in valOptionsArr)
                                {
                                    if (optionsCnt++ >= 1)
                                    {
                                        r_attributeXPath.Append(" or ");
                                    }
                                    r_attributeXPath.AppendFormat("contains(translate({0}, \"ABCDEFGHIJKLMNOPQRSTUVWXYZ\", \"abcdefghijklmnopqrstuvwxyz\"), \"{1}\")"
                                        , myAttribute.Name.ToLower().StartsWith("text") ? "." : $"@{myAttribute.Name}", valOption.Trim().ToLower());

                                }
                                r_attributeXPath.Append(")");
                            }
                            else
                            {
                                r_attributeXPath.AppendFormat("contains(translate(@{0}, \"ABCDEFGHIJKLMNOPQRSTUVWXYZ\", \"abcdefghijklmnopqrstuvwxyz\"), \"{1}\")"
                                    , myAttribute.Name.ToLower().StartsWith("text") ? "." : $"@{myAttribute.Name}", myAttribute.Value.Trim().ToLower());
                            }
                        }
                    }
                }
                if (!string.IsNullOrEmpty(p_innerText))
                {
                    if (cnt++ >= 1)
                    {
                        r_attributeXPath.Append(" and ");
                    }
                    if (p_innerText.Trim().ToLower() == "!empty")
                    {
                        r_attributeXPath.Append("string(.)");
                    }
                    else
                    {
                        r_attributeXPath.AppendFormat("contains(translate(t., \"ABCDEFGHIJKLMNOPQRSTUVWXYZ\", \"abcdefghijklmnopqrstuvwxyz\"), \"{0}\")"
                        , p_innerText.Trim().ToLower());
                    }
                }
                r_attributeXPath.Append("]");
            }
            //else if (p_attributeList != null && p_attributeList.Values.First().IsTargetAttribute)
            //{
            //    r_attributeXPath.AppendFormat("[string(@{0})]", p_attributeList.Values.First().Name);
            //}
            else
            {
                if (!string.IsNullOrEmpty(p_innerText))
                {
                    r_attributeXPath.Append("[");
                    if (p_innerText.Trim().ToLower() == "!empty")
                    {
                        r_attributeXPath.Append("string(.)");
                    }
                    else
                    {
                        r_attributeXPath.AppendFormat("contains(translate(., \"ABCDEFGHIJKLMNOPQRSTUVWXYZ\", \"abcdefghijklmnopqrstuvwxyz\"), \"{0}\")"
                        , p_innerText.Trim().ToLower());
                    }
                    r_attributeXPath.Append("]");

                }
            }

            return r_attributeXPath.ToString();
        }


        internal bool SuspendTillTimeout(int timeoutSecs)
        {
            Thread.Sleep(timeoutSecs * 1000);
            return true;
        }


        private void AbortTrip()
        {
            var pageDefinition = GetPageSource();
            if (pageDefinition.IsSuccess)
            {
                TripAborted?.Invoke(this, new CustomThreadProcessingEventArgs()
                {
                    ExecutionResult = new DriverResult()
                    {
                        ElementStructure = pageDefinition.ElementStructure,
                        IsAborted = true,
                    },
                });
            }
        }


        public DriverResult TestFunctionBasedActivity(InteractionCapsule p_scopeElement, Activity p_Activity)
        {
            DriverResult r_result = new DriverResult();
            try
            {
                DataItem result = ProcessResultBasedActivity(p_scopeElement, new ActivityItem() { EffectiveActivity = p_Activity }, ExecutionModeEnum.Recon, new OperationConfig());
                if (result != null)
                {
                    r_result.DataListResult = new List<DataItem>() { result };
                }

            }
            catch (Exception ex)
            {
                r_result.ErrorMessage = ex.Message;
                r_result.IsSuccess = false;
            }
            return r_result;
        }


        private BreakpointSetting LocateBreakpoint(List<BreakpointSetting> p_breakpointList, ActivityItemContextIdentifier p_activityItemContextId,
            long? p_activityActionSequenceNumber = null)
        {
            BreakpointSetting r_breakpoint = null;
            if (p_breakpointList != null && p_activityItemContextId != null)
            {
                var myBreakpoint = p_breakpointList.FirstOrDefault(x => !x.IsProcessed
                && x.ActivityActionSequenceNumber == p_activityActionSequenceNumber
                && x.ContextId != null && x.ContextId == p_activityItemContextId);
                if (myBreakpoint != null)
                {
                    r_breakpoint = myBreakpoint;
                }
            }
            return r_breakpoint;
        }


        private string FormatXPathForAncestor(string p_sourceXPath)
        {
            string r_XPath = string.Empty;
            if (!string.IsNullOrEmpty(p_sourceXPath))
            {
                r_XPath = string.Format("/ancestor::{0}", p_sourceXPath.Substring(p_sourceXPath.IndexOf("//") + 2));
            }

            return r_XPath;
        }


        private ScalarData VerifyInput(DataItem p_targetItem, string p_expectedValue, InputValueVerifyRule p_verifyRule)
        {
            ScalarData p_discoveredData = null;
            if (p_verifyRule != null)
            {
                if (p_verifyRule.VerifyValueLocator != null)
                {
                    string xPathLocator = BuildXPathForElement(p_verifyRule.VerifyValueLocator, false);
                    if (p_verifyRule.LocatorDirection == ElementPathDirectionEnum.Ancestor)
                    {
                        xPathLocator = FormatXPathForAncestor(xPathLocator);
                    }
                    var idfElements = ProcessInteractionRequest(new InteractionRequest()
                    {
                        RequestType = InteractionRequestTypeEnum.FindSingleElement,
                        TargetItem = p_targetItem,
                        XPathSearchText = xPathLocator.StartsWith(".") ? xPathLocator : string.Format(".{0}", xPathLocator),
                    }).CapsuleList;

                    if (idfElements != null)
                    {
                        p_targetItem = new DataItem() { DriverElement = idfElements[0] };
                    }
                }
                p_discoveredData = WaitForElementAttribute(p_targetItem, p_expectedValue, p_verifyRule.TargetProperty);

            }

            return p_discoveredData;
        }

        private ScalarData WaitForElementAttribute(DataItem p_targetItem, string p_expectedValue, ElementAttributeSpecification p_targetProperty)
        {
            ScalarData p_discoveredData = null;

            DateTime endTime = DateTime.Now.AddSeconds(10);
            while (DateTime.Now < endTime)
            {
                var attributeValue = ProcessInteractionRequest(new InteractionRequest()
                {
                    RequestType = InteractionRequestTypeEnum.GetAttribute,
                    TargetItem = p_targetItem.DriverElement,
                    AttributeRequested = p_targetProperty
                }).PageElementAttributeValue;
                if (!string.IsNullOrEmpty(attributeValue))
                {
                    p_discoveredData = new ScalarData() { TextValue = attributeValue };
                    if (p_expectedValue.EndsWith("*"))
                    {
                        if (attributeValue.StartsWith(p_expectedValue.Substring(0, p_expectedValue.IndexOf("*"))))
                        {
                            break;
                        }
                    }
                    else
                    {
                        if (attributeValue == p_expectedValue)
                        {
                            break;
                        }
                    }
                }
            }

            return p_discoveredData;

        }


    }

}

