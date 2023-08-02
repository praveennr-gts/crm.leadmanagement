using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Media.Media3D;
using Dapper;
using Gabriels.CRM.Common.Logging;
using Gabriels.CRM.DataAccessLayer.Base.Contracts;

namespace Gabriels.CRM.DataAccessLayer.Base
{
	abstract partial class BaseDataAccessLayer : ISqlDataAccessLayer
	{
		public T QueryFirstOrDefault<T>(string sql, object parameters = null, CommandType commandType = CommandType.StoredProcedure)
		{
			T result;

			using (var connection = new SqlConnection(SqlConfigurationProvider.ConnectionString))
			{
				connection.StatisticsEnabled = true;

				connection.Open();

				try
				{
					result = connection.QueryFirstOrDefault<T>(sql, parameters, null, SqlConfigurationProvider.SqlTimeout, commandType);
				}
				catch (Exception ex)
				{
					throw new CRMException(QueryStatsMessageProvider.GetStatsMessage(sql, parameters), ex);
				}

				ExceptionLogger.LogInfo(new CRMException(QueryStatsMessageProvider.GetStatsMessage(sql, parameters, connection.RetrieveStatistics())));
			}
			return result;
		}

		public async Task<T> QueryFirstOrDefaultAsync<T>(string sql, object parameters = null, CommandType commandType = CommandType.StoredProcedure)
		{
			T result;

			using (var connection = new SqlConnection(SqlConfigurationProvider.ConnectionString))
			{
				connection.StatisticsEnabled = true;

				await connection.OpenAsync();

				try
				{
					result = await connection.QueryFirstOrDefaultAsync<T>(sql, parameters, null, SqlConfigurationProvider.SqlTimeout, commandType);
				}
				catch (Exception ex)
				{
					throw new CRMException(QueryStatsMessageProvider.GetStatsMessage(sql, parameters), ex);
				}

				ExceptionLogger.LogInfo(new CRMException(QueryStatsMessageProvider.GetStatsMessage(sql, parameters, connection.RetrieveStatistics())));
			}
			return result;
		}

        public async Task<T> QueryFirstOrDefaultAsync<T>(string sql, int sqlTimeout, object parameters = null, CommandType commandType = CommandType.StoredProcedure)
        {
			if (sqlTimeout <= 0)
			{
				sqlTimeout = SqlConfigurationProvider.SqlTimeout;
            }

            T result;

            using (var connection = new SqlConnection(SqlConfigurationProvider.ConnectionString))
            {
                connection.StatisticsEnabled = true;

                await connection.OpenAsync();

                try
                {
                    result = await connection.QueryFirstOrDefaultAsync<T>(sql, parameters, null, sqlTimeout, commandType);
                }
                catch (Exception ex)
                {
                    throw new CRMException(QueryStatsMessageProvider.GetStatsMessage(sql, parameters), ex);
                }

                ExceptionLogger.LogInfo(new CRMException(QueryStatsMessageProvider.GetStatsMessage(sql, parameters, connection.RetrieveStatistics())));
            }
            return result;
        }

        public async Task<IList<dynamic>> QueryAsync(string sql, object parameters = null, CommandType commandType = CommandType.StoredProcedure)
		{
			dynamic result;

			using (var connection = new SqlConnection(SqlConfigurationProvider.ConnectionString))
			{
				connection.StatisticsEnabled = true;

				await connection.OpenAsync();

				try
				{
					result = await connection.QueryAsync(sql, parameters, null, SqlConfigurationProvider.SqlTimeout, commandType);
				}
				catch (Exception ex)
				{
					throw new CRMException(QueryStatsMessageProvider.GetStatsMessage(sql, parameters), ex);
				}

				ExceptionLogger.LogInfo(new CRMException(QueryStatsMessageProvider.GetStatsMessage(sql, parameters, connection.RetrieveStatistics())));
			}

			return result;
		}

