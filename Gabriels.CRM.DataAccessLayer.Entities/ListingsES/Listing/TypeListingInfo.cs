using System;

namespace Gabriels.CRM.DataAccessLayer.Entities.ListingsES.Listing
{
	public class TypeListingInfo
	{
		public int IdAccountGroup { get; set; }
		public int IdAccount { get; set; }
		public string IdListing { get; set; }
		public DateTime SearchLastUpdate { get; set; }
		public string CommentsLong { get; set; }
		public string CommentsShort { get; set; }
	}
}
