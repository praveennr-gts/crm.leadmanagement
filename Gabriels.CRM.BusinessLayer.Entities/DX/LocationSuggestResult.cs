namespace Gabriels.CRM.BusinessLayer.Entities.DX
{
	public class LocationSuggestResult
	{
		public string SuggestFull { get; set; }
		public string IdRegionsFull { get; set; }
		public decimal IdRegion { get; set; }
		public string Neighborhood { get; set; }
		public string City { get; set; }
		public string State { get; set; }
		public string StateAbbreviation { get; set; }
		public string Country { get; set; }
		public string CountryAbbreviation { get; set; }
		public string Zip { get; set; }
		public string SeoPath { get; set; }
		public string Url { get; set; }
        public double SRLevel { get; set; }
        public string RegionName { get; set; }
    }
}

