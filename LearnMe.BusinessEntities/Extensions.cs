using System;
using System.Collections.Generic;
using System.Text;

namespace LearnMe.DefineMe
{
    public static class Extensions
    {
        public static string FormatDateTime(this DateTime dt)
        {            
            return dt.ToString("dd/MMM/yyyy HH:mm");
        }
    }
}
