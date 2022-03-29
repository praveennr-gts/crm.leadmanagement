using Gabriels.CRM.Common.Utilities;
using Gabriels.CRM.DataAccessLayerContracts.Contacts;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Contact = Gabriels.CRM.ApplicationService.Models.Contacts.Contact;
using ContactInfo = Gabriels.CRM.DataAccessLayer.Entities.ContactsAPI.ContactInfo;

namespace Gabriels.CRM.ApplicationService.Processors
{
	public class DatabaseContactsProcessor : IDatabaseContactsProcessor
	{
		private readonly IContactsApiDAL _contactsApiDAL;

		public DatabaseContactsProcessor(IContactsApiDAL contactsApiDAL)
		{
			_contactsApiDAL = contactsApiDAL;
		}

		/// <summary>
		/// Add database info to the contacts from result.
		/// </summary>
		/// <param name="contacts"></param>
		/// <returns></returns>
		public async Task<IEnumerable<Contact>> MergeDatabaseInfoInExistingContacts(IEnumerable<Contact> contacts)
		{
			if (contacts == null)
			{
				return null;
			}

			var newContacts = contacts.ToList();
			if (!newContacts.Any())
			{
				return new List<Contact>();
			}

			var databaseContactDetails = (await GetContactsDetailsByIdContactsAsync(newContacts.Select(
				contact => contact.ContactId).ToList())).ToList();

			return databaseContactDetails.Any()
				? AddDetailsFromDatabase(newContacts, databaseContactDetails)
				: newContacts;
		}

		private async Task<IEnumerable<ContactInfo>> GetContactsDetailsByIdContactsAsync(IList<int> idContacts)
		{
			var idContactsInfo = HelperMethods.ConvertFromIntListToIntValueInfoList(idContacts);
			return await _contactsApiDAL.GetContactsDetailsByIdContactsAsync(idContactsInfo);
		}

		private static IEnumerable<Contact> AddDetailsFromDatabase(IEnumerable<Contact> contacts,
			IReadOnlyCollection<ContactInfo> details)
			=> (from contact in contacts
				let contactDetails = details.FirstOrDefault(c => c.IdContact == contact.ContactId)
				where contactDetails != null
				select AddExtraDetailToContact(contact, contactDetails)).ToList();

