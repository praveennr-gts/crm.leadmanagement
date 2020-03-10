using System.Collections.Generic;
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

		[JsonProperty("budget")]
		public decimal? Budget { get; set; }

		[JsonProperty("lotAcreage")]
		public string LotAcreage { get; set; }

		[JsonProperty("levelOfInterest")]
		public string LevelOfInterest { get; set; }

		[JsonProperty("isPrimaryResidence", DefaultValueHandling = DefaultValueHandling.Include)]
		public bool? IsPrimaryResidence { get; set; }

		[JsonProperty("isIncomeProperty", DefaultValueHandling = DefaultValueHandling.Include)]
		public bool? IsIncomeProperty { get; set; }

		[JsonProperty("isDoormanRequired", DefaultValueHandling = DefaultValueHandling.Include)]
		public bool? IsDoormanRequired { get; set; }

		[JsonProperty("petsAllowed", DefaultValueHandling = DefaultValueHandling.Include)]
		public bool? PetsAllowed { get; set; }

		[JsonProperty("isCurrentlyRenting", DefaultValueHandling = DefaultValueHandling.Include)]
		public bool? IsCurrentlyRenting { get; set; }

		[JsonProperty("lifeStyles")]
		public IEnumerable<string> LifeStyles { get; set; }

		[JsonProperty("channel")]
		public string Channel { get; set; }

		[JsonProperty("propertyTypes")]
		public IEnumerable<string> PropertyTypes { get; set; }

		[JsonProperty("locations")]
		public IEnumerable<string> Locations { get; set; }

		[JsonProperty("listings")]
		public IEnumerable<AddressESInfo> Listings { get; set; }

		[JsonProperty("propertyPurpose")]
		public string PropertyPurpose { get; set; }
	}
}