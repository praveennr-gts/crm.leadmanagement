using Newtonsoft.Json;
using System.Collections.Generic;
using System.Runtime.Serialization;

namespace Gabriels.CRM.ApplicationService.Models.Contacts
{
	[DataContract(Namespace = "", Name = "ResidentialBuyer")]
	public class ResidentialBuyer
	{
		[DataMember(Name = "Bedrooms", EmitDefaultValue = false)]
		[JsonProperty("bedrooms")]
		public int? Bedrooms { get; set; }

		[DataMember(Name = "Bathrooms", EmitDefaultValue = false)]
		[JsonProperty("bathrooms")]
		public int? Bathrooms { get; set; }

		[DataMember(Name = "Price", EmitDefaultValue = false)]
		[JsonProperty("price")]
		public DecimalInterval Price { get; set; }

		[DataMember(Name = "Sqft", EmitDefaultValue = false)]
		[JsonProperty("sqft")]
		public DecimalInterval Sqft { get; set; }

		[DataMember(Name = "Budget", EmitDefaultValue = false)]
		[JsonProperty("budget")]
		public decimal? Budget { get; set; }

		[DataMember(Name = "LotAcreage", EmitDefaultValue = false)]
		[JsonProperty("lotAcreage")]
		public string LotAcreage { get; set; }

		[DataMember(Name = "LevelOfInterest", EmitDefaultValue = false)]
		[JsonProperty("levelOfInterest")]
		public string LevelOfInterest { get; set; }

		[DataMember(Name = "IsPrimaryResidence", EmitDefaultValue = false)]
		[JsonProperty("isPrimaryResidence", DefaultValueHandling = DefaultValueHandling.Include)]
		public bool? IsPrimaryResidence { get; set; }

		[DataMember(Name = "IsIncomeProperty", EmitDefaultValue = false)]
		[JsonProperty("isIncomeProperty", DefaultValueHandling = DefaultValueHandling.Include)]
		public bool? IsIncomeProperty { get; set; }

		[DataMember(Name = "IsDoormanRequired", EmitDefaultValue = false)]
		[JsonProperty("isDoormanRequired", DefaultValueHandling = DefaultValueHandling.Include)]
		public bool? IsDoormanRequired { get; set; }

		[DataMember(Name = "PetsAllowed", EmitDefaultValue = false)]
		[JsonProperty("petsAllowed", DefaultValueHandling = DefaultValueHandling.Include)]
		public bool? PetsAllowed { get; set; }

		[DataMember(Name = "IsCurrentlyRenting", EmitDefaultValue = false)]
		[JsonProperty("isCurrentlyRenting", DefaultValueHandling = DefaultValueHandling.Include)]
		public bool? IsCurrentlyRenting { get; set; }

		[DataMember(Name = "LifeStyles", EmitDefaultValue = false)]
		[JsonProperty("lifeStyles")]
		public IEnumerable<string> LifeStyles { get; set; }

		[DataMember(Name = "Channel", EmitDefaultValue = false)]
		[JsonProperty("channel")]
		public string Channel { get; set; }

		[DataMember(Name = "PropertyTypes", EmitDefaultValue = false)]
		[JsonProperty("propertyTypes")]
		public IEnumerable<string> PropertyTypes { get; set; }

		[DataMember(Name = "Locations", EmitDefaultValue = false)]
		[JsonProperty("locations")]
		public IEnumerable<string> Locations { get; set; }

		[DataMember(Name = "Listings", EmitDefaultValue = false)]
		[JsonProperty("listings")]
		public IEnumerable<Address> Listings { get; set; }

		[DataMember(Name = "PropertyPurpose", EmitDefaultValue = false)]
		[JsonProperty("propertyPurpose")]
		public string PropertyPurpose { get; set; }
	}
}
