using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Autofac.Extras.DynamicProxy;
using Gabriels.CRM.Common.Interceptors.Setup;
using Gabriels.CRM.DataAccessLayer.Entities.QuickSearch;

namespace Gabriels.CRM.DataAccessLayerContracts.QuickSearch
{
	[Intercept(InterceptorService.Security)]
	public interface IQuickSearcherDAL
	{
		Task<IEnumerable<QuickSearchResultItemInfo>> GetLeadsAdditionalDocsQuickSearchResultsAsync(int idAppUserContext, string searchTerm, int resultCount, CancellationToken cancellationToken);
		Task<IEnumerable<QuickSearchResultItemInfo>> GetMyListingsDocumentsQuickSearchResultsAsync(int idAppUserContext, string searchTerm, int resultCount, CancellationToken cancellationToken);
		Task<IEnumerable<QuickSearchResultItemInfo>> GetMyListingsDetailsQuickSearchResultsAsync(int idAppUserContext, string searchTerm, int resultCount, CancellationToken cancellationToken);
		Task<IEnumerable<QuickSearchResultItemInfo>> GetMyListingsAdditionalDocsQuickSearchResultsAsync(int idAppUserContext, string searchTerm, int resultCount, CancellationToken cancellationToken);
		Task<IEnumerable<QuickSearchResultItemInfo>> GetMLSListingsDocumentsQuickSearchResultsAsync(int idAppUserContext, string searchTerm, int resultCount, CancellationToken cancellationToken);
		Task<IEnumerable<QuickSearchResultItemInfo>> GetMLSListingsDetailsQuickSearchResultsAsync(int idAppUserContext, string searchTerm, int resultCount, CancellationToken cancellationToken);
		Task<IEnumerable<QuickSearchResultItemInfo>> GetMLSListingsAdditionalDocsQuickSearchResultsAsync(int idAppUserContext, string searchTerm, int resultCount, CancellationToken cancellationToken);
		Task<IEnumerable<QuickSearchResultItemInfo>> GetExpiredListingsDetailsQuickSearchResultsAsync(int idAppUserContext, string searchTerm, int resultCount, CancellationToken cancellationToken);
		Task<IEnumerable<QuickSearchResultItemInfo>> GetPocketListingsDetailsQuickSearchResultsAsync(int idAppUserContext, string searchTerm, int resultCount, CancellationToken cancellationToken);
		Task<IEnumerable<QuickSearchResultItemInfo>> GetListingAlertsQuickSearchResultsAsync(int idAppUserContext, string searchTerm, int resultCount, CancellationToken cancellationToken);
		Task<IEnumerable<QuickSearchResultItemInfo>> GetMassEmailsQuickSearchResultsAsync(int idAppUserContext, string searchTerm, int resultCount, CancellationToken cancellationToken);
		Task<IEnumerable<QuickSearchResultItemInfo>> GetTemplatesQuickSearchResultsAsync(int idAppUserContext, string searchTerm, int resultCount, CancellationToken cancellationToken);
		Task<IEnumerable<QuickSearchResultItemInfo>> GetContactDetailsQuickSearchResultsAsync(int idAppUserContext, string searchTerm, int resultCount, CancellationToken cancellationToken);
		Task<IEnumerable<QuickSearchResultItemInfo>> GetBusinessDealsQuickSearchResultsAsync(int idAppUserContext, string searchTerm, int resultCount, CancellationToken cancellationToken);
		Task<IEnumerable<QuickSearchResultItemInfo>> GetBusinessDocumentsQuickSearchResultsAsync(int idAppUserContext, string searchTerm, int resultCount, CancellationToken cancellationToken);
		Task<IEnumerable<QuickSearchResultItemInfo>> GetBusinessReportsQuickSearchResultsAsync(int idAppUserContext, string searchTerm, int resultCount, CancellationToken cancellationToken);
		Task<IEnumerable<QuickSearchResultItemInfo>> GetServiceProvidersQuickSearchResultsAsync(int idAppUserContext, string searchTerm, int resultCount, CancellationToken cancellationToken);
		Task<IEnumerable<QuickSearchResultItemInfo>> GetTeamsQuickSearchResultsAsync(int idAppUserContext, string searchTerm, int resultCount, CancellationToken cancellationToken);
		Task<IEnumerable<QuickSearchResultItemInfo>> GetUsersQuickSearchResultsAsync(int idAppUserContext, string searchTerm, int resultCount, CancellationToken cancellationToken);
		Task<IEnumerable<QuickSearchResultItemInfo>> GetRSVPQuickSearchResultsAsync(int idAppUserContext, string searchTerm, int resultCount, CancellationToken cancellationToken);
		Task<IEnumerable<QuickSearchResultItemInfo>> GetAQProjectDetailsQuickSearchResultsAsync(int idAppUserContext, string searchTerm, int resultCount, CancellationToken cancellationToken);
		Task<IEnumerable<QuickSearchResultItemInfo>> GetAEProjectDetailsQuickSearchResultsAsync(int idAppUserContext, string searchTerm, int resultCount, CancellationToken cancellationToken);
		Task<IEnumerable<QuickSearchResultItemInfo>> GetPMPProjectDetailsQuickSearchResultsAsync(int idAppUserContext, string searchTerm, int resultCount, CancellationToken cancellationToken);
		Task<IEnumerable<QuickSearchResultItemInfo>> GetWorkflowDetailsQuickSearchResultsAsync(int idAppUserContext, string searchTerm, int resultCount, CancellationToken cancellationToken);
	}
}