		public async Task<IEnumerable<T>> QueryAsync<T>(string sql, object parameters = null, CommandType commandType = CommandType.StoredProcedure, CancellationToken cancellationToken = default(CancellationToken))
		{
			IEnumerable<T> result;

			using (var connection = new SqlConnection(SqlConfigurationProvider.ConnectionString))
			{
				connection.StatisticsEnabled = true;

				await connection.OpenAsync();

				try
				{
					result = await connection.QueryAsync<T>(new CommandDefinition(sql, parameters, null, SqlConfigurationProvider.SqlTimeout, commandType, cancellationToken: cancellationToken));
				}
				catch (Exception ex)
				{
					throw new CRMException(QueryStatsMessageProvider.GetStatsMessage(sql, parameters), ex);
				}

				ExceptionLogger.LogInfo(new CRMException(QueryStatsMessageProvider.GetStatsMessage(sql, parameters, connection.RetrieveStatistics())));
			}
			return result;
		}

		public async Task<Tuple<IEnumerable<T1>, IEnumerable<T2>>> QueryMultipleAsync<T1, T2>(string sql, object parameters = null, CommandType commandType = CommandType.StoredProcedure)
		{
			IEnumerable<T1> result1;
			IEnumerable<T2> result2;


			using (var connection = new SqlConnection(SqlConfigurationProvider.ConnectionString))
			{
				connection.StatisticsEnabled = true;

				await connection.OpenAsync();

				try
				{
					using (var resultSets = await connection.QueryMultipleAsync(sql, parameters, null, SqlConfigurationProvider.SqlTimeout, commandType))
					{
						result1 = await resultSets.ReadAsync<T1>();
						result2 = await resultSets.ReadAsync<T2>();
					}
				}
				catch (Exception ex)
				{
					throw new CRMException(QueryStatsMessageProvider.GetStatsMessage(sql, parameters), ex);
				}

				ExceptionLogger.LogInfo(new CRMException(QueryStatsMessageProvider.GetStatsMessage(sql, parameters, connection.RetrieveStatistics())));
			}
			return new Tuple<IEnumerable<T1>, IEnumerable<T2>>(result1, result2);
		}

		public async Task<Tuple<IEnumerable<T1>, IEnumerable<T2>, IEnumerable<T3>>> QueryMultipleAsync<T1, T2, T3>(string sql, object parameters = null, CommandType commandType = CommandType.StoredProcedure)
		{
			IEnumerable<T1> result1;
			IEnumerable<T2> result2;
			IEnumerable<T3> result3;

			using (var connection = new SqlConnection(SqlConfigurationProvider.ConnectionString))
			{
				connection.StatisticsEnabled = true;

				await connection.OpenAsync();

				try
				{
					using (var resultSets = await connection.QueryMultipleAsync(sql, parameters, null, SqlConfigurationProvider.SqlTimeout, commandType))
					{
						result1 = await resultSets.ReadAsync<T1>();
						result2 = await resultSets.ReadAsync<T2>();
						result3 = await resultSets.ReadAsync<T3>();
					}
				}
				catch (Exception ex)
				{
					throw new CRMException(QueryStatsMessageProvider.GetStatsMessage(sql, parameters), ex);
				}

				ExceptionLogger.LogInfo(new CRMException(QueryStatsMessageProvider.GetStatsMessage(sql, parameters, connection.RetrieveStatistics())));
			}
			return new Tuple<IEnumerable<T1>, IEnumerable<T2>, IEnumerable<T3>>(result1, result2, result3);
		}

