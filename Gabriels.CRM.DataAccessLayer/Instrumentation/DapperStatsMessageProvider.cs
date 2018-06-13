using System;
using System.Collections;
using System.Data;
using System.Reflection;
using System.Text;
using Dapper;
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
				var value = prop.GetValue(parameters);

				if (value is SqlMapper.ICustomQueryParameter)
				{
					result.AppendFormat("@{0}='({1})', ", prop.Name, GetTableValuedParameterInfo((SqlMapper.ICustomQueryParameter)prop.GetValue(parameters)));
				}
				else
				{
					if (value != null)
					{
						result.AppendFormat("@{0}='{1}', ", prop.Name, value);
					}
					else
					{
						result.AppendFormat("@{0}=null, ", prop.Name);
					}
				}
			}

			result.Replace(", ", String.Empty, result.Length - 2, 2);

			return result.ToString();
		}

		private string GetTableValuedParameterInfo(SqlMapper.ICustomQueryParameter parameter)
		{
			var result = new StringBuilder();
			var table = (DataTable)parameter.GetType().GetField("table", BindingFlags.NonPublic | BindingFlags.Instance).GetValue(parameter);

			foreach (var column in table.Columns)
			{
				result.AppendFormat(@"{0}, ", column);
			}
			result.Replace(", ", String.Empty, result.Length - 2, 2);
			result.Append(Environment.NewLine);

			foreach (DataRow row in table.Rows)
			{
				foreach (DataColumn column in table.Columns)
				{
					result.AppendFormat(@"{0}, ", row[column]);
				}
				result.Replace(", ", String.Empty, result.Length - 2, 2);
				result.Append(Environment.NewLine);
			}
			return result.ToString();
		}

	}
}
