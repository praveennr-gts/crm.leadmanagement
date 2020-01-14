using System.Collections.Generic;

namespace Gabriels.CRM.ApplicationService.Models
{
	public class ProcessResult
	{
		public IEnumerable<object> Data { get; set; }
		public string Message { get; set; }
		public bool Success { get; set; }
	}
}