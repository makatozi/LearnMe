using LearnMe.DefineMe;
using LearnMe.DefineMe.Capture;
using LearnMe.HepMe;
using LearnMe.HepMe.Enumerations;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;

namespace LearnMe.PersistMe
{
    public class CapturePM
    {
        public void CreateMaster(CaptureMaster p_captureMaster)
        {
            List<SqlParameter> myParameters = new List<SqlParameter>();

            myParameters.Add(new SqlParameter("CaptureId", p_captureMaster.captureCommonData.captureId));
            myParameters.Add(new SqlParameter("CaptureTitle", p_captureMaster.captureCommonData.captureTitle));
            myParameters.Add(new SqlParameter("ActivityRuleId", ConversionHelper.ObjToDLongNullable(p_captureMaster.captureCommonData.activityRuleId)));
            myParameters.Add(new SqlParameter("ElementRuleId", ConversionHelper.ObjToDLongNullable(p_captureMaster.captureCommonData.elementRuleId)));
            myParameters.Add(new SqlParameter("ActivityScopeProcedureId", ConversionHelper.ObjToDLongNullable(p_captureMaster.captureCommonData.activityScopeProcedureId)));
            myParameters.Add(new SqlParameter("ActivityIdentificationProcedureId", ConversionHelper.ObjToDLongNullable(p_captureMaster.captureCommonData.activityIdentificationProcedureId)));
            myParameters.Add(new SqlParameter("ElementFindRuleId", ConversionHelper.ObjToDLongNullable(p_captureMaster.captureCommonData.elementRuleLocatorId)));
            myParameters.Add(new SqlParameter("ElementIdentifyRuleId", ConversionHelper.ObjToDLongNullable(p_captureMaster.captureCommonData.elementIdentificationRuleId)));
            myParameters.Add(new SqlParameter("ElementReadRuleId", ConversionHelper.ObjToDLongNullable(p_captureMaster.captureCommonData.elementReadRuleId)));
            myParameters.Add(new SqlParameter("ElementInputRuleId", ConversionHelper.ObjToDLongNullable(p_captureMaster.captureCommonData.elementInputRuleId)));
            myParameters.Add(new SqlParameter("TabularElementFindRowProcedureId", ConversionHelper.ObjToDLongNullable(p_captureMaster.captureCommonData.tabularElementFindRowProcedureId)));
            myParameters.Add(new SqlParameter("TabularElementFindColumnHeaderProcedureId", ConversionHelper.ObjToDLongNullable(p_captureMaster.captureCommonData.tabularElementFindColumnHeaderProcedureId)));
            myParameters.Add(new SqlParameter("CaptureContext", p_captureMaster.captureCommonData.captureContext));
            myParameters.Add(new SqlParameter("TargetItem", p_captureMaster.captureCommonData.targetItem));

            DatabaseHelper.PerformProcedureCommand("Capture_Create_Master", myParameters, DataSourceEnum.LearnThis);

        }


        public List<CaptureMaster> GetCaptureMasterList(string p_searchText)
        {
            List<CaptureMaster> r_captureList = null;

            List<SqlParameter> myParameters = new List<SqlParameter>();

            myParameters.Add(new SqlParameter("SearchText", p_searchText));

            var myTableResult = DatabaseHelper.PerformProcedureQuery("Capture_Read_MasterList", myParameters, DataSourceEnum.LearnThis);

            if (myTableResult != null && myTableResult.Rows.Count > 0)
            {
                r_captureList = new List<CaptureMaster>();

                foreach (DataRow myRow in myTableResult.Rows)
                {
                    r_captureList.Add(new CaptureMaster()
                    {
                        captureCommonData = new CaptureCommonData()
                        {
                            captureId = ConversionHelper.ObjToString(myRow["CaptureId"]),
                            captureTitle = ConversionHelper.ObjToString(myRow["CaptureTitle"]),
                        },
                        Timestamp = ConversionHelper.ObjToDate(myRow["DateCreated"])
                    });
                }
            }

            return r_captureList;
        }

