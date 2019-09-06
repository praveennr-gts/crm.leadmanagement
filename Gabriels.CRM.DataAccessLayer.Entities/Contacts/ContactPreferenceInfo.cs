using Slapper;

namespace Gabriels.CRM.DataAccessLayer.Entities.Contacts
{
	public class ContactPreferenceInfo
	{
		[AutoMapper.Id]
		public int IdContact { get; set; }
		public int? Bedrooms { get; set; }
		public int? Bathrooms { get; set; }
		public decimal? MinPriceResidential { get; set; }
		public decimal? MaxPriceResidential { get; set; }
		public decimal? MinSqFtResidential { get; set; }
		public decimal? MaxSqFtResidential { get; set; }
		public decimal? MinPriceCommercial { get; set; }
		public decimal? MaxPriceCommercial { get; set; }
		public decimal? MinSqFtCommercial { get; set; }
		public decimal? MaxSqFtCommercial { get; set; }
		public string LotAcreage { get; set; }
		public bool? IsDoormanRequired { get; set; }
		public bool? PetsAllowed { get; set; }
		public bool? IsPrimaryResidence { get; set; }
		public bool? IsIncomeProperty { get; set; }
		public int? ContactIdStatus { get; set; }
		public bool? IsCurrentlyRenting { get; set; }
		public decimal? MinCeilingHeight { get; set; }
		public decimal? MaxCeilingHeight { get; set; }
		public bool? HasLoadingDock { get; set; }
		public decimal? MinPercentageOfOffice { get; set; }
		public decimal? MaxPercentageOfOffice { get; set; }
		public decimal? MinCapRate { get; set; }
		public decimal? MaxCapRate { get; set; }
		public int? IdLevelOfInterest { get; set; }
		public string LevelOfInterest { get; set; }
		public decimal? ResidentialBudget { get; set; }
		public decimal? CommercialBudget { get; set; }
		public int? Rank { get; set; }
		public int? IdPropertyPurpose { get; set; }
	}
}
