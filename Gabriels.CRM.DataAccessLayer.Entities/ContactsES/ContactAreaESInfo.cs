using System;
using Newtonsoft.Json;

namespace Gabriels.CRM.DataAccessLayer.Entities.ContactsES
{
	/// <summary>
	/// Check if this class is used anymore.
	/// </summary>
	[Obsolete]
	public class ContactAreaESInfo
	{
		[JsonProperty("name")]
		public string Name { get; set; }

		[JsonProperty("region")]
		public string Region { get; set; }
	}
}