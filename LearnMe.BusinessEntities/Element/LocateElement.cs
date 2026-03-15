using System;
using System.Collections.Generic;
using System.Text;

namespace LearnMe.DefineMe
{
    public class LocateElement
    {
        public ElementBranch Locator { get; set; }

        public ElementAttributeSpecification TargetAttributeDetail
        {
            get
            {
                var myLocatorCopy = Locator;
                while (myLocatorCopy != null)
                {
                    if(myLocatorCopy.AttributeList?.Count > 0) 
                    {
                        foreach(var myAttribute in myLocatorCopy.AttributeList.Values) 
                        { 
                            if(myAttribute.IsTargetAttribute)
                            {
                                return new ElementAttributeSpecification { AttributeName = myAttribute.Name, AttributeValue = myAttribute.Value };
                            }
                        }
                    }
                    if (myLocatorCopy.ChildElementList?.Count > 0)
                    {
                        myLocatorCopy = myLocatorCopy.ChildElementList[1];
                    }
                    else
                    {
                        break;
                    }
                }
                return null;
            }
        }

        public ElementPathDirectionEnum? LocatorDirection { get; set; }

        public ActivityItem SelectionActivity { get; set; }
    }


    public class ElementAttributeSpecification
    {

        public string AttributeName { get; set; }

        public dynamic AttributeValue { get; set; } 
    }
}
