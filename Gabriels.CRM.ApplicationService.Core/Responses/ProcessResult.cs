using System.Collections.Generic;
using Gabriels.CRM.ApplicationService.Core.Models.Listings;

namespace Gabriels.CRM.ApplicationService.Core.Responses
{
	public class ProcessResult
	{
		public IEnumerable<Listing> Data { get; set; }
		public string Message { get; set; }
		public bool Success { get; set; }
	}
}
