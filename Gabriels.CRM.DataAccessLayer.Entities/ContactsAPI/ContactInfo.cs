using Slapper;
using System;

namespace Gabriels.CRM.DataAccessLayer.Entities.ContactsAPI
{
	public class ContactInfo
	{
		[AutoMapper.Id] 
		public int? IdContact { get; set; }

		public string AgentEmail { get; set; }

		public string IdAgent { get; set; }

		public string ContactAgentName { get; set; }

		public string ContactCompanyName { get; set; }

		public string ContactConsultantName { get; set; }

		public string ContactStatus { get; set; }

		public string ContactTitle { get; set; }

		public string ContactFirstName { get; set; }

		public string ContactLastName { get; set; }



		public string ContactAddress1 { get; set; }

		public string ContactAddress2 { get; set; }

		public string ContactCity { get; set; }

		public string ContactState { get; set; }

		public string ContactZip { get; set; }

		public string ContactCountry { get; set; }



		public string ContactMobilePhone { get; set; }

		public string ContactPhone { get; set; }

		public string ContactWorkPhone { get; set; }

		public string ContactEmail { get; set; }

		public string ContactNotes { get; set; }



		public DateTime? ContactAnniversary { get; set; }

		public DateTime? ContactBirthday { get; set; }

		public DateTime? ContactDateCreated { get; set; }

		public DateTime? ContactDateLastActive { get; set; }

		public DateTime? ContactDateModified { get; set; }

		public DateTime? PurchaseDate { get; set; }



		public string LeadType { get; set; }

		public string ContactNotesDateCreated { get; set; }

		public string ContactTags { get; set; }

		public string ContactTypes { get; set; }

		public bool? ContactSubscribedToEmails { get; set; }

		public string ContactOfficeLocation { get; set; }



		public string ContactFamilyMembersBirthday { get; set; }

		public string ContactFamilyMembersEmail { get; set; }

		public string ContactFamilyMembersFirstName { get; set; }

		public string ContactFamilyMembersLastName { get; set; }

		public string ContactFamilyMembersName { get; set; }

		public string ContactFamilyMembers_Notes { get; set; }

		public string ContactFamilyMembersRelationshipType { get; set; }

		public string ContactFamilyMembersFullName { get; set; }



		public int? BedroomsResidentialBuyer { get; set; }

		public int? BathroomsResidentialBuyer { get; set; }

		public decimal? MinPriceResidentialBuyer { get; set; }

		public decimal? MaxPriceResidentialBuyer { get; set; }

		public decimal? MinSqFtResidentialBuyer { get; set; }

		public decimal? MaxSqFtResidentialBuyer { get; set; }

		public decimal? BudgetResidentialBuyer { get; set; }

		public string LotAcreageResidentialBuyer { get; set; }

		public string LevelOfInterestResidentialBuyer { get; set; }

		public bool? IsPrimaryResidenceResidentialBuyer { get; set; }

		public bool? IsIncomePropertyResidentialBuyer { get; set; }

		public bool? IsDoormanRequiredResidentialBuyer { get; set; }

		public bool? PetsAllowedResidentialBuyer { get; set; }

		public bool? IsCurrentlyRentingResidentialBuyer { get; set; }

		public string LifeStylesResidentialBuyer { get; set; }

		public string ChannelResidentialBuyer { get; set; }

		public string PropertyTypesResidentialBuyer { get; set; }

		public string LocationsResidentialBuyer { get; set; }

		public string ListingsResidentialBuyer { get; set; }

		public string PropertyPurposeResidentialBuyer { get; set; }


		public decimal? MinPriceCommercialBuyer { get; set; }

		public decimal? MaxPriceCommercialBuyer { get; set; }

		public decimal? BudgetCommercialBuyer { get; set; }

		public decimal? MinSqFtCommercialBuyer { get; set; }

		public decimal? MaxSqFtCommercialBuyer { get; set; }

		public decimal? MinCeilingHeightCommercialBuyer { get; set; }

		public decimal? MaxCeilingHeightCommercialBuyer { get; set; }

		public decimal? MinCapRateCommercialBuyer { get; set; }

		public decimal? MaxCapRateCommercialBuyer { get; set; }

		public decimal? MinPercentageOfOfficeCommercialBuyer { get; set; }

		public decimal? MaxPercentageOfOfficeCommercialBuyer { get; set; }

		public bool? HasLoadingDockCommercialBuyer { get; set; }

		public string CustomerTypesCommercialBuyer { get; set; }

		public string PropertyDescriptionTypesCommercialBuyer { get; set; }



		public string LevelOfInterestSeller { get; set; }

		public string IdListingSeller { get; set; }

		public string Address1Seller { get; set; }

		public string Address2Seller { get; set; }

		public string CountrySeller { get; set; }

		public string StateSeller { get; set; }

		public string CitySeller { get; set; }

		public string ZipSeller { get; set; }

		public string BedroomsSeller { get; set; }

		public string BathroomsSeller { get; set; }

		public string MinPriceSeller { get; set; }

		public string MaxPriceSeller { get; set; }



		public decimal? BudgetRenter { get; set; }

		public string LevelOfInterestRenter { get; set; }

		public string IdListingRenter { get; set; }

		public string Address1Renter { get; set; }

		public string Address2Renter { get; set; }

		public string CountryRenter { get; set; }

		public string StateRenter { get; set; }

		public string CityRenter { get; set; }

		public string ZipRenter { get; set; }

		public string BedroomsRenter { get; set; }

		public string BathroomsRenter { get; set; }

		public string MinPriceRenter { get; set; }

		public string MaxPriceRenter { get; set; }



		public string Landlord_LevelOfInterestLandlord { get; set; }

		public string IdListingLandlord { get; set; }

		public string Address1Landlord { get; set; }

		public string Address2Landlord { get; set; }

		public string CountryLandlord { get; set; }

		public string StateLandlord { get; set; }

		public string CityLandlord { get; set; }

		public string ZipLandlord { get; set; }

		public string BedroomsLandlord { get; set; }

		public string BathroomsLandlord { get; set; }

		public string MinPriceLandlord { get; set; }

		public string MaxPriceLandlord { get; set; }



		public string Inquired_Listing { get; set; }



		public string ContactInquiredDate { get; set; }

		public string ContactInquiredMessage { get; set; }



		public string ContactSavedListingIds { get; set; }

		public string ContactSavedListingsTitle { get; set; }

		public string ContactSavedSearches { get; set; }

		public string ContactSavedSearchesTitle { get; set; }



		public string ContactViewedListingIds { get; set; }

		public string ContactViewedListingsTitle { get; set; }



		public bool? ContactWebsiteAlertEnabled { get; set; }
	}
}
