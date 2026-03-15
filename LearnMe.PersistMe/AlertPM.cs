using LearnMe.DefineMe;
using LearnMe.DefineMe.Rule;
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
    public class AlertPM
    {
        public List<GeneralAlert> GetGeneralAlertList(PopulationSchemeEnum copyScheme)
        {
            List<GeneralAlert> r_generalAlertList = null;

            var myTableResult = DatabaseHelper.PerformProcedureQuery("Config_Read_Alert_List", null, DataSourceEnum.LearnThis);

            if (myTableResult != null && myTableResult.Rows.Count > 0)
            {
                r_generalAlertList = new List<GeneralAlert>();
                foreach (DataRow myDataRow in myTableResult.Rows)
                {
                    var myAlert = new GeneralAlert
                    {
                        AlertId = ConversionHelper.ObjToInteger(myDataRow["AlertId"]),
                        AlertTitle = ConversionHelper.ObjToString(myDataRow["AlertTitle"]),
                    };
                    if (copyScheme == PopulationSchemeEnum.Deep)
                    {
                        myAlert.AlertLocator = new ElementRulePM().GetElement(ConversionHelper.ObjToInteger(myDataRow["ElementBranchId"]));
                        myAlert.AlertType = (AlertTypeEnum)Enum.Parse(typeof(AlertTypeEnum), ConversionHelper.ObjToInteger(myDataRow["AlertTypeId"]).ToString());
                        myAlert.ElementPathContext = (ElementPathContextEnum)Enum.Parse(typeof(ElementPathContextEnum), ConversionHelper.ObjToInteger(myDataRow["ElementPathContextId"]).ToString());
                        myAlert.ResponseList = GetGeneralAlertResponseList(ConversionHelper.ObjToInteger(myDataRow["AlertId"]));
                    }

                    r_generalAlertList.Add(myAlert);
                };
            }
            return r_generalAlertList;
        }


        public GeneralAlert GetGeneralAlert(int? p_alertId)
        {
            GeneralAlert r_general = null;

            List<SqlParameter> myParameters = new List<SqlParameter>();

            myParameters.Add(new SqlParameter("AlertId", p_alertId));
            var myTableResult = DatabaseHelper.PerformProcedureQuery("Config_Read_Alert", myParameters, DataSourceEnum.LearnThis);

            if (myTableResult != null && myTableResult.Rows.Count > 0)
            {
                r_general = new GeneralAlert()
                {
                    AlertId = ConversionHelper.ObjToInteger(myTableResult.Rows[0]["AlertId"]),
                    AlertTitle = ConversionHelper.ObjToString(myTableResult.Rows[0]["AlertTitle"]),
                    AlertLocator = new ElementRulePM().GetElement(ConversionHelper.ObjToInteger(myTableResult.Rows[0]["ElementBranchId"])),
                    AlertType = (AlertTypeEnum)Enum.Parse(typeof(AlertTypeEnum), ConversionHelper.ObjToString(myTableResult.Rows[0]["AlertTypeId"])),
                    ElementPathContext = (ElementPathContextEnum)Enum.Parse(typeof(ElementPathContextEnum), ConversionHelper.ObjToString(myTableResult.Rows[0]["ElementPathContextId"])),
                    ResponseList = GetGeneralAlertResponseList(ConversionHelper.ObjToInteger(myTableResult.Rows[0]["AlertId"]))
                };
            }
            return r_general;
        }


        private Dictionary<AlertResponseTypeEnum, AlertResponse> GetGeneralAlertResponseList(int? p_alertId)
        {
            Dictionary<AlertResponseTypeEnum, AlertResponse> r_responseList = null;

            List<SqlParameter> myParameters = new List<SqlParameter>();

            myParameters.Add(new SqlParameter("AlertId", p_alertId));

            var myTableResult = DatabaseHelper.PerformProcedureQuery("Config_Read_AlertResponse", myParameters, DataSourceEnum.LearnThis);

            if (myTableResult != null && myTableResult.Rows.Count > 0)
            {
                r_responseList = new Dictionary<AlertResponseTypeEnum, AlertResponse>();
                foreach (DataRow myDataRow in myTableResult.Rows)
                {
                    var myAlertResponse = new AlertResponse
                    {
                        ResponseMethod = new ElementRulePM().GetElementInteraction(ConversionHelper.ObjToIntegerNullable(myDataRow["ResponseProcedureId"])),
                        ResponseType = (AlertResponseTypeEnum)Enum.Parse(typeof(AlertResponseTypeEnum), ConversionHelper.ObjToString(myDataRow["ResponseTypeId"]))
                    };
                    r_responseList.Add(myAlertResponse.ResponseType, myAlertResponse);
                };
            }
            return r_responseList;

        }

        public int? CreateAlert(GeneralAlert p_alert)
        {
            int? r_AlertId = null;
            if (p_alert != null)
            {
                List<SqlParameter> myParameters = new List<SqlParameter>();

                myParameters.Add(new SqlParameter("AlertTitle", p_alert.AlertTitle));
                myParameters.Add(new SqlParameter("ElementBranchId", new ElementRulePM().CreateElementBranch(p_alert.AlertLocator)));
                myParameters.Add(new SqlParameter("AlertTypeId", (short)p_alert.AlertType));
                myParameters.Add(new SqlParameter("ElementPathContextId", (short)p_alert.ElementPathContext));

                var identityResult = DatabaseHelper.PerformProcedureQuery("Config_Create_Alert", myParameters, DataSourceEnum.LearnThis);
                if (identityResult.Rows.Count > 0 && !DBNull.Value.Equals(identityResult.Rows[0][0]))
                {
                    r_AlertId = ConversionHelper.ObjToInteger(identityResult.Rows[0][0]);
                    if (p_alert.ResponseList != null)
                    {
                        foreach (AlertResponse myResponse in p_alert.ResponseList.Values)
                        {
                            UpdateAlertResponse(r_AlertId, myResponse);
                        }
                    }
                }
            }
            return r_AlertId;
        }


        public void UpdateAlert(GeneralAlert p_alert)
        {
            if (p_alert != null && p_alert.AlertId.HasValue)
            {
                ClearAlertForeignData(p_alert.AlertId);

                List<SqlParameter> myParameters = new List<SqlParameter>();

                myParameters.Add(new SqlParameter("AlertId", p_alert.AlertId));
                myParameters.Add(new SqlParameter("AlertTitle", p_alert.AlertTitle));
                myParameters.Add(new SqlParameter("ElementBranchId", new ElementRulePM().CreateElementBranch(p_alert.AlertLocator)));
                myParameters.Add(new SqlParameter("AlertTypeId", (short)p_alert.AlertType));
                myParameters.Add(new SqlParameter("ElementPathContextId", (short)p_alert.ElementPathContext));

                DatabaseHelper.PerformProcedureQuery("Config_Update_Alert", myParameters, DataSourceEnum.LearnThis);

                if (p_alert.ResponseList != null)
                {
                    foreach (AlertResponse myResponse in p_alert.ResponseList.Values)
                    {
                        UpdateAlertResponse(p_alert.AlertId, myResponse);
                    }
                }

            }
        }


        private void ClearAlertForeignData(int? p_alertId)
        {
            List<SqlParameter> myParameters = new List<SqlParameter>();

            myParameters.Add(new SqlParameter("AlertId", p_alertId));

            DatabaseHelper.PerformProcedureCommand("Config_Delete_Alert_ForeignData", myParameters, DataSourceEnum.LearnThis);
        }


        public void UpdateAlertResponse(int? p_alertId, AlertResponse p_alertResponse)
        {
            if (p_alertId != null && p_alertResponse != null)
            {

                List<SqlParameter> myParameters = new List<SqlParameter>();

                myParameters.Add(new SqlParameter("p_AlertId", p_alertId));
                myParameters.Add(new SqlParameter("p_ResponseProcedureId", new ElementRulePM().UpsertElementInteraction(p_alertResponse.ResponseMethod)));
                myParameters.Add(new SqlParameter("p_ResponseTypeId", (short)p_alertResponse.ResponseType));

                DatabaseHelper.PerformProcedureCommand("Config_Update_AlertResponse", myParameters, DataSourceEnum.LearnThis);
            }
        }

    }
}