        public List<ListItem> GetCaptureTargetList(int p_projectId, string p_captureContext)
        {
            List<ListItem> r_captureTargetList = null;

            List<SqlParameter> myParameters = new List<SqlParameter>();

            myParameters.Add(new SqlParameter("CaptureContext", p_captureContext));
            myParameters.Add(new SqlParameter("ProjectId", p_projectId));

            var myTableResult = DatabaseHelper.PerformProcedureQuery("Capture_Get_CaptureTargetList", myParameters, DataSourceEnum.LearnThis);

            if (myTableResult != null && myTableResult.Rows.Count > 0)
            {
                r_captureTargetList = new List<ListItem>();

                foreach (DataRow myRow in myTableResult.Rows)
                {
                    r_captureTargetList.Add(new ListItem()
                    {
                        Key = ConversionHelper.ObjToString(myRow["ItemId"]),
                        Value = ConversionHelper.ObjToString(myRow["ItemName"])
                    });
                }
            }

            return r_captureTargetList;
        }


        public List<ListItem> GetCaptureProjectList()
        {
            List<ListItem> r_captureProjectList = null;

            var myTableResult = DatabaseHelper.PerformProcedureQuery("Capture_Get_CaptureProjectList", null, DataSourceEnum.LearnThis);

            if (myTableResult != null && myTableResult.Rows.Count > 0)
            {
                r_captureProjectList = new List<ListItem>();

                foreach (DataRow myRow in myTableResult.Rows)
                {
                    r_captureProjectList.Add(new ListItem()
                    {
                        Key = ConversionHelper.ObjToString(myRow["ItemId"]),
                        Value = ConversionHelper.ObjToString(myRow["ItemName"])
                    });
                }
            }

            return r_captureProjectList;
        }



        public List<CaptureDetail> GetCaptureDetail(string p_captureId)
        {
            List<CaptureDetail> r_captureDetailList = null;

            List<SqlParameter> myParameters = new List<SqlParameter>();

            myParameters.Add(new SqlParameter("CaptureId", p_captureId));

            var myTableResult = DatabaseHelper.PerformProcedureQuery("Capture_Read_Detail", myParameters, DataSourceEnum.LearnThis);

            if (myTableResult != null && myTableResult.Rows.Count > 0)
            {
                r_captureDetailList = new List<CaptureDetail>();

                foreach (DataRow myRow in myTableResult.Rows)
                {
                    r_captureDetailList.Add(new CaptureDetail()
                    {
                        CaptureId = ConversionHelper.ObjToString(myRow["CaptureId"]),
                        EventType = (CaptureEventTypeEnum)Enum.Parse(typeof(CaptureEventTypeEnum), ConversionHelper.ObjToString(myRow["EventType"])),
                        Detail = ConversionHelper.ObjToString(myRow["Detail"]),
                        Timestamp = ConversionHelper.ObjToDate(myRow["DateCreated"]),
                    });
                }
            }

            return r_captureDetailList;
        }

        public void RecordEvent(CaptureDetail p_captureDetail)
        {

            List<SqlParameter> myParameters = new List<SqlParameter>();

            myParameters.Add(new SqlParameter("CaptureId", p_captureDetail.CaptureId));
            myParameters.Add(new SqlParameter("EventTimestamp", p_captureDetail.Timestamp == null ? DateTime.Now : p_captureDetail.Timestamp));
            myParameters.Add(new SqlParameter("EventType", (int)p_captureDetail.EventType));
            myParameters.Add(new SqlParameter("Detail", p_captureDetail.Detail));

            DatabaseHelper.PerformProcedureCommand("Capture_Create_Event", myParameters, DataSourceEnum.LearnThis);

        }


        public List<ListItem> GetElementRuleList(int p_projectId)
        {
            List<ListItem> r_elementRuleList = null;

            List<SqlParameter> myParameters = new List<SqlParameter>();

            myParameters.Add(new SqlParameter("ProjectId", p_projectId));

            var myTableResult = DatabaseHelper.PerformProcedureQuery("Capture_Get_ElementRuleList", myParameters, DataSourceEnum.LearnThis);

            if (myTableResult != null && myTableResult.Rows.Count > 0)
            {
                r_elementRuleList = new List<ListItem>();

                foreach (DataRow myRow in myTableResult.Rows)
                {
                    r_elementRuleList.Add(new ListItem()
                    {
                        Key = ConversionHelper.ObjToString(myRow["ItemId"]),
                        Value = ConversionHelper.ObjToString(myRow["ItemName"])
                    });
                }
            }

            return r_elementRuleList;
        }



