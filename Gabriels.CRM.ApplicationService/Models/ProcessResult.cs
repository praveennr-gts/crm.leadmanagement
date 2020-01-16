using System.Collections.Generic;
using Gabriels.CRM.BusinessLayer.Entities.Agents;

namespace Gabriels.CRM.ApplicationService.Models
{
	public class ProcessResult
	{
		public IEnumerable<Listing> Listings { get; set; }
		public IEnumerable<AgentES> Agents { get; set; }
		public string Message { get; set; }
		public bool Success { get; set; }
	}
}