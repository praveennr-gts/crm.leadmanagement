using Newtonsoft.Json;

namespace Gabriels.CRM.DataAccessLayer.Entities.ContactsES
{
	public class PreferenceContainerESInfo
	{
		[JsonProperty("residentialBuyer")]
		public ResidentialBuyerESInfo ResidentialBuyer { get; set; }

		[JsonProperty("commercialBuyer")]
		public CommercialBuyerESInfo CommercialBuyer { get; set; }

		[JsonProperty("seller")]
		public SellerESInfo Seller { get; set; }

		[JsonProperty("renter")]
		public RenterESInfo Renter { get; set; }

		[JsonProperty("landlord")]
		public LandlordESInfo Landlord { get; set; }
	}
}