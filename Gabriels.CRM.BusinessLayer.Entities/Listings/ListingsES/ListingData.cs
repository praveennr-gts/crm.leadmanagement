using System;
namespace Gabriels.CRM.BusinessLayer.Entities.Listings.ListingsES
{
	public class ListingData
	{
		public int IdAccountGroup { get; set; }
		public int IdAccount { get; set; }
		public string IdListing { get; set; }
		public string SearchLastUpdate { get; set; }
		public string CommentsLong { get; set; }
		public string CommentsShort { get; set; }
	}
}
