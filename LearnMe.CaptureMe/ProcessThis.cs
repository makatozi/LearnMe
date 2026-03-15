using LearnMe.DefineMe;
using LearnMe.DriveMe;
using LearnMe.InformMe;
using System;
using System.Collections.Generic;
using System.ComponentModel;

namespace LearnMe.ExecuteMe
{
    public class ProcessThis
    {
        private class ParameterContainer
        {
            public ActivityItem Param_Activity { get; set; }
            public ActivityRule Param_ActivityRule { get; set; }
            public ElementRule Param_ElementRule { get; set; }
            public string Param_Identifier { get; set; }
            public ActivityPlan Param_ActivityPlan { get; set; }
            public TabularActionConfig Param_TabularTableActionConfig { get; set; }

            public bool Param_IsSurangTrip = false;

            public OperationConfig Param_OperationConfig { get; set; }
        }


        public event ErrorHandler OnError;
        public event AutomationHandler ActionCompleted;
        public event AutomationHandler ItemProcessingStarted;
        public event AutomationHandler BreakpointHit;
        public event AutomationHandler TripPaused;
        public event AutomationHandler TripResumed;

        private BabyDriver _Driver;
        private BackgroundWorker _Highway = null;
        private BackgroundWorker _Surang = null; // = Tunnel (@08/10/20 11:30am)
        public AutomationHandler _OnHighwayTripCompleteHandler { get; set; }
        public AutomationHandler _OnSurangTripCompleteHandler { get; set; }

        private DriverResult _HighwayTripResult = null;

        private DriverResult _SurangTripResult = null;

        public void ProcessActivityPlanConfig(ActivityPlanConfig p_executionConfig)
        {
            try
            {
                if (p_executionConfig != null)
                {
                    var automationDetail = new AutomationManager();
                    automationDetail.ActionCompleted += ExecutionResult_ActionCompleted;
                    var executionResult = automationDetail.ImplementActivityPlanConfig(p_executionConfig);
                    if (executionResult.IsSuccess)
                    {
                        _Driver = executionResult.ImplementationDriver;
                        _Driver.ActionCompleted += ExecutionResult_ActionCompleted;
                        _Driver.ItemProcessingStarted += ExecutionResult_ItemProcessingStarted;
                        _Driver.BreakpointHit += ExecutionResult_BreakpointHit;
                        _Driver.TripPaused += ExecutionResult_TripPaused;
                        _Driver.TripResumed += ExecutionResult_TripResumed;
                    }
                }
            }
            catch (Exception ex)
            {
                OnError?.Invoke(this, new MessagingEventArgs() { ErrorMessage = ex.Message });
            }
        }

        public void Invoke_TestActivityRule(ActivityRule p_activityRule, AutomationHandler p_OnCompleteHandler)
        {
            try
            {
                if (_Highway != null && _Highway.IsBusy)
                {
                    if (_Driver._DriverStatus == DriverStatusEnum.Paused)
                    {
                        _Surang = new BackgroundWorker() { WorkerReportsProgress = true, WorkerSupportsCancellation = true };
                        _Surang.DoWork += TestActivityRule_DoWork;
                        _Surang.RunWorkerCompleted += Surang_RunWorkerCompleted;
                        _SurangTripResult = null;
                        var myParameters = new ParameterContainer() { Param_ActivityRule = p_activityRule };
                        _OnSurangTripCompleteHandler = p_OnCompleteHandler;
                        _Surang.RunWorkerAsync(myParameters);
                    }
                    else
                    {
                        OnError?.Invoke(this, new MessagingEventArgs() { ErrorMessage = "Trip is in progress" });
                    }
                }
                else
                {
                    _Highway = new BackgroundWorker() { WorkerReportsProgress = true, WorkerSupportsCancellation = true };
                    _Highway.DoWork += TestActivityRule_DoWork;
                    _Highway.RunWorkerCompleted += Highway_RunWorkerCompleted;
                    _HighwayTripResult = null;
                    var myParameters = new ParameterContainer() { Param_ActivityRule = p_activityRule };
                    _OnHighwayTripCompleteHandler = p_OnCompleteHandler;
                    _Highway.RunWorkerAsync(myParameters);
                }

            }
            catch (Exception ex)
            {
                OnError?.Invoke(this, new MessagingEventArgs() { ErrorMessage = ex.Message });
            }
        }

