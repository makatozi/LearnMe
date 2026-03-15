using System;
using System.Collections.Generic;
using System.Text;

namespace LearnMe.DefineMe
{
    public class ElementAttribute
    {
        public string Name { get; set; }
        public string Value { get; set; }

        public bool IsTargetAttribute { get; set; }

        public List<string>  ValueList { get; set; }
    }
}
