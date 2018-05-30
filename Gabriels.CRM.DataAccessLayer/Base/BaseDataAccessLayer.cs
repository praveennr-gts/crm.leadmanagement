using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Threading.Tasks;
using Dapper;
using Gabriels.CRM.Common.Logging;
using Gabriels.CRM.Common.Utilities;
using Gabriels.CRM.DataAccessLayer.Instrumentation;
using Gabriels.CRM.DataAccessLayerContracts.Instrumentation;

namespace Gabriels.CRM.DataAccessLayer.Base
{
	abstract class BaseDataAccessLayer
	{
		private readonly IQueryStatsMessageProvider _queryStatsMessageProvider;

		protected BaseDataAccessLayer(IQueryStatsMessageProvider queryStatsMessageProvider)
		{
			_queryStatsMessageProvider = queryStatsMessageProvider;
		}

		protected async Task<T> QueryFirstOrDefaultAsync<T>(string sql, object parameters = null, CommandType commandType = CommandType.StoredProcedure)
		{
			T result;

			using (var connection = new SqlConnection(Configuration.CRMConnectionString))
			{
				connection.StatisticsEnabled = true;

				await connection.OpenAsync();

				try
				{
					result = await connection.QueryFirstOrDefaultAsync<T>(sql, parameters, null, Configuration.SqlTimeout, commandType);
				}
				catch (Exception ex)
				{
					throw new CRMException(_queryStatsMessageProvider.GetStatsMessage(sql, parameters), ex);
				}

				ExceptionLogger.LogInfo(new CRMException(_queryStatsMessageProvider.GetStatsMessage(sql, parameters, connection.RetrieveStatistics())));
			}
			return result;
		}

		protected async Task<IEnumerable<T>> QueryAsync<T>(string sql, object parameters = null, CommandType commandType = CommandType.StoredProcedure)
		{
			IEnumerable<T> result;

			using (var connection = new SqlConnection(Configuration.CRMConnectionString))
			{
				connection.StatisticsEnabled = true;

				await connection.OpenAsync();

				try
				{
					result = await connection.QueryAsync<T>(sql, parameters, null, Configuration.SqlTimeout, commandType);
				}
				catch (Exception ex)
				{
					throw new CRMException(_queryStatsMessageProvider.GetStatsMessage(sql, parameters), ex);
				}

				ExceptionLogger.LogInfo(new CRMException(_queryStatsMessageProvider.GetStatsMessage(sql, parameters, connection.RetrieveStatistics())));
			}
			return result;
		}

		protected async Task ExecuteAsync(string sql, object parameters = null, CommandType commandType = CommandType.StoredProcedure)
		{
			using (var connection = new SqlConnection(Configuration.CRMConnectionString))
			{
				connection.StatisticsEnabled = true;

				await connection.OpenAsync();

				try
				{
					await connection.ExecuteAsync(sql, parameters, null, Configuration.SqlTimeout, commandType);
				}
				catch (Exception ex)
				{
					throw new CRMException(_queryStatsMessageProvider.GetStatsMessage(sql, parameters), ex);
				}

				ExceptionLogger.LogInfo(new CRMException(_queryStatsMessageProvider.GetStatsMessage(sql, parameters, connection.RetrieveStatistics())));
			}
		}
	}
}