        private void TestActivityRule_DoWork(object sender, DoWorkEventArgs e)
        {
            ParameterContainer myParameters = (ParameterContainer)e.Argument;
            TestActivityRule(myParameters.Param_ActivityRule);
        }

        private void TestActivityRule(ActivityRule p_activityRule)
        {
            try
            {
                ValidateDriver();
                if (_Driver._DriverStatus == DriverStatusEnum.Paused)
                {
                    _SurangTripResult = _Driver.TestActivityRule(_Driver.CurrentEffectiveScope, p_activityRule);

                }
                else
                {
                    _HighwayTripResult = _Driver.TestActivityRule(null, p_activityRule);
                }
            }
            catch (Exception ex)
            {
                OnError?.Invoke(this, new MessagingEventArgs() { ErrorMessage = ex.Message });
            }

        }


        public void Invoke_TestActivityRuleIdentifier(ActivityRule p_activityRule, string p_identifier, AutomationHandler p_OnCompleteHandler)
        {
            try
            {
                if (_Highway != null && _Highway.IsBusy)
                {
                    if (_Driver._DriverStatus == DriverStatusEnum.Paused)
                    {
                        _Surang = new BackgroundWorker() { WorkerReportsProgress = true, WorkerSupportsCancellation = true };
                        _Surang.DoWork += TestActivityRuleIdentifier_DoWork;
                        _Surang.RunWorkerCompleted += Surang_RunWorkerCompleted;
                        _SurangTripResult = null;
                        var myParameters = new ParameterContainer() { Param_ActivityRule = p_activityRule, Param_Identifier = p_identifier };
                        _OnSurangTripCompleteHandler = p_OnCompleteHandler;
                        _Surang.RunWorkerAsync(myParameters);
                    }
                    else
                    {
                        OnError?.Invoke(this, new MessagingEventArgs() { ErrorMessage = "Trip is in progress" });
                    }
                }
                else
                {
                    _Highway = new BackgroundWorker() { WorkerReportsProgress = true, WorkerSupportsCancellation = true };
                    _Highway.DoWork += TestActivityRuleIdentifier_DoWork;
                    _Highway.RunWorkerCompleted += Highway_RunWorkerCompleted;
                    _HighwayTripResult = null;
                    var myParameters = new ParameterContainer() { Param_ActivityRule = p_activityRule, Param_Identifier = p_identifier };
                    _OnHighwayTripCompleteHandler = p_OnCompleteHandler;
                    _Highway.RunWorkerAsync(myParameters);
                }

            }
            catch (Exception ex)
            {
                OnError?.Invoke(this, new MessagingEventArgs() { ErrorMessage = ex.Message });
            }
        }


        public void Invoke_PerformActivity(ActivityItem p_activity, OperationConfig p_operationConfig, AutomationHandler p_OnCompleteHandler)
        {
            try
            {
                if (_Highway != null && _Highway.IsBusy && !_Highway.CancellationPending)
                {
                    OnError?.Invoke(this, new MessagingEventArgs() { ErrorMessage = "Trip is in progress" });
                }
                else
                {
                    _Highway = new BackgroundWorker() { WorkerReportsProgress = true, WorkerSupportsCancellation = true };
                    _Highway.DoWork += PerformActivity_DoWork;
                    _Highway.RunWorkerCompleted += Highway_RunWorkerCompleted;

                    _HighwayTripResult = null;
                    var myParameters = new ParameterContainer() { Param_Activity = p_activity, Param_OperationConfig = p_operationConfig };
                    _OnHighwayTripCompleteHandler = p_OnCompleteHandler;
                    _Highway.RunWorkerAsync(myParameters);
                }
            }
            catch (Exception ex)
            {
                OnError?.Invoke(this, new MessagingEventArgs() { ErrorMessage = ex.Message });
            }
        }


