namespace Gabriels.CRM.DataAccessLayer.Entities.Contacts
{
	public class ContactPreferenceInfo
	{
		public int? Bedrooms { get; set; }
		public int? Bathrooms { get; set; }
		public decimal? MinPriceResidential { get; set; }
		public decimal? MaxPriceResidential { get; set; }
		public double? MinSqFtResidential { get; set; }
		public double? MaxSqFtResidential { get; set; }
		public decimal? MinPriceCommercial { get; set; }
		public decimal? MaxPriceCommercial { get; set; }
		public double? MinSqFtCommercial { get; set; }
		public double? MaxSqFtCommercial { get; set; }
		public double? LotAcreage { get; set; }
		public bool? IsDoormanRequired { get; set; }
		public bool? PetsAllowed { get; set; }
		public bool? IsPrimaryResidence { get; set; }
		public bool? IsIncomeProperty { get; set; }
		public int? IdLeadStatus { get; set; }
		public bool? IsCurrentlyRenting { get; set; }
		public double? MinCeilingHeight { get; set; }
		public double? MaxCeilingHeight { get; set; }
		public bool? HasLoadingDock { get; set; }
		public double? MinPercentageOfOffice { get; set; }
		public double? MaxPercentageOfOffice { get; set; }
		public double? MinCapRate { get; set; }
		public double? MaxCapRate { get; set; }
		public int? LevelOfInterest { get; set; }
	}
}
