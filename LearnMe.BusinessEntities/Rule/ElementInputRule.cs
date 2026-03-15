using System;
using System.Collections.Generic;
using System.Text;

namespace LearnMe.DefineMe
{
    public class ElementInputRule
    {
        public InputGroupTypeEnum ElementGroupType { get; set; }

        public StandardInputValueFindAndSetRule StandardValueFindAndSetRule {get;set;}

        public CustomInputValueFindAndSetRule CustomValueFindAndSetRule { get; set; }

    }
}
