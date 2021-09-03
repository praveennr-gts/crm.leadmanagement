using System.Collections.Generic;
using System.Threading.Tasks;
using Gabriels.CRM.BusinessLayer.Entities.ListinDocuments;

namespace Gabriels.CRM.BusinessLayer.ListingDocuments
{
	public interface IListingDocumentsBL
	{
		Task<bool> DeleteMkAutomationListingDocumentsAsync(int idMkAutomationPackage);

		Task<IEnumerable<ListingDocument>> GetListingDocumentsAsync(string idListing, int idDocumentType, int recordsFrom, int? recordsTo, string orderBy, bool orderAscending, string searchTerm, bool returnListingMarketingTemplates);
	}
}
