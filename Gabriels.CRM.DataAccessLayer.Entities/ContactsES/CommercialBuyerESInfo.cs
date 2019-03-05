using System.Collections.Generic;
using Newtonsoft.Json;

namespace Gabriels.CRM.DataAccessLayer.Entities.ContactsES
{
	public class CommercialBuyerESInfo
	{
		[JsonProperty("price")]
		public DecimalIntervalESInfo Price { get; set; }

		[JsonProperty("budget")]
		public decimal? Budget { get; set; }

		[JsonProperty("sqft")]
		public DecimalIntervalESInfo Sqft { get; set; }

		[JsonProperty("ceilingHeight")]
		public DecimalIntervalESInfo CeilingHeight { get; set; }

		[JsonProperty("capRate")]
		public DecimalIntervalESInfo CapRate { get; set; }

		[JsonProperty("percentageOfOffice")]
		public DecimalIntervalESInfo PercentageOfOffice { get; set; }

		[JsonProperty("hasLoadingDock", DefaultValueHandling = DefaultValueHandling.Include)]
		public bool? HasLoadingDock { get; set; }

		[JsonProperty("customerTypes")]
		public IEnumerable<string> CustomerTypes { get; set; }

		[JsonProperty("propertyDescriptionTypes")]
		public IEnumerable<string> PropertyDescriptionTypes { get; set; }
	}
}