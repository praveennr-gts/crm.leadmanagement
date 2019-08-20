using System.Collections.Generic;
using Gabriels.CRM.BussinesLayer.Entities.Listings.ListingsES.Listing;

namespace ListingService.Models
{
	public class ProcessResult
	{
		public IEnumerable<ListingES> Data { get; set; }
		public string Message { get; set; }
		public bool Success { get; set; }
	}
}