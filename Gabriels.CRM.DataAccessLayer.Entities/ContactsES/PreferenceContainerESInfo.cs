using System.Collections.Generic;
using Nest;
using Newtonsoft.Json;

namespace Gabriels.CRM.DataAccessLayer.Entities.ContactsES
{
	public class PreferenceContainerESInfo
	{
		[Nested]
		[JsonProperty("residentialBuyer")]
		public ResidentialBuyerESInfo ResidentialBuyer { get; set; }
		
		[Nested]
		[JsonProperty("commercialBuyer")]
		public CommercialBuyerESInfo CommercialBuyer { get; set; }

		[Nested]
		[JsonProperty("sellers")]
		public List<SellerESInfo> Sellers { get; set; }

		[Nested]
		[JsonProperty("renters")]
		public List<RenterESInfo> Renters { get; set; }

		[Nested]
		[JsonProperty("landlords")]
		public List<LandlordESInfo> Landlords { get; set; }
	}
}