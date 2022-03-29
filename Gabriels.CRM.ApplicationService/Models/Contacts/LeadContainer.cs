using Newtonsoft.Json;
using System;

namespace Gabriels.CRM.ApplicationService.Models.Contacts
{
	/// <summary>
	/// Check if this class is used anymore.
	/// </summary>
	[Obsolete]
	public class LeadContainer
	{
		[JsonProperty("flag")]
		public string Flag { get; set; }

		[JsonProperty("type")]
		public string Type { get; set; }
	}
}
