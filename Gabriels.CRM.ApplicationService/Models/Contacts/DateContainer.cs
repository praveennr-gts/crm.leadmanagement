using Newtonsoft.Json;
using System;
using System.Runtime.Serialization;

namespace Gabriels.CRM.ApplicationService.Models.Contacts
{
	/// <summary>
	/// Contact's dates used to synchronize with DE Intranet => Contacts API
	/// </summary>
	/// <summary>
	/// Check if this class is used anymore.
	/// </summary>
	[Obsolete]
	[DataContract(Namespace = "", Name = "Date")]
	public class DateContainer
	{
		[JsonProperty("dateCreated")]
		public DateTime DateCreated { get; set; }

		[JsonProperty("dateModified")]
		public DateTime DateModified { get; set; }

		[JsonProperty("lastActive")]
		public DateTime? LastActive { get; set; }

		[JsonProperty("birthday")]
		public DateTime? Birthday { get; set; }

		[JsonProperty("anniversary")]
		public DateTime? Anniversary { get; set; }

		[JsonProperty("purchaseDate")]
		public DateTime? PurchaseDate { get; set; }

		[JsonProperty("dateAssigned")]
		public DateTime? DateAssigned { get; set; }
	}
}
