using Newtonsoft.Json;

namespace Gabriels.CRM.DataAccessLayer.Entities.ContactsES
{
	public class ResidentialBuyerESInfo
	{
		[JsonProperty("bedrooms")]
		public int? Bedrooms { get; set; }

		[JsonProperty("bathrooms")]
		public int? Bathrooms { get; set; }

		[JsonProperty("price")]
		public DecimalIntervalESInfo Price { get; set; }

		[JsonProperty("sqft")]
		public DecimalIntervalESInfo Sqft { get; set; }

		[JsonProperty("lotAcreage")]
		public string LotAcreage { get; set; }

		[JsonProperty("levelOfInterest")]
		public string LevelOfInterest { get; set; }

		[JsonProperty("isPrimaryResidence")]
		public bool? IsPrimaryResidence { get; set; }

		[JsonProperty("isIncomeProperty")]
		public bool? IsIncomeProperty { get; set; }

		[JsonProperty("isDoormanRequired")]
		public bool? IsDoormanRequired { get; set; }

		[JsonProperty("petsAllowed")]
		public bool? PetsAllowed { get; set; }

		[JsonProperty("isCurrentlyRenting")]
		public bool? IsCurrentlyRenting { get; set; }

		[JsonProperty("lifeStyles")]
		public string[] LifeStyles { get; set; }

		[JsonProperty("channel")]
		public string Channel { get; set; }

		[JsonProperty("propertyTypes")]
		public string[] PropertyTypes { get; set; }

		[JsonProperty("locations")]
		public string[] Locations { get; set; }

		[JsonProperty("listings")]
		public AddressESInfo[] Listings { get; set; }
	}
}