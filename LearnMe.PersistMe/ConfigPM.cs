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
    public class ConfigPM
    {
        public List<VerificationType> GetVerificationTypeList()
        {
            List<VerificationType> r_verificationTypeList = null;
            var myTableResult = DatabaseHelper.PerformProcedureQuery("Config_Read_VerificationType_List", null, DataSourceEnum.LearnThis);

            if (myTableResult != null && myTableResult.Rows.Count > 0)
            {
                r_verificationTypeList = new List<VerificationType>();
                foreach (DataRow myDataRow in myTableResult.Rows)
                {
                    var myVerification = new VerificationType()
                    {
                        VerificationTypeId = ConversionHelper.ObjToInteger(myDataRow["VerificationTypeId"]),
                        Title = ConversionHelper.ObjToString(myDataRow["Title"]),
                        EffectiveFunction = new InbuiltFunctionPM().GetFunction(ConversionHelper.ObjToInteger(myDataRow["FunctionId"]))
                    };
                    r_verificationTypeList.Add(myVerification);
                }
            }
            return r_verificationTypeList;
        }

        public VerificationType GetVerificationType(int? p_verificationTypeId)
        {
            VerificationType r_verificationType = null;

            List<SqlParameter> myParameters = new List<SqlParameter>();

            myParameters.Add(new SqlParameter("VerificationTypeId", p_verificationTypeId));

            var myTableResult = DatabaseHelper.PerformProcedureQuery("Config_Read_Verification", myParameters, DataSourceEnum.LearnThis);

            if (myTableResult != null && myTableResult.Rows.Count > 0)
            {
                r_verificationType = new VerificationType()
                {
                    VerificationTypeId = ConversionHelper.ObjToInteger(myTableResult.Rows[0]["VerificationTypeId"]),
                    Title = ConversionHelper.ObjToString(myTableResult.Rows[0]["Title"]),
                    EffectiveFunction = new InbuiltFunctionPM().GetFunction(ConversionHelper.ObjToInteger(myTableResult.Rows[0]["FunctionId"]))
                };
            }
            return r_verificationType;
        }
    }
}
