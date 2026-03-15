using System;
using System.Collections.Generic;
using System.Text;

namespace LearnMe.DefineMe
{
    public class Verification
    {
        public VerificationType VerificationTypeDetail { get; set; }

        public string Title { get; set; }

        public ScalarData ValueAgainst { get; set; }

        public ScalarData VerificationResult { get; set; }
    }


    public class VerificationType
    {
        public int? VerificationTypeId { get; set; }

        public string Title { get; set; }
        public InbuiltFunction EffectiveFunction { get; set; }


    }

}
