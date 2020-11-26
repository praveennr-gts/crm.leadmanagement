namespace Gabriels.CRM.BusinessLayer.Entities.Contacts
{
	public class BasePreference
	{
		public string IdListing { get; set; }
		public string Address1 { get; set; }
		public string Address2 { get; set; }
		public string Country { get; set; }
		public string State { get; set; }
		public string City { get; set; }
		public string Zip { get; set; }
		public int? Bedrooms { get; set; }
		public int? Bathrooms { get; set; }
		public decimal? MinPrice { get; set; }
		public decimal? MaxPrice { get; set; }

		public int IdPreference { get; set; }
		public bool Active { get; set; }
		public string Action { get; set; }

		public decimal CityRegionId { get; set; }

		public decimal? Budget { get; set; }
	}
}