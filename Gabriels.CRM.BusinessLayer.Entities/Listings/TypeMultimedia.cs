using System;

namespace Gabriels.CRM.BusinessLayer.Entities.Listings
{
	public class TypeMultimedia
	{
		public string Path { get; set; }
		public int? OrderNo { get; set; }
		public string Caption { get; set; }
		public int? Type { get; set; }

		public int UploaderAppUserId { get; set; }

		public string UploaderAppUserName { get; set; }

		public string Title { get; set; }

		public DateTime? UploadedDate { get; set; }
	}
}