		public async Task<Tuple<IEnumerable<T1>, IEnumerable<T2>, IEnumerable<T3>, IEnumerable<T4>>> QueryMultipleAsync<T1, T2, T3, T4>(string sql, object parameters = null, CommandType commandType = CommandType.StoredProcedure)
		{
			IEnumerable<T1> result1;
			IEnumerable<T2> result2;
			IEnumerable<T3> result3;
			IEnumerable<T4> result4;

			using (var connection = new SqlConnection(SqlConfigurationProvider.ConnectionString))
			{
				connection.StatisticsEnabled = true;

				await connection.OpenAsync();

				try
				{
					using (var resultSets = await connection.QueryMultipleAsync(sql, parameters, null, SqlConfigurationProvider.SqlTimeout, commandType))
					{
						result1 = await resultSets.ReadAsync<T1>();
						result2 = await resultSets.ReadAsync<T2>();
						result3 = await resultSets.ReadAsync<T3>();
						result4 = await resultSets.ReadAsync<T4>();
					}
				}
				catch (Exception ex)
				{
					throw new CRMException(QueryStatsMessageProvider.GetStatsMessage(sql, parameters), ex);
				}

				ExceptionLogger.LogInfo(new CRMException(QueryStatsMessageProvider.GetStatsMessage(sql, parameters, connection.RetrieveStatistics())));
			}
			return new Tuple<IEnumerable<T1>, IEnumerable<T2>, IEnumerable<T3>, IEnumerable<T4>>(result1, result2, result3, result4);
		}

		public async Task<Tuple<IEnumerable<T1>, IEnumerable<T2>, IEnumerable<T3>, IEnumerable<T4>, IEnumerable<T5>>> QueryMultipleAsync<T1, T2, T3, T4, T5>(string sql, object parameters = null, CommandType commandType = CommandType.StoredProcedure)
		{
			IEnumerable<T1> result1;
			IEnumerable<T2> result2;
			IEnumerable<T3> result3;
			IEnumerable<T4> result4;
			IEnumerable<T5> result5;

			using (var connection = new SqlConnection(SqlConfigurationProvider.ConnectionString))
			{
				connection.StatisticsEnabled = true;

				await connection.OpenAsync();

				try
				{
					using (var resultSets = await connection.QueryMultipleAsync(sql, parameters, null, SqlConfigurationProvider.SqlTimeout, commandType))
					{
						result1 = await resultSets.ReadAsync<T1>();
						result2 = await resultSets.ReadAsync<T2>();
						result3 = await resultSets.ReadAsync<T3>();
						result4 = await resultSets.ReadAsync<T4>();
						result5 = await resultSets.ReadAsync<T5>();
					}
				}
				catch (Exception ex)
				{
					throw new CRMException(QueryStatsMessageProvider.GetStatsMessage(sql, parameters), ex);
				}

				ExceptionLogger.LogInfo(new CRMException(QueryStatsMessageProvider.GetStatsMessage(sql, parameters, connection.RetrieveStatistics())));
			}
			return new Tuple<IEnumerable<T1>, IEnumerable<T2>, IEnumerable<T3>, IEnumerable<T4>, IEnumerable<T5>>(result1, result2, result3, result4, result5);
		}

		public async Task<Tuple<IEnumerable<T1>, IEnumerable<T2>, IEnumerable<T3>, IEnumerable<T4>, IEnumerable<T5>, IEnumerable<T6>>> QueryMultipleAsync<T1, T2, T3, T4, T5, T6>(string sql, object parameters = null, CommandType commandType = CommandType.StoredProcedure)
		{
			IEnumerable<T1> result1;
			IEnumerable<T2> result2;
			IEnumerable<T3> result3;
			IEnumerable<T4> result4;
			IEnumerable<T5> result5;
			IEnumerable<T6> result6;

			using (var connection = new SqlConnection(SqlConfigurationProvider.ConnectionString))
			{
				connection.StatisticsEnabled = true;

				await connection.OpenAsync();

				try
				{
					using (var resultSets = await connection.QueryMultipleAsync(sql, parameters, null, SqlConfigurationProvider.SqlTimeout, commandType))
					{
						result1 = await resultSets.ReadAsync<T1>();
						result2 = await resultSets.ReadAsync<T2>();
						result3 = await resultSets.ReadAsync<T3>();
						result4 = await resultSets.ReadAsync<T4>();
						result5 = await resultSets.ReadAsync<T5>();
						result6 = await resultSets.ReadAsync<T6>();
					}
				}
				catch (Exception ex)
				{
					throw new CRMException(QueryStatsMessageProvider.GetStatsMessage(sql, parameters), ex);
				}

				ExceptionLogger.LogInfo(new CRMException(QueryStatsMessageProvider.GetStatsMessage(sql, parameters, connection.RetrieveStatistics())));
			}
			return new Tuple<IEnumerable<T1>, IEnumerable<T2>, IEnumerable<T3>, IEnumerable<T4>, IEnumerable<T5>, IEnumerable<T6>>(result1, result2, result3, result4, result5, result6);
		}

