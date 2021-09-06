using System.Collections.Generic;
using System.Threading.Tasks;
using Autofac.Extras.DynamicProxy;
using Gabriels.CRM.Common.Interceptors.Setup;
using Gabriels.CRM.DataAccessLayer.Entities.Common;
using Gabriels.CRM.DataAccessLayer.Entities.ListingDocuments;

namespace Gabriels.CRM.DataAccessLayerContracts.ListingDocuments
{
	[Intercept(InterceptorService.Security)]
	public interface IListingDocumentsDAL
	{
		Task<int> DeleteMkAutomationListingDocumentsAsync(int idMkAutomationPackage);
		Task<IEnumerable<ListingDocumentInfo>> GetListingDocumentsAsync(string idListing, int idDocumentType, int recordsFrom, int? recordsTo, string orderBy, bool orderAscending, string searchTerm, bool returnListingMarketingTemplates, int idAppUser, IEnumerable<StringValueInfo> idAgentsShared);

	}
}