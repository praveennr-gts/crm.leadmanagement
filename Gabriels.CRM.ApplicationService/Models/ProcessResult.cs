using System.Collections.Generic;
using Gabriels.CRM.BusinessLayer.Entities.Agents;

namespace Gabriels.CRM.ApplicationService.Models
{
	public class ProcessResult
	{
		public IEnumerable<Listing> Data { get; set; }
		public string Message { get; set; }
		public bool Success { get; set; }
	}

	public class ProcessResultAgents
	{
		public IEnumerable<AgentES> Data { get; set; }
		public string Message { get; set; }
		public bool Success { get; set; }
	}
}