		public async Task<Tuple<IEnumerable<T1>, IEnumerable<T2>, IEnumerable<T3>, IEnumerable<T4>, IEnumerable<T5>, IEnumerable<T6>, IEnumerable<T7>>> QueryMultipleAsync<T1, T2, T3, T4, T5, T6, T7>(string sql, object parameters = null, CommandType commandType = CommandType.StoredProcedure)
		{
			IEnumerable<T1> result1;
			IEnumerable<T2> result2;
			IEnumerable<T3> result3;
			IEnumerable<T4> result4;
			IEnumerable<T5> result5;
			IEnumerable<T6> result6;
			IEnumerable<T7> result7;

			using (var connection = new SqlConnection(SqlConfigurationProvider.ConnectionString))
			{
				connection.StatisticsEnabled = true;

				await connection.OpenAsync();

				try
				{
					using (var resultSets = await connection.QueryMultipleAsync(sql, parameters, null, SqlConfigurationProvider.SqlTimeout, commandType))
					{
						result1 = await resultSets.ReadAsync<T1>();
						result2 = await resultSets.ReadAsync<T2>();
						result3 = await resultSets.ReadAsync<T3>();
						result4 = await resultSets.ReadAsync<T4>();
						result5 = await resultSets.ReadAsync<T5>();
						result6 = await resultSets.ReadAsync<T6>();
						result7 = await resultSets.ReadAsync<T7>();
					}
				}
				catch (Exception ex)
				{
					throw new CRMException(QueryStatsMessageProvider.GetStatsMessage(sql, parameters), ex);
				}

				ExceptionLogger.LogInfo(new CRMException(QueryStatsMessageProvider.GetStatsMessage(sql, parameters, connection.RetrieveStatistics())));
			}
			return new Tuple<IEnumerable<T1>, IEnumerable<T2>, IEnumerable<T3>, IEnumerable<T4>, IEnumerable<T5>, IEnumerable<T6>, IEnumerable<T7>>(result1, result2, result3, result4, result5, result6, result7);
		}

		public async Task<Tuple<IEnumerable<T1>, IEnumerable<T2>, IEnumerable<T3>, IEnumerable<T4>, IEnumerable<T5>, IEnumerable<T6>, Tuple<IEnumerable<T7>, IEnumerable<T8>>>> QueryMultipleAsync<T1, T2, T3, T4, T5, T6, T7, T8>(string sql, object parameters = null, CommandType commandType = CommandType.StoredProcedure)
		{
			IEnumerable<T1> result1;
			IEnumerable<T2> result2;
			IEnumerable<T3> result3;
			IEnumerable<T4> result4;
			IEnumerable<T5> result5;
			IEnumerable<T6> result6;
			IEnumerable<T7> result7;
			IEnumerable<T8> result8;

			using (var connection = new SqlConnection(SqlConfigurationProvider.ConnectionString))
			{
				connection.StatisticsEnabled = true;

				await connection.OpenAsync();

				try
				{
					using (var resultSets = await connection.QueryMultipleAsync(sql, parameters, null, SqlConfigurationProvider.SqlTimeout, commandType))
					{
						result1 = await resultSets.ReadAsync<T1>();
						result2 = await resultSets.ReadAsync<T2>();
						result3 = await resultSets.ReadAsync<T3>();
						result4 = await resultSets.ReadAsync<T4>();
						result5 = await resultSets.ReadAsync<T5>();
						result6 = await resultSets.ReadAsync<T6>();
						result7 = await resultSets.ReadAsync<T7>();
						result8 = await resultSets.ReadAsync<T8>();
					}
				}
				catch (Exception ex)
				{
					throw new CRMException(QueryStatsMessageProvider.GetStatsMessage(sql, parameters), ex);
				}

				ExceptionLogger.LogInfo(new CRMException(QueryStatsMessageProvider.GetStatsMessage(sql, parameters, connection.RetrieveStatistics())));
			}
			return new Tuple<IEnumerable<T1>, IEnumerable<T2>, IEnumerable<T3>, IEnumerable<T4>, IEnumerable<T5>, IEnumerable<T6>, Tuple<IEnumerable<T7>, IEnumerable<T8>>>(result1, result2, result3, result4, result5, result6, new Tuple<IEnumerable<T7>, IEnumerable<T8>>(result7, result8));
		}

