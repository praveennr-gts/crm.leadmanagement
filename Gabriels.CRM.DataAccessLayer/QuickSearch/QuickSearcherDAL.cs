using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Gabriels.CRM.DataAccessLayer.Base;
using Gabriels.CRM.DataAccessLayer.Entities.QuickSearch;
using Gabriels.CRM.DataAccessLayerContracts.Base.Configuration.Sql;
using Gabriels.CRM.DataAccessLayerContracts.Instrumentation;
using Gabriels.CRM.DataAccessLayerContracts.QuickSearch;

namespace Gabriels.CRM.DataAccessLayer.QuickSearch
{
	class QuickSearcherDAL : BaseDataAccessLayer, IQuickSearcherDAL
	{
		public QuickSearcherDAL(ISqlConfigurationProvider sqlConfigurationProvider, IQueryStatsMessageProvider queryStatsMessageProvider)
			: base(sqlConfigurationProvider, queryStatsMessageProvider)
		{
		}

		public async Task<IEnumerable<QuickSearchResultItemInfo>> GetLeadsAdditionalDocsQuickSearchResultsAsync(int idAppUserContext, string searchTerm, int resultCount, CancellationToken cancellationToken)
		{
			return await GetQuickSearchResultsAsync("usp_CRM_GetLeadsAdditionalDocsQuickSearchResults", idAppUserContext, searchTerm, resultCount, cancellationToken);
		}

		public async Task<IEnumerable<QuickSearchResultItemInfo>> GetMyListingsDocumentsQuickSearchResultsAsync(int idAppUserContext, string searchTerm, int resultCount, CancellationToken cancellationToken)
		{
			return await GetQuickSearchResultsAsync("usp_CRM_GetMyListingsDocumentsQuickSearchResults", idAppUserContext, searchTerm, resultCount, cancellationToken);
		}

		public async Task<IEnumerable<QuickSearchResultItemInfo>> GetMyListingsDetailsQuickSearchResultsAsync(int idAppUserContext, string searchTerm, int resultCount, CancellationToken cancellationToken)
		{
			return await GetQuickSearchResultsAsync("usp_CRM_GetMyListingsDetailsQuickSearchResults", idAppUserContext, searchTerm, resultCount, cancellationToken);
		}

		public async Task<IEnumerable<QuickSearchResultItemInfo>> GetMyListingsAdditionalDocsQuickSearchResultsAsync(int idAppUserContext, string searchTerm, int resultCount, CancellationToken cancellationToken)
		{
			return await GetQuickSearchResultsAsync("usp_CRM_GetMyListingsAdditionalDocsQuickSearchResults", idAppUserContext, searchTerm, resultCount, cancellationToken);
		}

		public async Task<IEnumerable<QuickSearchResultItemInfo>> GetMLSListingsDocumentsQuickSearchResultsAsync(int idAppUserContext, string searchTerm, int resultCount, CancellationToken cancellationToken)
		{
			return await GetQuickSearchResultsAsync("usp_CRM_GetMLSListingsDocumentsQuickSearchResults", idAppUserContext, searchTerm, resultCount, cancellationToken);
		}

		public async Task<IEnumerable<QuickSearchResultItemInfo>> GetMLSListingsDetailsQuickSearchResultsAsync(int idAppUserContext, string searchTerm, int resultCount, CancellationToken cancellationToken)
		{
			return await GetQuickSearchResultsAsync("usp_CRM_GetMLSListingsDetailsQuickSearchResults", idAppUserContext, searchTerm, resultCount, cancellationToken);
		}

		public async Task<IEnumerable<QuickSearchResultItemInfo>> GetMLSListingsAdditionalDocsQuickSearchResultsAsync(int idAppUserContext, string searchTerm, int resultCount, CancellationToken cancellationToken)
		{
			return await GetQuickSearchResultsAsync("usp_CRM_GetMLSListingsAdditionalDocsQuickSearchResults", idAppUserContext, searchTerm, resultCount, cancellationToken);
		}
		public async Task<IEnumerable<QuickSearchResultItemInfo>> GetExpiredListingsDetailsQuickSearchResultsAsync(int idAppUserContext, string searchTerm, int resultCount, CancellationToken cancellationToken)
		{
			return await GetQuickSearchResultsAsync("usp_CRM_GetExpiredListingsDetailsQuickSearchResults", idAppUserContext, searchTerm, resultCount, cancellationToken);
		}

		public async Task<IEnumerable<QuickSearchResultItemInfo>> GetPocketListingsDetailsQuickSearchResultsAsync(int idAppUserContext, string searchTerm, int resultCount, CancellationToken cancellationToken)
		{
			return await GetQuickSearchResultsAsync("usp_CRM_GetPocketListingsDetailsQuickSearchResults", idAppUserContext, searchTerm, resultCount, cancellationToken);
		}

		public async Task<IEnumerable<QuickSearchResultItemInfo>> GetListingAlertsQuickSearchResultsAsync(int idAppUserContext, string searchTerm, int resultCount, CancellationToken cancellationToken)
		{
			return await GetQuickSearchResultsAsync("usp_CRM_GetListingAlertsQuickSearchResults", idAppUserContext, searchTerm, resultCount, cancellationToken);
		}

		public async Task<IEnumerable<QuickSearchResultItemInfo>> GetMassEmailsQuickSearchResultsAsync(int idAppUserContext, string searchTerm, int resultCount, CancellationToken cancellationToken)
		{
			return await GetQuickSearchResultsAsync("usp_CRM_GetMassEmailsQuickSearchResults", idAppUserContext, searchTerm, resultCount, cancellationToken);
		}

