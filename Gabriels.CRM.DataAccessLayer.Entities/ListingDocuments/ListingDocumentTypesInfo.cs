using Gabriels.CRM.DataAccessLayer.Entities.Base;

namespace Gabriels.CRM.DataAccessLayer.Entities.ListingDocuments
{
	public class ListingDocumentTypesInfo : IEntity
	{
		public int IdDocumentType { get; set; }
		public string DocumentType { get; set; }
	}
}