		public async Task<int> ExecuteAsync(string sql, object parameters = null, CommandType commandType = CommandType.StoredProcedure)
		{
			using (var connection = new SqlConnection(SqlConfigurationProvider.ConnectionString))
			{
				connection.StatisticsEnabled = true;

				await connection.OpenAsync();

				int result;
				try
				{
					result = await connection.ExecuteAsync(sql, parameters, null, SqlConfigurationProvider.SqlTimeout, commandType);
				}
				catch (Exception ex)
				{
					throw new CRMException(QueryStatsMessageProvider.GetStatsMessage(sql, parameters), ex);
				}

				ExceptionLogger.LogInfo(new CRMException(QueryStatsMessageProvider.GetStatsMessage(sql, parameters, connection.RetrieveStatistics())));

				return result;
			}
		}

		public async Task<IDictionary<string, object>> QueryDictionaryAsync(string sql, object parameters = null, CommandType commandType = CommandType.StoredProcedure)
		{
			IDictionary<string, object> result;

			using (var connection = new SqlConnection(SqlConfigurationProvider.ConnectionString))
			{
				connection.StatisticsEnabled = true;

				await connection.OpenAsync();

				try
				{
					result = await connection.QueryFirstOrDefaultAsync(sql, parameters, null, SqlConfigurationProvider.SqlTimeout, commandType);
				}
				catch (Exception ex)
				{
					throw new CRMException(QueryStatsMessageProvider.GetStatsMessage(sql, parameters), ex);
				}

				ExceptionLogger.LogInfo(new CRMException(
					QueryStatsMessageProvider.GetStatsMessage(sql, parameters, connection.RetrieveStatistics())));
			}

			return result;
		}

		public async Task<IEnumerable<T>> QueryAsyncUsingDynamicParameter<T>(string sql, Dictionary<string, string> dictionary = null, CommandType commandType = CommandType.StoredProcedure, CancellationToken cancellationToken = default(CancellationToken))
		{
			IEnumerable<T> result;

			using (var connection = new SqlConnection(SqlConfigurationProvider.ConnectionString))
			{
				connection.StatisticsEnabled = true;

				await connection.OpenAsync();

				var dynamicParameters = new DynamicParameters();

				foreach (var item in dictionary)
				{
					dynamicParameters.Add("@" + item.Key, item.Value);
				}

				try
				{
					result = await connection.QueryAsync<T>(new CommandDefinition(sql, dynamicParameters, null, SqlConfigurationProvider.SqlTimeout, commandType, cancellationToken: cancellationToken));
				}
				catch (Exception ex)
				{
					throw new CRMException(QueryStatsMessageProvider.GetStatsMessage(sql, dynamicParameters), ex);
				}

				ExceptionLogger.LogInfo(new CRMException(QueryStatsMessageProvider.GetStatsMessage(sql, dynamicParameters, connection.RetrieveStatistics())));
			}
			return result;
		}
	}
}