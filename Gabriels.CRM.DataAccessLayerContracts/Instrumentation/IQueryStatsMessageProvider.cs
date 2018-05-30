using System.Collections;

namespace Gabriels.CRM.DataAccessLayerContracts.Instrumentation
{
	public interface IQueryStatsMessageProvider
	{

		string GetStatsMessage(string sql, object parameters);

		string GetStatsMessage(string sql, object parameters, IDictionary stats);
	}
}
