using LearnMe.DefineMe;
using LearnMe.DefineMe.Capture;
using LearnMe.HepMe;
using LearnMe.PersistMe;
using Microsoft.IdentityModel.Tokens;
using System;
using System.Collections.Generic;
using System.Reflection;
using System.Text;
using System.Xml.Linq;

namespace LearnMe.InformMe
{
    public class CaptureIM
    {
        public static void CreateMaster(CaptureMaster p_captureMaster)
        {
            new CapturePM().CreateMaster(p_captureMaster);
        }


        public static void RecordEvent(CaptureDetail p_captureDetail)
        {

            new CapturePM().RecordEvent(p_captureDetail);

        }

        public static List<CaptureMaster> GetCaptureMasterList(string p_searchText)
        {
            return new CapturePM().GetCaptureMasterList(p_searchText);
        }

        public static List<CaptureDetail> GetCaptureDetail(string p_captureId)
        {
            return new CapturePM().GetCaptureDetail(p_captureId);
        }

        public static dynamic GetCaptureTargetList(string p_captureContext, string p_projectId)
        {
            return new CapturePM().GetCaptureTargetList(ConversionHelper.ObjToInteger(p_projectId), p_captureContext);
        }

        public static dynamic GetCaptureProjectList()
        {
            return new CapturePM().GetCaptureProjectList();
        }

        public static dynamic GetElementRuleList(string p_projectId)
        {
            return new CapturePM().GetElementRuleList(ConversionHelper.ObjToInteger(p_projectId));
        }

        public static dynamic GetElementUsageRuleList(string p_projectId)
        {
            return new CapturePM().GetElementUsageRuleList(ConversionHelper.ObjToInteger(p_projectId));
        }


        public static dynamic GetActivityRuleList(string p_projectId)
        {
            return new CapturePM().GetActivityRuleList(ConversionHelper.ObjToInteger(p_projectId));
        }




        public static dynamic CreateActivityRule(string projectId, string activityRuleTitle)
        {
            return new CapturePM().CreateActivityRule(projectId, activityRuleTitle);
        }

        public static dynamic CreateElementRuleIdentification(string projectId, string elementRuleId, string elementIdentificationTitle)
        {
            return new CapturePM().CreateElementRuleIdentification(projectId, elementRuleId, elementIdentificationTitle);
        }

        public static dynamic CreateElementUsageRule(string projectId, string elementRuleId, string elementUsageRuleTitle, string sequenceNumber)
        {
            return new CapturePM().CreateElementUsageRule(projectId, elementRuleId, elementUsageRuleTitle, ConversionHelper.ObjToInteger(sequenceNumber));
        }


        public static dynamic UpdateElementRuleLocator(string elementRuleId, string elementRuleLocatorTitle)
        {
            return new CapturePM().UpdateElementRuleLocator(elementRuleId, elementRuleLocatorTitle);
        }


        public static dynamic GetElementIdentificationRuleList(string p_projectId)
        {
            return new CapturePM().GetElementIdentificationRuleList(ConversionHelper.ObjToInteger(p_projectId));
        }


        public static dynamic GetElementRuleLocator(string p_projectId, string p_elementRuleId)
        {
            return new CapturePM().GetElementRuleLocator(ConversionHelper.ObjToInteger(p_projectId), ConversionHelper.ObjToInteger(p_elementRuleId));
        }



