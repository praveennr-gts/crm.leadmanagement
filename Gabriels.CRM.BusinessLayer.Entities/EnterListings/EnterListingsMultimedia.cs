using Gabriels.CRM.BusinessLayer.Entities.Base;
using Gabriels.CRM.BusinessLayer.Entities.Listings;

namespace Gabriels.CRM.BusinessLayer.Entities.EnterListings
{
    public class EnterListingsMultimedia : IBusinessEntity
    {
		public string Path { get; set; }
		public int? OrderNo { get; set; }
		public string Caption { get; set; }
		public int? Type { get; set; }

		public int UploaderAppUserId { get; set; }

		public string UploaderAppUserName { get; set; }

		public string Title { get; set; }

		public string UploadedDate { get; set; }
	}
}
