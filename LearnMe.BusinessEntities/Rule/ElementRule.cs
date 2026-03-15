using System;
using System.Collections.Generic;
using System.Text;

namespace LearnMe.DefineMe
{
    public class ElementRule
    {
        public int? RuleId { get; set; }

        public string RuleName { get; set; }
        public FindElementRule HowToFindElement { get; set; }
        public List<IdentifyElementDetail> HowToIdentifyElementList { get; set; }

        public List<ElementUsageDetail> HowToUseElementList { get; set; }
        public Version EffectiveVersion { get; set; }

        public bool IsExclusion { get; set; }
    }

    public class ElementUsageDetail
    {
        public int? ElementUsageRuleId { get; set; }
        public string Alias { get; set; }
        public UseElementRule HowToUseElement { get; set; }

        public int SequenceNumber { get; set; }

    }

    public class IdentifyElementDetail
    {
        public string Alias { get; set; }
        public IdentifyElementRule HowToIdentifyElement { get; set; }

    }
}
