using System.Collections.Generic;
using System.Threading.Tasks;
using Gabriels.CRM.BusinessLayer.Entities.ListinDocuments;

namespace Gabriels.CRM.BusinessLayer.ListingDocuments
{
	public interface IListingDocumentsBL
	{
		Task<bool> DeleteMkAutomationListingDocumentsAsync(int idMkAutomationPackage);

		Task<IEnumerable<ListingDocument>> GetListingDocumentsAsync(string idListing, int idDocumentType, int recordsFrom, int? recordsTo, string orderBy, bool orderAscending, string searchTerm, bool returnListingMarketingTemplates);
		Task<int> AddListingDocumentAsync(string idListing,
							string idDocumentTemplate,
							int? idDocumentType,
							string documentName,
							string documentContent,
							string documentMetaData,
							string socialMediaShareImageUrl
							);
		Task<bool> UpdateListingDocumentAsync(int idDocument,
							string idDocumentTemplate,
							int? idDocumentType,
							string documentName,
							string documentContent,
							string documentMetaData,
							string socialMediaShareImageUrl
							);
		Task<bool> DeleteListingDocumentAsync(int idDocument);
		Task<IEnumerable<ListingDocumentTypes>> GetListingDocumentTypesAsync();
	}
}
