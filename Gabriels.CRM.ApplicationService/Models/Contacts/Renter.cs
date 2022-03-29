using Newtonsoft.Json;
using System.Collections.Generic;
using System.Runtime.Serialization;

namespace Gabriels.CRM.ApplicationService.Models.Contacts
{
	[DataContract(Namespace = "", Name = "Renter")]
	public class Renter
	{
		[DataMember(Name = "ListingPreferences", EmitDefaultValue = false)]
		[JsonProperty("listingPreferences")] 
		public List<ListingPreference> ListingPreferences;

		[DataMember(Name = "Budget", EmitDefaultValue = false)]
		[JsonProperty("budget")]
		public decimal? Budget { get; set; }

		[DataMember(Name = "LevelOfInterest", EmitDefaultValue = false)]
		[JsonProperty("levelOfInterest")]
		public string LevelOfInterest { get; set; }
		
		public Renter() => ListingPreferences = new List<ListingPreference>();
	}
}
