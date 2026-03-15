using LearnMe.DefineMe;
using System;
using System.Collections.Generic;
using System.Text;

namespace LearnMe.DefineMe
{
    public class ElementBranch
    {
        public ElementTypeEnum ElementType { get; set; }

        public int BranchId { get; set;}

        public string ElementName { get; set; }

        public bool IsFocalElement { get; set; }
 
        public Dictionary<string, ElementAttribute> AttributeList { get; set; }

        public SortedDictionary<int, ElementBranch> ChildElementList { get; set; }

        public string InnerText { get; set; }

        public bool IsDisplayed { get; set; }

        public bool IsHighlighted { get; set; }

        public bool IsExpanded { get; set; }

        public string ExpansionMarkup { get; set; }

        public ElementBranch ParentElement { get; set; }


        public ElementBranch(int p_elementId = 0)
        {
            
            BranchId = p_elementId;
            ChildElementList = new SortedDictionary<int, ElementBranch>();
        }


    }

}