		public async Task<IEnumerable<QuickSearchResultItemInfo>> GetTemplatesQuickSearchResultsAsync(int idAppUserContext, string searchTerm, int resultCount, CancellationToken cancellationToken)
		{
			return await GetQuickSearchResultsAsync("usp_CRM_GetTemplatesQuickSearchResults", idAppUserContext, searchTerm, resultCount, cancellationToken);
		}

		public async Task<IEnumerable<QuickSearchResultItemInfo>> GetContactDetailsQuickSearchResultsAsync(int idAppUserContext, string searchTerm, int resultCount, CancellationToken cancellationToken)
		{
			return await GetQuickSearchResultsAsync("usp_CRM_GetContactDetailsQuickSearchResults", idAppUserContext, searchTerm, resultCount, cancellationToken);
		}

		public async Task<IEnumerable<QuickSearchResultItemInfo>> GetBusinessDealsQuickSearchResultsAsync(int idAppUserContext, string searchTerm, int resultCount, CancellationToken cancellationToken)
		{
			return await GetQuickSearchResultsAsync("usp_CRM_GetBusinessDealsQuickSearchResults", idAppUserContext, searchTerm, resultCount, cancellationToken);
		}

		public async Task<IEnumerable<QuickSearchResultItemInfo>> GetBusinessDocumentsQuickSearchResultsAsync(int idAppUserContext, string searchTerm, int resultCount, CancellationToken cancellationToken)
		{
			return await GetQuickSearchResultsAsync("usp_CRM_GetBusinessDocumentsQuickSearchResults", idAppUserContext, searchTerm, resultCount, cancellationToken);
		}

		public async Task<IEnumerable<QuickSearchResultItemInfo>> GetBusinessReportsQuickSearchResultsAsync(int idAppUserContext, string searchTerm, int resultCount, CancellationToken cancellationToken)
		{
			return await GetQuickSearchResultsAsync("usp_CRM_GetBusinessReportsQuickSearchResults", idAppUserContext, searchTerm, resultCount, cancellationToken);
		}

		public async Task<IEnumerable<QuickSearchResultItemInfo>> GetServiceProvidersQuickSearchResultsAsync(int idAppUserContext, string searchTerm, int resultCount, CancellationToken cancellationToken)
		{
			return await GetQuickSearchResultsAsync("usp_CRM_GetServiceProvidersQuickSearchResults", idAppUserContext, searchTerm, resultCount, cancellationToken);
		}

		public async Task<IEnumerable<QuickSearchResultItemInfo>> GetTeamsQuickSearchResultsAsync(int idAppUserContext, string searchTerm, int resultCount, CancellationToken cancellationToken)
		{
			return await GetQuickSearchResultsAsync("usp_CRM_GetTeamsQuickSearchResults", idAppUserContext, searchTerm, resultCount, cancellationToken);
		}

		public async Task<IEnumerable<QuickSearchResultItemInfo>> GetUsersQuickSearchResultsAsync(int idAppUserContext, string searchTerm, int resultCount, CancellationToken cancellationToken)
		{
			return await GetQuickSearchResultsAsync("usp_CRM_GetUsersQuickSearchResults", idAppUserContext, searchTerm, resultCount, cancellationToken);
		}

		public async Task<IEnumerable<QuickSearchResultItemInfo>> GetRSVPQuickSearchResultsAsync(int idAppUserContext, string searchTerm, int resultCount, CancellationToken cancellationToken)
		{
			return await GetQuickSearchResultsAsync("usp_CRM_GetRSVPQuickSearchResults", idAppUserContext, searchTerm, resultCount, cancellationToken);
		}

		public async Task<IEnumerable<QuickSearchResultItemInfo>> GetAQProjectDetailsQuickSearchResultsAsync(int idAppUserContext, string searchTerm, int resultCount, CancellationToken cancellationToken)
		{
			return await GetQuickSearchResultsAsync("usp_CRM_GetAQProjectDetailsQuickSearchResults", idAppUserContext, searchTerm, resultCount, cancellationToken);
		}

		public async Task<IEnumerable<QuickSearchResultItemInfo>> GetAEProjectDetailsQuickSearchResultsAsync(int idAppUserContext, string searchTerm, int resultCount, CancellationToken cancellationToken)
		{
			return await GetQuickSearchResultsAsync("usp_CRM_GetAEProjectDetailsQuickSearchResults", idAppUserContext, searchTerm, resultCount, cancellationToken);
		}

		public async Task<IEnumerable<QuickSearchResultItemInfo>> GetPMPProjectDetailsQuickSearchResultsAsync(int idAppUserContext, string searchTerm, int resultCount, CancellationToken cancellationToken)
		{
			return await GetQuickSearchResultsAsync("usp_CRM_GetPMPProjectDetailsQuickSearchResults", idAppUserContext, searchTerm, resultCount, cancellationToken);
		}

		public async Task<IEnumerable<QuickSearchResultItemInfo>> GetWorkflowDetailsQuickSearchResultsAsync(int idAppUserContext, string searchTerm, int resultCount, CancellationToken cancellationToken)
		{
			return await GetQuickSearchResultsAsync("usp_CRM_GetWorkflowDetailsQuickSearchResults", idAppUserContext, searchTerm, resultCount, cancellationToken);
		}

		private async Task<IEnumerable<QuickSearchResultItemInfo>> GetQuickSearchResultsAsync(string storedProcedure, int idAppUserContext, string searchTerm, int resultCount, CancellationToken cancellationToken)
		{
			return await QueryAsync<QuickSearchResultItemInfo>(storedProcedure,
				new
				{
					IdAppUserContext = idAppUserContext,
					SearchTerm = searchTerm,
					ResultCount = resultCount
				}, cancellationToken: cancellationToken);
		}
	}
}
