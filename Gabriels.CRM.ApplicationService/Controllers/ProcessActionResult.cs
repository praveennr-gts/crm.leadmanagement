namespace Gabriels.CRM.ApplicationService.Controllers
{
	public class ProcessActionResult
	{
		public bool SuccessStatus { get; set; }
		public string Message { get; set; }
		public object Data { get; set; }
		public string[] SerializedProperties { get; set; }
	}
}