        public static InteractWithElement GetInteractionDefinition(CaptureMaster p_testParameters)
        {
            InteractWithElement r_interactionDetail = null;
            ElementRule elementRule = null;
            if (!string.IsNullOrEmpty(p_testParameters.captureCommonData.captureId))
            {
                r_interactionDetail = GetCaptureInteractionData(p_testParameters);
            }
            else
            {
                if (p_testParameters.captureCommonData.targetItem == "ElementRuleLocator")
                {
                    elementRule = ElementRuleIM.ReadRule(ConversionHelper.ObjToIntegerNullable(p_testParameters.captureCommonData.elementRuleId));
                    r_interactionDetail = elementRule?.HowToFindElement?.FindingProcedure;
                }

                else if (p_testParameters.captureCommonData.targetItem == "ElementRuleIdentification" && !p_testParameters.captureCommonData.useElementLocatorRule)
                {
                    elementRule = ElementRuleIM.ReadRule(ConversionHelper.ObjToIntegerNullable(p_testParameters.captureCommonData.elementRuleId));
                    r_interactionDetail = elementRule?.HowToIdentifyElementList[0].HowToIdentifyElement.IdentifyingProcedure;

                }
                else if (p_testParameters.captureCommonData.targetItem == "ElementRuleUsage")
                {
                    elementRule = ElementRuleIM.ReadRule(ConversionHelper.ObjToIntegerNullable(p_testParameters.captureCommonData.elementRuleId));
                    var howToUseList = elementRule.HowToUseElementList;
                    if (howToUseList != null)
                    {
                        int count = 1;
                        foreach (var usageRule in howToUseList)
                        {
                            if (count++ == 1)
                            {
                                r_interactionDetail = usageRule?.HowToUseElement?.InputRule?.StandardValueFindAndSetRule?.SetRule?.HowToSetValue;
                            }
                            else
                            {
                                r_interactionDetail.NextStep = usageRule?.HowToUseElement?.InputRule?.StandardValueFindAndSetRule?.SetRule?.HowToSetValue;
                            }
                        }
                    }

                }
                else if (p_testParameters.captureCommonData.targetItem == "TabularUsageRule_RowHeaderDefinition")
                {
                }
                else if (p_testParameters.captureCommonData.targetItem == "TabularUsageRule_DataRowDefinition")
                {
                }
                else if (p_testParameters.captureCommonData.targetItem == "TabularCellRule_FindElementDefinition")
                {
                }
            }
            return r_interactionDetail;
        }


        public static InteractWithElement GetInteractionDefinition(List<string> captureEventDetailList)
        {
            InteractWithElement r_elementIntteraction = null;

            if (captureEventDetailList?.Count > 0)
            {
                List<CaptureDetail> testEventList = new List<CaptureDetail>();
                foreach (var eventDetail in captureEventDetailList)
                {
                    testEventList.Add(new CaptureDetail()
                    {
                        EventType = CaptureEventTypeEnum.MouseClick,
                        Detail = eventDetail
                    });
                }
                r_elementIntteraction = GetEventInteractionData(testEventList);
            }
            return r_elementIntteraction;
        }


        private static InteractWithElement GetCaptureInteractionData(CaptureMaster p_testParameters)
        {
            InteractWithElement r_elementInteraction = null;

            List<CaptureDetail> testEventList = new CapturePM().GetEventList(p_testParameters);

            InteractWithElement effectiveInteraction = null;
            while (testEventList?.Count > 0)
            {
                if (effectiveInteraction == null)
                {
                    r_elementInteraction = GetEventInteractionData(testEventList, p_testParameters);
                    effectiveInteraction = r_elementInteraction;
                }
                else
                {
                    effectiveInteraction.NextStep = GetEventInteractionData(testEventList, p_testParameters);
                    effectiveInteraction = effectiveInteraction.NextStep;

                }

            }

            return r_elementInteraction;

        }

        private static InteractWithElement GetEventInteractionData(List<CaptureDetail> testEventList, CaptureMaster p_testParameters = null)
        {
            InteractWithElement r_elementIntteraction = null;

            if (testEventList?.Count > 0)
            {
                r_elementIntteraction = new InteractWithElement();

                if (testEventList[0].EventType == CaptureEventTypeEnum.Keypress)
                {
                    string keyedValue = string.Empty;
                    int index = 0;
                    while (index < testEventList.Count && testEventList[index].EventType == CaptureEventTypeEnum.Keypress)
                    {
                        keyedValue += testEventList[index].Detail;
                        testEventList.RemoveAt(index);
                    }
                    bool isLastEvent = index == testEventList.Count - 1;
                    if (isLastEvent)
                    {
                        r_elementIntteraction.InputDetail = new InputSpecification()
                        {
                            InputType = InputTypeEnum.Keyboard,
                            IsUseDataValue = true,

                        };
                    }
                    else
                    {
                        r_elementIntteraction.InputDetail = new InputSpecification()
                        {
                            InputType = InputTypeEnum.Keyboard,
                            IsUseDataValue = false,
                            InputText = keyedValue

                        };
                    }
                }
                else
                {

                    r_elementIntteraction.LocateElementDetail = new LocateElement();
                    r_elementIntteraction.LocateElementDetail.Locator = BuildElementBranchFromEventDetail(testEventList[0].Detail);
                    testEventList.RemoveAt(0);
                }

            }

            return r_elementIntteraction;
        }


