using System;
using System.Collections.Generic;
using System.Text;

namespace LearnMe.DefineMe
{
    
        //devidends inclusive of stake. So money back = 1.0, even money = 2.0, etc

    public class DividendStake
    {
        public int DividendID { get; set; } 
        public string DividendName { get; set; }

        public double DividendAmount { get; set; }

        public double? SuggestedStake { get; set; }


    }

    public class DivendStakeSetup
    {
        public List<DividendStake> DividendStakeList { get; set; }

        public ProfitabilityTypeEnum ProfitabilityType {  get; set; }   
    }


    public enum ProfitabilityTypeEnum
    {
        None = 0,
        Partial,
        Full
    }
}
