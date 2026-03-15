using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using LearnMe.DefineMe;
using LearnMe.DefineMe.Execution_Trace;
using LearnMe.HepMe;
using LearnMe.InformMe;
using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using OpenQA.Selenium.Support.UI;

namespace LearnMe.DriveMe
{
    public class SeleniumDriver : BabyDriver
    {
        dynamic _SelDriver;
        WebBrowserTypeEnum _BrowserType;
        TimeSpan _DefaultTimeout = new TimeSpan(0, 0, 1);
        public SeleniumDriver(WebBrowserTypeEnum p_BrowserType, string p_version)
        {
            if (_SelDriver != null)
            {
                _SelDriver.Quit();
            }
            _BrowserType = p_BrowserType;

            switch (p_BrowserType)
            {
                case WebBrowserTypeEnum.Chrome:
                    WebBrowser myBrowser = BrowserIM.GetBrowser(p_BrowserType, p_version);
                    if (myBrowser != null)
                    {
                        string pathToExtension = @"F:\Source\Extension_DetectEvents.crx";

                        ChromeOptions options = new ChromeOptions();
                       // options.BinaryLocation = @"F:\My Docs\Downloads\chrome-win64 (1)\chrome-win64\chrome.exe";


                        options.AddExtension(pathToExtension);

                        _SelDriver = new ChromeDriver(myBrowser.DriverLocation, options);
                    }
                    break;
            }
        }


