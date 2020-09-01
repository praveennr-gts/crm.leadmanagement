using System;
using System.Collections.Generic;
using System.Data;
using System.Threading;
using System.Threading.Tasks;

namespace Gabriels.CRM.DataAccessLayer.Base.Contracts
{
	public interface ISqlDataAccessLayer
	{
		T QueryFirstOrDefault<T>(string sql, object parameters = null, CommandType commandType = CommandType.StoredProcedure, bool logInfo = true);
		Task<T> QueryFirstOrDefaultAsync<T>(string sql, object parameters = null, CommandType commandType = CommandType.StoredProcedure, bool logInfo = true);
		Task<IEnumerable<T>> QueryAsync<T>(string sql, object parameters = null, CommandType commandType = CommandType.StoredProcedure, CancellationToken cancellationToken = default(CancellationToken), bool logInfo = true);
		Task<Tuple<IEnumerable<T1>, IEnumerable<T2>>> QueryMultipleAsync<T1, T2>(string sql, object parameters = null, CommandType commandType = CommandType.StoredProcedure, bool logInfo = true);
		Task<Tuple<IEnumerable<T1>, IEnumerable<T2>, IEnumerable<T3>>> QueryMultipleAsync<T1, T2, T3>(string sql, object parameters = null, CommandType commandType = CommandType.StoredProcedure, bool logInfo = true);
		Task<Tuple<IEnumerable<T1>, IEnumerable<T2>, IEnumerable<T3>, IEnumerable<T4>>> QueryMultipleAsync<T1, T2, T3, T4>(string sql, object parameters = null, CommandType commandType = CommandType.StoredProcedure, bool logInfo = true);
		Task<Tuple<IEnumerable<T1>, IEnumerable<T2>, IEnumerable<T3>, IEnumerable<T4>, IEnumerable<T5>>> QueryMultipleAsync<T1, T2, T3, T4, T5>(string sql, object parameters = null, CommandType commandType = CommandType.StoredProcedure, bool logInfo = true);
		Task<Tuple<IEnumerable<T1>, IEnumerable<T2>, IEnumerable<T3>, IEnumerable<T4>, IEnumerable<T5>, IEnumerable<T6>>> QueryMultipleAsync<T1, T2, T3, T4, T5, T6>(string sql, object parameters = null, CommandType commandType = CommandType.StoredProcedure, bool logInfo = true);
		Task<Tuple<IEnumerable<T1>, IEnumerable<T2>, IEnumerable<T3>, IEnumerable<T4>, IEnumerable<T5>, IEnumerable<T6>, IEnumerable<T7>>> QueryMultipleAsync<T1, T2, T3, T4, T5, T6, T7>(string sql, object parameters = null, CommandType commandType = CommandType.StoredProcedure, bool logInfo = true);
		Task<Tuple<IEnumerable<T1>, IEnumerable<T2>, IEnumerable<T3>, IEnumerable<T4>, IEnumerable<T5>, IEnumerable<T6>, Tuple<IEnumerable<T7>, IEnumerable<T8>>>> QueryMultipleAsync<T1, T2, T3, T4, T5, T6, T7, T8>(string sql, object parameters = null, CommandType commandType = CommandType.StoredProcedure, bool logInfo = true);
		Task<int> ExecuteAsync(string sql, object parameters = null, CommandType commandType = CommandType.StoredProcedure, bool logInfo = true);
	}
}