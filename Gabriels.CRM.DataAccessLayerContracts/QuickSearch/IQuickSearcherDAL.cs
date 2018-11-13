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
		Task<IEnumerable<QuickSearchResultItemInfo>> GetLeadsDetailsQuickSearchResultsAsync(int idAppUser, string searchTerm, int resultCount, CancellationToken cancellationToken);
		Task<IEnumerable<QuickSearchResultItemInfo>> GetLeadsAdditionalDocsQuickSearchResultsAsync(int idAppUser, string searchTerm, int resultCount, CancellationToken cancellationToken);
		Task<IEnumerable<QuickSearchResultItemInfo>> GetMyListingsDocumentsQuickSearchResultsAsync(int idAppUser, string searchTerm, int resultCount, CancellationToken cancellationToken);
		Task<IEnumerable<QuickSearchResultItemInfo>> GetMyListingsDetailsQuickSearchResultsAsync(int idAppUser, string searchTerm, int resultCount, CancellationToken cancellationToken);
		Task<IEnumerable<QuickSearchResultItemInfo>> GetMyListingsAdditionalDocsQuickSearchResultsAsync(int idAppUser, string searchTerm, int resultCount, CancellationToken cancellationToken);
		Task<IEnumerable<QuickSearchResultItemInfo>> GetMLSListingsDocumentsQuickSearchResultsAsync(int idAppUser, string searchTerm, int resultCount, CancellationToken cancellationToken);
		Task<IEnumerable<QuickSearchResultItemInfo>> GetMLSListingsDetailsQuickSearchResultsAsync(int idAppUser, string searchTerm, int resultCount, CancellationToken cancellationToken);
		Task<IEnumerable<QuickSearchResultItemInfo>> GetMLSListingsAdditionalDocsQuickSearchResultsAsync(int idAppUser, string searchTerm, int resultCount, CancellationToken cancellationToken);
		Task<IEnumerable<QuickSearchResultItemInfo>> GetExpiredListingsDetailsQuickSearchResultsAsync(int idAppUser, string searchTerm, int resultCount, CancellationToken cancellationToken);
		Task<IEnumerable<QuickSearchResultItemInfo>> GetPocketListingsDetailsQuickSearchResultsAsync(int idAppUser, string searchTerm, int resultCount, CancellationToken cancellationToken);
		Task<IEnumerable<QuickSearchResultItemInfo>> GetListingAlertsQuickSearchResultsAsync(int idAppUser, string searchTerm, int resultCount, CancellationToken cancellationToken);
		Task<IEnumerable<QuickSearchResultItemInfo>> GetMassEmailsQuickSearchResultsAsync(int idAppUser, string searchTerm, int resultCount, CancellationToken cancellationToken);
		Task<IEnumerable<QuickSearchResultItemInfo>> GetTemplatesQuickSearchResultsAsync(int idAppUser, string searchTerm, int resultCount, CancellationToken cancellationToken);
		Task<IEnumerable<QuickSearchResultItemInfo>> GetContactDetailsQuickSearchResultsAsync(int idAppUser, string searchTerm, int resultCount, CancellationToken cancellationToken);
		Task<IEnumerable<QuickSearchResultItemInfo>> GetBusinessDealsQuickSearchResultsAsync(int idAppUser, string searchTerm, int resultCount, CancellationToken cancellationToken);
		Task<IEnumerable<QuickSearchResultItemInfo>> GetBusinessDocumentsQuickSearchResultsAsync(int idAppUser, string searchTerm, int resultCount, CancellationToken cancellationToken);
		Task<IEnumerable<QuickSearchResultItemInfo>> GetBusinessReportsQuickSearchResultsAsync(int idAppUser, string searchTerm, int resultCount, CancellationToken cancellationToken);
		Task<IEnumerable<QuickSearchResultItemInfo>> GetServiceProvidersQuickSearchResultsAsync(int idAppUser, string searchTerm, int resultCount, CancellationToken cancellationToken);
		Task<IEnumerable<QuickSearchResultItemInfo>> GetTeamsQuickSearchResultsAsync(int idAppUser, string searchTerm, int resultCount, CancellationToken cancellationToken);
		Task<IEnumerable<QuickSearchResultItemInfo>> GetUsersQuickSearchResultsAsync(int idAppUser, string searchTerm, int resultCount, CancellationToken cancellationToken);
		Task<IEnumerable<QuickSearchResultItemInfo>> GetRSVPQuickSearchResultsAsync(int idAppUser, string searchTerm, int resultCount, CancellationToken cancellationToken);
		Task<IEnumerable<QuickSearchResultItemInfo>> GetAQProjectDetailsQuickSearchResultsAsync(int idAppUser, string searchTerm, int resultCount, CancellationToken cancellationToken);
		Task<IEnumerable<QuickSearchResultItemInfo>> GetAEProjectDetailsQuickSearchResultsAsync(int idAppUser, string searchTerm, int resultCount, CancellationToken cancellationToken);
		Task<IEnumerable<QuickSearchResultItemInfo>> GetCustomerDetailsQuickSearchResultsAsync(int idAppUser, string searchTerm, int resultCount, CancellationToken cancellationToken);
		Task<IEnumerable<QuickSearchResultItemInfo>> GetPMPProjectDetailsQuickSearchResultsAsync(int idAppUser, string searchTerm, int resultCount, CancellationToken cancellationToken);
		Task<IEnumerable<QuickSearchResultItemInfo>> GetWorkflowDetailsQuickSearchResultsAsync(int idAppUser, string searchTerm, int resultCount, CancellationToken cancellationToken);
	}
}