        public override DriverResult HighlightElement(ElementBranch p_elementBranch)
        {
            DriverResult r_result = new DriverResult();
            try
            {
                if (p_elementBranch != null && PageIsLoaded())
                {
                    string xPath = BuildXPathForElement(p_elementBranch, true);
                    if (!string.IsNullOrEmpty(xPath))
                    {
                        var myNodes = _SelDriver.FindElements(By.XPath(xPath));
                        if (myNodes != null && myNodes.Count > 0)
                        {
                            PerformHighlight(myNodes[0], _SelDriver);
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

        public override DriverResult Navigate(string p_path)
        {
            DriverResult r_result = new DriverResult();
            try
            {
                switch (_BrowserType)
                {
                    case WebBrowserTypeEnum.Chrome:
                        ((ChromeDriver)_SelDriver).Navigate().GoToUrl(p_path);
                        ((ChromeDriver)_SelDriver).Manage().Window.FullScreen();
                        break;
                }
                r_result.StepExecutionDetail = new DefineMe.Execution_Trace.ExecutionActionStep()
                {
                    ActionType = ActionTypeEnum.Navigate,
                    Detail = p_path
                };
            }
            catch (Exception ex)
            {
                r_result.IsSuccess = false;
                r_result.ErrorMessage = ex.Message;
            }
            return r_result;
        }


        public override DriverResult GetScreenshot()
        {
            DriverResult r_result = new DriverResult();
            try
            {
                r_result.CapturedScreenShot = ((ChromeDriver)_SelDriver).GetScreenshot();
            }
            catch (Exception ex)
            {
                r_result.IsSuccess = false;
                r_result.ErrorMessage = ex.Message;
            }
            return r_result;


        }


        public override DriverResult Close()
        {
            DriverResult r_result = new DriverResult();
            try
            {
                _SelDriver.Close();
            }
            catch (Exception ex)
            {
                r_result.IsSuccess = false;
                r_result.ErrorMessage = ex.Message;
            }
            return r_result;
        }

        public override DriverResult ProcessNavigation(Navigation p_navigation)
        {
            DriverResult r_result = new DriverResult();
            try
            {
                if (p_navigation != null)
                {
                    _SelDriver.Navigate().GoToUrl(p_navigation.Path);
                    new WebDriverWait(_SelDriver, _DefaultTimeout).Until(d => ((IJavaScriptExecutor)d).ExecuteScript("return document.readyState").Equals("complete"));
                    r_result.StepExecutionDetail = new DefineMe.Execution_Trace.ExecutionActionStep()
                    {
                        ActionType = ActionTypeEnum.Navigate,
                        Detail = p_navigation.Path
                    };
                }
                else
                {
                    throw new Exception("Page URL empty");
                }
            }
            catch (Exception ex)
            {
                r_result.IsSuccess = false;
                r_result.ErrorMessage = ex.Message;
            }
            NotifyActionCompleted(r_result);
            return r_result;
        }


        public override DriverResult GetPageSource()
        {
            DriverResult r_result = new DriverResult();
            try
            {
                if (PageIsLoaded())
                {
                    r_result.ElementStructure = WebPageHelper.GetNodeFromSourceText(_SelDriver.PageSource);
                }
            }
            catch (Exception ex)
            {
                r_result.IsSuccess = false;
                r_result.ErrorMessage = ex.Message;
            }
            return r_result;
        }

        public override DriverResult GetCurrentURL()
        {
            DriverResult r_result = new DriverResult();
            try
            {
                if (PageIsLoaded())
                {
                    r_result.FeedbackMessage = ((IWebDriver)_SelDriver).Url;
                }
            }
            catch (Exception ex)
            {
                r_result.IsSuccess = false;
                r_result.ErrorMessage = ex.Message;
            }
            return r_result;
        }



        public override DriverResult Quit()
        {
            DriverResult r_result = new DriverResult();
            try
            {
                _SelDriver.Quit();
            }
            catch (Exception ex)
            {
                r_result.IsSuccess = false;
                r_result.ErrorMessage = ex.Message;
            }
            return r_result;
        }

        private static IWebElement FindSingleElement(IWebDriver driver, By by, int timeoutInSeconds)
        {
            IWebElement r_targetElement = null;
            while (timeoutInSeconds-- >= 0)
            {
                try
                {
                    r_targetElement = driver.FindElement(by);
                }
                catch
                {
                    if (timeoutInSeconds > 0)
                    {
                        Thread.Sleep(1000);
                    }
                }
            }
            return r_targetElement;
        }

        private static IWebElement FindSingleElement(IWebElement scopeItem, By by, int timeoutInSeconds)
        {
            IWebElement r_targetElement = null;
            while (timeoutInSeconds-- >= 0)
            {
                try
                {
                    r_targetElement = scopeItem.FindElement(by);
                }
                catch
                {
                    if (timeoutInSeconds > 0)
                    {
                        Thread.Sleep(1000);
                    }
                }
            }
            return r_targetElement;
        }


        private dynamic GetElementPropertyValue(IWebElement p_targetElement, ElementPropertyEnum p_propertyRequested)
        {
            dynamic r_propertyValue = null;
            if (p_targetElement != null)
            {
                switch (p_propertyRequested)
                {
                    case ElementPropertyEnum.Visible:
                        r_propertyValue = p_targetElement.Displayed;
                        break;
                }
            }
            return r_propertyValue;
        }


        internal override InteractionResult ProcessInteractionRequest(InteractionRequest p_requestDetails, bool IsRetry = false)
        {
            InteractionResult r_result = new InteractionResult();

            CheckJourneyFlags();

            if (p_requestDetails != null)
            {
                if (p_requestDetails.XPathSearchText == ".//html")
                {
                    p_requestDetails.XPathSearchText = "//html";
                }
                if (p_requestDetails.CheckForAlerts)
                {
                    CheckBusySignal(p_requestDetails.ActivityExecutionContextId);
                }
                NotifyActionCompleted(new DriverResult
                {
                    StepExecutionDetail = new ExecutionActionStep()
                    {
                        ActionStatus = ActionStatusEnum.PreAction,
                        ActionType = ActionTypeEnum.LocateElement,
                        Detail = string.Format("Finding web element for {0}", p_requestDetails.TargetItem?.ElementIdentifierDetail),
                        TraceLevel = TraceLevelEnum.DebugYourArseOff
                    }
                });
                IWebElement myWebElement = p_requestDetails.TargetItem?.DriverElement?.WebElementId == null ? FindSingleElement((IWebDriver)_SelDriver, By.XPath("//html"), 5)
                    : IsRetry ? GetLastValidActivityScope()?.TargetWebElement
                    : p_requestDetails.TargetItem.DriverElement.TargetWebElement;
                if (myWebElement != null)
                {
                    //try
                    //{
                    //    myWebElement.GetCssValue("style");
                    //}
                    //catch (Exception ex)
                    //{
                    //    NotifyActionCompleted(new DriverResult
                    //    {
                    //        StepExecutionDetail = new ExecutionActionStep()
                    //        {
                    //            ActionStatus = ActionStatusEnum.Error,
                    //            ActionType = ActionTypeEnum.LocateElement,
                    //            Detail = string.Format("Error finding web element for {0}. {1}", p_requestDetails.TargetItem.ElementIdentifierDetail, ex.Message),
                    //            TraceLevel = TraceLevelEnum.DebugYourArseOff
                    //        }
                    //    });
                    //    if (!string.IsNullOrEmpty(p_requestDetails.TargetItem.DriverElement.WebElementId))
                    //    {
                    //        myWebElement = FindSingleElement((IWebDriver)_SelDriver, By.Id(p_requestDetails.TargetItem.DriverElement.WebElementId), 5);
                    //    }
                    //}
                    //NotifyActionCompleted(new DriverResult
                    //{
                    //    StepExecutionDetail = new ExecutionActionStep()
                    //    {
                    //        ActionStatus = ActionStatusEnum.Success,
                    //        ActionType = ActionTypeEnum.LocateElement,
                    //        Detail = string.Format("Success finding web element for {0}", p_requestDetails?.TargetItem?.ElementIdentifierDetail),
                    //        TraceLevel = TraceLevelEnum.DebugYourArseOff
                    //    }
                    //});

                    try
                    {
                        ExecutionActionStep postStepExecutionDetail;
                        switch (p_requestDetails.RequestType)
                        {
                            case InteractionRequestTypeEnum.FindSingleElement:
                                {
                                    NotifyActionCompleted(new DriverResult
                                    {
                                        StepExecutionDetail = new ExecutionActionStep()
                                        {
                                            ActionStatus = ActionStatusEnum.PreAction,
                                            ActionType = ActionTypeEnum.LocateElement,
                                            Detail = string.Format("Finding elements for {0}", p_requestDetails.XPathSearchText),
                                            TraceLevel = TraceLevelEnum.CutTheCrap
                                        }
                                    });
                                    postStepExecutionDetail = new ExecutionActionStep()
                                    {
                                        ActionType = ActionTypeEnum.LocateElement,
                                    };

                                    var myResult = FindSinglePageElement(p_requestDetails);
                                    if (myResult != null && myResult.IsSuccess)
                                    {
                                        postStepExecutionDetail.ActionStatus = ActionStatusEnum.Success;
                                        postStepExecutionDetail.Detail = string.Format("Found element for {0}", p_requestDetails.XPathSearchText);
                                        postStepExecutionDetail.TraceLevel = TraceLevelEnum.CutTheCrap;

                                        r_result.CapsuleList = myResult.CapsuleList;
                                    }
                                    else
                                    {
                                        postStepExecutionDetail.ActionStatus = ActionStatusEnum.Success;
                                        postStepExecutionDetail.Detail = string.Format("Found 0 elements for {0}", p_requestDetails.XPathSearchText);
                                        postStepExecutionDetail.TraceLevel = TraceLevelEnum.CutTheCrap;
                                    }
                                }
                                break;

                            case InteractionRequestTypeEnum.FindElements:
                                NotifyActionCompleted(new DriverResult
                                {
                                    StepExecutionDetail = new ExecutionActionStep()
                                    {
                                        ActionStatus = ActionStatusEnum.PreAction,
                                        ActionType = ActionTypeEnum.LocateElement,
                                        Detail = string.Format("Finding elements for {0}", p_requestDetails.XPathSearchText == p_requestDetails.XPathSearchText),
                                        TraceLevel = TraceLevelEnum.CutTheCrap
                                    }
                                });
                                postStepExecutionDetail = new ExecutionActionStep()
                                {
                                    ActionType = ActionTypeEnum.LocateElement,
                                };
                                if (p_requestDetails.SecondsToWait.HasValue)
                                {
                                    SuspendTillTimeout(p_requestDetails.SecondsToWait.Value);
                                }
                                var myElements = myWebElement.FindElements(By.XPath(p_requestDetails.XPathSearchText));
                                if (myElements != null && myElements.Count > 0)
                                {
                                    postStepExecutionDetail.ActionStatus = ActionStatusEnum.Success;
                                    postStepExecutionDetail.Detail = string.Format("Found {0} elements for {1}", myElements.Count, p_requestDetails.XPathSearchText);
                                    postStepExecutionDetail.TraceLevel = TraceLevelEnum.CutTheCrap;

                                    List<InteractionCapsule> elementList = new List<InteractionCapsule>();
                                    foreach (var myElement in myElements)
                                    {
                                        try
                                        {
                                            var displayProperty = myElement.GetCssValue("display");
                                            if (displayProperty != "none")
                                            {
                                                InteractionCapsule myCapsule = new InteractionCapsule();
                                                myCapsule.TargetWebElement = myElement;
                                                myCapsule.WebElementId = myElement.GetAttribute("id");
                                                string tagName = myElement.TagName.ToLower();
                                                switch (tagName)
                                                {
                                                    case "textarea":
                                                        {
                                                            myCapsule.ElementType = ElementTypeEnum.TextArea;
                                                        }
                                                        break;
                                                    case "select":
                                                        {
                                                            myCapsule.ElementType = ElementTypeEnum.Select;
                                                        }
                                                        break;

                                                }
                                                elementList.Add(myCapsule);
                                            }
                                        }
                                        catch
                                        {
                                            //ignore individual element exceptions and continue with others
                                        }
                                    }
                                    r_result.CapsuleList = elementList;
                                }
                                else
                                {
                                    postStepExecutionDetail.ActionStatus = ActionStatusEnum.Success;
                                    postStepExecutionDetail.Detail = string.Format("Found 0 elements for {0}", p_requestDetails.XPathSearchText);
                                    postStepExecutionDetail.TraceLevel = TraceLevelEnum.CutTheCrap;
                                }
                                break;

                            case InteractionRequestTypeEnum.GetAttribute:
                                //NotifyActionCompleted(new DriverResult
                                //{
                                //    StepExecutionDetail = new ActionStep()
                                //    {
                                //        ActionStatus = ActionStatusEnum.PreAction,
                                //        ActionType = ActionTypeEnum.GetAttribute,
                                //        Detail = string.Format("Getting {1} attribute for {0}",
                                //        p_requestDetails.TargetItem.ElementIdentifierDetail, Enum.GetName(typeof(ElementAttributeEnum), p_requestDetails.AttributeRequested)),
                                //        TraceLevel = TraceLevelEnum.CutTheCrap
                                //    }
                                //});
                                r_result.PageElementAttributeValue = GetElementAttributeValue(myWebElement, p_requestDetails.AttributeRequested);

                                NotifyActionCompleted(new DriverResult
                                {
                                    StepExecutionDetail = new ExecutionActionStep()
                                    {
                                        ActionStatus = ActionStatusEnum.Success,
                                        ActionType = ActionTypeEnum.GetAttribute,
                                        Detail = string.Format("Fetched attribute value '{1}' for {0}", p_requestDetails.TargetItem.ElementIdentifierDetail, r_result.PageElementAttributeValue),
                                        TraceLevel = TraceLevelEnum.CutTheCrap
                                    }
                                });

                                break;

                            case InteractionRequestTypeEnum.GetProperty:
                                NotifyActionCompleted(new DriverResult
                                {
                                    StepExecutionDetail = new ExecutionActionStep()
                                    {
                                        ActionStatus = ActionStatusEnum.PreAction,
                                        ActionType = ActionTypeEnum.GetProperty,
                                        Detail = string.Format("Getting {1} property for {0}",
                                        p_requestDetails.TargetItem.ElementIdentifierDetail, Enum.GetName(typeof(ElementPropertyEnum), p_requestDetails.PropertyRequested)),
                                        TraceLevel = TraceLevelEnum.CutTheCrap
                                    }
                                });
                                r_result.PageElementPropertyValue = GetElementPropertyValue(myWebElement, p_requestDetails.PropertyRequested);
                                NotifyActionCompleted(new DriverResult
                                {
                                    StepExecutionDetail = new ExecutionActionStep()
                                    {
                                        ActionStatus = ActionStatusEnum.Success,
                                        ActionType = ActionTypeEnum.GetProperty,
                                        Detail = string.Format("Fetched property value '{1}' for {0}", p_requestDetails.TargetItem.ElementIdentifierDetail, r_result.PageElementPropertyValue),
                                        TraceLevel = TraceLevelEnum.CutTheCrap
                                    }
                                }); break;

                            case InteractionRequestTypeEnum.SendClick:

                                if (p_requestDetails.InteractionLatencyInSeconds.HasValue)
                                {
                                    SuspendTillTimeout(p_requestDetails.InteractionLatencyInSeconds.Value);
                                }

                                NotifyActionCompleted(new DriverResult
                                {
                                    StepExecutionDetail = new ExecutionActionStep()
                                    {
                                        ActionStatus = ActionStatusEnum.PreAction,
                                        ActionType = ActionTypeEnum.ClickOnElement,
                                        Detail = string.Format("Clicking on {0}", p_requestDetails.TargetItem.ElementIdentifierDetail, p_requestDetails.TargetItem.ElementIdentifierDetail),
                                        TraceLevel = TraceLevelEnum.CutTheCrap
                                    }
                                });
                                myWebElement = ClickWhenElementDisplayed(p_requestDetails);
                                NotifyActionCompleted(new DriverResult
                                {
                                    StepExecutionDetail = new ExecutionActionStep()
                                    {
                                        ActionStatus = ActionStatusEnum.Success,
                                        ActionType = ActionTypeEnum.ClickOnElement,
                                        Detail = string.Format("Successfully clicked on {0}", p_requestDetails.TargetItem.ElementIdentifierDetail),
                                        TraceLevel = TraceLevelEnum.CutTheCrap
                                    }
                                });
                                break;

                            case InteractionRequestTypeEnum.ClickToSelect:

                                if (p_requestDetails.InteractionLatencyInSeconds.HasValue)
                                {
                                    SuspendTillTimeout(p_requestDetails.InteractionLatencyInSeconds.Value);
                                }
                                myWebElement.Click();
                                break;

                            case InteractionRequestTypeEnum.RefreshPage:
                                ((IWebDriver)_SelDriver).Navigate().Refresh();
                                ((IWebDriver)_SelDriver).Manage().Window.FullScreen();
                                break;

                            case InteractionRequestTypeEnum.SelectBeforeSendText:

                                if (p_requestDetails.InteractionLatencyInSeconds.HasValue)
                                {
                                    SuspendTillTimeout(p_requestDetails.InteractionLatencyInSeconds.Value);
                                }
                                myWebElement.Click();
                                SuspendTillTimeout(2);
                                SendTextToWebElement(myWebElement, p_requestDetails.TextToSetOrSelect);
                                break;

                            case InteractionRequestTypeEnum.SendText:

                                if (p_requestDetails.InteractionLatencyInSeconds.HasValue)
                                {
                                    SuspendTillTimeout(p_requestDetails.InteractionLatencyInSeconds.Value);
                                }
                                NotifyActionCompleted(new DriverResult
                                {
                                    StepExecutionDetail = new ExecutionActionStep()
                                    {
                                        ActionStatus = ActionStatusEnum.PreAction,
                                        ActionType = ActionTypeEnum.SendText,
                                        Detail = string.Format("Sending text '{0}' to {1}", p_requestDetails.TextToSetOrSelect, p_requestDetails.TargetItem?.ElementIdentifierDetail?.ElementIdentifier),
                                        TraceLevel = TraceLevelEnum.CutTheCrap
                                    }
                                });
                                myWebElement.Click();
                                SendTextToWebElement(myWebElement, p_requestDetails.TextToSetOrSelect);
                                NotifyActionCompleted(new DriverResult
                                {
                                    StepExecutionDetail = new ExecutionActionStep()
                                    {
                                        ActionStatus = ActionStatusEnum.Success,
                                        ActionType = ActionTypeEnum.SendText,
                                        Detail = string.Format("Successfully sent text '{0}' to {1}", p_requestDetails.TextToSetOrSelect, p_requestDetails.TargetItem?.ElementIdentifierDetail?.ElementIdentifier),
                                        TraceLevel = TraceLevelEnum.CutTheCrap
                                    }
                                });

                                break;

                            case InteractionRequestTypeEnum.SendSpecialKeys:

                                if (p_requestDetails.InteractionLatencyInSeconds.HasValue)
                                {
                                    SuspendTillTimeout(p_requestDetails.InteractionLatencyInSeconds.Value);
                                }
                                NotifyActionCompleted(new DriverResult
                                {
                                    StepExecutionDetail = new ExecutionActionStep()
                                    {
                                        ActionStatus = ActionStatusEnum.PreAction,
                                        ActionType = ActionTypeEnum.SendSpecialKey,
                                        Detail = string.Format("Sending special key '{0}' to {1}",
                                        Enum.GetName(typeof(SpecialKeysEnum), p_requestDetails.SpecialKeyToSend), p_requestDetails.TargetItem?.ElementIdentifierDetail?.ElementIdentifier),
                                        TraceLevel = TraceLevelEnum.CutTheCrap
                                    }
                                });
                                myWebElement.Click();
                                SendSpecialKeyToPageElement(myWebElement, p_requestDetails.SpecialKeyToSend);
                                NotifyActionCompleted(new DriverResult
                                {
                                    StepExecutionDetail = new ExecutionActionStep()
                                    {
                                        ActionStatus = ActionStatusEnum.Success,
                                        ActionType = ActionTypeEnum.SendSpecialKey,
                                        Detail = string.Format("Successfully sent special key '{0}' to {1}",
                                        Enum.GetName(typeof(SpecialKeysEnum), p_requestDetails.SpecialKeyToSend), p_requestDetails.TargetItem?.ElementIdentifierDetail?.ElementIdentifier),
                                        TraceLevel = TraceLevelEnum.CutTheCrap
                                    }
                                });

                                break;
                            case InteractionRequestTypeEnum.SelectDropDownItem:

                                if (p_requestDetails.InteractionLatencyInSeconds.HasValue)
                                {
                                    SuspendTillTimeout(p_requestDetails.InteractionLatencyInSeconds.Value);
                                }

                                NotifyActionCompleted(new DriverResult
                                {
                                    StepExecutionDetail = new ExecutionActionStep()
                                    {
                                        ActionStatus = ActionStatusEnum.PreAction,
                                        ActionType = ActionTypeEnum.SetSelection,
                                        Detail = string.Format("Selecting dropdown item '{0}' to {1}", p_requestDetails.TextToSetOrSelect, p_requestDetails.TargetItem?.ElementIdentifierDetail?.ElementIdentifier),
                                        TraceLevel = TraceLevelEnum.CutTheCrap
                                    }
                                });

                                SelectDropDownValue(myWebElement, p_requestDetails.TextToSetOrSelect);

                                NotifyActionCompleted(new DriverResult
                                {
                                    StepExecutionDetail = new ExecutionActionStep()
                                    {
                                        ActionStatus = ActionStatusEnum.Success,
                                        ActionType = ActionTypeEnum.SetSelection,
                                        Detail = string.Format("Successfully selected dropdown item '{0}' from {1}", p_requestDetails.TextToSetOrSelect, p_requestDetails.TargetItem?.ElementIdentifierDetail?.ElementIdentifier),
                                        TraceLevel = TraceLevelEnum.CutTheCrap
                                    }
                                });
                                break;

                            case InteractionRequestTypeEnum.ReadStandardSelectBoxSelectedValue:
                                SelectElement mydropDown = new SelectElement(myWebElement);
                                r_result.PageElementAttributeValue = mydropDown.SelectedOption.Text;

                                break;

                            case InteractionRequestTypeEnum.ReadStandardTextAreaValue:
                                r_result.PageElementAttributeValue = myWebElement.GetAttribute("value");
                                if (string.IsNullOrEmpty(r_result.PageElementAttributeValue))
                                {
                                    r_result.PageElementAttributeValue = myWebElement.GetAttribute("title");
                                }

                                break;
                        }
                    }
                    catch (Exception ex)
                    {
                        if (ex.Message.ToLower().Contains("stale") || ex.Message.ToLower().Contains("intercept"))
                        {
                            if (!IsRetry)
                            {
                                NotifyActionCompleted(new DriverResult
                                {
                                    StepExecutionDetail = new ExecutionActionStep()
                                    {
                                        ActionStatus = ActionStatusEnum.Error,
                                        ActionType = ActionTypeEnum.Unknown,
                                        Detail = string.Format("Stale/Intercepted web element for {0}. Attempting retry.", p_requestDetails.XPathSearchText),
                                        TraceLevel = TraceLevelEnum.DebugYourArseOff
                                    }
                                });
                                ProcessInteractionRequest(p_requestDetails, true);
                            }
                            else
                            {
                                NotifyActionCompleted(new DriverResult
                                {
                                    StepExecutionDetail = new ExecutionActionStep()
                                    {
                                        ActionStatus = ActionStatusEnum.Error,
                                        ActionType = ActionTypeEnum.Unknown,
                                        Detail = string.Format("Stale/Intercepted web element for {0}. Aborting.", p_requestDetails.XPathSearchText),
                                        TraceLevel = TraceLevelEnum.DebugYourArseOff
                                    }
                                });

                                r_result.IsSuccess = false;
                                r_result.ErrorMessage = ex.Message;
                            }
                        }
                        else
                        {
                            NotifyActionCompleted(new DriverResult
                            {
                                StepExecutionDetail = new ExecutionActionStep()
                                {
                                    ActionStatus = ActionStatusEnum.Error,
                                    ActionType = ActionTypeEnum.Unknown,
                                    Detail = string.Format("Unexpected exception occured: {0}", ex.Message),
                                    TraceLevel = TraceLevelEnum.DebugYourArseOff
                                }
                            });
                            r_result.IsSuccess = false;
                            r_result.ErrorMessage = ex.Message;
                        }
                    }

                }
            }
            return r_result;
        }


        public override InteractionCapsule GetLastValidActivityScope()
        {
            IWebElement r_element = FindSingleElement((IWebDriver)_SelDriver, By.XPath("//html"), 5);
            if (_ActivityPathHistory?.Count > 0)
            {
                string currentURL = GetCurrentURL()?.FeedbackMessage;

                if (!string.IsNullOrEmpty(currentURL))
                {

                    foreach (var activityPath in _ActivityPathHistory.Reverse())
                    {
                        if (activityPath.PageURL == currentURL)
                        {
                            r_element = FindSingleElement(r_element, By.XPath(activityPath.ActivityXPath), 5);
                        }
                    }
                }
            }
            return new InteractionCapsule() { TargetWebElement = r_element };
        }



        internal override void ScrollElementIntoView(InteractionCapsule p_webElement)
        {
            if (p_webElement != null)
            {
                ((IJavaScriptExecutor)_SelDriver).ExecuteScript("arguments[0].scrollIntoView(true);", p_webElement.TargetWebElement);
            }
        }


        private IWebElement ClickWhenElementDisplayed(InteractionRequest p_request)
        {
            IWebElement r_updatedElement = null;
            bool isSuccess = false;
            if (p_request != null)
            {
                if (((InteractionCapsule)(p_request.TargetItem.DriverElement)).TargetWebElement.Displayed)
                {
                    try
                    {
                        p_request.TargetItem.DriverElement.TargetWebElement.Click();
                        isSuccess = true;
                    }
                    catch (Exception ex)
                    {
                        if (ex.Message.ToLower().Contains("intercept"))
                        {
                            try
                            {
                                IJavaScriptExecutor jse = (IJavaScriptExecutor)_SelDriver;
                                jse.ExecuteScript("arguments[0].click()", ((InteractionCapsule)(p_request.TargetItem.DriverElement)).TargetWebElement);
                            }
                            catch
                            {
                                throw ex;
                            }
                        }
                        else
                        {
                            isSuccess = false;
                        }
                    }
                }
                else
                {
                    DateTime endTime = DateTime.Now.AddSeconds(10);
                    while (DateTime.Now < endTime)
                    {
                        var result = FindSinglePageElement(p_request);
                        if (result.IsSuccess && result.CapsuleList != null && result.CapsuleList.Count > 0)
                        {
                            if (result.CapsuleList[0].TargetWebElement.Displayed)
                            {
                                try
                                {
                                    result.CapsuleList[0].TargetWebElement.Click();
                                    isSuccess = true;
                                }
                                catch
                                {
                                    isSuccess = false;
                                }
                                if (isSuccess)
                                {
                                    r_updatedElement = result.CapsuleList[0].TargetWebElement;
                                    break;
                                }
                            }

                        }
                        else
                        {
                            break;
                        }
                    }
                }
            }
            return r_updatedElement;
        }


        internal override InteractionResult FindPageElements(InteractionRequest p_requestDetails)
        {
            InteractionResult r_result = new InteractionResult();
            int secondsRemaining = 0;
            if (p_requestDetails.SecondsToWait.HasValue)
            {
                secondsRemaining = p_requestDetails.SecondsToWait.Value;
            }
            while ((r_result.CapsuleList == null || r_result.CapsuleList.Count == 0)
                && secondsRemaining >= 0)
            {
                if (p_requestDetails.TargetItem?.DriverElement?.TargetWebElement != null)
                {
                    var myElements = p_requestDetails.TargetItem.DriverElement.TargetWebElement.FindElements(By.XPath(string.IsNullOrEmpty(p_requestDetails.XPathSearchText) || p_requestDetails.XPathSearchText == "." ? @"/*" : p_requestDetails.XPathSearchText));
                    if (myElements != null && myElements.Count > 0)
                    {
                        List<InteractionCapsule> elementList = new List<InteractionCapsule>();
                        foreach (var myElement in myElements)
                        {
                            if (((IWebElement)myElement).Displayed)
                            {
                                InteractionCapsule myCapsule = new InteractionCapsule();
                                myCapsule.TargetWebElement = myElement;
                                myCapsule.WebElementId = myElement.GetAttribute("id");
                                elementList.Add(myCapsule);
                            }
                        }
                        r_result.CapsuleList = elementList;
                        break;
                    }
                    else
                    {
                        if (secondsRemaining > 0)
                        {
                            SuspendTillTimeout(1);
                        }
                        --secondsRemaining;
                    }
                }
                else
                {
                    var myElements = _SelDriver.FindElements(By.XPath(string.IsNullOrEmpty(p_requestDetails.XPathSearchText) || p_requestDetails.XPathSearchText == "." ? @"/*" : p_requestDetails.XPathSearchText));
                    if (myElements != null && myElements.Count > 0)
                    {
                        List<InteractionCapsule> elementList = new List<InteractionCapsule>();
                        foreach (var myElement in myElements)
                        {
                            if (((IWebElement)myElement).Displayed)
                            {
                                InteractionCapsule myCapsule = new InteractionCapsule();
                                myCapsule.TargetWebElement = myElement;
                                myCapsule.WebElementId = myElement.GetAttribute("id");
                                elementList.Add(myCapsule);
                            }
                        }
                        r_result.CapsuleList = elementList;
                        break;
                    }
                    else
                    {
                        if (secondsRemaining > 0)
                        {
                            SuspendTillTimeout(1);
                        }
                        --secondsRemaining;
                    }
                }
            }
            return r_result;
        }


        internal override InteractionResult FindSinglePageElement(InteractionRequest p_requestDetails)
        {
            InteractionResult r_result = new InteractionResult();
            try
            {
                ProcessingActionStep myTraceInfo = new ProcessingActionStep()
                {
                    MethodName = string.Format("FindSinglePageElement (RequestType = {1}, XPathSearchText = {2}, PropertyRequested = {0}, Secs = {3})",
                    p_requestDetails.PropertyRequested, p_requestDetails.RequestType, p_requestDetails.XPathSearchText ?? "null",
                    p_requestDetails.SecondsToWait.HasValue ? p_requestDetails.SecondsToWait.Value.ToString() : "default"),
                    ActivityExecutionContextId = p_requestDetails.ActivityExecutionContextId
                };
                ExecutionTraceIM.CreateProcessingTraceStep(myTraceInfo, string.Format("Start"));

                IWebElement myElement = null;
                int secondsToWait = 10;
                if (p_requestDetails.SecondsToWait.HasValue)
                {
                    secondsToWait = p_requestDetails.SecondsToWait.Value;
                }
                if (string.IsNullOrEmpty(p_requestDetails.XPathSearchText))
                {
                    myElement = FindSingleElement((IWebDriver)_SelDriver, By.Id(p_requestDetails.TargetItem.DriverElement.WebElementId), secondsToWait);
                }
                else
                {
                    if (p_requestDetails?.TargetItem?.DriverElement?.TargetWebElement == null)
                    {
                        myElement = FindSingleElement((IWebDriver)_SelDriver, By.XPath(p_requestDetails.XPathSearchText), secondsToWait);
                    }
                    else
                    {
                        myElement = FindSingleElement(((IWebElement)p_requestDetails.TargetItem.DriverElement.TargetWebElement), By.XPath(p_requestDetails.XPathSearchText), secondsToWait);

                    }
                }
                if (myElement == null)
                {
                    r_result.IsSuccess = false;
                    r_result.ErrorMessage = "Timeout finding element";
                    r_result.IsTimeout = true;
                }
                else
                {
                    r_result.CapsuleList = new List<InteractionCapsule>();
                    r_result.CapsuleList.Add(new InteractionCapsule() { TargetWebElement = myElement, WebElementId = myElement.GetAttribute("id") });
                }
                ExecutionTraceIM.CreateProcessingTraceStep(myTraceInfo, string.Format("End"));

            }
            catch (Exception ex)
            {
                r_result.IsSuccess = false;
                r_result.ErrorMessage = ex.Message;
            }
            return r_result;
        }


        internal override void UpdateWebElement(InteractionCapsule p_webElement)
        {
            try
            {
                IWebElement myElement = null;

                myElement = FindSingleElement((IWebDriver)_SelDriver, By.Id(p_webElement.WebElementId), 2);

                if (myElement == null)
                {
                    throw new Exception("Timeout finding element");
                }
                else
                {
                    p_webElement.TargetWebElement = myElement;
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        private static void PerformHighlight(IWebElement p_element, IWebDriver p_driver)
        {
            IJavaScriptExecutor js = ((IJavaScriptExecutor)p_driver);
            String oldStyle = p_element.GetCssValue("style");
            ChangeStyle("border: 1px solid red; background-color: coral", p_element, js);
            Thread.Sleep(3000);
            ChangeStyle(oldStyle, p_element, js);
        }

        private static void ChangeStyle(string p_style, IWebElement p_element, IJavaScriptExecutor p_js)
        {
            p_js.ExecuteScript(string.Format("arguments[0].setAttribute('style', '{0}')", p_style), p_element);

        }


        private bool PageIsLoaded()
        {
            return _SelDriver != null && !string.IsNullOrEmpty(_SelDriver.Url) && !(_SelDriver.Url == "data:,");
        }


        private void SendTextToWebElement(IWebElement p_webElement, string p_text, int p_timeout = 10)
        {
            //try
            //{
            if (p_webElement != null)
            {
                p_webElement.Clear();
                p_webElement.SendKeys(p_text);
            }
            //}
            //catch(Exception ex)
            //{
            //    if(ex is ElementNotInteractableException)
            //    {
            //        if (p_timeout > 0)
            //        {
            //            DateTime tryAgainTime = DateTime.Now.AddSeconds(1);
            //            while (DateTime.Now < tryAgainTime)
            //            {
            //                Thread.Sleep(1000);
            //            }
            //            SendTextToWebElement(p_webElement, p_text, --p_timeout);

            //        }
            //        else
            //        {
            //            throw ex;
            //        }
            //    }
            //    else
            //    {
            //        throw ex;
            //    }


            //}
        }

        private void SelectDropDownValue(IWebElement p_webElement, string p_text)
        {
            SelectElement objSelect = new SelectElement(p_webElement);
            objSelect.SelectByText(p_text);
        }


        private void SendSpecialKeyToPageElement(IWebElement p_webElement, SpecialKeysEnum p_specialKey)
        {
            if (p_webElement != null)
            {
                switch (p_specialKey)
                {
                    case SpecialKeysEnum.Enter:
                        p_webElement.SendKeys(Keys.Enter);
                        break;

                    case SpecialKeysEnum.Esc:
                        p_webElement.SendKeys(Keys.Escape);
                        break;
                }
            }
        }

        private string GetElementAttributeValue(IWebElement p_targetElement, ElementAttributeSpecification p_attributeRequested)
        {
            string r_attributeValue = null;
            if (p_targetElement != null && p_attributeRequested != null)
            {
                if (!string.IsNullOrEmpty(p_attributeRequested.AttributeName))
                {

                    if (p_attributeRequested.AttributeName == "text(*)")
                    {
                        r_attributeValue = p_targetElement.Text.Replace("\r", "").Replace("\n", " ").Trim().ToLower();
                    }
                    else if (p_attributeRequested.AttributeName == "text()")
                    {
                        r_attributeValue = p_targetElement.Text;
                        if (!string.IsNullOrEmpty(r_attributeValue))
                        {
                            var childElements = p_targetElement.FindElements(By.XPath(".//*"));
                            if (childElements?.Count > 0)
                            {
                                foreach (var childElement in childElements)
                                {
                                    if (string.IsNullOrEmpty(r_attributeValue))
                                    {
                                        break;
                                    }
                                    if (!string.IsNullOrEmpty(childElement.Text) && childElement.Text != r_attributeValue)
                                    {
                                        r_attributeValue = r_attributeValue.Replace(childElement.Text, "");
                                    }
                                }
                                if (!string.IsNullOrEmpty(r_attributeValue))
                                {
                                    r_attributeValue = r_attributeValue.Replace("\r", "").Replace("\n", "");
                                }
                            }

                        }
                        r_attributeValue = r_attributeValue.Trim().ToLower();
                    }
                    else
                    {
                        r_attributeValue = p_targetElement.GetAttribute(p_attributeRequested.AttributeName);
                    }
                }
            }
            return r_attributeValue;
        }

    }

}
