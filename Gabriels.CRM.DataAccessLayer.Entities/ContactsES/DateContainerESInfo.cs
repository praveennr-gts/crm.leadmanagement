using System;
using Newtonsoft.Json;

namespace Gabriels.CRM.DataAccessLayer.Entities.ContactsES
{
	public class DateContainerESInfo
	{
		[JsonProperty("dateCreated", DefaultValueHandling = DefaultValueHandling.Ignore)]
		public DateTime DateCreated { get; set; }

		[JsonProperty("dateModified", DefaultValueHandling = DefaultValueHandling.Ignore)]
		public DateTime DateModified { get; set; }

		[JsonProperty("lastActive", DefaultValueHandling = DefaultValueHandling.Ignore)]
		public DateTime? LastActive { get; set; }

		[JsonProperty("birthday", DefaultValueHandling = DefaultValueHandling.Ignore)]
		public DateTime? Birthday { get; set; }

		[JsonProperty("anniversary", DefaultValueHandling = DefaultValueHandling.Ignore)]
		public DateTime? Anniversary { get; set; }

		[JsonProperty("purchaseDate", DefaultValueHandling = DefaultValueHandling.Ignore)]
		public DateTime? PurchaseDate { get; set; }

		[JsonProperty("dateAssigned", DefaultValueHandling = DefaultValueHandling.Ignore)]
		public DateTime? DateAssigned { get; set; }
	}
}