        public void Invoke_PerformActivityPlan(ActivityPlan p_activityPlan, OperationConfig p_operationConfig, AutomationHandler p_OnCompleteHandler)
        {
            try
            {
                if (_Highway != null && _Highway.IsBusy)
                {
                    OnError?.Invoke(this, new MessagingEventArgs() { ErrorMessage = "Trip is in progress" });
                }
                else
                {
                    _Highway = new BackgroundWorker() { WorkerReportsProgress = true, WorkerSupportsCancellation = true };
                    _Highway.DoWork += PerformActivityPlan_DoWork;
                    _Highway.RunWorkerCompleted += Highway_RunWorkerCompleted;
                    //      _Driver._IsTripAborted = false;

                    _HighwayTripResult = null;
                    var myParameters = new ParameterContainer() { Param_ActivityPlan = p_activityPlan, Param_OperationConfig = p_operationConfig };
                    _OnHighwayTripCompleteHandler = p_OnCompleteHandler;
                    _Highway.RunWorkerAsync(myParameters);
                }
            }
            catch (Exception ex)
            {
                OnError?.Invoke(this, new MessagingEventArgs() { ErrorMessage = ex.Message });
            }
        }

        public void PauseExecutingProcess()
        {
            ValidateDriver();
            if (_Highway != null && _Highway.IsBusy)
            {
                _Driver._JourneyDirective = JourneyDirectiveEnum.Halt;
            }
        }


        public void StopExecutingProcess()
        {
            ValidateDriver();
            if (_Highway != null && _Highway.IsBusy)
            {
                _Highway.CancelAsync();
            }
        }

        public void ResumeExecutingProcess()
        {
            ValidateDriver();
            if (_Highway != null && _Highway.IsBusy)
            {
                _Driver._JourneyDirective = JourneyDirectiveEnum.Proceed;
            }
        }


        public DriverResult GetPageSource()
        {
            DriverResult r_result = null;
            try
            {
                ValidateDriver();
                r_result = _Driver.GetPageSource();
            }
            catch (Exception ex)
            {
                r_result = new DriverResult()
                {
                    IsSuccess = false,
                    ErrorMessage = ex.Message
                };
            }
            return r_result;
        }


        public void HighlightElement(ElementBranch p_elementBranch)
        {
            ValidateDriver();
            _Driver.HighlightElement(p_elementBranch);
        }

        private void TestActivityRuleIdentifier_DoWork(object sender, DoWorkEventArgs e)
        {
            ParameterContainer myParameters = (ParameterContainer)e.Argument;
            TestActivityRuleIdentifier(myParameters.Param_ActivityRule, myParameters.Param_Identifier);
        }


        private void TestActivityRuleIdentifier(ActivityRule p_activityRule, string p_identifier)
        {
            try
            {
                ValidateDriver();
                if (_Driver._DriverStatus == DriverStatusEnum.Paused)
                {
                    _SurangTripResult = _Driver.TestActivityRuleIdentifier(_Driver.GetLastValidActivityScope(), p_activityRule, p_identifier);

                }
                else
                {
                    _HighwayTripResult = _Driver.TestActivityRuleIdentifier(null, p_activityRule, p_identifier);
                }
            }
            catch (Exception ex)
            {
                OnError?.Invoke(this, new MessagingEventArgs() { ErrorMessage = ex.Message });
            }

        }


        private void TestTabularRuleIdentifier_DoWork(object sender, DoWorkEventArgs e)
        {
            ParameterContainer myParameters = (ParameterContainer)e.Argument;
            TestTabularRuleIdentifier(myParameters.Param_ElementRule, myParameters.Param_Identifier);
        }