        public List<ListItem> GetElementUsageRuleList(int p_projectId)
        {
            List<ListItem> r_elementUsageRuleList = null;

            List<SqlParameter> myParameters = new List<SqlParameter>();

            myParameters.Add(new SqlParameter("ProjectId", p_projectId));

            var myTableResult = DatabaseHelper.PerformProcedureQuery("Capture_Get_ElementUsageRuleList", myParameters, DataSourceEnum.LearnThis);

            if (myTableResult != null && myTableResult.Rows.Count > 0)
            {
                r_elementUsageRuleList = new List<ListItem>();

                foreach (DataRow myRow in myTableResult.Rows)
                {
                    r_elementUsageRuleList.Add(new ListItem()
                    {
                        Key = ConversionHelper.ObjToString(myRow["ItemId"]),
                        Value = DBNull.Value.Equals(myRow["ItemName"]) ? $"NoName {ConversionHelper.ObjToString(myRow["ItemId"])}" :  ConversionHelper.ObjToString(myRow["ItemName"])
                    });
                }
            }

            return r_elementUsageRuleList;
        }


        public List<ListItem> GetActivityRuleList(int p_projectId)
        {
            List<ListItem> r_activityRuleList = null;

            List<SqlParameter> myParameters = new List<SqlParameter>();

            myParameters.Add(new SqlParameter("ProjectId", p_projectId));

            var myTableResult = DatabaseHelper.PerformProcedureQuery("Capture_Get_ActivityRuleList", myParameters, DataSourceEnum.LearnThis);

            if (myTableResult != null && myTableResult.Rows.Count > 0)
            {
                r_activityRuleList = new List<ListItem>();

                foreach (DataRow myRow in myTableResult.Rows)
                {
                    r_activityRuleList.Add(new ListItem()
                    {
                        Key = ConversionHelper.ObjToString(myRow["ItemId"]),
                        Value = ConversionHelper.ObjToString(myRow["ItemName"])
                    });
                }
            }

            return r_activityRuleList;
        }



        public dynamic CreateActivityRule(string projectId, string activityRuleTitle)
        {
            List<SqlParameter> myParameters = new List<SqlParameter>();

            myParameters.Add(new SqlParameter("ProjectId", projectId));
            myParameters.Add(new SqlParameter("ActivityRuleTitle", activityRuleTitle));

            var myTableResult = DatabaseHelper.PerformProcedureQuery("Capture_Create_ActivityRule", myParameters, DataSourceEnum.LearnThis);

            if (myTableResult != null && myTableResult.Rows.Count > 0)
            {
                return ConversionHelper.ObjToString(myTableResult.Rows[0][0]);
            }

            return null;
        }

        public dynamic CreateElementRuleIdentification(string projectId, string elementRuleId, string elementIdentificationTitle)
        {
            List<SqlParameter> myParameters = new List<SqlParameter>();
            myParameters.Add(new SqlParameter("ProjectId", projectId));
            myParameters.Add(new SqlParameter("ElementRuleId", elementRuleId));
            myParameters.Add(new SqlParameter("ElementIdentificationTitle", elementIdentificationTitle));

            var myTableResult = DatabaseHelper.PerformProcedureQuery("Capture_Create_ElementRuleIdentification", myParameters, DataSourceEnum.LearnThis);
            if (myTableResult != null && myTableResult.Rows.Count > 0)
            {
                return ConversionHelper.ObjToString(myTableResult.Rows[0][0]);
            }

            return null;
        }


        public dynamic CreateElementUsageRule(string projectId, string elementRuleId, string elementUsageRuleTitle, int sequenceNumber)
        {
            List<SqlParameter> myParameters = new List<SqlParameter>();
            myParameters.Add(new SqlParameter("ProjectId", projectId));
            myParameters.Add(new SqlParameter("ElementRuleId", elementRuleId));
            myParameters.Add(new SqlParameter("ElementUsageRuleTitle", elementUsageRuleTitle));
            myParameters.Add(new SqlParameter("SequenceNumber", sequenceNumber));

            var myTableResult = DatabaseHelper.PerformProcedureQuery("Capture_Create_ElementRuleUsage", myParameters, DataSourceEnum.LearnThis);
            if (myTableResult != null && myTableResult.Rows.Count > 0)
            {
                return ConversionHelper.ObjToString(myTableResult.Rows[0][0]);
            }

            return null;
        }

