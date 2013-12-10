using System;
using System.Collections;
using System.Data;
using System.Data.SqlClient;
using System.Collections.Generic;
using System.Text.RegularExpressions;
using Gabriels.CRM.LeadCore.Exceptions;

namespace Gabriels.CRM.LeadCore.Utilities
{
    public static class DbHelperSQL
    {

        public static string ConnectionString { get; set; }

        public static bool ValidSQLParam(string Param)
        {

            //Allow all characters / digits / apostrophy / dot

            return Regex.IsMatch(Param, @"^[a-zA-Z\d'.@,]*$");

        }
        public static bool ColumnExists(string TableName, string ColumnName)
        {

            string sql = "select count(1) from syscolumns where [id]=object_id('" + TableName + "') and [name]='" + ColumnName + "'";

            object res = GetSingle(sql);

            if (res == null)
            {

                return false;

            }

            return Convert.ToInt32(res) > 0;

        }
        public static int GetMaxID(string FieldName, string TableName)
        {

            string strsql = "select max(" + FieldName + ")+1 from " + TableName;

            object obj = GetSingle(strsql);

            if (obj == null)
            {

                return 1;

            }

            else
            {

                return int.Parse(obj.ToString());

            }

        }
        public static bool Exists(string StrSql)
        {

            object obj = GetSingle(StrSql);

            int cmdresult;

            if ((Object.Equals(obj, null)) || (Object.Equals(obj, System.DBNull.Value)))
            {

                cmdresult = 0;

            }

            else
            {

                cmdresult = int.Parse(obj.ToString());

            }

            if (cmdresult == 0)
            {

                return false;

            }

            else
            {

                return true;

            }

        }
        public static bool TabExists(string TableName)
        {

            string strsql = "select count(*) from sysobjects where id = object_id(N'[" + TableName + "]') and OBJECTPROPERTY(id, N'IsUserTable') = 1";

            object obj = GetSingle(strsql);

            int cmdresult;

            if ((Object.Equals(obj, null)) || (Object.Equals(obj, System.DBNull.Value)))
            {

                cmdresult = 0;

            }

            else
            {

                cmdresult = int.Parse(obj.ToString());

            }

            if (cmdresult == 0)
            {

                return false;

            }

            else
            {

                return true;

            }

        }
        public static bool Exists(string StrSql, params SqlParameter[] cmdParms)
        {

            object obj = GetSingle(StrSql, cmdParms);

            int cmdresult;

            if ((Object.Equals(obj, null)) || (Object.Equals(obj, System.DBNull.Value)))
            {

                cmdresult = 0;

            }

            else
            {

                cmdresult = int.Parse(obj.ToString());

            }

            if (cmdresult == 0)
            {

                return false;

            }

            else
            {

                return true;

            }

        }
        public static int ExecuteSql(string SQLString)
        {

            using (SqlConnection connection = new SqlConnection(ConnectionString))
            {

                using (SqlCommand cmd = new SqlCommand(SQLString, connection))
                {

                    try
                    {

                        connection.Open();

                        int rows = cmd.ExecuteNonQuery();

                        return rows;

                    }

                    catch (System.Data.SqlClient.SqlException e)
                    {

                        connection.Close();

                        throw e;

                    }

                }

            }

        }
        public static int ExecuteSqlByTime(string SQLString, int Times)
        {

            using (SqlConnection connection = new SqlConnection(ConnectionString))
            {

                using (SqlCommand cmd = new SqlCommand(SQLString, connection))
                {

                    try
                    {

                        connection.Open();

                        cmd.CommandTimeout = Times;

                        int rows = cmd.ExecuteNonQuery();

                        return rows;

                    }

                    catch (System.Data.SqlClient.SqlException e)
                    {

                        connection.Close();

                        throw e;

                    }

                }

            }

        }
        public static int ExecuteSqlTran(List<String> SQLStringList)
        {

            using (SqlConnection conn = new SqlConnection(ConnectionString))
            {

                conn.Open();

                SqlCommand cmd = new SqlCommand();

                cmd.Connection = conn;

                SqlTransaction tx = conn.BeginTransaction();

                cmd.Transaction = tx;

                try
                {

                    int count = 0;

                    for (int n = 0; n < SQLStringList.Count; n++)
                    {

                        string strsql = SQLStringList[n];

                        if (strsql.Trim().Length > 1)
                        {

                            cmd.CommandText = strsql;

                            count += cmd.ExecuteNonQuery();

                        }

                    }

                    tx.Commit();

                    return count;

                }

                catch
                {

                    tx.Rollback();

                    return 0;

                }

            }

        }
        public static int ExecuteSql(string SQLString, string content)
        {

            using (SqlConnection connection = new SqlConnection(ConnectionString))
            {

                SqlCommand cmd = new SqlCommand(SQLString, connection);

                System.Data.SqlClient.SqlParameter myParameter = new System.Data.SqlClient.SqlParameter("@content", SqlDbType.NText);

                myParameter.Value = content;

                cmd.Parameters.Add(myParameter);

                try
                {

                    connection.Open();

                    int rows = cmd.ExecuteNonQuery();

                    return rows;

                }

                catch (System.Data.SqlClient.SqlException e)
                {

                    throw e;

                }

                finally
                {

                    cmd.Dispose();

                    connection.Close();

                }

            }

        }
        public static object ExecuteSqlGet(string SQLString, string content)
        {

