using LearnMe.HepMe;
using LearnMe.HepMe.Enumerations;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LearnMe.PersistMe
{
    public class VersionPM
    {
        public List<DefineMe.Version> GetVersions()
        {
            List<DefineMe.Version> r_versionList = null;

            var myTableResult = DatabaseHelper.PerformProcedureQuery("DE_Read_Version_List",null, DataSourceEnum.LearnThis);

            if (myTableResult != null && myTableResult.Rows.Count > 0)
            {
                r_versionList = new List<DefineMe.Version>();
                foreach(DataRow myDataRow in myTableResult.Rows)
                {
                    var myVersion = new DefineMe.Version
                    {
                        VersionId = ConversionHelper.ObjToInteger(myDataRow["VersionId"]),
                        VersionNumberPart1 = ConversionHelper.ObjToInteger(myDataRow["VersionNumber1"]),
                        VersionNumberPart2 = ConversionHelper.ObjToInteger(myDataRow["VersionNumber2"])
                    };
                    r_versionList.Add(myVersion);
                };
            }

            return r_versionList;

        }
    }
}
