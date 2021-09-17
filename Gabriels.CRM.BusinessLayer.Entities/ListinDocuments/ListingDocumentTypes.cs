using Gabriels.CRM.BusinessLayer.Entities.Base;

namespace Gabriels.CRM.BusinessLayer.Entities.ListinDocuments
{
	public class ListingDocumentTypes : IBusinessEntity
	{
		public int IdDocumentType { get; set; }
		public string DocumentType { get; set; }
	}
}