            using (SqlConnection connection = new SqlConnection(ConnectionString))
            {

                SqlCommand cmd = new SqlCommand(SQLString, connection);

                System.Data.SqlClient.SqlParameter myParameter = new System.Data.SqlClient.SqlParameter("@content", SqlDbType.NText);

                myParameter.Value = content;

                cmd.Parameters.Add(myParameter);

                try
                {

                    connection.Open();

                    object obj = cmd.ExecuteScalar();

                    if ((Object.Equals(obj, null)) || (Object.Equals(obj, System.DBNull.Value)))
                    {

                        return null;

                    }

                    else
                    {

                        return obj;

                    }

                }

                catch (System.Data.SqlClient.SqlException e)
                {

                    throw e;

                }

                finally
                {

                    cmd.Dispose();

                    connection.Close();

                }

            }

        }
        public static int ExecuteSqlInsertImg(string StrSQL, byte[] fs)
        {

            using (SqlConnection connection = new SqlConnection(ConnectionString))
            {

                SqlCommand cmd = new SqlCommand(StrSQL, connection);

                System.Data.SqlClient.SqlParameter myParameter = new System.Data.SqlClient.SqlParameter("@fs", SqlDbType.Image);

                myParameter.Value = fs;

                cmd.Parameters.Add(myParameter);

                try
                {

                    connection.Open();

                    int rows = cmd.ExecuteNonQuery();

                    return rows;

                }

                catch (System.Data.SqlClient.SqlException e)
                {

                    throw e;

                }

                finally
                {

                    cmd.Dispose();

                    connection.Close();

                }

            }

        }
        public static object GetSingle(string SQLString)
        {

            using (SqlConnection connection = new SqlConnection(ConnectionString))
            {

                using (SqlCommand cmd = new SqlCommand(SQLString, connection))
                {

                    try
                    {

                        connection.Open();

                        object obj = cmd.ExecuteScalar();

                        if ((Object.Equals(obj, null)) || (Object.Equals(obj, System.DBNull.Value)))
                        {

                            return null;

                        }

                        else
                        {

                            return obj;

                        }

                    }

                    catch (System.Data.SqlClient.SqlException e)
                    {

                        connection.Close();

                        throw e;

                    }

                }

            }

        }
        public static object GetSingle(string SQLString, int Times)
        {