        public dynamic UpdateElementRuleLocator(string elementRuleId, string elementRuleLocatorTitle)
        {
            List<SqlParameter> myParameters = new List<SqlParameter>();

            myParameters.Add(new SqlParameter("elementRuleId", elementRuleId));
            myParameters.Add(new SqlParameter("elementRuleLocatorTitle", elementRuleLocatorTitle));

            var myTableResult = DatabaseHelper.PerformProcedureQuery("Capture_Update_ElementRuleLocator", myParameters, DataSourceEnum.LearnThis);
            if (myTableResult != null && myTableResult.Rows.Count > 0)
            {
                return ConversionHelper.ObjToString(myTableResult.Rows[0][0]);
            }

            return null;

        }


        public ListItem GetElementRuleLocator(int p_projectId, int p_elementRuleId)
        {
            ListItem r_locatorDetail = null;

            List<SqlParameter> myParameters = new List<SqlParameter>();

            myParameters.Add(new SqlParameter("ProjectId", p_projectId));
            myParameters.Add(new SqlParameter("ElementRuleId", p_elementRuleId));

            var myTableResult = DatabaseHelper.PerformProcedureQuery("Capture_Get_GetElementRuleLocator", myParameters, DataSourceEnum.LearnThis);

            if (myTableResult != null && myTableResult.Rows.Count > 0)
            {
                r_locatorDetail = new ListItem()
                {
                    Key = ConversionHelper.ObjToString(myTableResult.Rows[0]["FindElementRuleId"]),
                    Value = ConversionHelper.ObjToString(myTableResult.Rows[0]["Title"])
                };
            }

            return r_locatorDetail;
        }


        public dynamic GetElementIdentificationRuleList(int p_projectId)
        {
            List<ListItem> r_elementIdentificationList = null;

            List<SqlParameter> myParameters = new List<SqlParameter>();

            myParameters.Add(new SqlParameter("ProjectId", p_projectId));

            var myTableResult = DatabaseHelper.PerformProcedureQuery("Capture_Get_ElementRuleIdentificationList", myParameters, DataSourceEnum.LearnThis);

            if (myTableResult != null && myTableResult.Rows.Count > 0)
            {
                r_elementIdentificationList = new List<ListItem>();

                foreach (DataRow myRow in myTableResult.Rows)
                {
                    r_elementIdentificationList.Add(new ListItem()
                    {
                        Key = ConversionHelper.ObjToString(myRow["ItemId"]),
                        Value = DBNull.Value.Equals(myRow["ItemName"]) ? $"NoName ({ConversionHelper.ObjToString(myRow["ItemId"])})" :  ConversionHelper.ObjToString(myRow["ItemName"])
                    });
                }
            }

            return r_elementIdentificationList;
        }

        public List<CaptureDetail> GetEventList(CaptureMaster p_testParameters)
        {
            List<CaptureDetail> r_eventListList = null;

            List<SqlParameter> myParameters = new List<SqlParameter>();

            myParameters.Add(new SqlParameter("CaptureId", p_testParameters.captureCommonData.captureId));

            var myTableResult = DatabaseHelper.PerformProcedureQuery("Capture_Get_CaptureEventList", myParameters, DataSourceEnum.LearnThis);

            if (myTableResult != null && myTableResult.Rows.Count > 0)
            {
                r_eventListList = new List<CaptureDetail>();

                foreach (DataRow myRow in myTableResult.Rows)
                {
                    r_eventListList.Add(new CaptureDetail()
                    {
                        EventType = (CaptureEventTypeEnum)Enum.Parse(typeof(CaptureEventTypeEnum), ConversionHelper.ObjToString(myRow["EventType"])),
                        Detail = ConversionHelper.ObjToString(myRow["Detail"])
                    });
                }
            }

            return r_eventListList;
        }
    }
}
