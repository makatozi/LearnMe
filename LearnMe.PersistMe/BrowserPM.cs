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
    public class BrowserPM
    {
        public List<DefineMe.WebBrowser> GetBrowserVersionListForBrowserType(WebBrowserTypeEnum p_browserType)
        {
            List<DefineMe.WebBrowser> r_browserVersionList = null;
            List<SqlParameter> myParameters = new List<SqlParameter>();

            myParameters.Add(new SqlParameter("BrowserTypeId", (short)p_browserType));

            var myTableResult = DatabaseHelper.PerformProcedureQuery("Config_Read_Browser_By_BrowserType", myParameters, DataSourceEnum.LearnThis);

            if (myTableResult != null && myTableResult.Rows.Count > 0)
            {
                r_browserVersionList = new List<DefineMe.WebBrowser>();
                foreach (DataRow myDataRow in myTableResult.Rows)
                {
                    var myBrowser = new DefineMe.WebBrowser
                    {
                        WebBrowserId = ConversionHelper.ObjToInteger(myDataRow["WebBrowserId"]),
                        VersionNumber = ConversionHelper.ObjToString(myDataRow["VersionNumber"]),
                        DriverLocation = ConversionHelper.ObjToString(myDataRow["DriverLocation"])
                    };
                    r_browserVersionList.Add(myBrowser);
                };
            }
            return r_browserVersionList;

        }

        public WebBrowser GetBrowser(WebBrowserTypeEnum p_browserType, string p_version)
        {
            WebBrowser r_browser = null;

            List<SqlParameter> myParameters = new List<SqlParameter>();

            myParameters.Add(new SqlParameter("BrowserTypeId", (short)p_browserType));
            myParameters.Add(new SqlParameter("BrowserVersion", p_version));

            var myTableResult = DatabaseHelper.PerformProcedureQuery("Config_Read_Browser_By_BrowserTypeVersion", myParameters, DataSourceEnum.LearnThis);

            if (myTableResult != null && myTableResult.Rows.Count > 0)
            {
                r_browser = new DefineMe.WebBrowser
                {
                    WebBrowserId = ConversionHelper.ObjToInteger(myTableResult.Rows[0]["WebBrowserId"]),
                    VersionNumber = ConversionHelper.ObjToString(myTableResult.Rows[0]["VersionNumber"]),
                    DriverLocation = ConversionHelper.ObjToString(myTableResult.Rows[0]["DriverLocation"])
                };
            }
            return r_browser;

        }


        public WebBrowser GetBrowser(int? p_browserId)
        {
            WebBrowser r_webBrowser = null;

            if (p_browserId.HasValue)
            {
                List<SqlParameter> myParameters = new List<SqlParameter>();

                myParameters.Add(new SqlParameter("BrowserId", p_browserId));

                var myTableResult = DatabaseHelper.PerformProcedureQuery("Config_Read_Browser", myParameters, DataSourceEnum.LearnThis);

                if (myTableResult != null && myTableResult.Rows.Count > 0)
                {
                    r_webBrowser = new WebBrowser()
                    {
                        WebBrowserId = p_browserId.Value,
                        BrowserType = (WebBrowserTypeEnum)Enum.Parse(typeof(WebBrowserTypeEnum), ConversionHelper.ObjToString(myTableResult.Rows[0]["BrowserTypeId"])),
                        VersionNumber = ConversionHelper.ObjToString(myTableResult.Rows[0]["VersionNumber"])
                    };
                }
            }
            return r_webBrowser;
        }

    }
}