        private void TestTabularRuleTableInput_DoWork(object sender, DoWorkEventArgs e)
        {
            ParameterContainer myParameters = (ParameterContainer)e.Argument;
            TestTabularRuleTableInput(myParameters.Param_ElementRule, myParameters.Param_Identifier, myParameters.Param_TabularTableActionConfig);
        }
        
        
        private void TestTabularRuleIdentifier(ElementRule p_elementRule, string p_identifier)
        {
            try
            {
                ValidateDriver();
                if (_Driver._DriverStatus == DriverStatusEnum.Paused)
                {
                    _SurangTripResult = _Driver.TestTabularRuleIdentifier(_Driver.CurrentEffectiveScope, p_elementRule, p_identifier);

                }
                else
                {
                    _HighwayTripResult = _Driver.TestTabularRuleIdentifier(null, p_elementRule, p_identifier);
                }
            }
            catch (Exception ex)
            {
                OnError?.Invoke(this, new MessagingEventArgs() { ErrorMessage = ex.Message });
            }

        }



        private void TestTabularRuleTableInput(ElementRule p_elementRule, string p_identifier, TabularActionConfig p_tabularTableActionConfig)
        {
            try
            {
                ValidateDriver();
                if (_Driver._DriverStatus == DriverStatusEnum.Paused)
                {
                    _SurangTripResult = _Driver.TestTabularRuleTableInput(_Driver.CurrentEffectiveScope, p_elementRule, p_identifier, p_tabularTableActionConfig);

                }
                else
                {
                    _HighwayTripResult = _Driver.TestTabularRuleTableInput(null, p_elementRule, p_identifier, p_tabularTableActionConfig);
                }
            }
            catch (Exception ex)
            {
                OnError?.Invoke(this, new MessagingEventArgs() { ErrorMessage = ex.Message });
            }

        }


        private void PerformActivity_DoWork(object sender, DoWorkEventArgs e)
        {
            ParameterContainer myParameters = (ParameterContainer)e.Argument;
            PerformActivity(myParameters.Param_Activity, myParameters.Param_OperationConfig);
        }

        private void PerformActivity(ActivityItem p_activity, OperationConfig p_operationConfig)
        {
            try
            {
                ValidateDriver();
                _HighwayTripResult = _Driver.PerformActivity(null, p_activity, null, new ExecutionDetail { ExecutionMode = ExecutionModeEnum.Normal }, p_operationConfig);
                _Highway.ReportProgress(100);
            }
            catch (Exception ex)
            {
                OnError?.Invoke(this, new MessagingEventArgs() { ErrorMessage = ex.Message });
            }
        }


        private void PerformActivityPlan_DoWork(object sender, DoWorkEventArgs e)
        {
            ParameterContainer myParameters = (ParameterContainer)e.Argument;
            PerformActivityPlan(myParameters.Param_ActivityPlan, myParameters.Param_OperationConfig);
        }

        private void PerformActivityPlan(ActivityPlan p_activityPlan, OperationConfig p_operationConfig)
        {
            try
            {
                ProcessActivityPlanConfig(p_activityPlan.ExecutionConfig);

                _HighwayTripResult = _Driver.PerformActivityPlan(p_activityPlan, ExecutionModeEnum.Normal, p_operationConfig);
                _Highway.ReportProgress(100);
            }
            catch (Exception ex)
            {
                OnError?.Invoke(this, new MessagingEventArgs() { ErrorMessage = ex.Message });

            }
        }

        public IdentifyElementRule GetElementIdentifier(string detail)
        {
            return null;
        }

        public ElementBranch GetElementLocator(string detail)
        {
            return null;
        }

        private void Highway_RunWorkerCompleted(object sender, RunWorkerCompletedEventArgs e)
        {
            _OnHighwayTripCompleteHandler(this, new CustomAutomationEventArgs() { ExecutionResult = _HighwayTripResult });
        }


