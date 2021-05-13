using System.Collections.Generic;
using Gabriels.CRM.BusinessLayer.Entities.Agents;

namespace Gabriels.CRM.ApplicationService.Core.Responses
{
	public class ProcessResultAgents
	{
		public IEnumerable<AgentES> Data { get; set; }
		public string Message { get; set; }
		public bool Success { get; set; }
	}
}
