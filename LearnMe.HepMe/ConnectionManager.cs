using System;
using System.Collections.Generic;
using System.Data;
using LearnMe.HepMe.Enumerations;
using System.Linq;
using System.Data.SqlClient;

namespace LearnMe.HepMe
{
    public class ConnectionManager
    {
        private static Dictionary<DataSourceEnum, List<SqlConnection>> _ConnectionPool;
        private const int _PoolLimit = 4;
        private const int _TimeOutSecs = 10;

        public static SqlConnection GetSQLConnection(DataSourceEnum dataSource, string connectionString)
        {
            //SqlConnection connection = null;
            //if (_ConnectionPool == null)
            //    _ConnectionPool = new Dictionary<DataSourceEnum, List<SqlConnection>>();
            //if (!_ConnectionPool.ContainsKey(dataSource))
            //    _ConnectionPool.Add(dataSource, new List<SqlConnection>());

            //var dataSourceConnectionList = _ConnectionPool[dataSource];
            //if (dataSourceConnectionList.Count < _PoolLimit)
            //{
            //    connection = new SqlConnection(connectionString);
            //    dataSourceConnectionList.Add(connection);
            //}
            //else
            //{
            //    DateTime timeout = DateTime.Now.AddSeconds(_TimeOutSecs);
            //    do
            //        connection = dataSourceConnectionList.FirstOrDefault(c => c.State == ConnectionState.Closed);
            //    while (connection == null && DateTime.Now < timeout);
            //    if (connection != null)
            //        connection = new SqlConnection(connectionString);
            //}

            return new SqlConnection(connectionString);
        }
    }
}
