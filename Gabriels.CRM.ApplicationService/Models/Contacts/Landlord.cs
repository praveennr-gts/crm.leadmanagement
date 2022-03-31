using Newtonsoft.Json;
using System.Collections.Generic;
using System.Runtime.Serialization;

namespace Gabriels.CRM.ApplicationService.Models.Contacts
{
	[DataContract(Namespace = "", Name = "Landlord")]
	public class Landlord
	{
		[DataMember(Name = "ListingPreferences", EmitDefaultValue = false)]
		[JsonProperty("listingPreferences")]
		public List<ListingPreference> ListingPreferences;

		[DataMember(Name = "LevelOfInterest", EmitDefaultValue = false)]
		[JsonProperty("levelOfInterest")]
		public string LevelOfInterest { get; set; }
		
		public Landlord() => ListingPreferences = new List<ListingPreference>();
	}
}
