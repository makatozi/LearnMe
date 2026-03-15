using LearnMe.DefineMe;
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
    public class EnvironmentPM
    {
        public List<DefineMe.Environment> GetEnvironmentList()
        {
            List<DefineMe.Environment> r_environmentList = null;
            var myTableResult = DatabaseHelper.PerformProcedureQuery("Config_Read_Environment_List", null, DataSourceEnum.LearnThis);

            if (myTableResult != null && myTableResult.Rows.Count > 0)
            {
                r_environmentList = new List<DefineMe.Environment>();
                foreach (DataRow myDataRow in myTableResult.Rows)
                {
                    var myEnvironment = new DefineMe.Environment()
                    {
                        EnvironmentId = ConversionHelper.ObjToInteger(myDataRow["EnvironmentId"]),
                        Title = ConversionHelper.ObjToString(myDataRow["Title"]),
                        Url = ConversionHelper.ObjToString(myDataRow["URL"]),
                    };
                    r_environmentList.Add(myEnvironment);
                }
            }
            return r_environmentList;
        }

        public void UpdateEnvironment(DefineMe.Environment p_environment)
        {
            if (p_environment != null)
            {
                List<SqlParameter> myParameters = new List<SqlParameter>();

                myParameters.Add(new SqlParameter("EnvironmentId", p_environment.EnvironmentId));
                myParameters.Add(new SqlParameter("Title", p_environment.Title));
                myParameters.Add(new SqlParameter("Url", p_environment.Url));

                DatabaseHelper.PerformProcedureCommand("Config_Update_Environment", myParameters, DataSourceEnum.LearnThis);
            }
        }

        public void CreateEnvironment(DefineMe.Environment p_environment)
        {
            if (p_environment != null)
            {
                List<SqlParameter> myParameters = new List<SqlParameter>();

                myParameters.Add(new SqlParameter("Title", p_environment.Title));
                myParameters.Add(new SqlParameter("Url", p_environment.Url));

                DatabaseHelper.PerformProcedureCommand("Config_Create_Environment", myParameters, DataSourceEnum.LearnThis);
            }
        }

        public DefineMe.Environment GetEnvironment(int? p_environmentId)
        {
            DefineMe.Environment r_environment = null;

            if (p_environmentId.HasValue)
            {
                List<SqlParameter> myParameters = new List<SqlParameter>();

                myParameters.Add(new SqlParameter("EnvironmentId", p_environmentId));

                var myTableResult = DatabaseHelper.PerformProcedureQuery("Config_Read_Environment", myParameters, DataSourceEnum.LearnThis);

                if (myTableResult != null && myTableResult.Rows.Count > 0)
                {
                    r_environment = new DefineMe.Environment()
                    {
                        Title = ConversionHelper.ObjToString(myTableResult.Rows[0]["Title"]),
                        Url = ConversionHelper.ObjToString(myTableResult.Rows[0]["URL"])
                    };
                }
            }
            return r_environment;
        }

    }
}
