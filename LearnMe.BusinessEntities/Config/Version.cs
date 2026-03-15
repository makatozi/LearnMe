using System;
using System.Collections.Generic;
using System.Text;

namespace LearnMe.DefineMe
{
    public class Version
    {
        public int? VersionId { get; set; }
        public string VersionTitle { get; set; }
        public int VersionNumberPart1 { get; set; }
        public int VersionNumberPart2 { get; set; }
        public string VersionNumber
        {
            get
            {
                return string.Format("{0}.{1}", VersionNumberPart1, VersionNumberPart2);
            }
        }

    }
}
