using System;
using System.Collections.Generic;
using System.Text;

namespace LearnMe.DefineMe.Data
{
    public class ValueSource
    {
        public ScalarData ScalarDataItem { get; set; }
        public TabularData TabularDataItem { get; set; }

        public ElementValue ElementSource { get; set; }

    }

    public class ElementValue
    {
        public ElementRule ReferencedElementRule { get; set; }

        public string ElementIdentifier { get; set; }

    }

}
