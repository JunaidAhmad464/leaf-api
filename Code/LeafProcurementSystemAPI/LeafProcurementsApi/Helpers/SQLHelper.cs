using LPS_Context;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Common;
using System.Data.SqlClient;
using System.Dynamic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LeafProcurementsApi.Helpers
{
    public static class SQLHelper
    {
        public static string conStrLiveServer;
        public static string connectionString;
        public static IEnumerable<dynamic> CollectionFromSql(this LeafDbContext dbContext, string sql, Dictionary<string, object> parameters)
        {
            using (
                var cmd = dbContext.Database.GetDbConnection().CreateCommand())
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = sql;
                if (cmd.Connection.State != ConnectionState.Open)
                    cmd.Connection.Open();
                if (parameters != null)
                {
                    foreach (KeyValuePair<string, object> param in parameters)
                    {
                        DbParameter dbParameter = cmd.CreateParameter();
                        dbParameter.ParameterName = param.Key;
                        dbParameter.Value = param.Value;
                        cmd.Parameters.Add(dbParameter);
                    }
                }
                cmd.CommandTimeout = 200000;
                using (var dataReader = cmd.ExecuteReader())
                {
                    while (dataReader.Read())
                    {
                        var dataRow = GetDataRow(dataReader);
                        yield return dataRow;
                    }
                }
            }
        }
        private static dynamic GetDataRow(DbDataReader dataReader)
        {
            var dataRow = new ExpandoObject() as IDictionary<string, object>;
            for (var fieldCount = 0; fieldCount < dataReader.FieldCount; fieldCount++)
                dataRow.Add(dataReader.GetName(fieldCount), dataReader[fieldCount]);
            return dataRow;
        }
        public static string PostSql(this LeafDbContext dbContext, string sql, Dictionary<string, object> parameters)
        {
            using (var cmd = dbContext.Database.GetDbConnection().CreateCommand())
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = sql;
                if (cmd.Connection.State != ConnectionState.Open)
                    cmd.Connection.Open();
                if (parameters != null)
                {
                    foreach (KeyValuePair<string, object> param in parameters)
                    {
                        DbParameter dbParameter = cmd.CreateParameter();
                        dbParameter.ParameterName = param.Key;
                        dbParameter.Value = param.Value;
                        cmd.Parameters.Add(dbParameter);
                    }
                }
                cmd.CommandTimeout = 200000;
                string typeNo = cmd.ExecuteScalar().ToString();
                if (cmd.Connection.State != ConnectionState.Closed)
                    cmd.Connection.Close();

                return typeNo;
            }
        }

        public static DataTable ExecuteQuery(this LeafDbContext dbContext, string sql, Dictionary<string, object> parameters)
        {
            using (var cmd = dbContext.Database.GetDbConnection().CreateCommand())
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = sql;
                if (cmd.Connection.State != ConnectionState.Open)
                    cmd.Connection.Open();
                if (parameters != null)
                {
                    foreach (KeyValuePair<string, object> param in parameters)
                    {
                        DbParameter dbParameter = cmd.CreateParameter();
                        dbParameter.ParameterName = param.Key;
                        dbParameter.Value = param.Value;
                        cmd.Parameters.Add(dbParameter);
                    }
                }
                cmd.CommandTimeout = 200000;
                DbDataReader reader = cmd.ExecuteReader();

                DataTable dt = new DataTable();
                dt.Load(reader);

                if (cmd.Connection.State != ConnectionState.Closed)
                    cmd.Connection.Close();

                return dt;
            }
        }

        public static DataTable GetDataTableBySP(SqlCommand com)
        {
            DataTable dt = new DataTable();

            try
            {
                if (String.IsNullOrEmpty(conStrLiveServer))
                {
                    throw new Exception("User With these Credential Not Allowed to SyncUp or Sync Down.");
                }
                for (int i = 0; i < com.Parameters.Count; i++)
                {
                    if (com.Parameters[i].Value == null)
                    {
                        com.Parameters[i].Value = DBNull.Value;
                    }
                }
                using (var conn = new SqlConnection(connectionString))
                {
                    com.Connection = conn;
                    com.CommandType = CommandType.StoredProcedure;

                    SqlDataAdapter da = new SqlDataAdapter(com);

                    da.Fill(dt);
                }
            }
            catch (Exception exx)
            {
                try
                {
                    StringBuilder callDefinition = new StringBuilder();
                    callDefinition.Append(string.Format("exec {0} ", com.CommandText));

                    for (int i = 0; i < com.Parameters.Count; i++)
                    {
                        callDefinition.Append(string.Format("{0}='{1}',", com.Parameters[i].ParameterName, com.Parameters[i].Value));
                    }

                    string finalCallDefinition = callDefinition.ToString().TrimEnd(',');

                    SqlCommand comL = new SqlCommand("InsertSpException", new SqlConnection(connectionString));
                    comL.CommandType = CommandType.StoredProcedure;
                    comL.Parameters.AddWithValue("@SpCallDef", finalCallDefinition);
                    comL.Parameters.AddWithValue("@ExceptionDetails", exx.ToString());

                    if (comL.Connection.State != ConnectionState.Open)
                        comL.Connection.Open();
                    comL.ExecuteNonQuery();
                    comL.Connection.Close();


                }
                catch (Exception)
                {
                }

                throw exx;
            }



            return dt;
        }

        public static DataTable GetDataTableBySpFromLiveServer(SqlCommand com)
        {
            DataTable dt = new DataTable();

            try
            {
                if (String.IsNullOrEmpty(conStrLiveServer))
                {
                    throw new Exception("User With these Credential Not Allowed to SyncUp or Sync Down.");
                }
                for (int i = 0; i < com.Parameters.Count; i++)
                {
                    if (com.Parameters[i].Value == null)
                    {
                        com.Parameters[i].Value = DBNull.Value;
                    }
                }
                using (var conn = new SqlConnection(conStrLiveServer))
                {
                    com.Connection = conn;
                    com.CommandType = CommandType.StoredProcedure;

                    SqlDataAdapter da = new SqlDataAdapter(com);

                    da.Fill(dt);
                }
            }
            catch (Exception exx)
            {
                try
                {
                    StringBuilder callDefinition = new StringBuilder();
                    callDefinition.Append(string.Format("exec {0} ", com.CommandText));

                    for (int i = 0; i < com.Parameters.Count; i++)
                    {
                        callDefinition.Append(string.Format("{0}='{1}',", com.Parameters[i].ParameterName, com.Parameters[i].Value));
                    }

                    string finalCallDefinition = callDefinition.ToString().TrimEnd(',');

                    SqlCommand comL = new SqlCommand("InsertSpException", new SqlConnection(conStrLiveServer));
                    comL.CommandType = CommandType.StoredProcedure;
                    comL.Parameters.AddWithValue("@SpCallDef", finalCallDefinition);
                    comL.Parameters.AddWithValue("@ExceptionDetails", exx.ToString());

                    if (comL.Connection.State != ConnectionState.Open)
                        comL.Connection.Open();
                    comL.ExecuteNonQuery();
                    comL.Connection.Close();


                }
                catch (Exception)
                {
                }

                throw exx;
            }



            return dt;
        }

        public static string PostSqlForLiveServer(string sql, Dictionary<string, object> parameters)
        {
            try
            {
                if (String.IsNullOrEmpty(conStrLiveServer))
                {
                    throw new Exception("User With these Credential Not Allowed to SyncUp or Sync Down.");
                }
                using (var conn = new SqlConnection(conStrLiveServer))
                {
                    var cmd = new SqlCommand();
                    cmd.Connection = conn;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.CommandText = sql;
                    if (cmd.Connection.State != ConnectionState.Open)
                        cmd.Connection.Open();
                    if (parameters != null)
                    {
                        foreach (KeyValuePair<string, object> param in parameters)
                        {
                            DbParameter dbParameter = cmd.CreateParameter();
                            dbParameter.ParameterName = param.Key;
                            dbParameter.Value = param.Value;
                            cmd.Parameters.Add(dbParameter);
                        }
                    }
                    cmd.CommandTimeout = 200000;
                    string typeNo = cmd.ExecuteScalar().ToString();
                    if (cmd.Connection.State != ConnectionState.Closed)
                        cmd.Connection.Close();

                    return typeNo;
                }
            }
            catch (Exception)
            {

                throw;
            }
        }

    }
}