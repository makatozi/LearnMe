using LearnMe.PersistMe;
using System;
using System.Collections.Generic;
using System.Text;

namespace LearnMe.InformMe
{
    public class EnvironmentIM
    {
        public static List<DefineMe.Environment> GetEnvironmentList()
        {
            List<DefineMe.Environment> r_environmentList = new EnvironmentPM().GetEnvironmentList();

            return r_environmentList;

        }

        public static DefineMe.Environment GetEnvironment(int? p_environmentId)
        {
            return new EnvironmentPM().GetEnvironment(p_environmentId);
        }

        public static void SaveEnvironment(DefineMe.Environment p_environment)
        {
            if(p_environment != null)
            {
                if(p_environment.EnvironmentId.HasValue)
                {
                    new EnvironmentPM().UpdateEnvironment(p_environment);
                }
                else
                {
                    new EnvironmentPM().CreateEnvironment(p_environment);
                }
            }
        }
    }
}
