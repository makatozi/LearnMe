using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using LearnMe.DefineMe;
using LearnMe.DefineMe.AlgorithmBuilder;
using LearnMe.HepMe;
using LearnMe.HepMe.Enumerations;

namespace LearnMe.PersistMe
{
    public class InbuiltFunctionPM
    {
        public InbuiltFunction GetFunction(int? p_functionId)
        {
            InbuiltFunction r_function = null;

            if (p_functionId.HasValue)
            {
                List<SqlParameter> myParameters = new List<SqlParameter>();

                myParameters.Add(new SqlParameter("FunctionId", p_functionId));

                var myResultTable = DatabaseHelper.PerformProcedureQuery("DE_Read_Function", myParameters, DataSourceEnum.LearnThis);

                if (myResultTable != null && myResultTable.Rows.Count > 0)
                {
                    r_function = new InbuiltFunction()
                    {
                        FunctionId = p_functionId,
                        FunctionName = ConversionHelper.ObjToString(myResultTable.Rows[0]["FunctionName"]),
                        ResultType = (FunctionResultTypeEnum)Enum.Parse(typeof(FunctionResultTypeEnum), ConversionHelper.ObjToString(myResultTable.Rows[0]["ResultTypeId"])),
                        MyAlgorithm = new AlgorithmPM().GetAlgorithm(ConversionHelper.ObjToIntegerNullable(myResultTable.Rows[0]["AlgorithmId"])),
                        ReturnValueReference = ConversionHelper.ObjToString(myResultTable.Rows[0]["ReturnValueReference"]),
                        ParameterList = GetFunctionParameterList(p_functionId)
                    };
                }
            }

            return r_function;
        }


        private List<string> GetFunctionParameterList(int? p_functionId)
        {
            List<string> r_paramterList = null;

            if (p_functionId.HasValue)
            {
                List<SqlParameter> myParameters = new List<SqlParameter>();

                myParameters.Add(new SqlParameter("FunctionId", p_functionId));

                var myResultTable = DatabaseHelper.PerformProcedureQuery("DE_Read_Function_ParameterList", myParameters, DataSourceEnum.LearnThis);

                if (myResultTable != null && myResultTable.Rows.Count > 0)
                {
                    r_paramterList = new List<string>();
                    foreach(DataRow paramRow in myResultTable.Rows)
                    {
                        r_paramterList.Add(ConversionHelper.ObjToString(paramRow["ParameterName"]));
                    }
                }
            }

            return r_paramterList;
        }


        public int? CreateFunction(InbuiltFunction p_function)
        {
            int? r_FunctionId = null;

            if (p_function != null)
            {
                List<SqlParameter> myParameters = new List<SqlParameter>();

                myParameters.Add(new SqlParameter("FunctionName", p_function.FunctionName));
                myParameters.Add(new SqlParameter("AlgorithmId", new AlgorithmPM().CreateAlgorithm(p_function.MyAlgorithm)));
                myParameters.Add(new SqlParameter("ResultTypeId", (short)p_function.ResultType));
                myParameters.Add(new SqlParameter("ReturnValueReference", p_function.ReturnValueReference));

                var identityResult = DatabaseHelper.PerformProcedureQuery("DE_Create_Function", myParameters, DataSourceEnum.LearnThis);
                if (identityResult.Rows.Count > 0 && !DBNull.Value.Equals(identityResult.Rows[0][0]))
                {
                    r_FunctionId = ConversionHelper.ObjToInteger(identityResult.Rows[0][0]);
                    p_function.FunctionId = r_FunctionId;
                    CreateFunctionParamterList(r_FunctionId.Value, p_function.ParameterList);
                }
            }
            return r_FunctionId;
        }


        private void CreateFunctionParamterList(int p_FunctionId, List<string> p_parameterList)
        {
            if (p_parameterList != null)
            {
                foreach (string param in p_parameterList)
                {
                    CreateFunctionParameter(p_FunctionId, param);
                }
            }
        }


        private void CreateFunctionParameter(int p_FunctionId, string p_paramName)
        {
            if (!string.IsNullOrEmpty(p_paramName))
            {
                List<SqlParameter> myParameters = new List<SqlParameter>();

                myParameters.Add(new SqlParameter("FunctionId", p_FunctionId));
                myParameters.Add(new SqlParameter("ParameterName", p_paramName));

                DatabaseHelper.PerformProcedureCommand("DE_Create_FunctionParameter", myParameters, DataSourceEnum.LearnThis);
            }
        }


        public void UpdateFunction(InbuiltFunction p_function)
        {
            ClearFunctionForeignData(p_function);
            if (p_function != null)
            {
                List<SqlParameter> myParameters = new List<SqlParameter>();

                myParameters.Add(new SqlParameter("FunctionId", p_function.FunctionId));
                myParameters.Add(new SqlParameter("FunctionName", p_function.FunctionName));
                myParameters.Add(new SqlParameter("AlgorithmId", new AlgorithmPM().CreateAlgorithm(p_function.MyAlgorithm)));
                myParameters.Add(new SqlParameter("ResultTypeId", (short)p_function.ResultType));
                myParameters.Add(new SqlParameter("ReturnValueReference", p_function.ReturnValueReference));

                DatabaseHelper.PerformProcedureCommand("DE_Update_Function", myParameters, DataSourceEnum.LearnThis);

                CreateFunctionParamterList(p_function.FunctionId.Value, p_function.ParameterList);

            }
        }


        private void ClearFunctionForeignData(InbuiltFunction p_function)
        {
            if (p_function != null)
            {
                List<SqlParameter> myParameters = new List<SqlParameter>();

                myParameters.Add(new SqlParameter("FunctionId", p_function.FunctionId));

                DatabaseHelper.PerformProcedureCommand("DE_Delete_Function_ForeignData", myParameters, DataSourceEnum.LearnThis);
            }
        }



        public List<InbuiltFunction> GetFunctionList()
        {
            List<InbuiltFunction> r_functionList = null;
            List<SqlParameter> myParameters = new List<SqlParameter>();

            var myTableResult = DatabaseHelper.PerformProcedureQuery("DE_Read_Function_List", myParameters, DataSourceEnum.LearnThis);

            if (myTableResult != null && myTableResult.Rows.Count > 0)
            {
                r_functionList = new List<InbuiltFunction>();
                foreach (DataRow myRow in myTableResult.Rows)
                {
                    var myFunction = new InbuiltFunction()
                    {
                        FunctionId = ConversionHelper.ObjToIntegerNullable(myRow["FunctionId"]),
                        FunctionName = ConversionHelper.ObjToString(myRow["FunctionName"])
                    };
                    r_functionList.Add(myFunction);
                }
            }
            return r_functionList;
        }

    }
}
