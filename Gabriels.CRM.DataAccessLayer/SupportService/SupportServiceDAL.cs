using Gabriels.CRM.DataAccessLayer.Base;
using Gabriels.CRM.DataAccessLayer.Entities.SupportService;
using Gabriels.CRM.DataAccessLayerContracts.Base.Configuration.ElasticSearch;
using Gabriels.CRM.DataAccessLayerContracts.Base.Configuration.Sql;
using Gabriels.CRM.DataAccessLayerContracts.Instrumentation;
using Gabriels.CRM.DataAccessLayerContracts.SupportService;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Gabriels.CRM.DataAccessLayer.SupportService
{
	public class SupportServiceDAL : BaseDataAccessLayer, ISupportServiceDAL
	{
		public SupportServiceDAL(ISqlConfigurationProvider sqlConfigurationProvider,
			IQueryStatsMessageProvider queryStatsMessageProvider) : base(sqlConfigurationProvider,
			queryStatsMessageProvider)
		{
		}

		public SupportServiceDAL(ISqlConfigurationProvider sqlConfigurationProvider,
			IQueryStatsMessageProvider queryStatsMessageProvider,
			IElasticSearchClientProvider elasticSearchClientProvider,
			IElasticSearchConfigurationProvider elasticSearchConfigurationProvider) : base(sqlConfigurationProvider,
			queryStatsMessageProvider, elasticSearchClientProvider, elasticSearchConfigurationProvider)
		{
		}

		public async Task<IEnumerable<TicketInfo>> GetTicketsAsync(int idAppUser, int start, int count, string type,
			string sortColumn, string sortMode, string searchKey)
			=> await QueryAsync<TicketInfo>("usp_CRM_SupportService_GetTickets", new
			{
				IdAppUser = idAppUser,
				Start = start,
				Count = count,
				Type = type,
				SortColumn = sortColumn,
				SortMode = sortMode,
				SearchKey = searchKey
			});

		public async Task<TicketsConfigurationInfo> GetTicketsManagerAsync(int idAppUser)
			=> await QueryFirstOrDefaultAsync<TicketsConfigurationInfo>(
				"usp_Configuration_SupportService_GetTicketsManager", new
				{
					IdAppUser = idAppUser
				});

		public async Task<IEnumerable<ProductTypeInfo>> GetProductTypesAsync(int idAppUser)
			=> await QueryAsync<ProductTypeInfo>(
				"usp_Configuration_SupportService_GetProductTypes", new
				{
					IdAppUser = idAppUser
				});

		public async Task<IEnumerable<TicketTypeInfo>> GetTicketTypesAsync(int idAppUser)
			=> await QueryAsync<TicketTypeInfo>(
				"usp_Configuration_SupportService_GetTicketTypes", new
				{
					IdAppUser = idAppUser
				});

		public async Task<IEnumerable<TicketStatusTypeInfo>> GetTicketStatusTypesAsync(int idAppUser)
			=> await QueryAsync<TicketStatusTypeInfo>(
				"usp_Configuration_SupportService_GetTicketStatusTypes", new
				{
					IdAppUser = idAppUser
				});

		public async Task<IEnumerable<TicketCostTypeInfo>> GetTicketCostTypesAsync(int idAppUser)
			=> await QueryAsync<TicketCostTypeInfo>(
				"usp_Configuration_SupportService_GetTicketCostTypes", new
				{
					IdAppUser = idAppUser
				});
	}
}
