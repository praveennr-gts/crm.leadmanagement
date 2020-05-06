using Nest;
using Newtonsoft.Json;

namespace Gabriels.CRM.DataAccessLayer.Entities.RecordES.Listing.Elements.RentalPeriod
{
	public class Period
	{
		[JsonProperty("seo")]
		public string Seo { get; set; }

		[Nested]
		[JsonProperty("price")]
		public PeriodPrice Price { get; set; }
	}
}