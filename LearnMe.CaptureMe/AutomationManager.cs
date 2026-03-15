using LearnMe.DefineMe;
using LearnMe.DriveMe;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace LearnMe.ExecuteMe
{
    public class AutomationManager
    {
        public event AutomationHandler ActionCompleted;

        public static ProcessThis _ProcessManager { get; set; }

        private BabyDriver GetDriver(Automation p_automationDetails)
        {
            BabyDriver r_driver = null;
            if (p_automationDetails != null)
            {
                if (p_automationDetails.BrowserSettings != null)
                {
                    r_driver = new SeleniumDriver(p_automationDetails.BrowserSettings.BrowserType, p_automationDetails.BrowserSettings.VersionNumber);

                }
            }

            return r_driver;
        }

        public DriverResult ImplementActivityPlanConfig(ActivityPlanConfig p_executionConfig)
        {
            DriverResult r_result = new DriverResult();
            try
            {
                if (p_executionConfig != null)
                {
                    r_result.ImplementationDriver = GetDriver(p_executionConfig.AutomationDetails);
                    r_result.StepExecutionDetail = new DefineMe.Execution_Trace.ExecutionActionStep()
                    {
                        ActionType = ActionTypeEnum.LoadAutomationDriver,
                        Detail = string.Format("Browser: {0} - version {1}",
                          Enum.GetName(typeof(WebBrowserTypeEnum), p_executionConfig.AutomationDetails.BrowserSettings.BrowserType),
                          p_executionConfig.AutomationDetails.BrowserSettings.VersionNumber)
                    };
                    NotifyActionCompleted(r_result);
                    if (p_executionConfig.AutomationDetails.EffectiveEnvironment != null
                        && !string.IsNullOrEmpty(p_executionConfig.AutomationDetails.EffectiveEnvironment.Url))
                    {
                        r_result.ImplementationDriver.Navigate(p_executionConfig.AutomationDetails.EffectiveEnvironment.Url);
                        r_result.StepExecutionDetail = new DefineMe.Execution_Trace.ExecutionActionStep()
                        {
                            ActionType = ActionTypeEnum.Navigate,
                            Detail = string.Format("URL: {0}", p_executionConfig.AutomationDetails.EffectiveEnvironment.Url)
                        };
                        NotifyActionCompleted(r_result);
                    }
                    else
                    {
                        throw new Exception("Incomplete Environment definition");
                    }
                }
                else
                {
                    throw new Exception("Incomplete Execution definition");
                }
            }
            catch (Exception ex)
            {
                r_result.IsSuccess = false;
                r_result.ErrorMessage = ex.Message;
            }
            
            return r_result;
        }

        private void NotifyActionCompleted(DriverResult p_stepResult)
        {
            ActionCompleted?.Invoke(this, new CustomAutomationEventArgs() { ExecutionResult = p_stepResult });
        }

    }

}

