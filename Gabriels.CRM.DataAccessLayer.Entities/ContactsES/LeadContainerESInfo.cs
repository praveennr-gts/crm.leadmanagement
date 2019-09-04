using Newtonsoft.Json;

namespace Gabriels.CRM.DataAccessLayer.Entities.ContactsES
{
	public class LeadContainerESInfo
	{
		[JsonProperty("flag")]
		public string Flag { get; set; }

		[JsonProperty("status")]
		public string ContactStatus { get; set; }

		[JsonProperty("type")]
		public string Type { get; set; }
	}
}