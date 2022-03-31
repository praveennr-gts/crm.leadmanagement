using Newtonsoft.Json;
using System.Collections.Generic;
using System.Runtime.Serialization;

namespace Gabriels.CRM.ApplicationService.Models.Contacts
{
	[DataContract(Namespace = "", Name = "CommercialBuyer")]
	public class CommercialBuyer
	{
		[DataMember(Name = "Price", EmitDefaultValue = false)]
		[JsonProperty("price")]
		public DecimalInterval Price { get; set; }

		[DataMember(Name = "Budget", EmitDefaultValue = false)]
		[JsonProperty("budget")]
		public decimal? Budget { get; set; }

		[DataMember(Name = "Sqft", EmitDefaultValue = false)]
		[JsonProperty("sqft")]
		public DecimalInterval Sqft { get; set; }

		[DataMember(Name = "CeilingHeight", EmitDefaultValue = false)]
		[JsonProperty("ceilingHeight")]
		public DecimalInterval CeilingHeight { get; set; }

		[DataMember(Name = "CapRate", EmitDefaultValue = false)]
		[JsonProperty("capRate")]
		public DecimalInterval CapRate { get; set; }

		[DataMember(Name = "PercentageOfOffice", EmitDefaultValue = false)]
		[JsonProperty("percentageOfOffice")]
		public DecimalInterval PercentageOfOffice { get; set; }

		[DataMember(Name = "HasLoadingDock", EmitDefaultValue = false)]
		[JsonProperty("hasLoadingDock", DefaultValueHandling = DefaultValueHandling.Include)]
		public bool? HasLoadingDock { get; set; }

		[DataMember(Name = "CustomerTypes", EmitDefaultValue = false)]
		[JsonProperty("customerTypes")]
		public IEnumerable<string> CustomerTypes { get; set; }

		[DataMember(Name = "PropertyDescriptionTypes", EmitDefaultValue = false)]
		[JsonProperty("propertyDescriptionTypes")]
		public IEnumerable<string> PropertyDescriptionTypes { get; set; }
	}
}
