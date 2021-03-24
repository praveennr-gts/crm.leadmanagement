using System.Collections.Generic;
using Gabriels.CRM.ApplicationService.Models.Listings;

namespace Gabriels.CRM.ApplicationService.Responses
{
	public class ProcessResult
	{
		public IEnumerable<Listing> Data { get; set; }
		public string Message { get; set; }
		public bool Success { get; set; }
	}
}
