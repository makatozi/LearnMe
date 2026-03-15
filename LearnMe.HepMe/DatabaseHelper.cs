using System;
using System.Collections.Generic;
using System.Configuration;

using LearnMe.HepMe.Enumerations;
using System.Data;
using System.Data.SqlClient;

namespace LearnMe.HepMe
{

    public class DatabaseHelper
    {
        public const int _RetryLimit = 5;

        public static Dictionary<DataSourceEnum, string> ConnectionStringLookup = null;


        public static DataTable PerformProcedureQuery(string procedureName, List<SqlParameter> parameters, DataSourceEnum dataSource, double retryDuration = 5)
        {
            DataTable retVal = new DataTable();

            DateTime timestamp = DateTime.Now;
            IntialiseConnectionStrings();

            using (var dbConnection = ConnectionManager.GetSQLConnection(dataSource, ConnectionStringLookup[dataSource]))
            {
                using (SqlCommand dbCommand = new SqlCommand(procedureName, dbConnection))
                {
                    dbCommand.CommandType = CommandType.StoredProcedure;

                    if (parameters != null)
                        dbCommand.Parameters.AddRange(parameters.ToArray());

                    using (SqlDataAdapter dbAdapter = new SqlDataAdapter(dbCommand))
                    {
                        try
                        {
                            dbAdapter.Fill(retVal);
                        }
                        catch (Exception ex)
                        {
                            retryDuration = retryDuration - (DateTime.Now - timestamp).TotalMinutes;
                            if (retryDuration > 0 && ((ex.Message.ToLower().Contains("timeout") || ex.Message.ToLower().Contains("network-related")) 
                                || (ex.InnerException != null && (ex.InnerException.Message.ToLower().Contains("timeout") 
                                || ex.InnerException.Message.ToLower().Contains("network-related")))))
                                return PerformProcedureQuery(procedureName, parameters, dataSource, retryDuration);
                            else if ((ConversionHelper.ObjToBool(ConfigurationManager.AppSettings["SuppressDebugInfo"])))
                                throw ex;
                            else
                                throw new Exception(string.Format("{0} : {1}", dbCommand.Connection.ConnectionString, ex.Message));
                        }
                    }
                }
            }

            return retVal;
        }


        public static DataSet PerformProcedureMultipleQuery(string procedureName, List<SqlParameter> parameters, DataSourceEnum dataSource, double retryDuration = 5)
        {
            DataSet retVal = new DataSet();

            DateTime timestamp = DateTime.Now;
            IntialiseConnectionStrings();

            using (var dbConnection = ConnectionManager.GetSQLConnection(dataSource, ConnectionStringLookup[dataSource]))
            {
                using (SqlCommand dbCommand = new SqlCommand(procedureName, dbConnection))
                {
                    dbCommand.CommandType = CommandType.StoredProcedure;

                    if (parameters != null)
                        dbCommand.Parameters.AddRange(parameters.ToArray());

                    using (SqlDataAdapter dbAdapter = new SqlDataAdapter(dbCommand))
                    {
                        try
                        {
                            dbAdapter.Fill(retVal);
                        }
                        catch (Exception ex)
                        {
                            retryDuration = retryDuration - (DateTime.Now - timestamp).TotalMinutes;
                            if (retryDuration > 0 && ((ex.Message.ToLower().Contains("timeout") || ex.Message.ToLower().Contains("network-related")) || (ex.InnerException != null && (ex.InnerException.Message.ToLower().Contains("timeout") || ex.InnerException.Message.ToLower().Contains("network-related")))))
                                return PerformProcedureMultipleQuery(procedureName, parameters, dataSource, retryDuration);
                            else if ((ConversionHelper.ObjToBool(ConfigurationManager.AppSettings["SuppressDebugInfo"])))
                                throw ex;
                            else
                                throw new Exception(string.Format("{0} : {1}", dbCommand.Connection.ConnectionString, ex.Message));
                        }
                    }
                }
            }

            return retVal;
        }


        public static void PerformProcedureCommand(string procedureName, List<SqlParameter> parameters, DataSourceEnum dataSource, double retryDuration = 5)
        {
            DataTable retVal = new DataTable();

            DateTime timestamp = DateTime.Now;
            IntialiseConnectionStrings();

            using (var dbConnection = ConnectionManager.GetSQLConnection(dataSource, ConnectionStringLookup[dataSource]))
            {
                dbConnection.Open();

                using (SqlCommand dbCommand = new SqlCommand(procedureName, dbConnection))
                {
                    dbCommand.CommandType = CommandType.StoredProcedure;

                    if (parameters != null)
                        dbCommand.Parameters.AddRange(parameters.ToArray());
                    try
                    {
                        dbCommand.ExecuteNonQuery();
                    }
                    catch (Exception ex)
                    {
                        retryDuration = retryDuration - (DateTime.Now - timestamp).TotalMinutes;
                        if (retryDuration > 0 && ((ex.Message.ToLower().Contains("timeout") || ex.Message.ToLower().Contains("network-related")) || (ex.InnerException != null && (ex.InnerException.Message.ToLower().Contains("timeout") || ex.InnerException.Message.ToLower().Contains("network-related")))))
                            PerformProcedureCommand(procedureName, parameters, dataSource, retryDuration);
                        else if ((ConversionHelper.ObjToBool(ConfigurationManager.AppSettings["SuppressDebugInfo"])))
                            throw ex;
                        else
                            throw new Exception(string.Format("{0} : {1}", dbCommand.Connection.ConnectionString, ex.Message));
                    }
                }
            }
        }



        private static void IntialiseConnectionStrings()
        {
            if (ConnectionStringLookup == null || ConnectionStringLookup.Count == 0)
            {
                // database connection strings
                ConnectionStringLookup = new Dictionary<DataSourceEnum, string>();
                ConnectionStringLookup.Add(DataSourceEnum.LearnThis, GetConfigConnectionString("LearnThis"));
            }
        }


        private static string GetConfigConnectionString(string connectionName)
        {
            string connectionValue = null;
            if (ConfigurationManager.ConnectionStrings[connectionName] == null)
            {
                connectionValue = "Server=MORESHWAR;Database=LearnThis_Take3; User Id=ChromeExtension;Password=chrext3;";
            }
            else 
            {
                connectionValue = ConfigurationManager.ConnectionStrings[connectionName].ToString();
            }
            

            if ((connectionValue != null))
            {
                if (connectionValue.StartsWith("EN:"))
                {
                    var startindex = 3;
                    var length = connectionValue.IndexOf("IV:", startindex) - startindex;
                    var encrytionAlgorithmId = connectionValue.Substring(startindex, length);

                    startindex += length + 3;
                    length = connectionValue.IndexOf("KY:", startindex) - startindex;
                    var IV = connectionValue.Substring(startindex, length);

                    startindex += length + 3;
                    length = connectionValue.IndexOf("VL:", startindex) - startindex;
                    var key = connectionValue.Substring(startindex, length);

                    startindex += length + 3;
                    var encryptedValue = connectionValue.Substring(startindex);

                    connectionValue = EncryptionHelper.Decrypt(encryptedValue, key, Convert.ToInt16(encrytionAlgorithmId), IV);
                }
                if (!connectionValue.Contains("timeout"))
                {
                    var insertIndex = connectionValue.LastIndexOf(";");
                    if (insertIndex > 0)
                        connectionValue = string.Format("{0}; Timeout=70{1}", connectionValue.Substring(0, insertIndex), connectionValue.Substring(insertIndex));
                }
            }

            return connectionValue;
        }
    }
}
