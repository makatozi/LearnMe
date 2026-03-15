using LearnMe.DefineMe.AlgorithmBuilder;
using LearnMe.PersistMe;
using System;
using System.Collections.Generic;
using System.Text;

namespace LearnMe.InformMe
{
    public class AlgorithmIM
    {
        public static Algorithm GetAlgorithm(int? p_activityId)
        {
            return new AlgorithmPM().GetAlgorithm(p_activityId);
        }


        public static int? CreateAlgorithm(Algorithm p_algorithm)
        {
            return new AlgorithmPM().CreateAlgorithm(p_algorithm);
        }
    }

}

