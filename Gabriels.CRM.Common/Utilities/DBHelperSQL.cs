using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;

namespace Gabriels.CRM.LeadCore.Utilities
{
	public static class DbHelperSQL
	{
		public static string ConnectionString { get; set; }

		public static SqlDataReader RunProcedure(string storedProcedureName, IDataParameter[] parameters)
		{
			var connection = new SqlConnection(ConnectionString);
			connection.Open();
			var command = BuildQueryCommand(connection, storedProcedureName, parameters);
			command.CommandType = CommandType.StoredProcedure;
			//TODO - Refactor ConfigurationManager.AppSettings usage: This needs to be moved in a Configuration Provider => see CRMListingsSqlConfigurationProvider as example
			command.CommandTimeout = int.Parse(ConfigurationManager.AppSettings["SqlTimeout"]);
			var returnReader = command.ExecuteReader(CommandBehavior.CloseConnection);
			return returnReader;
		}

		public static DataSet RunProcedure(string storedProcedureName, IDataParameter[] parameters, string tableName,
			string connectionStringOverride = null)
		{
			string connectionString = string.IsNullOrEmpty(connectionStringOverride)
				? ConnectionString
				: connectionStringOverride;
			using (var connection = new SqlConnection(connectionString))
			{
				var dataSet = new DataSet();
				connection.Open();
				var sqlDataAdapter = new SqlDataAdapter
				{
					SelectCommand = BuildQueryCommand(connection, storedProcedureName, parameters)
				};
				sqlDataAdapter.SelectCommand.CommandTimeout = int.Parse(ConfigurationManager.AppSettings["SqlTimeout"]);
				sqlDataAdapter.Fill(dataSet);
				sqlDataAdapter.Dispose();
				connection.Close();
				return dataSet;
			}
		}

		private static SqlCommand BuildQueryCommand(SqlConnection sqlConnection, string storedProcedureName,
			IEnumerable<IDataParameter> parameters)
		{
			var command = new SqlCommand(storedProcedureName, sqlConnection)
			{
				CommandType = CommandType.StoredProcedure
			};
			foreach (var parameter in parameters.Where(parameter => parameter != null))
			{
				if ((parameter.Direction == ParameterDirection.InputOutput ||
				     parameter.Direction == ParameterDirection.Input) &&
				    parameter.Value == null)
				{
					parameter.Value = DBNull.Value;
				}

				command.Parameters.Add(parameter);
			}

			return command;
		}

		public static int RunProcedure(string storedProcedureName, IDataParameter[] parameters, out int rowsAffected,
			string connectionStringOverride = null)
		{
			string connectionString = string.IsNullOrEmpty(connectionStringOverride)
				? ConnectionString
				: connectionStringOverride;
			using (var connection = new SqlConnection(connectionString))
			{
				connection.Open();
				var command = BuildIntCommand(connection, storedProcedureName, parameters);
				rowsAffected = command.ExecuteNonQuery();
				var result = (int) command.Parameters["ReturnValue"].Value;
				//connection.Close();
				return result;
			}
		}

		private static SqlCommand BuildIntCommand(SqlConnection sqlConnection, string storedProcedureName,
			IEnumerable<IDataParameter> parameters)
		{
			var command = BuildQueryCommand(sqlConnection, storedProcedureName, parameters);
			command.Parameters.Add(new SqlParameter("ReturnValue", SqlDbType.Int, 4, ParameterDirection.ReturnValue,
				false, 0, 0, string.Empty, DataRowVersion.Default, null));
			return command;
		}
	}
}
