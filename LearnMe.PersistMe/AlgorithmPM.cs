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
    public class AlgorithmPM
    {
        public Algorithm GetAlgorithm(int? p_algorithmId)
        {
            Algorithm r_algorithm = null;

            if (p_algorithmId.HasValue)
            {
                List<SqlParameter> myParameters = new List<SqlParameter>();

                myParameters.Add(new SqlParameter("AlgorithmId", p_algorithmId));

                var myTableResult = DatabaseHelper.PerformProcedureQuery("DE_Read_Algorithm", myParameters, DataSourceEnum.LearnThis);

                if (myTableResult != null && myTableResult.Rows.Count > 0)
                {
                    r_algorithm = new Algorithm()
                    {
                        Description = ConversionHelper.ObjToString(myTableResult.Rows[0]["Description"]),
                        MyCondition = GetCondition(ConversionHelper.ObjToIntegerNullable(myTableResult.Rows[0]["ConditionId"])),
                        MyReturnValue = GetOperand(ConversionHelper.ObjToIntegerNullable(myTableResult.Rows[0]["ReturnValueOperandId"])),
                        OperationList_FalsePath = GetAlgorithmConditionalOperationList(p_algorithmId, false),
                        OperationList_TruePath = GetAlgorithmConditionalOperationList(p_algorithmId, true),
                        OperationList_UnconditionalPath = GetAlgorithmConditionalOperationList(p_algorithmId, null),
                    };
                };
            }

            return r_algorithm;
        }

        public int? CreateAlgorithm(Algorithm p_algorithm)
        {
            int? r_AlgroithmId = null;

            if (p_algorithm != null)
            {
                List<SqlParameter> myParameters = new List<SqlParameter>();

                myParameters.Add(new SqlParameter("Description", p_algorithm.Description));
                myParameters.Add(new SqlParameter("ConditionId", CreateCondition(p_algorithm.MyCondition)));

                var identityResult = DatabaseHelper.PerformProcedureQuery("DE_Create_Algorithm", myParameters, DataSourceEnum.LearnThis);
                if (identityResult.Rows.Count > 0 && !DBNull.Value.Equals(identityResult.Rows[0][0]))
                {
                    r_AlgroithmId = ConversionHelper.ObjToInteger(identityResult.Rows[0][0]);

                    if (p_algorithm.MyCondition != null)
                    {
                        CreateAlgorithmOperationList(r_AlgroithmId, p_algorithm.OperationList_TruePath, true);
                        CreateAlgorithmOperationList(r_AlgroithmId, p_algorithm.OperationList_FalsePath, false);
                    }
                    CreateAlgorithmOperationList(r_AlgroithmId, p_algorithm.OperationList_UnconditionalPath, null);

                }
            }
            return r_AlgroithmId;
        }


        private int? CreateCondition(Condition p_Condition)
        {
            int? r_ConditionId = null;

            if (p_Condition != null)
            {
                List<SqlParameter> myParameters = new List<SqlParameter>();

                myParameters.Add(new SqlParameter("Description", p_Condition.Description));
                myParameters.Add(new SqlParameter("LeftOperandId", CreateOperand(p_Condition.LeftOperand)));
                myParameters.Add(new SqlParameter("LogicalOperatorId", (short)p_Condition.Operator));
                myParameters.Add(new SqlParameter("RightOperandId", CreateOperand(p_Condition.RightOperand)));

                var identityResult = DatabaseHelper.PerformProcedureQuery("DE_Create_Condition", myParameters, DataSourceEnum.LearnThis);
                if (identityResult.Rows.Count > 0 && !DBNull.Value.Equals(identityResult.Rows[0][0]))
                {
                    r_ConditionId = ConversionHelper.ObjToInteger(identityResult.Rows[0][0]);
                }
            }
            return r_ConditionId;
        }


        private int? CreateOperand(Operand p_operand)
        {
            int? r_OperandId = null;

            if (p_operand != null)
            {
                int? functionId = p_operand.MyFunctionUsage?.MyFunction.FunctionId;

                List<SqlParameter> myParameters = new List<SqlParameter>();

                myParameters.Add(new SqlParameter("Description", p_operand.Description));
                myParameters.Add(new SqlParameter("DataTag", p_operand.MyDataTag?.TagName));
                myParameters.Add(new SqlParameter("ScalarDataId", new ActivityPM().CreateScalarValue(p_operand.MyDataTag?.MyDataItem?.ScalarValue)));
                myParameters.Add(new SqlParameter("OperationId", CreateOperation(p_operand.MyOperation)));
                myParameters.Add(new SqlParameter("ConditionId", CreateCondition(p_operand.MyCondition)));
                myParameters.Add(new SqlParameter("InbuiltFunctionId", functionId));

                var identityResult = DatabaseHelper.PerformProcedureQuery("DE_Create_Operand", myParameters, DataSourceEnum.LearnThis);
                if (identityResult.Rows.Count > 0 && !DBNull.Value.Equals(identityResult.Rows[0][0]))
                {
                    r_OperandId = ConversionHelper.ObjToInteger(identityResult.Rows[0][0]);

                    if (functionId.HasValue)
                    {
                        CreateOperandFunctionParameterUsageList(functionId.Value, r_OperandId.Value, p_operand.MyFunctionUsage?.ParameterMapping);
                    }
                }
            }
            return r_OperandId;
        }


        private void CreateOperandFunctionParameterUsageList(int p_FunctionId, int p_OperandId, Dictionary<string, string> p_paramterMapping)
        {
            if (p_paramterMapping != null)
            {
                foreach (var param in p_paramterMapping)
                {
                    CreateOperandFunctionParameterUsage(p_FunctionId, p_OperandId, param.Key, param.Value);
                }
            }
        }


        private void CreateOperandFunctionParameterUsage(int p_FunctionId, int p_OperandId, string p_paramName, string p_paramValue)
        {
            if (!string.IsNullOrEmpty(p_paramName))
            {
                List<SqlParameter> myParameters = new List<SqlParameter>();

                myParameters.Add(new SqlParameter("FunctionId", p_FunctionId));
                myParameters.Add(new SqlParameter("OperandId", p_OperandId));
                myParameters.Add(new SqlParameter("ParameterName", p_paramName));
                myParameters.Add(new SqlParameter("MappedValue", p_paramValue));

                DatabaseHelper.PerformProcedureCommand("DE_Create_FunctionParameter_Usage", myParameters, DataSourceEnum.LearnThis);
            }
        }


        private int? CreateOperation(Operation p_operation)
        {
            int? r_operationId = null;

            if (p_operation != null)
            {
                List<SqlParameter> myParameters = new List<SqlParameter>();

                myParameters.Add(new SqlParameter("Description", p_operation.Description));
                myParameters.Add(new SqlParameter("LeftOperandId", CreateOperand(p_operation.LeftOperand)));
                myParameters.Add(new SqlParameter("OperationOperatorId", (short)p_operation.Operator));
                myParameters.Add(new SqlParameter("RightOperandId", CreateOperand(p_operation.RightOperand)));
                myParameters.Add(new SqlParameter("AlgorithmId", CreateAlgorithm(p_operation.MyAlgorithm)));

                var identityResult = DatabaseHelper.PerformProcedureQuery("DE_Create_Operation", myParameters, DataSourceEnum.LearnThis);
                if (identityResult.Rows.Count > 0 && !DBNull.Value.Equals(identityResult.Rows[0][0]))
                {
                    r_operationId = ConversionHelper.ObjToInteger(identityResult.Rows[0][0]);
                }
            }
            return r_operationId;
        }


        private void CreateAlgorithmOperationList(int? p_AlgroithmId, Dictionary<long, Operation> p_operationList, bool? p_conditional)
        {
            if (p_AlgroithmId.HasValue && p_operationList != null && p_operationList.Count > 0)
            {
                foreach (var item in p_operationList)
                {
                    CreateAlgorithmOperation(p_AlgroithmId.Value, item.Value, item.Key, p_conditional);
                }
            }
        }

        private void CreateAlgorithmOperation(int p_algorithmId, Operation p_Operation, long p_sequeneNumber, bool? p_conditional)
        {

            if (p_Operation != null)
            {
                List<SqlParameter> myParameters = new List<SqlParameter>();

                myParameters.Add(new SqlParameter("AlgorithmId", p_algorithmId));
                myParameters.Add(new SqlParameter("ConditionalPath", p_conditional));
                myParameters.Add(new SqlParameter("SequenceNumber", p_sequeneNumber));
                myParameters.Add(new SqlParameter("OperationId", CreateOperation(p_Operation)));

                DatabaseHelper.PerformProcedureCommand("DE_Create_AlgorithmOperation", myParameters, DataSourceEnum.LearnThis);
            }
        }


        private Dictionary<long, Operation> GetAlgorithmConditionalOperationList(int? p_algorithmId, bool? p_effectCondition)
        {
            Dictionary<long, Operation> r_operationList = null;

            if (p_algorithmId.HasValue)
            {
                List<SqlParameter> myParameters = new List<SqlParameter>();

                myParameters.Add(new SqlParameter("AlgorithmId", p_algorithmId));
                myParameters.Add(new SqlParameter("ConditionalPath", p_effectCondition));

                var myTableResult = DatabaseHelper.PerformProcedureQuery("DE_Read_AlgorithmOperationList", myParameters, DataSourceEnum.LearnThis);

                if (myTableResult != null && myTableResult.Rows.Count > 0)
                {
                    r_operationList = new Dictionary<long, Operation>();
                    foreach (DataRow myRow in myTableResult.Rows)
                    {
                        r_operationList.Add(ConversionHelper.ObjToInteger(myRow["SequenceNumber"]),
                            GetOperation(ConversionHelper.ObjToIntegerNullable(myRow["OperationId"])));
                    }
                }
            }

            return r_operationList;
        }


        private Condition GetCondition(int? p_conditionId)
        {
            Condition r_condition = null;

            if (p_conditionId.HasValue)
            {
                List<SqlParameter> myParameters = new List<SqlParameter>();

                myParameters.Add(new SqlParameter("ConditionId", p_conditionId));

                var myTableResult = DatabaseHelper.PerformProcedureQuery("DE_Read_Condition", myParameters, DataSourceEnum.LearnThis);

                if (myTableResult != null && myTableResult.Rows.Count > 0)
                {
                    r_condition = new Condition()
                    {
                        Description = ConversionHelper.ObjToString(myTableResult.Rows[0]["Description"]),
                        LeftOperand = GetOperand(ConversionHelper.ObjToIntegerNullable(myTableResult.Rows[0]["LeftOperandId"])),
                        Operator = (LogicalOperatorEnum)Enum.Parse(typeof(LogicalOperatorEnum), ConversionHelper.ObjToString(myTableResult.Rows[0]["LogicalOperatorId"])),
                        RightOperand = GetOperand(ConversionHelper.ObjToIntegerNullable(myTableResult.Rows[0]["RightOperandId"])),
                    };
                };
            }

            return r_condition;
        }

        private Operand GetOperand(int? p_OperandId)
        {
            Operand r_operand = null;

            if (p_OperandId.HasValue)
            {
                List<SqlParameter> myParameters = new List<SqlParameter>();

                myParameters.Add(new SqlParameter("OperandId", p_OperandId));

                var myTableResult = DatabaseHelper.PerformProcedureQuery("DE_Read_Operand", myParameters, DataSourceEnum.LearnThis);

                if (myTableResult != null && myTableResult.Rows.Count > 0)
                {

                    r_operand = new Operand()
                    {
                        Description = ConversionHelper.ObjToString(myTableResult.Rows[0]["Description"]),
                        MyCondition = GetCondition(ConversionHelper.ObjToIntegerNullable(myTableResult.Rows[0]["ConditionId"])),                       
                        MyOperation = GetOperation(ConversionHelper.ObjToIntegerNullable(myTableResult.Rows[0]["OperationId"])),
                    };
                    var myFunctionId = ConversionHelper.ObjToIntegerNullable(myTableResult.Rows[0]["InbuiltFunctionId"]);
                    if(myFunctionId.HasValue)
                    {
                        r_operand.MyFunctionUsage = new InbuiltFunctionUsage()
                        {
                            MyFunction = new InbuiltFunctionPM().GetFunction(myFunctionId),
                             ParameterMapping = GetOperandFunctionParameterMappingList(p_OperandId, myFunctionId)
                        };
                    }

                    string myDataTag = ConversionHelper.ObjToString(myTableResult.Rows[0]["DataTag"]);
                    var scalarDataId = ConversionHelper.ObjToIntegerNullable(myTableResult.Rows[0]["ScalarDataId"]);
                    if(!string.IsNullOrEmpty(myDataTag) || scalarDataId.HasValue)
                    {
                        r_operand.MyDataTag = new DefineMe.Data.DataItemTag()
                        {
                            TagName = myDataTag,
                            MyDataItem = scalarDataId.HasValue
                             ? new DataItem()
                             {
                                 ScalarValue = new ActivityPM().GetScalarValue(scalarDataId)
                             }
                             : null
                        };
                    }
                    if(r_operand.MyCondition != null)
                    {
                        r_operand.OperandType = OperandTypeEnum.Condition;
                    }
                    else if (r_operand.MyFunctionUsage != null)
                    {
                        r_operand.OperandType = OperandTypeEnum.Function;
                    }
                    else if (r_operand.MyOperation != null)
                    {
                        r_operand.OperandType = OperandTypeEnum.Operation;
                    }
                    else
                    if (r_operand.MyDataTag != null)
                    {
                        if(string.IsNullOrEmpty(r_operand.MyDataTag.TagName))
                        {
                            r_operand.OperandType = OperandTypeEnum.Literal;
                        }
                        else
                        {
                            r_operand.OperandType = OperandTypeEnum.GlobalDataItem;
                        }                        
                    }
                }
            }

            return r_operand;
        }


        private Dictionary<string, string> GetOperandFunctionParameterMappingList(int? p_OperandId, int? p_FunctionId)
        {
            Dictionary<string, string> r_ParamterList = null;

            if (p_OperandId.HasValue && p_FunctionId.HasValue)
            {
                List<SqlParameter> myParameters = new List<SqlParameter>();

                myParameters.Add(new SqlParameter("OperandId", p_OperandId));
                myParameters.Add(new SqlParameter("FunctionId", p_FunctionId));

                var myTableResult = DatabaseHelper.PerformProcedureQuery("DE_Read_FunctionParameter_Usage_Operand", myParameters, DataSourceEnum.LearnThis);

                if (myTableResult != null && myTableResult.Rows.Count > 0)
                {
                    r_ParamterList = new Dictionary<string, string>();
                    foreach(DataRow myRow in myTableResult.Rows)
                    {
                        r_ParamterList.Add(ConversionHelper.ObjToString(myRow["ParamterName"]), ConversionHelper.ObjToString(myRow["MappedValue"]));
                    }
                };
            }
            return r_ParamterList;
        }


        private Operation GetOperation(int? p_operationId)
        {
            Operation r_operation = null;

            if (p_operationId.HasValue)
            {
                List<SqlParameter> myParameters = new List<SqlParameter>();

                myParameters.Add(new SqlParameter("OperationId", p_operationId));

                var myTableResult = DatabaseHelper.PerformProcedureQuery("DE_Read_Operation", myParameters, DataSourceEnum.LearnThis);

                if (myTableResult != null && myTableResult.Rows.Count > 0)
                {
                    r_operation = new Operation()
                    {
                        Description = ConversionHelper.ObjToString(myTableResult.Rows[0]["Description"]),
                        LeftOperand = GetOperand(ConversionHelper.ObjToIntegerNullable(myTableResult.Rows[0]["LeftOperandId"])),
                        Operator = (OperationOperatorEnum)Enum.Parse(typeof(OperationOperatorEnum), ConversionHelper.ObjToString(myTableResult.Rows[0]["OperationOperatorId"])),
                        RightOperand = GetOperand(ConversionHelper.ObjToIntegerNullable(myTableResult.Rows[0]["RightOperandId"])),
                        MyAlgorithm = GetAlgorithm(ConversionHelper.ObjToIntegerNullable(myTableResult.Rows[0]["AlgorithmId"])),
                    };
                };
            }

            return r_operation;

        }
    }
}