        private void Surang_RunWorkerCompleted(object sender, RunWorkerCompletedEventArgs e)
        {
            _OnSurangTripCompleteHandler(this, new CustomAutomationEventArgs() { ExecutionResult = _SurangTripResult });
        }


        private void ValidateDriver()
        {
            if (_Driver == null)
            {
                throw new Exception("Driver not initialised");
            }
        }


        private void ExecutionResult_ActionCompleted(object sender, CustomAutomationEventArgs e)
        {
            ActionCompleted?.Invoke(sender, e);
        }


        private void ExecutionResult_ItemProcessingStarted(object sender, CustomAutomationEventArgs e)
        {
            ItemProcessingStarted?.Invoke(sender, e);
        }

        private void ExecutionResult_BreakpointHit(object sender, CustomAutomationEventArgs e)
        {
            BreakpointHit?.Invoke(sender, e);
        }

        private void ExecutionResult_TripPaused(object sender, CustomAutomationEventArgs e)
        {
            TripPaused?.Invoke(sender, e);
        }

        private void ExecutionResult_TripResumed(object sender, CustomAutomationEventArgs e)
        {
            TripResumed?.Invoke(sender, e);
        }


        public void Invoke_TestFunctionBasedActivity(Activity p_Activity, AutomationHandler p_OnCompleteHandler)
        {
            try
            {
                if (_Highway != null && _Highway.IsBusy)
                {
                    if (_Driver._DriverStatus == DriverStatusEnum.Paused)
                    {
                        _Surang = new BackgroundWorker() { WorkerReportsProgress = true, WorkerSupportsCancellation = true };
                        _Surang.DoWork += TestFunctionBasedActivity_DoWork;
                        _Surang.RunWorkerCompleted += Surang_RunWorkerCompleted;
                        _SurangTripResult = null;
                        var myParameters = new ParameterContainer()
                        {
                            Param_Activity = new ActivityItem()
                            {
                                EffectiveActivity = p_Activity
                            }
                        };
                        _OnSurangTripCompleteHandler = p_OnCompleteHandler;
                        _Surang.RunWorkerAsync(myParameters);
                    }
                    else
                    {
                        OnError?.Invoke(this, new MessagingEventArgs() { ErrorMessage = "Trip is in progress" });
                    }
                }
                else
                {
                    _Highway = new BackgroundWorker() { WorkerReportsProgress = true, WorkerSupportsCancellation = true };
                    _Highway.DoWork += TestFunctionBasedActivity_DoWork;
                    _Highway.RunWorkerCompleted += Highway_RunWorkerCompleted;
                    _HighwayTripResult = null;
                    var myParameters = new ParameterContainer()
                    {
                        Param_Activity = new ActivityItem()
                        {
                            EffectiveActivity = p_Activity
                        }
                    };
                    _OnHighwayTripCompleteHandler = p_OnCompleteHandler;
                    _Highway.RunWorkerAsync(myParameters);
                }

            }
            catch (Exception ex)
            {
                OnError?.Invoke(this, new MessagingEventArgs() { ErrorMessage = ex.Message });
            }
        }


        private void TestFunctionBasedActivity_DoWork(object sender, DoWorkEventArgs e)
        {
            ParameterContainer myParameters = (ParameterContainer)e.Argument;
            TestFunctionBasedActivity(myParameters.Param_Activity.EffectiveActivity);
        }


        private void TestFunctionBasedActivity(Activity p_Activity)
        {
            try
            {
                ValidateDriver();
                if (_Driver._DriverStatus == DriverStatusEnum.Paused)
                {
                    _SurangTripResult = _Driver.TestFunctionBasedActivity(_Driver.CurrentEffectiveScope, p_Activity);

                }
                else
                {
                    _HighwayTripResult = _Driver.TestFunctionBasedActivity(null, p_Activity);
                }
            }
            catch (Exception ex)
            {
                OnError?.Invoke(this, new MessagingEventArgs() { ErrorMessage = ex.Message });
            }

        }

