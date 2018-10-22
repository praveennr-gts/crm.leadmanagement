using System;
using Newtonsoft.Json;

namespace Gabriels.CRM.DataAccessLayer.Entities.ContactsES
{
	public class DateContainerESInfo
	{
		[JsonProperty("dateCreated")]
		public DateTime DateCreated { get; set; }

		[JsonProperty("dateModified")]
		public DateTime DateModified { get; set; }

		[JsonProperty("birthday")]
		public DateTime? Birthday { get; set; }

		[JsonProperty("anniversary")]
		public DateTime? Anniversary { get; set; }

		[JsonProperty("purchaseDate")]
		public DateTime? PurchaseDate { get; set; }
	}
}