		private static Contact AddExtraDetailToContact(Contact contact, ContactInfo details)
		{
			contact.AgentEmail.PopulateString(details.AgentEmail);
			contact.AgentId.PopulateString(details.IdAgent);
			contact.AgentName.PopulateString(details.ContactAgentName);
			contact.CompanyName.PopulateString(details.ContactCompanyName);
			contact.ConsultantName.PopulateString(details.ContactConsultantName);

			contact.Title.PopulateString(details.ContactTitle);
			contact.FirstName.PopulateString(details.ContactFirstName);
			contact.LastName.PopulateString(details.ContactLastName);
			contact.ContactStatus.PopulateString(details.ContactStatus);

			contact.Address1.PopulateString(details.ContactAddress1);
			contact.Address2.PopulateString(details.ContactAddress2);
			contact.City.PopulateString(details.ContactCity);
			contact.State.PopulateString(details.ContactState);
			contact.Zip.PopulateString(details.ContactZip);
			contact.Country.PopulateString(details.ContactCountry);

			contact.MobilePhone.PopulateString(details.ContactMobilePhone);
			contact.Phone.PopulateString(details.ContactPhone);
			contact.WorkPhone.PopulateString(details.ContactWorkPhone);
			contact.Email.PopulateString(details.ContactEmail);
			contact.ContactNotes.PopulateString(details.ContactNotes);
			contact.ContactNotesDateCreated.PopulateString(details.ContactNotesDateCreated);

			contact.Anniversary.PopulateString(details.ContactAnniversary);
			contact.Birthday.PopulateString(details.ContactBirthday);
			contact.DateCreated.PopulateString(details.ContactDateCreated);
			contact.DateModified.PopulateString(details.ContactDateModified);
			contact.LastActive.PopulateString(details.ContactDateLastActive);
			contact.PurchaseDate.PopulateString(details.PurchaseDate);

			contact.ContactTypes.PopulateString(details.ContactTypes);
			contact.LeadType.PopulateString(details.LeadType);
			contact.OfficeLocation.PopulateString(details.ContactOfficeLocation);
			contact.SubscribedToEmails.PopulateString(details.ContactSubscribedToEmails);
			contact.Tags = details.ContactTags;

			contact.ContactFamilyMembersBirthday.PopulateString(details.ContactFamilyMembersBirthday);
			contact.ContactFamilyMembersEmail.PopulateString(details.ContactFamilyMembersEmail);
			contact.ContactFamilyMembersFirstName.PopulateString(details.ContactFamilyMembersFirstName);
			contact.ContactFamilyMembersLastName.PopulateString(details.ContactFamilyMembersLastName);
			contact.ContactFamilyMembersName.PopulateString(details.ContactFamilyMembersName);
			contact.ContactFamilyMembers_Notes.PopulateString(details.ContactFamilyMembers_Notes);
			contact.ContactFamilyMembersRelationshipType.PopulateString(details.ContactFamilyMembersRelationshipType);
			contact.ContactFamilyMembersFullName.PopulateString(details.ContactFamilyMembersFullName);


			contact.BedroomsResidentialBuyer.PopulateString(details.BedroomsResidentialBuyer);
			contact.BathroomsResidentialBuyer.PopulateString(details.BathroomsResidentialBuyer);
			contact.MinPriceResidentialBuyer.PopulateString(details.MinPriceResidentialBuyer);
			contact.MaxPriceResidentialBuyer.PopulateString(details.MaxPriceResidentialBuyer);
			contact.MinSqFtResidentialBuyer.PopulateString(details.MinSqFtResidentialBuyer);
			contact.MaxSqFtResidentialBuyer.PopulateString(details.MaxSqFtResidentialBuyer);
			contact.BudgetResidentialBuyer.PopulateString(details.BudgetResidentialBuyer);
			contact.LotAcreageResidentialBuyer.PopulateString(details.LotAcreageResidentialBuyer);
			contact.LevelOfInterestResidentialBuyer.PopulateString(details.LevelOfInterestResidentialBuyer);
			contact.IsPrimaryResidenceResidentialBuyer.PopulateString(details.IsPrimaryResidenceResidentialBuyer);
			contact.IsIncomePropertyResidentialBuyer.PopulateString(details.IsIncomePropertyResidentialBuyer);
			contact.IsDoormanRequiredResidentialBuyer.PopulateString(details.IsDoormanRequiredResidentialBuyer);
			contact.PetsAllowedResidentialBuyer.PopulateString(details.PetsAllowedResidentialBuyer);
			contact.IsCurrentlyRentingResidentialBuyer.PopulateString(details.IsCurrentlyRentingResidentialBuyer);
			contact.LifeStylesResidentialBuyer.PopulateString(details.LifeStylesResidentialBuyer);
			contact.ChannelResidentialBuyer.PopulateString(details.ChannelResidentialBuyer);
			contact.PropertyTypesResidentialBuyer.PopulateString(details.PropertyTypesResidentialBuyer);
			contact.LocationsResidentialBuyer.PopulateString(details.LocationsResidentialBuyer);
			contact.ListingsResidentialBuyer.PopulateString(details.ListingsResidentialBuyer);
			contact.PropertyPurposeResidentialBuyer.PopulateString(details.PropertyPurposeResidentialBuyer);


			contact.MinPriceCommercialBuyer.PopulateString(details.MinPriceCommercialBuyer);
			contact.MaxPriceCommercialBuyer.PopulateString(details.MaxPriceCommercialBuyer);
			contact.BudgetCommercialBuyer.PopulateString(details.BudgetCommercialBuyer);
			contact.MinSqFtCommercialBuyer.PopulateString(details.MinSqFtCommercialBuyer);
			contact.MaxSqFtCommercialBuyer.PopulateString(details.MaxSqFtCommercialBuyer);
			contact.MinCeilingHeightCommercialBuyer.PopulateString(details.MinCeilingHeightCommercialBuyer);
			contact.MaxCeilingHeightCommercialBuyer.PopulateString(details.MaxCeilingHeightCommercialBuyer);
			contact.MinCapRateCommercialBuyer.PopulateString(details.MinCapRateCommercialBuyer);
			contact.MaxCapRateCommercialBuyer.PopulateString(details.MaxCapRateCommercialBuyer);
			contact.MinPercentageOfOfficeCommercialBuyer.PopulateString(details.MinPercentageOfOfficeCommercialBuyer);
			contact.MaxPercentageOfOfficeCommercialBuyer.PopulateString(details.MaxPercentageOfOfficeCommercialBuyer);
			contact.HasLoadingDockCommercialBuyer.PopulateString(details.HasLoadingDockCommercialBuyer);
			contact.CustomerTypesCommercialBuyer.PopulateString(details.CustomerTypesCommercialBuyer);
			contact.PropertyDescriptionTypesCommercialBuyer.PopulateString(details.PropertyDescriptionTypesCommercialBuyer);


			contact.LevelOfInterestSeller.PopulateString(details.LevelOfInterestSeller);
			contact.IdListingSeller.PopulateString(details.IdListingSeller);
			contact.Address1Seller.PopulateString(details.Address1Seller);
			contact.Address2Seller.PopulateString(details.Address2Seller);
			contact.CountrySeller.PopulateString(details.CountrySeller);
			contact.StateSeller.PopulateString(details.StateSeller);
			contact.CitySeller.PopulateString(details.CitySeller);
			contact.ZipSeller.PopulateString(details.ZipSeller);
			contact.BedroomsSeller.PopulateString(details.BedroomsSeller);
			contact.BathroomsSeller.PopulateString(details.BathroomsSeller);
			contact.MinPriceSeller.PopulateString(details.MinPriceSeller);
			contact.MaxPriceSeller.PopulateString(details.MaxPriceSeller);


			contact.BudgetRenter.PopulateString(details.BudgetRenter);
			contact.LevelOfInterestRenter.PopulateString(details.LevelOfInterestRenter);
			contact.IdListingRenter.PopulateString(details.IdListingRenter);
			contact.Address1Renter.PopulateString(details.Address1Renter);
			contact.Address2Renter.PopulateString(details.Address2Renter);
			contact.CountryRenter.PopulateString(details.CountryRenter);
			contact.StateRenter.PopulateString(details.StateRenter);
			contact.CityRenter.PopulateString(details.CityRenter);
			contact.ZipRenter.PopulateString(details.ZipRenter);
			contact.BedroomsRenter.PopulateString(details.BedroomsRenter);
			contact.BathroomsRenter.PopulateString(details.BathroomsRenter);
			contact.MinPriceRenter.PopulateString(details.MinPriceRenter);
			contact.MaxPriceRenter.PopulateString(details.MaxPriceRenter);


			contact.Landlord_LevelOfInterestLandlord.PopulateString(details.Landlord_LevelOfInterestLandlord);
			contact.IdListingLandlord.PopulateString(details.IdListingLandlord);
			contact.Address1Landlord.PopulateString(details.Address1Landlord);
			contact.Address2Landlord.PopulateString(details.Address2Landlord);
			contact.CountryLandlord.PopulateString(details.CountryLandlord);
			contact.StateLandlord.PopulateString(details.StateLandlord);
			contact.CityLandlord.PopulateString(details.CityLandlord);
			contact.ZipLandlord.PopulateString(details.ZipLandlord);
			contact.BedroomsLandlord.PopulateString(details.BedroomsLandlord);
			contact.BathroomsLandlord.PopulateString(details.BathroomsLandlord);
			contact.MinPriceLandlord.PopulateString(details.MinPriceLandlord);
			contact.MaxPriceLandlord.PopulateString(details.MaxPriceLandlord);


			contact.Inquired_Listing.PopulateString(details.Inquired_Listing);

			contact.ContactInquiredDate.PopulateString(details.ContactInquiredDate);
			contact.ContactInquiredMessage.PopulateString(details.ContactInquiredMessage);

			contact.ContactSavedListingIds.PopulateString(details.ContactSavedListingIds);
			contact.ContactSavedListingsTitle.PopulateString(details.ContactSavedListingsTitle);
			contact.ContactSavedSearches.PopulateString(details.ContactSavedSearches);
			contact.ContactSavedSearchesTitle.PopulateString(details.ContactSavedSearchesTitle);

			contact.ContactViewedListingIds.PopulateString(details.ContactViewedListingIds);
			contact.ContactViewedListingsTitle.PopulateString(details.ContactViewedListingsTitle);

			contact.ContactWebsiteAlertEnabled.PopulateString(details.ContactWebsiteAlertEnabled);

			return contact;
		}
	}
}
