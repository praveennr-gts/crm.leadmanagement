using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Gabriels.CRM.DataAccessLayer.Base;
using Gabriels.CRM.DataAccessLayer.Base.Configuration;
using Gabriels.CRM.DataAccessLayer.Base.Configuration.Sql;
using Gabriels.CRM.DataAccessLayer.Entities.QuickSearch;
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

		public async Task<IEnumerable<QuickSearchResultItemInfo>> GetLeadsDetailsQuickSearchResultsAsync(int idAppUser, string searchTerm, int resultCount, CancellationToken cancellationToken)
		{
			return await GetQuickSearchResultsAsync("usp_CRM_GetLeadsDetailsQuickSearchResults", idAppUser, searchTerm, resultCount, cancellationToken);
		}

		public async Task<IEnumerable<QuickSearchResultItemInfo>> GetLeadsAdditionalDocsQuickSearchResultsAsync(int idAppUser, string searchTerm, int resultCount, CancellationToken cancellationToken)
		{
			return await GetQuickSearchResultsAsync("usp_CRM_GetLeadsAdditionalDocsQuickSearchResults", idAppUser, searchTerm, resultCount, cancellationToken);
		}

		public async Task<IEnumerable<QuickSearchResultItemInfo>> GetMyListingsDocumentsQuickSearchResultsAsync(int idAppUser, string searchTerm, int resultCount, CancellationToken cancellationToken)
		{
			return await GetQuickSearchResultsAsync("usp_CRM_GetMyListingsDocumentsQuickSearchResults", idAppUser, searchTerm, resultCount, cancellationToken);
		}

		public async Task<IEnumerable<QuickSearchResultItemInfo>> GetMyListingsDetailsQuickSearchResultsAsync(int idAppUser, string searchTerm, int resultCount, CancellationToken cancellationToken)
		{
			return await GetQuickSearchResultsAsync("usp_CRM_GetMyListingsDetailsQuickSearchResults", idAppUser, searchTerm, resultCount, cancellationToken);
		}

		public async Task<IEnumerable<QuickSearchResultItemInfo>> GetMyListingsAdditionalDocsQuickSearchResultsAsync(int idAppUser, string searchTerm, int resultCount, CancellationToken cancellationToken)
		{
			return await GetQuickSearchResultsAsync("usp_CRM_GetMyListingsAdditionalDocsQuickSearchResults", idAppUser, searchTerm, resultCount, cancellationToken);
		}

		public async Task<IEnumerable<QuickSearchResultItemInfo>> GetMLSListingsDocumentsQuickSearchResultsAsync(int idAppUser, string searchTerm, int resultCount, CancellationToken cancellationToken)
		{
			return await GetQuickSearchResultsAsync("usp_CRM_GetMLSListingsDocumentsQuickSearchResults", idAppUser, searchTerm, resultCount, cancellationToken);
		}

		public async Task<IEnumerable<QuickSearchResultItemInfo>> GetMLSListingsDetailsQuickSearchResultsAsync(int idAppUser, string searchTerm, int resultCount, CancellationToken cancellationToken)
		{
			return await GetQuickSearchResultsAsync("usp_CRM_GetMLSListingsDetailsQuickSearchResults", idAppUser, searchTerm, resultCount, cancellationToken);
		}

		public async Task<IEnumerable<QuickSearchResultItemInfo>> GetMLSListingsAdditionalDocsQuickSearchResultsAsync(int idAppUser, string searchTerm, int resultCount, CancellationToken cancellationToken)
		{
			return await GetQuickSearchResultsAsync("usp_CRM_GetMLSListingsAdditionalDocsQuickSearchResults", idAppUser, searchTerm, resultCount, cancellationToken);
		}
		public async Task<IEnumerable<QuickSearchResultItemInfo>> GetExpiredListingsDetailsQuickSearchResultsAsync(int idAppUser, string searchTerm, int resultCount, CancellationToken cancellationToken)
		{
			return await GetQuickSearchResultsAsync("usp_CRM_GetExpiredListingsDetailsQuickSearchResults", idAppUser, searchTerm, resultCount, cancellationToken);
		}

		public async Task<IEnumerable<QuickSearchResultItemInfo>> GetPocketListingsDetailsQuickSearchResultsAsync(int idAppUser, string searchTerm, int resultCount, CancellationToken cancellationToken)
		{
			return await GetQuickSearchResultsAsync("usp_CRM_GetPocketListingsDetailsQuickSearchResults", idAppUser, searchTerm, resultCount, cancellationToken);
		}

		public async Task<IEnumerable<QuickSearchResultItemInfo>> GetListingAlertsQuickSearchResultsAsync(int idAppUser, string searchTerm, int resultCount, CancellationToken cancellationToken)
		{
			return await GetQuickSearchResultsAsync("usp_CRM_GetListingAlertsQuickSearchResults", idAppUser, searchTerm, resultCount, cancellationToken);
		}

		public async Task<IEnumerable<QuickSearchResultItemInfo>> GetMassEmailsQuickSearchResultsAsync(int idAppUser, string searchTerm, int resultCount, CancellationToken cancellationToken)
		{
			return await GetQuickSearchResultsAsync("usp_CRM_GetMassEmailsQuickSearchResults", idAppUser, searchTerm, resultCount, cancellationToken);
		}

		public async Task<IEnumerable<QuickSearchResultItemInfo>> GetTemplatesQuickSearchResultsAsync(int idAppUser, string searchTerm, int resultCount, CancellationToken cancellationToken)
		{
			return await GetQuickSearchResultsAsync("usp_CRM_GetTemplatesQuickSearchResults", idAppUser, searchTerm, resultCount, cancellationToken);
		}

		public async Task<IEnumerable<QuickSearchResultItemInfo>> GetContactDetailsQuickSearchResultsAsync(int idAppUser, string searchTerm, int resultCount, CancellationToken cancellationToken)
		{
			return await GetQuickSearchResultsAsync("usp_CRM_GetContactDetailsQuickSearchResults", idAppUser, searchTerm, resultCount, cancellationToken);
		}

		public async Task<IEnumerable<QuickSearchResultItemInfo>> GetBusinessDealsQuickSearchResultsAsync(int idAppUser, string searchTerm, int resultCount, CancellationToken cancellationToken)
		{
			return await GetQuickSearchResultsAsync("usp_CRM_GetBusinessDealsQuickSearchResults", idAppUser, searchTerm, resultCount, cancellationToken);
		}

		public async Task<IEnumerable<QuickSearchResultItemInfo>> GetBusinessDocumentsQuickSearchResultsAsync(int idAppUser, string searchTerm, int resultCount, CancellationToken cancellationToken)
		{
			return await GetQuickSearchResultsAsync("usp_CRM_GetBusinessDocumentsQuickSearchResults", idAppUser, searchTerm, resultCount, cancellationToken);
		}

		public async Task<IEnumerable<QuickSearchResultItemInfo>> GetBusinessReportsQuickSearchResultsAsync(int idAppUser, string searchTerm, int resultCount, CancellationToken cancellationToken)
		{
			return await GetQuickSearchResultsAsync("usp_CRM_GetBusinessReportsQuickSearchResults", idAppUser, searchTerm, resultCount, cancellationToken);
		}

		public async Task<IEnumerable<QuickSearchResultItemInfo>> GetServiceProvidersQuickSearchResultsAsync(int idAppUser, string searchTerm, int resultCount, CancellationToken cancellationToken)
		{
			return await GetQuickSearchResultsAsync("usp_CRM_GetServiceProvidersQuickSearchResults", idAppUser, searchTerm, resultCount, cancellationToken);
		}

		public async Task<IEnumerable<QuickSearchResultItemInfo>> GetTeamsQuickSearchResultsAsync(int idAppUser, string searchTerm, int resultCount, CancellationToken cancellationToken)
		{
			return await GetQuickSearchResultsAsync("usp_CRM_GetTeamsQuickSearchResults", idAppUser, searchTerm, resultCount, cancellationToken);
		}

		public async Task<IEnumerable<QuickSearchResultItemInfo>> GetUsersQuickSearchResultsAsync(int idAppUser, string searchTerm, int resultCount, CancellationToken cancellationToken)
		{
			return await GetQuickSearchResultsAsync("usp_CRM_GetUsersQuickSearchResults", idAppUser, searchTerm, resultCount, cancellationToken);
		}

		public async Task<IEnumerable<QuickSearchResultItemInfo>> GetRSVPQuickSearchResultsAsync(int idAppUser, string searchTerm, int resultCount, CancellationToken cancellationToken)
		{
			return await GetQuickSearchResultsAsync("usp_CRM_GetRSVPQuickSearchResults", idAppUser, searchTerm, resultCount, cancellationToken);
		}

		public async Task<IEnumerable<QuickSearchResultItemInfo>> GetAQProjectDetailsQuickSearchResultsAsync(int idAppUser, string searchTerm, int resultCount, CancellationToken cancellationToken)
		{
			return await GetQuickSearchResultsAsync("usp_CRM_GetAQProjectDetailsQuickSearchResults", idAppUser, searchTerm, resultCount, cancellationToken);
		}

		public async Task<IEnumerable<QuickSearchResultItemInfo>> GetAEProjectDetailsQuickSearchResultsAsync(int idAppUser, string searchTerm, int resultCount, CancellationToken cancellationToken)
		{
			return await GetQuickSearchResultsAsync("usp_CRM_GetAEProjectDetailsQuickSearchResults", idAppUser, searchTerm, resultCount, cancellationToken);
		}

		public async Task<IEnumerable<QuickSearchResultItemInfo>> GetCustomerDetailsQuickSearchResultsAsync(int idAppUser, string searchTerm, int resultCount, CancellationToken cancellationToken)
		{
			return await GetQuickSearchResultsAsync("usp_CRM_GetCustomerDetailsQuickSearchResults", idAppUser, searchTerm, resultCount, cancellationToken);
		}

		public async Task<IEnumerable<QuickSearchResultItemInfo>> GetPMPProjectDetailsQuickSearchResultsAsync(int idAppUser, string searchTerm, int resultCount, CancellationToken cancellationToken)
		{
			return await GetQuickSearchResultsAsync("usp_CRM_GetPMPProjectDetailsQuickSearchResults", idAppUser, searchTerm, resultCount, cancellationToken);
		}

		public async Task<IEnumerable<QuickSearchResultItemInfo>> GetWorkflowDetailsQuickSearchResultsAsync(int idAppUser, string searchTerm, int resultCount, CancellationToken cancellationToken)
		{
			return await GetQuickSearchResultsAsync("usp_CRM_GetWorkflowDetailsQuickSearchResults", idAppUser, searchTerm, resultCount, cancellationToken);
		}

		private async Task<IEnumerable<QuickSearchResultItemInfo>> GetQuickSearchResultsAsync(string storedProcedure, int idAppUser, string searchTerm, int resultCount, CancellationToken cancellationToken)
		{
			return await QueryAsync<QuickSearchResultItemInfo>(storedProcedure,
				new
				{
					IdAppUser = idAppUser,
					SearchTerm = searchTerm,
					ResultCount = resultCount
				}, cancellationToken: cancellationToken);
		}
	}
}
