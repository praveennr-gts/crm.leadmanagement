using System;
using System.Collections;
using System.Text;
using Gabriels.CRM.DataAccessLayerContracts.Instrumentation;

namespace Gabriels.CRM.DataAccessLayer.Instrumentation
{
	class DapperStatsMessageProvider : IQueryStatsMessageProvider
	{
		public string GetStatsMessage(string sql, object parameters)
		{
			var result = new StringBuilder();

			result.AppendFormat(@"
								  SQL: {0}
								  Parameters: {1}"
								  , sql, GetParametersInfo(parameters));

			return result.ToString();
		}

		public string GetStatsMessage(string sql, object parameters, IDictionary stats)
		{
			var result = new StringBuilder();

			result.AppendFormat(@"
								  SQL: {0}
								  Parameters: {1}
								  ExecutionTime: {2}
								  NetworkServerTime: {3}
								  BytesSent: {4}
								  BytesReceived: {5}
								  SelectRows: {6}
								  ElaspedTime: {7}"
								  , sql, GetParametersInfo(parameters), stats["ExecutionTime"], stats["NetworkServerTime"], stats["BytesSent"], stats["BytesReceived"], stats["SelectRows"], (long)stats["ConnectionTime"]);

			return result.ToString();
		}

		private string GetParametersInfo(object parameters)
		{
			if (parameters == null) return string.Empty;
			
			var result = new StringBuilder();
			
			var props = parameters.GetType().GetProperties();
			foreach (var prop in props)
			{
				result.AppendFormat("@{0}='{1}', ", prop.Name, prop.GetValue(parameters));
			}

			if (result.Length > 0)
			{
				result.Replace(", ", String.Empty, result.Length - 2, 2);
			}

			return result.ToString();
		}
	}
}
