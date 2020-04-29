using System;
using Newtonsoft.Json;

namespace Gabriels.CRM.DataAccessLayer.Entities.RecordES.Listing.Elements
{
	public class History
	{
		[JsonProperty("date")]
		public DateTime Date { get; set; }

		[JsonProperty("value")]
		public string Value { get; set; }
	}
}