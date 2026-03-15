using System;
using System.Collections.Generic;
using System.Text;

namespace LearnMe.DefineMe
{
    public class Navigation
    {
        public event IsUpdatedHandler IAmUpdated;
        public string Title { get; set; }
        public string Path { get; set; }

        public NavigationTypeEnum NavigationType { get; set; }
    }
}
