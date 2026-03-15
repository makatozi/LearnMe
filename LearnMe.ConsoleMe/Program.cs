// See https://aka.ms/new-console-template for more information
using LearnMe.DefineMe;
using LearnMe.DefineMe.Data;
using LearnMe.DriveMe;
using LearnMe.DriveMe.Betting;
using LearnMe.HepMe;
using LearnMe.InformMe;
using System.Speech.Synthesis;

DateTime cycleStartTime = DateTime.Now;
BabyDriver _babyDriver = null;
try
{
    MiscHelper.SpeakText("Howdy parrdener!", VoiceGender.Male);
    SendStartedEmail();
    if (EnvironmentVariables.ProjectId == null)
    {
        EnvironmentVariables.ProjectId = 2;
    }

    _babyDriver = GetDriver(new Automation()
    {
        BrowserSettings = new WebBrowser()
        {
            BrowserType = WebBrowserTypeEnum.Chrome,
            VersionNumber = "Current"
        }
    });

    OperationConfig _operationConfig = new OperationConfig() { IsStrategicPauseEnabled = false };
    ElementRule _ButtonsElementRule = ElementRuleIM.ReadRule(1026);
    ElementRule _TextfieldElementRule = ElementRuleIM.ReadRule(1027);
    ElementRule _PasswordElementRule = ElementRuleIM.ReadRule(1028);
    ElementRule _Buttons2ElementRule = ElementRuleIM.ReadRule(1029);
    ActivityRule _LoginDialogActivityRule = ActivityRuleIM.ReadRule(19);


    //navigate to URL
    _babyDriver.Navigate("https://www.tabtouch.com.au");

    //click on login button
    var driverResult = _babyDriver.PerformElementRule(null, _ButtonsElementRule, "log in", null, null, _operationConfig, 7);
    if (!driverResult.IsSuccess)
    {
        EmailHelper.SendEmail("LearnMe - Failed to click on log in button: ", driverResult.ErrorMessage);
        return;
    }
    var loginDialogScopeElement = _babyDriver.ProcessActivityRuleScope(null, _LoginDialogActivityRule, null, null);
    if (loginDialogScopeElement == null)
    {
        EmailHelper.SendEmail($"unable to locate scope for login dialog");
        return;
    }
 
    _operationConfig.DataTagList = new List<DataItemTag>();
    _operationConfig.DataTagList.Add(new DataItemTag()
    {
        MyDataItem = new DataItem()
        {
            ScalarValue = new ScalarData() { TextValue = "59920" },
        }
    });
    driverResult = _babyDriver.PerformElementRule(loginDialogScopeElement, _TextfieldElementRule, "account number", null, null, _operationConfig, 3);
    if (!driverResult.IsSuccess)
    {
        EmailHelper.SendEmail("LearnMe - Failed to enter account number: ", driverResult.ErrorMessage);
        return;
    }
    _operationConfig.DataTagList = new List<DataItemTag>();
    _operationConfig.DataTagList.Add(new DataItemTag()
    {
        MyDataItem = new DataItem()
        {
            ScalarValue = new ScalarData() { TextValue = "9496" },
        }
    });
    driverResult = _babyDriver.PerformElementRule(loginDialogScopeElement, _PasswordElementRule, "password", null, null, _operationConfig);
    if (!driverResult.IsSuccess)
    {
        EmailHelper.SendEmail("LearnMe - Failed to enter password: ", driverResult.ErrorMessage);
        return;
    }
    driverResult = _babyDriver.PerformElementRule(loginDialogScopeElement, _Buttons2ElementRule, "log in", null, null, _operationConfig);
    if (!driverResult.IsSuccess)
    {
        EmailHelper.SendEmail("LearnMe - Failed to click on log in button in login dialog: ", driverResult.ErrorMessage);
        return;
    }
    PerformSportBettingStrategy(_operationConfig, _babyDriver);
    Thread.Sleep(5000);
    MiscHelper.SpeakText("Cycle completed successfully. Shutting down!", VoiceGender.Male);
}
catch (Exception ex)
{
    EmailHelper.SendEmail("LearnMe - Unhandled exception performing cycle: ", ex.Message);
    MiscHelper.SpeakText("Unhandled exception in main thread. Shutting down!", VoiceGender.Female);
}

finally
{
    SendCompletedEmail(DateTime.Now - cycleStartTime);
    if (_babyDriver != null)
    {
        _babyDriver.Close();
        _babyDriver.Quit();
    }
    MiscHelper.SpeakText("Shut down successfully!", VoiceGender.Male);


}


BabyDriver GetDriver(Automation p_automationDetails)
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


void PerformSportBettingStrategy(OperationConfig p_operationConfig, BabyDriver p_driver)
{
    var myOrchestrator = new BettingOrchestrator(p_driver);
    myOrchestrator.PerformMainJob(p_operationConfig);
}

void SendStartedEmail()
{
    EmailHelper.SendEmail("Daily Cycle Commenced", "LearnMe - Start Daily Cycle");
}

void SendCompletedEmail(TimeSpan totalTime)
{
    EmailHelper.SendEmail($"Daily Cycle Completed<br/>Total duration : {totalTime.TotalMinutes} minutes", "LearnMe - End Daily Cycle");
}

