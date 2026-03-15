using System;
using System.Collections.Generic;
using System.Text;

namespace LearnMe.DefineMe
{
    public class EnvironmentVariables
    {
        public static int? ProjectId
        {
            get
            {
                if (string.IsNullOrEmpty(System.Environment.GetEnvironmentVariable("ProjectId")))
                {
                    return null;
                }
                else
                {
                    return Convert.ToInt32(System.Environment.GetEnvironmentVariable("ProjectId"));
                }
                
            }
            set
            {
                System.Environment.SetEnvironmentVariable("ProjectId", value.Value.ToString());
            }
        }
    }
}