            using (SqlConnection connection = new SqlConnection(ConnectionString))
            {

                using (SqlCommand cmd = new SqlCommand(SQLString, connection))
                {

                    try
                    {

                        connection.Open();

                        cmd.CommandTimeout = Times;

                        object obj = cmd.ExecuteScalar();

                        if ((Object.Equals(obj, null)) || (Object.Equals(obj, System.DBNull.Value)))
                        {

                            return null;

                        }

                        else
                        {

                            return obj;

                        }

                    }

                    catch (System.Data.SqlClient.SqlException e)
                    {

                        connection.Close();

                        throw e;

                    }

                }

            }

        }
        public static SqlDataReader ExecuteReader(string StrSQL)
        {

            SqlConnection connection = new SqlConnection(ConnectionString);

            SqlCommand cmd = new SqlCommand(StrSQL, connection);

            try
            {

                connection.Open();

                SqlDataReader myReader = cmd.ExecuteReader(CommandBehavior.CloseConnection);

                return myReader;

            }

            catch (System.Data.SqlClient.SqlException e)
            {

                throw e;

            }



        }
        public static DataSet Query(string SQLString)
        {

            using (SqlConnection connection = new SqlConnection(ConnectionString))
            {

                DataSet ds = new DataSet();

                try
                {

                    connection.Open();

                    SqlDataAdapter command = new SqlDataAdapter(SQLString, connection);

                    command.Fill(ds, "ds");

                }

                catch (System.Data.SqlClient.SqlException ex)
                {

                    throw new Exception(ex.Message);

                }

                return ds;

            }

        }
        public static DataSet Query(string SQLString, int Times)
        {

            using (SqlConnection connection = new SqlConnection(ConnectionString))
            {

                DataSet ds = new DataSet();

                try
                {

                    connection.Open();

                    SqlDataAdapter command = new SqlDataAdapter(SQLString, connection);

                    command.SelectCommand.CommandTimeout = Times;

                    command.Fill(ds, "ds");

                }

                catch (System.Data.SqlClient.SqlException ex)
                {

                    throw new Exception(ex.Message);

                }

                return ds;

            }

        }
        public static int ExecuteSql(string SQLString, params SqlParameter[] cmdParms)
        {

            using (SqlConnection connection = new SqlConnection(ConnectionString))
            {

                using (SqlCommand cmd = new SqlCommand())
                {

                    try
                    {

                        PrepareCommand(cmd, connection, null, SQLString, cmdParms);

                        int rows = cmd.ExecuteNonQuery();

                        cmd.Parameters.Clear();

                        return rows;

                    }

                    catch (System.Data.SqlClient.SqlException e)
                    {

                        throw e;

                    }

                }

            }

        }
        public static void ExecuteSqlTran(Hashtable SQLStringList)
        {

            using (SqlConnection conn = new SqlConnection(ConnectionString))
            {

                conn.Open();

                using (SqlTransaction trans = conn.BeginTransaction())
                {

                    SqlCommand cmd = new SqlCommand();

                    try
                    {

                        foreach (DictionaryEntry myDE in SQLStringList)
                        {

                            string cmdText = myDE.Key.ToString();

                            SqlParameter[] cmdParms = (SqlParameter[])myDE.Value;

                            PrepareCommand(cmd, conn, trans, cmdText, cmdParms);

                            int val = cmd.ExecuteNonQuery();

                            cmd.Parameters.Clear();

                        }

                        trans.Commit();

                    }

                    catch
                    {

                        trans.Rollback();

                        throw;

                    }

                }

            }

        }
        public static void ExecuteSqlTranWithIndentity(Hashtable SQLStringList)
        {

            using (SqlConnection conn = new SqlConnection(ConnectionString))
            {

                conn.Open();

                using (SqlTransaction trans = conn.BeginTransaction())
                {

                    SqlCommand cmd = new SqlCommand();

                    try
                    {

                        int indentity = 0;

                        foreach (DictionaryEntry myDE in SQLStringList)
                        {

                            string cmdText = myDE.Key.ToString();

                            SqlParameter[] cmdParms = (SqlParameter[])myDE.Value;

                            foreach (SqlParameter q in cmdParms)
                            {

                                if (q.Direction == ParameterDirection.InputOutput)
                                {

                                    q.Value = indentity;

                                }

                            }

                            PrepareCommand(cmd, conn, trans, cmdText, cmdParms);

                            int val = cmd.ExecuteNonQuery();

                            foreach (SqlParameter q in cmdParms)
                            {

                                if (q.Direction == ParameterDirection.Output)
                                {

                                    indentity = Convert.ToInt32(q.Value);

                                }

                            }

                            cmd.Parameters.Clear();

                        }

                        trans.Commit();

                    }

                    catch
                    {

                        trans.Rollback();

                        throw;

                    }

                }

            }

        }
        public static object GetSingle(string SQLString, params SqlParameter[] cmdParms)
        {

