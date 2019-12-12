namespace Gabriels.CRM.LeadManagement
{
    public class ProcessLoginActionResult : ProcessActionResult
	{
        public string id { get; set; }
        public string success { get; set; }
		public string token { get; set; }
        public new string message { get; set; }
	}
}