        private static ElementBranch BuildElementBranchFromEventDetail(string p_eventDetail)
        {
            ElementBranch r_element = null;

            if (!string.IsNullOrEmpty(p_eventDetail))
            {
                p_eventDetail = p_eventDetail.Trim().ToLower();

                var elementArr = p_eventDetail.Split(new[] { "//" }, StringSplitOptions.None);
                ElementBranch prevElement = null;
                ElementBranch thisElementNode = null;
                bool hasFocalElement = false;
                foreach (var thisElementText in elementArr)
                {
                    if (thisElementText.Trim().Length > 0)
                    {
                        var elementTagArr = thisElementText.Split(new[] { "[" }, StringSplitOptions.None);
                        string elementTagName = elementTagArr[0];
                        thisElementNode = new ElementBranch()

                        {
                            ElementName = elementTagName,
                            ElementType = ElementTypeEnum.Unknown
                        };
                        if (prevElement == null)
                        {
                            r_element = thisElementNode;
                        }
                        else
                        {
                            prevElement.ChildElementList.Add(prevElement.ChildElementList.Keys.Count + 1, thisElementNode);
                        }
                        if (elementTagArr.Length > 1)
                        {
                            thisElementNode.AttributeList = new Dictionary<string, ElementAttribute>();

                            var attributeGroupText = elementTagArr[1].Replace("]", "").Trim().ToLower();
                            var attributeGroupArr = attributeGroupText.Split(new[] { " and " }, StringSplitOptions.None);
                            ElementAttribute thisElementAtttribute = null;
                            foreach (var thisAttribute in attributeGroupArr)
                            {
                                var attributeArr = thisAttribute.Split(new[] { "=" }, StringSplitOptions.None);
                                if (attributeArr.Length == 2)
                                {
                                    var isTrargetAttribute = false;

                                    var attributeName = attributeArr[0].Replace("@", string.Empty).Trim();
                                    if (attributeName.StartsWith("*"))
                                    {
                                        isTrargetAttribute = true;
                                        attributeName = attributeName.Substring(1);
                                    }
                                    if (attributeName == "focalelement")
                                    {
                                        thisElementNode.IsFocalElement = true;
                                        hasFocalElement = true;
                                    }
                                    else if (attributeName == "highlightelement")
                                    {
                                        thisElementNode.IsHighlighted = true;
                                    }
                                    else if (attributeName == "expandelement")
                                    {
                                        thisElementNode.IsExpanded = true;
                                    }
                                    else
                                    {
                                        const string _AttributeValueSeperator = " ";
                                        thisElementAtttribute = new ElementAttribute();
                                        thisElementAtttribute.Name = attributeName;
                                        thisElementAtttribute.IsTargetAttribute = isTrargetAttribute;
                                        var attributeValue = attributeArr[1].Replace("'", string.Empty).Trim();
                                        if (attributeName.StartsWith("class") && attributeValue.Contains(_AttributeValueSeperator))
                                        {
                                            thisElementAtttribute.ValueList = new List<string>();
                                            var attributeValueArr = attributeValue.Split(new[] { _AttributeValueSeperator }, StringSplitOptions.None);
                                            foreach (var attributeArrVal in attributeValueArr)
                                            {
                                                thisElementAtttribute.ValueList.Add(attributeArrVal.Trim());
                                            }
                                        }
                                        else
                                        {
                                            thisElementAtttribute.Value = attributeValue;
                                        }
                                        thisElementNode.AttributeList.Add(thisElementAtttribute.Name, thisElementAtttribute);
                                    }
                                }
                            }
                        }
                        prevElement = thisElementNode;
                    }
                }
                if (thisElementNode != null && !hasFocalElement)
                {
                    thisElementNode.IsFocalElement = true;
                }
            }

            return r_element;
        }

        private static void TransformIdentifierForLocator(InteractWithElement identificationEventData, InteractWithElement locatorEventData)
        {
            // transform identifier relative to locator
        }


    }
}