        public void Quit()
        {
            _Driver?.Quit();
        }

        public void Invoke_TestTabularRuleIdentifier(ElementRule p_elementRule, string p_identifier, AutomationHandler p_OnCompleteHandler)
        {
            try
            {
                if (_Highway != null && _Highway.IsBusy)
                {
                    if (_Driver._DriverStatus == DriverStatusEnum.Paused)
                    {
                        _Surang = new BackgroundWorker() { WorkerReportsProgress = true, WorkerSupportsCancellation = true };
                        _Surang.DoWork += TestTabularRuleIdentifier_DoWork;
                        _Surang.RunWorkerCompleted += Surang_RunWorkerCompleted;
                        _SurangTripResult = null;
                        var myParameters = new ParameterContainer() { Param_ElementRule = p_elementRule, Param_Identifier = p_identifier };
                        _OnSurangTripCompleteHandler = p_OnCompleteHandler;
                        _Surang.RunWorkerAsync(myParameters);
                    }
                    else
                    {
                        OnError?.Invoke(this, new MessagingEventArgs() { ErrorMessage = "Trip is in progress" });
                    }
                }
                else
                {
                    _Highway = new BackgroundWorker() { WorkerReportsProgress = true, WorkerSupportsCancellation = true };
                    _Highway.DoWork += TestTabularRuleIdentifier_DoWork;
                    _Highway.RunWorkerCompleted += Highway_RunWorkerCompleted;
                    _HighwayTripResult = null;
                    var myParameters = new ParameterContainer() { Param_ElementRule = p_elementRule, Param_Identifier = p_identifier };
                    _OnHighwayTripCompleteHandler = p_OnCompleteHandler;
                    _Highway.RunWorkerAsync(myParameters);
                }

            }
            catch (Exception ex)
            {
                OnError?.Invoke(this, new MessagingEventArgs() { ErrorMessage = ex.Message });
            }
        }

        public void Invoke_TestTabularRuleTableInput(ElementRule p_elementRule, string p_identifier, TabularActionConfig p_tabularActionTestActionConfig, AutomationHandler p_OnCompleteHandler)
        {
            try
            {
                if (_Highway != null && _Highway.IsBusy)
                {
                    if (_Driver._DriverStatus == DriverStatusEnum.Paused)
                    {
                        _Surang = new BackgroundWorker() { WorkerReportsProgress = true, WorkerSupportsCancellation = true };
                        _Surang.DoWork += TestTabularRuleTableInput_DoWork;
                        _Surang.RunWorkerCompleted += Surang_RunWorkerCompleted;
                        _SurangTripResult = null;
                        var myParameters = new ParameterContainer() { Param_ElementRule = p_elementRule, Param_Identifier = p_identifier, Param_TabularTableActionConfig = p_tabularActionTestActionConfig };
                        _OnSurangTripCompleteHandler = p_OnCompleteHandler;
                        _Surang.RunWorkerAsync(myParameters);
                    }
                    else
                    {
                        OnError?.Invoke(this, new MessagingEventArgs() { ErrorMessage = "Trip is in progress" });
                    }
                }
                else
                {
                    _Highway = new BackgroundWorker() { WorkerReportsProgress = true, WorkerSupportsCancellation = true };
                    _Highway.DoWork += TestTabularRuleTableInput_DoWork;
                    _Highway.RunWorkerCompleted += Highway_RunWorkerCompleted;
                    _HighwayTripResult = null;
                    var myParameters = new ParameterContainer() { Param_ElementRule = p_elementRule, Param_Identifier = p_identifier, Param_TabularTableActionConfig = p_tabularActionTestActionConfig };
                    _OnHighwayTripCompleteHandler = p_OnCompleteHandler;
                    _Highway.RunWorkerAsync(myParameters);
                }

            }
            catch (Exception ex)
            {
                OnError?.Invoke(this, new MessagingEventArgs() { ErrorMessage = ex.Message });
            }
        }
    }

}
