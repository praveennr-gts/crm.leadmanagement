using Newtonsoft.Json;
using System.Collections.Generic;
using System.Runtime.Serialization;

namespace Gabriels.CRM.ApplicationService.Models.Contacts
{
	[DataContract(Namespace = "", Name = "Seller")]
	public class Seller
	{
		[DataMember(Name = "ListingPreferences", EmitDefaultValue = false)]
		[JsonProperty("listingPreferences")]
		public List<ListingPreference> ListingPreferences;

		[DataMember(Name = "LevelOfInterest", EmitDefaultValue = false)]
		[JsonProperty("levelOfInterest")]
		public string LevelOfInterest { get; set; }
		
		public Seller() => ListingPreferences = new List<ListingPreference>();

		public Seller(string idListing, string address1, string city, string state, string country, string zip,
			int? bedrooms, int? bathrooms, DecimalInterval price) : this()
			=> ListingPreferences.Add(new ListingPreference
			{
				IdListing = idListing,
				Address1 = address1,
				City = city,
				State = state,
				Country = country,
				Zip = zip,
				Bedrooms = bedrooms,
				Bathrooms = bathrooms,
				Price = price
			});
	}
}
