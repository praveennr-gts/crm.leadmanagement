using System;
using System.Collections;
using System.Data;
using System.Data.SqlClient;
using System.Collections.Generic;
using System.Text.RegularExpressions;
using System.Configuration;

namespace Gabriels.CRM.LeadCore.Utilities
{
    public static class DbHelperSQL
    {
        public static string ConnectionString { get; set; }

        public static SqlDataReader RunProcedure(string StoredProcName, IDataParameter[] Parameters)
        {
            SqlConnection connection = new SqlConnection(ConnectionString);
            SqlDataReader returnReader;
            connection.Open();
            SqlCommand command = BuildQueryCommand(connection, StoredProcName, Parameters);
            command.CommandType = CommandType.StoredProcedure;
			command.CommandTimeout = int.Parse(ConfigurationManager.AppSettings["SqlTimeout"]);
			returnReader = command.ExecuteReader(CommandBehavior.CloseConnection);
            return returnReader;
        }

        public static DataSet RunProcedure(string StoredProcName, IDataParameter[] Parameters, string TableName, string ConnectionStringOverride = null)
        {
            string connectionString = String.IsNullOrEmpty(ConnectionStringOverride)
                                          ? ConnectionString
                                          : ConnectionStringOverride;
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                DataSet dataSet = new DataSet();
                connection.Open();
                SqlDataAdapter sqlDA = new SqlDataAdapter();
                sqlDA.SelectCommand = BuildQueryCommand(connection, StoredProcName, Parameters);
				sqlDA.SelectCommand.CommandTimeout = int.Parse(ConfigurationManager.AppSettings["SqlTimeout"]);
				sqlDA.Fill(dataSet);
                connection.Close();
                return dataSet;
           }
        }
       
        private static SqlCommand BuildQueryCommand(SqlConnection Connection, string StoredProcName, IDataParameter[] Parameters)
        {
            SqlCommand command = new SqlCommand(StoredProcName, Connection);
            command.CommandType = CommandType.StoredProcedure;
            foreach (SqlParameter parameter in Parameters)
            {
                if (parameter != null)
                {
                    if ((parameter.Direction == ParameterDirection.InputOutput || parameter.Direction == ParameterDirection.Input) &&
                        (parameter.Value == null)){
                        parameter.Value = DBNull.Value;
                    }
                    command.Parameters.Add(parameter);
                }
            }
            return command;
        }
        public static int RunProcedure(string StoredProcName, IDataParameter[] Parameters, out int RowsAffected, string ConnectionStringOverride = null)
        {
            string connectionString = String.IsNullOrEmpty(ConnectionStringOverride)
                                        ? ConnectionString
                                        : ConnectionStringOverride;
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                int result;
                connection.Open();
                SqlCommand command = BuildIntCommand(connection, StoredProcName, Parameters);
                RowsAffected = command.ExecuteNonQuery();
                result = (int)command.Parameters["ReturnValue"].Value;
                //Connection.Close();
                return result;
            }
        }
        private static SqlCommand BuildIntCommand(SqlConnection Connection, string StoredProcName, IDataParameter[] Parameters)
        {
            SqlCommand command = BuildQueryCommand(Connection, StoredProcName, Parameters);
            command.Parameters.Add(new SqlParameter("ReturnValue",
                SqlDbType.Int, 4, ParameterDirection.ReturnValue,
                false, 0, 0, string.Empty, DataRowVersion.Default, null));
            return command;
         }
    }
}





