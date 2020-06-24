using System.Threading.Tasks;

namespace Gabriels.CRM.BusinessLayer.ListingDocuments
{
	public interface IListingDocumentsBL
	{
		Task<bool> DeleteMkAutomationListingDocumentsAsync(int idMkAutomationPackage);
	}
}