            using (SqlConnection connection = new SqlConnection(ConnectionString))
            {

                using (SqlCommand cmd = new SqlCommand())
                {

                    try
                    {

                        PrepareCommand(cmd, connection, null, SQLString, cmdParms);

                        object obj = cmd.ExecuteScalar();

                        cmd.Parameters.Clear();

                        if ((Object.Equals(obj, null)) || (Object.Equals(obj, System.DBNull.Value)))
                        {

                            return null;

                        }

                        else
                        {

                            return obj;

                        }

                    }

                    catch (System.Data.SqlClient.SqlException e)
                    {

                        throw e;

                    }

                }

            }

        }
        public static SqlDataReader ExecuteReader(string SQLString, params SqlParameter[] cmdParms)
        {

            SqlConnection connection = new SqlConnection(ConnectionString);

            SqlCommand cmd = new SqlCommand();

            try
            {

                PrepareCommand(cmd, connection, null, SQLString, cmdParms);

                SqlDataReader myReader = cmd.ExecuteReader(CommandBehavior.CloseConnection);

                cmd.Parameters.Clear();

                return myReader;

            }

            catch (System.Data.SqlClient.SqlException e)
            {

                throw e;

            }

        }
        public static DataSet Query(string SQLString, params SqlParameter[] cmdParms)
        {

            using (SqlConnection connection = new SqlConnection(ConnectionString))
            {

                SqlCommand cmd = new SqlCommand();

                PrepareCommand(cmd, connection, null, SQLString, cmdParms);

                using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                {

                    DataSet ds = new DataSet();

                    try
                    {

                        da.Fill(ds, "ds");

                        cmd.Parameters.Clear();

                    }

                    catch (System.Data.SqlClient.SqlException ex)
                    {

                        throw new Exception(ex.Message);

                    }

                    return ds;

                }

            }

        }
        private static void PrepareCommand(SqlCommand CMD, SqlConnection Conn, SqlTransaction Trans, string CMDText, SqlParameter[] CMDParms)
        {

            if (Conn.State != ConnectionState.Open)

                Conn.Open();

            CMD.Connection = Conn;

            CMD.CommandText = CMDText;

            if (Trans != null)

                CMD.Transaction = Trans;

            CMD.CommandType = CommandType.Text;

            if (CMDParms != null)
            {





                foreach (SqlParameter parameter in CMDParms)
                {

                    if ((parameter.Direction == ParameterDirection.InputOutput || parameter.Direction == ParameterDirection.Input) &&

                        (parameter.Value == null))
                    {

                        parameter.Value = DBNull.Value;

                    }

                    CMD.Parameters.Add(parameter);

                }

            }

        }

        public static SqlDataReader RunProcedure(string StoredProcName, IDataParameter[] Parameters)
        {

            SqlConnection connection = new SqlConnection(ConnectionString);
            SqlDataReader returnReader;
            connection.Open();
            SqlCommand command = BuildQueryCommand(connection, StoredProcName, Parameters);
            command.CommandType = CommandType.StoredProcedure;
            returnReader = command.ExecuteReader(CommandBehavior.CloseConnection);
            return returnReader;

        }

        public static DataSet RunProcedure(string StoredProcName, IDataParameter[] Parameters, string TableName)
        {

            using (SqlConnection connection = new SqlConnection(ConnectionString))
            {

                DataSet dataSet = new DataSet();

                connection.Open();

                SqlDataAdapter sqlDA = new SqlDataAdapter();

                sqlDA.SelectCommand = BuildQueryCommand(connection, StoredProcName, Parameters);

                sqlDA.Fill(dataSet);

                connection.Close();

                return dataSet;

            }

        }

        public static DataSet RunProcedure(string StoredProcName, IDataParameter[] Parameters, string TableName, int Times)
        {

            using (SqlConnection connection = new SqlConnection(ConnectionString))
            {

                DataSet dataSet = new DataSet();

                connection.Open();

                SqlDataAdapter sqlDA = new SqlDataAdapter();

                sqlDA.SelectCommand = BuildQueryCommand(connection, StoredProcName, Parameters);

                sqlDA.SelectCommand.CommandTimeout = Times;

                sqlDA.Fill(dataSet, TableName);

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

                        (parameter.Value == null))
                    {

                        parameter.Value = DBNull.Value;

                    }

                    command.Parameters.Add(parameter);

                }

            }



            return command;

        }



        public static int RunProcedure(string StoredProcName, IDataParameter[] Parameters, out int RowsAffected)
        {

            using (SqlConnection connection = new SqlConnection(ConnectionString))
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





