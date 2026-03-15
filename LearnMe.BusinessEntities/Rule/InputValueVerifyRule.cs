using System;
using System.Collections.Generic;
using System.Text;

namespace LearnMe.DefineMe
{
    public class InputValueVerifyRule
    {
        public ElementBranch VerifyValueLocator { get; set; }

        public ElementAttributeSpecification TargetProperty
        {
            get
            {

                while (VerifyValueLocator != null)
                {
                    if (VerifyValueLocator.AttributeList?.Count > 0)
                    {
                        foreach (var myAttribute in VerifyValueLocator.AttributeList.Values)
                        {
                            if (myAttribute.IsTargetAttribute)
                            {
                                return new ElementAttributeSpecification { AttributeName = myAttribute.Name };
                            }
                        }
                    }
                    if (VerifyValueLocator.ChildElementList?.Count > 0)
                    {
                        VerifyValueLocator = VerifyValueLocator.ChildElementList[1];
                    }
                    else
                    {
                        break;
                    }
                }
                return null;
            }
        }


        public ElementPathDirectionEnum LocatorDirection { get; set; }

    }
}
