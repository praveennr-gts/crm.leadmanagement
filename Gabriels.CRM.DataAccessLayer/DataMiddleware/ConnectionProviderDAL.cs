using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Gabriels.CRM.BusinessLayer.Entities.Enums;
using Gabriels.CRM.DataAccessLayer.Base;
using Gabriels.CRM.DataAccessLayer.Base.Configuration;
using Gabriels.CRM.DataAccessLayer.Base.Configuration.Sql;
using Gabriels.CRM.DataAccessLayer.Entities.DataMiddleware;
using Gabriels.CRM.DataAccessLayerContracts.DataMiddleware;
using Gabriels.CRM.DataAccessLayerContracts.Instrumentation;

namespace Gabriels.CRM.DataAccessLayer.DataMiddleware
{
	class ConnectionProviderDAL : BaseDataAccessLayer, IConnectionProviderDAL
	{
		public ConnectionProviderDAL(ISqlConfigurationProvider sqlConfigurationProvider, IQueryStatsMessageProvider queryStatsMessageProvider)
			: base(sqlConfigurationProvider, queryStatsMessageProvider)
		{			
		}

		public async Task<IEnumerable<ConnectionDetailsInfo>> GetAllConnectionDetailsAsync()
		{
			var result = await QueryAsync("dbo.usp_CRM_GetPipelineConnectionString");

			return result.SelectMany(row =>
			{
				var connections = new List<ConnectionDetailsInfo>();

				if (!String.IsNullOrEmpty((String)row.ConnectionString))
				{
					connections.Add(GetConnectionDetailsInfo((Int32)row.IdWebsite, PipelineType.ActiveListings, (String)row.ConnectionString));
				}
				if (!String.IsNullOrEmpty((String)row.ConnectionString_ExpiredListings))
				{
					connections.Add(GetConnectionDetailsInfo((Int32)row.IdWebsite, PipelineType.ExpiredListings, (String)row.ConnectionString_ExpiredListings));
				}
				if (!String.IsNullOrEmpty((String)row.ConnectionString_OfflineListings))
				{
					connections.Add(GetConnectionDetailsInfo((Int32)row.IdWebsite, PipelineType.OfflineListings, (String)row.ConnectionString_OfflineListings));
				}

				return connections;
			});
		}

		private ConnectionDetailsInfo GetConnectionDetailsInfo(Int32 idWebsite, PipelineType pipelineType, String connectionString)
		{
			var connectionParts = GetConnectionPartsFromString(connectionString);
			return new ConnectionDetailsInfo
			{
				IdWebsite = idWebsite,
				PipelineType = pipelineType,
				Host = connectionParts.Item1,
				Port = connectionParts.Item2
			};
		}

		private Tuple<String, UInt16> GetConnectionPartsFromString(String connectionString)
		{
			var connectionParts = connectionString.Split(':');

			return new Tuple<String, UInt16>(connectionParts[0], UInt16.Parse(connectionParts[1]));
		}
	}
}
