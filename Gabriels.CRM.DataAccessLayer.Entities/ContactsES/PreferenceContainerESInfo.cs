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
		[JsonProperty("seller")]
		public SellerESInfo Seller { get; set; }

		[Nested]
		[JsonProperty("renter")]
		public RenterESInfo Renter { get; set; }

		[Nested]
		[JsonProperty("landlord")]
		public LandlordESInfo Landlord { get; set; }
	}
}