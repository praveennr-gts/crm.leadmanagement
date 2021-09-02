using Gabriels.CRM.BusinessLayer.Entities.Base;

namespace Gabriels.CRM.BusinessLayer.Entities.ListinDocuments
{
	public class ListingDocument : IBusinessEntity
	{
		public int IdDocument { get; set; }
		public int IdAppUser { get; set; }
		public string IdListing { get; set; }
		public string IdDocumentTemplate { get; set; }
		public int IdDocumentType { get; set; }
		public string DocumentName { get; set; }
		public string DocumentContent { get; set; }
		public string PreviewImageUrl { get; set; }
		public string PublicAccessToken { get; set; }
		public string DateCreated { get; set; }
		public string CreatedBy { get; set; }
		public string DateModified { get; set; }
		public string DocumentMetaData { get; set; }
		public int IdApprovalStatus { get; set; }
		public int IdTask { get; set; }
		public int IdMkAutomationPackage { get; set; }
		public string MkAutomationPackageName { get; set; }
		public int TotalResults { get; set; }
	}
}