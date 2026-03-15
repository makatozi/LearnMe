using System;
using System.Collections.Generic;
using System.Text;
using LearnMe.PersistMe;

namespace LearnMe.InformMe
{
    public class VersionIM
    {
        public static List<DefineMe.Version> GetVersions()
        {
            List<DefineMe.Version> r_versionList = new VersionPM().GetVersions();

            return r_versionList;

        }
    }
}
