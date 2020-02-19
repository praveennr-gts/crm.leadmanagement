using Dapper;
using Gabriels.CRM.BusinessLayer.Entities.Enums;
using Gabriels.CRM.Common.Logging;
using Gabriels.CRM.DataAccessLayer.Base;
using Gabriels.CRM.DataAccessLayer.Contacts.Metas;
using Gabriels.CRM.DataAccessLayer.Entities.Calendar;
using Gabriels.CRM.DataAccessLayer.Entities.Campaigns;
using Gabriels.CRM.DataAccessLayer.Entities.Common;
using Gabriels.CRM.DataAccessLayer.Entities.Configuration;
using Gabriels.CRM.DataAccessLayer.Entities.Contacts;
using Gabriels.CRM.DataAccessLayer.Entities.ContactsES;
using Gabriels.CRM.DataAccessLayer.Entities.Listings;
using Gabriels.CRM.DataAccessLayer.Utilities;
using Gabriels.CRM.DataAccessLayerContracts.Base.Configuration.ElasticSearch;
using Gabriels.CRM.DataAccessLayerContracts.Base.Configuration.Sql;
using Gabriels.CRM.DataAccessLayerContracts.Contacts;
using Gabriels.CRM.DataAccessLayerContracts.Instrumentation;
using Nest;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Threading.Tasks;

namespace Gabriels.CRM.DataAccessLayer.Contacts
{
	partial class ContactsDAL : BaseDataAccessLayer, IContactsDAL
	{
		private IContactSortDescriptorProvider _contactSortDescriptorProvider;
		private IContactSearchFilterProvider _contactSearchFilterProvider;

		public ContactsDAL(ISqlConfigurationProvider sqlConfigurationProvider, IQueryStatsMessageProvider queryStatsMessageProvider, IElasticSearchClientProvider elasticSearchClientProvider, IElasticSearchConfigurationProvider elasticSearchConfigurationProvider, IContactSortDescriptorProvider contactSortDescriptorProvider, IContactSearchFilterProvider contactSearchFilterProvider)
			: base(sqlConfigurationProvider, queryStatsMessageProvider, elasticSearchClientProvider, elasticSearchConfigurationProvider)
		{
			_contactSortDescriptorProvider = contactSortDescriptorProvider;
			_contactSearchFilterProvider = contactSearchFilterProvider;
		}

		public async Task<ContactInfo> GetContactByIdContactAsync(int idContact, int idAppUser = 0, bool includeCustomerInfo = false, bool isAdminMode = false)
		{
			return await GetContactAsync("usp_CRM_GetContactById", new { IdContact = idContact, IdAppUser = idAppUser, IncludeCustomerInfo = includeCustomerInfo, IsAdminMode = isAdminMode }, includeCustomerInfo, isAdminMode);

		}

		public async Task<ContactInfo> GetContactByIdLeadAsync(int idLead, int idAppUser = 0, bool isAdminMode = false)
		{
			return await GetContactAsync("usp_CRM_GetContactByIdLead", new { idLead = idLead, IdAppUser = idAppUser, IsAdminMode = isAdminMode }, isAdminMode: isAdminMode);
		}

		public async Task<ContactResultInfo> CreateContactAsync(ContactInfo contactInfo, int idWebsite, int idAppUser, int idAccountGroup, int idAccount, string idAgent)
		{
			return await QueryFirstOrDefaultAsync<ContactResultInfo>("usp_CRM_CreateContact",
				new
				{
					IdAppUser = idAppUser,
					IdAgent = idAgent,
					IdAccountGroup = idAccountGroup,
					IdAccount = idAccount,
					Title = contactInfo.Title,
					SubscribedToEmails = contactInfo.SubscribedToEmails,
					FirstName = contactInfo.FirstName,
					LastName = contactInfo.LastName,
					IdParentContact = contactInfo.IdParentContact,
					ExtraInfo = contactInfo.ExtraInfo,
					Consultant = contactInfo.Consultant,
					Birthday = contactInfo.Birthday,
					Anniversary = contactInfo.Anniversary,
					IdPurchaseType = contactInfo.IdPurchaseType,
					PurchaseDate = contactInfo.PurchaseDate,
					AdditionalInfo = contactInfo.AdditionalInfo,
					Website = contactInfo.Website,
					OfficeLocation = contactInfo.OfficeLocation,
					IdWebsite = idWebsite,
					IdCompany = contactInfo.Company != null ? contactInfo.Company.IdCompany : (int?)null,
					CompanyName = contactInfo.Company != null ? contactInfo.Company.Name : null,
					CompanyEmployeeCount = contactInfo.Company != null ? contactInfo.Company.EmployeeCount : null,
					ContactPhones = (contactInfo.Phones ?? new List<ContactPhoneInfo>()).AsTableValuedParameter(TVPType.ContactPhone, TVPColumnDefinition.ContactPhone),
					ContactEmails = (contactInfo.Emails ?? new List<ContactEmailInfo>()).AsTableValuedParameter(TVPType.ContactEmail, TVPColumnDefinition.ContactEmail),
					ContactAddresses = (contactInfo.Addresses ?? new List<ContactAddressInfo>()).AsTableValuedParameter(TVPType.ContactAddress, TVPColumnDefinition.ContactAddress),
					ContactListings = (contactInfo.Listings ?? new List<ContactListingInfo>()).AsTableValuedParameter(TVPType.ContactListing, TVPColumnDefinition.ContactListing),
					ContactFamilyMembers = (contactInfo.FamilyMembers ?? new List<ContactFamilyMemberInfo>()).AsTableValuedParameter(TVPType.ContactFamilyMember, TVPColumnDefinition.ContactFamilyMember),
					ContactTypes = (contactInfo.ContactTypes ?? new List<ContactTypeInfo>()).AsTableValuedParameter(TVPType.ContactType, TVPColumnDefinition.ContactType),
					ContactLocations = (contactInfo.Locations ?? new List<ContactLocationInfo>()).AsTableValuedParameter(TVPType.ContactLocation, TVPColumnDefinition.ContactLocation),
					ContactAreas = (contactInfo.Areas ?? new List<ContactAreaInfo>()).AsTableValuedParameter(TVPType.ContactArea, TVPColumnDefinition.ContactArea),
					ContactPropertyTypes = (contactInfo.PropertyTypes ?? new List<PropertyTypeInfo>()).AsTableValuedParameter(TVPType.ContactPropertyType, TVPColumnDefinition.ContactPropertyType),
					ContactLifeStyles = (contactInfo.LifeStyles ?? new List<LifeStyleInfo>()).AsTableValuedParameter(TVPType.ContactLifeStyle, TVPColumnDefinition.ContactLifeStyle),
					ContactChannels = (contactInfo.Channels ?? new List<ChannelInfo>()).AsTableValuedParameter(TVPType.ContactChannel, TVPColumnDefinition.ContactChannel),
					ContactClientCustomerTypes = (contactInfo.ClientCustomerTypes ?? new List<ClientCustomerTypeInfo>()).AsTableValuedParameter(TVPType.ContactClientCustomerType, TVPColumnDefinition.ContactClientCustomerType),
					ContactPropertyDescriptionTypes = (contactInfo.PropertyDescriptionTypes ?? new List<PropertyDescriptionTypeInfo>()).AsTableValuedParameter(TVPType.ContactPropertyDescriptionType, TVPColumnDefinition.ContactPropertyDescriptionType),
					ContactNotes = (contactInfo.Notes ?? new List<ContactNoteInfo>()).AsTableValuedParameter(TVPType.ContactNoteType, TVPColumnDefinition.ContactNoteType),
					ContactTags = (contactInfo.ContactTags ?? new List<ContactTagInfo>()).AsTableValuedParameter(TVPType.ContactTagType, TVPColumnDefinition.ContactTagType),
					IdContactStatus = contactInfo.IdContactStatus,
					IdLeadType = contactInfo.IdLeadType,
					LeadFlag = contactInfo.Flag,
					Referral = contactInfo.Referral,
					Comments = contactInfo.Comments,
					IdAppUserConsultant = contactInfo.IdAppUserConsultant,
					SecondaryOwners = (contactInfo.SecondaryOwners ?? new List<SecondaryOwnerInfo>()).AsTableValuedParameter(TVPType.SecondaryOwner, TVPColumnDefinition.SecondaryOwner),

					Bedrooms = contactInfo.Preference != null ? contactInfo.Preference.Bedrooms : null,
					Bathrooms = contactInfo.Preference != null ? contactInfo.Preference.Bathrooms : null,
					MinPriceResidential = contactInfo.Preference != null ? contactInfo.Preference.MinPriceResidential : null,
					MaxPriceResidential = contactInfo.Preference != null ? contactInfo.Preference.MaxPriceResidential : null,
					MinSqFtResidential = contactInfo.Preference != null ? contactInfo.Preference.MinSqFtResidential : null,
					MaxSqFtResidential = contactInfo.Preference != null ? contactInfo.Preference.MaxSqFtResidential : null,
					MinPriceCommercial = contactInfo.Preference != null ? contactInfo.Preference.MinPriceCommercial : null,
					MaxPriceCommercial = contactInfo.Preference != null ? contactInfo.Preference.MaxPriceCommercial : null,
					MinSqFtCommercial = contactInfo.Preference != null ? contactInfo.Preference.MinSqFtCommercial : null,
					MaxSqFtCommercial = contactInfo.Preference != null ? contactInfo.Preference.MaxSqFtCommercial : null,
					LotAcreage = contactInfo.Preference != null ? contactInfo.Preference.LotAcreage : null,
					IsDoormanRequired = contactInfo.Preference != null ? contactInfo.Preference.IsDoormanRequired : null,
					PetsAllowed = contactInfo.Preference != null ? contactInfo.Preference.PetsAllowed : null,
					IsPrimaryResidence = contactInfo.Preference != null ? contactInfo.Preference.IsPrimaryResidence : null,
					IsIncomeProperty = contactInfo.Preference != null ? contactInfo.Preference.IsIncomeProperty : null,
					IdLevelOfInterest = contactInfo.Preference != null ? contactInfo.Preference.IdLevelOfInterest : null,
					IsCurrentlyRenting = contactInfo.Preference != null ? contactInfo.Preference.IsCurrentlyRenting : null,
					MinCeilingHeight = contactInfo.Preference != null ? contactInfo.Preference.MinCeilingHeight : null,
					MaxCeilingHeight = contactInfo.Preference != null ? contactInfo.Preference.MaxCeilingHeight : null,
					HasLoadingDock = contactInfo.Preference != null ? contactInfo.Preference.HasLoadingDock : null,
					MinPercentageOfOffice = contactInfo.Preference != null ? contactInfo.Preference.MinPercentageOfOffice : null,
					MaxPercentageOfOffice = contactInfo.Preference != null ? contactInfo.Preference.MaxPercentageOfOffice : null,
					MinCapRate = contactInfo.Preference != null ? contactInfo.Preference.MinCapRate : null,
					MaxCapRate = contactInfo.Preference != null ? contactInfo.Preference.MaxCapRate : null,
					ResidentialBudget = contactInfo.Preference != null ? contactInfo.Preference.ResidentialBudget : null,
					CommercialBudget = contactInfo.Preference != null ? contactInfo.Preference.CommercialBudget : null,
					IdPropertyPurpose = contactInfo.Preference != null ? contactInfo.Preference.IdPropertyPurpose : null,

					SellerIdListing = contactInfo.SellerPreference != null ? contactInfo.SellerPreference.IdListing : null,
					SellerAddress1 = contactInfo.SellerPreference != null ? contactInfo.SellerPreference.Address1 : null,
					SellerAddress2 = contactInfo.SellerPreference != null ? contactInfo.SellerPreference.Address2 : null,
					SellerCountry = contactInfo.SellerPreference != null ? contactInfo.SellerPreference.Country : null,
					SellerState = contactInfo.SellerPreference != null ? contactInfo.SellerPreference.State : null,
					SellerCity = contactInfo.SellerPreference != null ? contactInfo.SellerPreference.City : null,
					SellerZip = contactInfo.SellerPreference != null ? contactInfo.SellerPreference.Zip : null,
					SellerBedrooms = contactInfo.SellerPreference != null ? contactInfo.SellerPreference.Bedrooms : null,
					SellerBathrooms = contactInfo.SellerPreference != null ? contactInfo.SellerPreference.Bathrooms : null,
					SellerMinPrice = contactInfo.SellerPreference != null ? contactInfo.SellerPreference.MinPrice : null,
					SellerMaxPrice = contactInfo.SellerPreference != null ? contactInfo.SellerPreference.MaxPrice : null,

					RenterIdListing = contactInfo.RenterPreference != null ? contactInfo.RenterPreference.IdListing : null,
					RenterAddress1 = contactInfo.RenterPreference != null ? contactInfo.RenterPreference.Address1 : null,
					RenterAddress2 = contactInfo.RenterPreference != null ? contactInfo.RenterPreference.Address2 : null,
					RenterCountry = contactInfo.RenterPreference != null ? contactInfo.RenterPreference.Country : null,
					RenterState = contactInfo.RenterPreference != null ? contactInfo.RenterPreference.State : null,
					RenterCity = contactInfo.RenterPreference != null ? contactInfo.RenterPreference.City : null,
					RenterZip = contactInfo.RenterPreference != null ? contactInfo.RenterPreference.Zip : null,
					RenterBedrooms = contactInfo.RenterPreference != null ? contactInfo.RenterPreference.Bedrooms : null,
					RenterBathrooms = contactInfo.RenterPreference != null ? contactInfo.RenterPreference.Bathrooms : null,
					RenterMinPrice = contactInfo.RenterPreference != null ? contactInfo.RenterPreference.MinPrice : null,
					RenterMaxPrice = contactInfo.RenterPreference != null ? contactInfo.RenterPreference.MaxPrice : null,
					RenterBudget = contactInfo.RenterPreference != null ? contactInfo.RenterPreference.Budget : null,

					LandlordIdListing = contactInfo.LandlordPreference != null ? contactInfo.LandlordPreference.IdListing : null,
					LandlordAddress1 = contactInfo.LandlordPreference != null ? contactInfo.LandlordPreference.Address1 : null,
					LandlordAddress2 = contactInfo.LandlordPreference != null ? contactInfo.LandlordPreference.Address2 : null,
					LandlordCountry = contactInfo.LandlordPreference != null ? contactInfo.LandlordPreference.Country : null,
					LandlordState = contactInfo.LandlordPreference != null ? contactInfo.LandlordPreference.State : null,
					LandlordCity = contactInfo.LandlordPreference != null ? contactInfo.LandlordPreference.City : null,
					LandlordZip = contactInfo.LandlordPreference != null ? contactInfo.LandlordPreference.Zip : null,
					LandlordBedrooms = contactInfo.LandlordPreference != null ? contactInfo.LandlordPreference.Bedrooms : null,
					LandlordBathrooms = contactInfo.LandlordPreference != null ? contactInfo.LandlordPreference.Bathrooms : null,
					LandlordMinPrice = contactInfo.LandlordPreference != null ? contactInfo.LandlordPreference.MinPrice : null,
					LandlordMaxPrice = contactInfo.LandlordPreference != null ? contactInfo.LandlordPreference.MaxPrice : null
				});
		}

		public async Task<ContactResultInfo> UpdateContactAsync(ContactInfo contactInfo, int idWebsite, int idAppUser)
		{
			return await QueryFirstOrDefaultAsync<ContactResultInfo>("usp_CRM_UpdateContact",
				new
				{
					IdContact = contactInfo.IdContact,
					SubscribedToEmails = contactInfo.SubscribedToEmails,
					FirstName = contactInfo.FirstName,
					LastName = contactInfo.LastName,
					ExtraInfo = contactInfo.ExtraInfo,
					Active = contactInfo.Active,
					IdAgent = contactInfo.IdAgent,
					IdAppUser = idAppUser,
					Title = contactInfo.Title,
					Consultant = contactInfo.Consultant,
					Birthday = contactInfo.Birthday,
					Anniversary = contactInfo.Anniversary,
					IdPurchaseType = contactInfo.IdPurchaseType,
					PurchaseDate = contactInfo.PurchaseDate,
					AdditionalInfo = contactInfo.AdditionalInfo,
					contactInfo.Website,
					contactInfo.OfficeLocation,
					IdWebsite = idWebsite,
					IdCompany = contactInfo.Company != null ? contactInfo.Company.IdCompany : (int?)null,
					CompanyName = contactInfo.Company != null ? contactInfo.Company.Name : null,
					CompanyEmployeeCount = contactInfo.Company != null ? contactInfo.Company.EmployeeCount : null,
					ContactPhones = (contactInfo.Phones ?? new List<ContactPhoneInfo>()).AsTableValuedParameter(TVPType.ContactPhone, TVPColumnDefinition.ContactPhone),
					ContactEmails = (contactInfo.Emails ?? new List<ContactEmailInfo>()).AsTableValuedParameter(TVPType.ContactEmail, TVPColumnDefinition.ContactEmail),
					ContactAddresses = (contactInfo.Addresses ?? new List<ContactAddressInfo>()).AsTableValuedParameter(TVPType.ContactAddress, TVPColumnDefinition.ContactAddress),
					ContactListings = (contactInfo.Listings ?? new List<ContactListingInfo>()).AsTableValuedParameter(TVPType.ContactListing, TVPColumnDefinition.ContactListing),
					ContactFamilyMembers = (contactInfo.FamilyMembers ?? new List<ContactFamilyMemberInfo>()).AsTableValuedParameter(TVPType.ContactFamilyMember, TVPColumnDefinition.ContactFamilyMember),
					ContactTypes = (contactInfo.ContactTypes ?? new List<ContactTypeInfo>()).AsTableValuedParameter(TVPType.ContactType, TVPColumnDefinition.ContactType),
					ContactLocations = (contactInfo.Locations ?? new List<ContactLocationInfo>()).AsTableValuedParameter(TVPType.ContactLocation, TVPColumnDefinition.ContactLocation),
					ContactAreas = (contactInfo.Areas ?? new List<ContactAreaInfo>()).AsTableValuedParameter(TVPType.ContactArea, TVPColumnDefinition.ContactArea),
					ContactPropertyTypes = (contactInfo.PropertyTypes ?? new List<PropertyTypeInfo>()).AsTableValuedParameter(TVPType.ContactPropertyType, TVPColumnDefinition.ContactPropertyType),
					ContactLifeStyles = (contactInfo.LifeStyles ?? new List<LifeStyleInfo>()).AsTableValuedParameter(TVPType.ContactLifeStyle, TVPColumnDefinition.ContactLifeStyle),
					ContactChannels = (contactInfo.Channels ?? new List<ChannelInfo>()).AsTableValuedParameter(TVPType.ContactChannel, TVPColumnDefinition.ContactChannel),
					ContactClientCustomerTypes = (contactInfo.ClientCustomerTypes ?? new List<ClientCustomerTypeInfo>()).AsTableValuedParameter(TVPType.ContactClientCustomerType, TVPColumnDefinition.ContactClientCustomerType),
					ContactPropertyDescriptionTypes = (contactInfo.PropertyDescriptionTypes ?? new List<PropertyDescriptionTypeInfo>()).AsTableValuedParameter(TVPType.ContactPropertyDescriptionType, TVPColumnDefinition.ContactPropertyDescriptionType),
					ContactNotes = (contactInfo.Notes ?? new List<ContactNoteInfo>()).AsTableValuedParameter(TVPType.ContactNoteType, TVPColumnDefinition.ContactNoteType),
					ContactTags = (contactInfo.ContactTags ?? new List<ContactTagInfo>()).AsTableValuedParameter(TVPType.ContactTagType, TVPColumnDefinition.ContactTagType),
					IdContactStatus = contactInfo.IdContactStatus,
					IdLeadType = contactInfo.IdLeadType,
					LeadFlag = contactInfo.Flag,
					Referral = contactInfo.Referral,
					Comments = contactInfo.Comments,
					IdAppUserConsultant = contactInfo.IdAppUserConsultant,
					SecondaryOwners = (contactInfo.SecondaryOwners ?? new List<SecondaryOwnerInfo>()).AsTableValuedParameter(TVPType.SecondaryOwner, TVPColumnDefinition.SecondaryOwner),

					Bedrooms = contactInfo.Preference != null ? contactInfo.Preference.Bedrooms : null,
					Bathrooms = contactInfo.Preference != null ? contactInfo.Preference.Bathrooms : null,
					MinPriceResidential = contactInfo.Preference != null ? contactInfo.Preference.MinPriceResidential : null,
					MaxPriceResidential = contactInfo.Preference != null ? contactInfo.Preference.MaxPriceResidential : null,
					MinSqFtResidential = contactInfo.Preference != null ? contactInfo.Preference.MinSqFtResidential : null,
					MaxSqFtResidential = contactInfo.Preference != null ? contactInfo.Preference.MaxSqFtResidential : null,
					MinPriceCommercial = contactInfo.Preference != null ? contactInfo.Preference.MinPriceCommercial : null,
					MaxPriceCommercial = contactInfo.Preference != null ? contactInfo.Preference.MaxPriceCommercial : null,
					MinSqFtCommercial = contactInfo.Preference != null ? contactInfo.Preference.MinSqFtCommercial : null,
					MaxSqFtCommercial = contactInfo.Preference != null ? contactInfo.Preference.MaxSqFtCommercial : null,
					LotAcreage = contactInfo.Preference != null ? contactInfo.Preference.LotAcreage : null,
					IsDoormanRequired = contactInfo.Preference != null ? contactInfo.Preference.IsDoormanRequired : null,
					PetsAllowed = contactInfo.Preference != null ? contactInfo.Preference.PetsAllowed : null,
					IsPrimaryResidence = contactInfo.Preference != null ? contactInfo.Preference.IsPrimaryResidence : null,
					IsIncomeProperty = contactInfo.Preference != null ? contactInfo.Preference.IsIncomeProperty : null,
					IdLevelOfInterest = contactInfo.Preference != null ? contactInfo.Preference.IdLevelOfInterest : null,
					IsCurrentlyRenting = contactInfo.Preference != null ? contactInfo.Preference.IsCurrentlyRenting : null,
					MinCeilingHeight = contactInfo.Preference != null ? contactInfo.Preference.MinCeilingHeight : null,
					MaxCeilingHeight = contactInfo.Preference != null ? contactInfo.Preference.MaxCeilingHeight : null,
					HasLoadingDock = contactInfo.Preference != null ? contactInfo.Preference.HasLoadingDock : null,
					MinPercentageOfOffice = contactInfo.Preference != null ? contactInfo.Preference.MinPercentageOfOffice : null,
					MaxPercentageOfOffice = contactInfo.Preference != null ? contactInfo.Preference.MaxPercentageOfOffice : null,
					MinCapRate = contactInfo.Preference != null ? contactInfo.Preference.MinCapRate : null,
					MaxCapRate = contactInfo.Preference != null ? contactInfo.Preference.MaxCapRate : null,
					ResidentialBudget = contactInfo.Preference != null ? contactInfo.Preference.ResidentialBudget : null,
					CommercialBudget = contactInfo.Preference != null ? contactInfo.Preference.CommercialBudget : null,
					IdPropertyPurpose = contactInfo.Preference != null ? contactInfo.Preference.IdPropertyPurpose : null,

					SellerIdListing = contactInfo.SellerPreference != null ? contactInfo.SellerPreference.IdListing : null,
					SellerAddress1 = contactInfo.SellerPreference != null ? contactInfo.SellerPreference.Address1 : null,
					SellerAddress2 = contactInfo.SellerPreference != null ? contactInfo.SellerPreference.Address2 : null,
					SellerCountry = contactInfo.SellerPreference != null ? contactInfo.SellerPreference.Country : null,
					SellerState = contactInfo.SellerPreference != null ? contactInfo.SellerPreference.State : null,
					SellerCity = contactInfo.SellerPreference != null ? contactInfo.SellerPreference.City : null,
					SellerZip = contactInfo.SellerPreference != null ? contactInfo.SellerPreference.Zip : null,
					SellerBedrooms = contactInfo.SellerPreference != null ? contactInfo.SellerPreference.Bedrooms : null,
					SellerBathrooms = contactInfo.SellerPreference != null ? contactInfo.SellerPreference.Bathrooms : null,
					SellerMinPrice = contactInfo.SellerPreference != null ? contactInfo.SellerPreference.MinPrice : null,
					SellerMaxPrice = contactInfo.SellerPreference != null ? contactInfo.SellerPreference.MaxPrice : null,

					RenterIdListing = contactInfo.RenterPreference != null ? contactInfo.RenterPreference.IdListing : null,
					RenterAddress1 = contactInfo.RenterPreference != null ? contactInfo.RenterPreference.Address1 : null,
					RenterAddress2 = contactInfo.RenterPreference != null ? contactInfo.RenterPreference.Address2 : null,
					RenterCountry = contactInfo.RenterPreference != null ? contactInfo.RenterPreference.Country : null,
					RenterState = contactInfo.RenterPreference != null ? contactInfo.RenterPreference.State : null,
					RenterCity = contactInfo.RenterPreference != null ? contactInfo.RenterPreference.City : null,
					RenterZip = contactInfo.RenterPreference != null ? contactInfo.RenterPreference.Zip : null,
					RenterBedrooms = contactInfo.RenterPreference != null ? contactInfo.RenterPreference.Bedrooms : null,
					RenterBathrooms = contactInfo.RenterPreference != null ? contactInfo.RenterPreference.Bathrooms : null,
					RenterMinPrice = contactInfo.RenterPreference != null ? contactInfo.RenterPreference.MinPrice : null,
					RenterMaxPrice = contactInfo.RenterPreference != null ? contactInfo.RenterPreference.MaxPrice : null,
					RenterBudget = contactInfo.RenterPreference != null ? contactInfo.RenterPreference.Budget : null,

					LandlordIdListing = contactInfo.LandlordPreference != null ? contactInfo.LandlordPreference.IdListing : null,
					LandlordAddress1 = contactInfo.LandlordPreference != null ? contactInfo.LandlordPreference.Address1 : null,
					LandlordAddress2 = contactInfo.LandlordPreference != null ? contactInfo.LandlordPreference.Address2 : null,
					LandlordCountry = contactInfo.LandlordPreference != null ? contactInfo.LandlordPreference.Country : null,
					LandlordState = contactInfo.LandlordPreference != null ? contactInfo.LandlordPreference.State : null,
					LandlordCity = contactInfo.LandlordPreference != null ? contactInfo.LandlordPreference.City : null,
					LandlordZip = contactInfo.LandlordPreference != null ? contactInfo.LandlordPreference.Zip : null,
					LandlordBedrooms = contactInfo.LandlordPreference != null ? contactInfo.LandlordPreference.Bedrooms : null,
					LandlordBathrooms = contactInfo.LandlordPreference != null ? contactInfo.LandlordPreference.Bathrooms : null,
					LandlordMinPrice = contactInfo.LandlordPreference != null ? contactInfo.LandlordPreference.MinPrice : null,
					LandlordMaxPrice = contactInfo.LandlordPreference != null ? contactInfo.LandlordPreference.MaxPrice : null
				});
		}

		public async Task<int> DeleteContactAsync(int idContact)
		{
			return await ExecuteAsync("usp_CRM_DeleteContact", new { IdContact = idContact });
		}
		public async Task<IEnumerable<ContactFamilyMemberInfo>> GetContactFamilyMembersByIdContactAsync(int idContact)
		{
			return await QueryAsync<ContactFamilyMemberInfo>("usp_GetContactFamilyMembersByIdContact", new { IdContact = idContact });
		}
		public async Task<IEnumerable<ContactNoteESInfo>> GetAllContactNotesByIdContactAsync(int idContact)
		{
			return await QueryAsync<ContactNoteESInfo>("usp_CRM_GetAllContactNotesByIdContact", new { IdContact = idContact });
		}
		public async Task AddContactNoteAsync(int idAppUser, ContactNoteInfo contactNote)
		{
			await ExecuteAsync("usp_CRM_AddContactNote", new { IdAppUser = idAppUser, IdContact = contactNote.IdContact, Note = contactNote.Note });

		}

		public async Task UpdateContactNoteAsync(ContactNoteInfo contactNote)
		{
			await ExecuteAsync("usp_CRM_UpdateContactNote", new { IdContactNote = contactNote.IdContactNote, Note = contactNote.Note });
		}

		public async Task DeleteContactNoteAsync(int idContactNote)
		{
			await ExecuteAsync("usp_CRM_DeleteContactNote", new { IdContactNote = idContactNote });
		}

		public async Task<Tuple<IEnumerable<ContactNoteInfo>, int>> GetContactNotesAsync(int idContact, int idAppUser, int recordsFrom = 0, int? recordsTo = null)
		{
			var result = await QueryMultipleAsync<ContactNoteInfo, int>("usp_CRM_GetContactsNotes", new
			{
				IdContact = idContact,
				IdAppUser = idAppUser,
				RecordsFrom = recordsFrom + 1,
				RecordsTo = recordsTo
			});

			return new Tuple<IEnumerable<ContactNoteInfo>, int>(result.Item1, result.Item2.FirstOrDefault());
		}

		public async Task<Tuple<IEnumerable<ContactESInfo>, int>> SearchContactsAsync(
																	int idAppUser,
																	string accountHierarchy,
																	string idAgent,
																	IEnumerable<int> idContacts,
																	IEnumerable<string> tags,
																	int recordsFrom,
																	int? size,
																	string searchTerm,
																	string orderBy,
																	bool orderAscending,
																	IEnumerable<string> contactTypeKeys,
																	IEnumerable<string> excludedContactTypeKeys,
																	IEnumerable<string> contactStatusesKeys,
																	IEnumerable<string> leadTypeKeys,
																	string leadFlag,
																	IEnumerable<int> idAppUserConsultants,
																	bool secondaryOwnerAssignment,
																	bool allowAccessAgentContacts,
																	bool allowAccessBrokerContacts,
																	IEnumerable<string> teamMemberIdAgents)
		{
			try
			{
				var sharedContactTags = (await GetContactTagsAsync(idAppUser, includeCompanySendOnly: true)).Where(item => item.IsCompanySendOnly);
				var miscFilter = _contactSearchFilterProvider.GetIdContactsFilter(idContacts) &&
								   _contactSearchFilterProvider.GetSearchTermFilter(searchTerm) &&
								   _contactSearchFilterProvider.GetTagsFilter(tags) &&
								   _contactSearchFilterProvider.GetContactsTypesFilter(contactTypeKeys) &&
								   _contactSearchFilterProvider.GetContactsTypesFilter(excludedContactTypeKeys, true) &&
								   _contactSearchFilterProvider.GetContactStatusesFilter(contactStatusesKeys) &&
								   _contactSearchFilterProvider.GetLeadTypesFilter(leadTypeKeys) &&
								   _contactSearchFilterProvider.GetLeadFlagFilter(leadFlag) &&
								   _contactSearchFilterProvider.GetConsultantsFilter(idAppUserConsultants, secondaryOwnerAssignment);

				var agentFilter = _contactSearchFilterProvider.GetAgentFilter(idAgent, allowAccessAgentContacts, allowAccessBrokerContacts, sharedContactTags) ||
									_contactSearchFilterProvider.GetAgentFilter(teamMemberIdAgents);

				var accountFilter = _contactSearchFilterProvider.GetAccountHierarchyFilter(accountHierarchy);


				var secondaryOwnerFilter = _contactSearchFilterProvider.GetSecondaryOwnerFilter(accountHierarchy);


				var queryContainer = miscFilter && agentFilter && (accountFilter || secondaryOwnerFilter);

				var sortDescriptor = _contactSortDescriptorProvider.GetSortDescriptor(orderBy, orderAscending);

				var searchDescriptor = new SearchDescriptor<ContactESInfo>().From(recordsFrom).Size(size ?? 10)
										   .Query(query => queryContainer)
										   .Sort(sort => sortDescriptor)
										   .TrackTotalHits(true);

				var elasticClient = ElasticSearchClientProvider.GetClient();

				var result = await elasticClient.SearchAsync<ContactESInfo>(search => searchDescriptor);

				if (!result.IsValid)
				{
					throw new CRMException(result.DebugInformation, result.OriginalException);
				}

				return new Tuple<IEnumerable<ContactESInfo>, int>(result.Documents, (int)result.Total);
			}
			catch (Exception ex)
			{
				throw new CRMException(ex);
			}
		}

		public async Task<Tuple<IEnumerable<ContactESInfo>, int>> SearchContactsByIdsAsync(
																	IEnumerable<int> idContacts,
																	int recordsFrom = 0,
																	int size = 10)
		{
			try
			{

				var searchDescriptor = new SearchDescriptor<ContactESInfo>().From(recordsFrom).Size(size)
				   .Query(query =>
				   _contactSearchFilterProvider.GetIdContactsFilter(idContacts));

				var elasticClient = ElasticSearchClientProvider.GetClient();

				var result = await elasticClient.SearchAsync<ContactESInfo>(search => searchDescriptor);

				if (!result.IsValid)
				{
					throw new CRMException(result.DebugInformation, result.OriginalException);
				}

				return new Tuple<IEnumerable<ContactESInfo>, int>(result.Documents, (int)result.Total);
			}
			catch (Exception ex)
			{
				throw new CRMException(ex);
			}
		}

		public async Task<Tuple<IEnumerable<ContactESInfo>, int>> SearchContactsByAgentAndDateAssignedAsync(
			string accountHierarchy,
			string idAgent,
			DateTime startAssignedServerDate,
			DateTime endAssignedServerDate,
			int recordsFrom,
			int? size,
			string orderBy,
			bool orderAscending,
			string searchTerm)
		{
			try
			{
				var queryContainer = _contactSearchFilterProvider.GetSearchTermFilter(searchTerm) &&
									_contactSearchFilterProvider.GetAccountHierarchyFilter(accountHierarchy) &&
									_contactSearchFilterProvider.GetRequiredAgentFilter(idAgent) &&
									_contactSearchFilterProvider.GetDateAssignedFilter(startAssignedServerDate,
										endAssignedServerDate);

				var sortDescriptor = _contactSortDescriptorProvider.GetSortDescriptor(orderBy, orderAscending);

				var searchDescriptor = new SearchDescriptor<ContactESInfo>().From(recordsFrom)
					.Size(size ?? 15)
					.Source(s => s.Includes(
						i => i.Fields(
							f => f.Id,
							f => f.Date.DateCreated,
							f => f.FirstName,
							f => f.LastName,
							f => f.AgentName,
							f => f.Date.DateAssigned,
							f => f.Lead.Type,
							f => f.Date.LastActive
						))).Query(query => queryContainer).Sort(sort => sortDescriptor);
				var elasticClient = ElasticSearchClientProvider.GetClient();
				var result = await elasticClient.SearchAsync<ContactESInfo>(search => searchDescriptor);
				if (!result.IsValid)
				{
					throw new CRMException(result.DebugInformation, result.OriginalException);
				}

				return new Tuple<IEnumerable<ContactESInfo>, int>(result.Documents, (int) result.Total);
			}
			catch (Exception ex)
			{
				throw new CRMException(ex);
			}
		}

		public async Task<Tuple<IEnumerable<ContactESInfo>, int>> SearchFollowUpContactsAsync(
														string accountHierarchy,
														string idAgent,
														DateTime? startLastActiveDate,
														DateTime endLastActiveDate,
														int recordsFrom,
														int? size,
														string orderBy,
														bool orderAscending,
														string contactStatus)
		{
			try
			{
				var queryContainer = _contactSearchFilterProvider.GetAccountHierarchyFilter(accountHierarchy) &&
									   _contactSearchFilterProvider.GetRequiredAgentFilter(idAgent) &&
									   _contactSearchFilterProvider.GetLastActiveDateFilter(startLastActiveDate, endLastActiveDate) &&
									   _contactSearchFilterProvider.GetContactStatusesFilter(new List<string> { contactStatus });

				var sortDescriptor = _contactSortDescriptorProvider.GetSortDescriptor(orderBy, orderAscending);

				var searchDescriptor = new SearchDescriptor<ContactESInfo>().From(recordsFrom).Size(size ?? 15)
										.Source(s => s
											.Includes(i => i
												.Fields(
													f => f.Id,
													f => f.Date.LastActive,
													f => f.FirstName,
													f => f.LastName,
													f => f.Emails,
													f => f.Phones
												)
											)
										)
										.Query(query => queryContainer).Sort(sort => sortDescriptor);

				var elasticClient = ElasticSearchClientProvider.GetClient();

				var result = await elasticClient.SearchAsync<ContactESInfo>(search => searchDescriptor);

				if (!result.IsValid)
				{
					throw new CRMException(result.DebugInformation, result.OriginalException);
				}

				return new Tuple<IEnumerable<ContactESInfo>, int>(result.Documents, (int)result.Total);
			}
			catch (Exception ex)
			{
				throw new CRMException(ex);
			}
		}
		public async Task<Tuple<IEnumerable<ContactESInfo>, int>> SearchContactsByFields(
														string accountHierarchy,
														string idAgent,
														bool isAdmin,
														Dictionary<string, object> fields,
														int recordsFrom,
														int? size,
														string orderBy,
														bool orderAscending)
		{
			try
			{
				var queryContainer = _contactSearchFilterProvider.GetAccountHierarchyFilter(accountHierarchy) 
									&& (isAdmin && string.IsNullOrEmpty(idAgent) 
										? _contactSearchFilterProvider.GetUnassignedAgentFilter()
										: _contactSearchFilterProvider.GetRequiredAgentFilter(idAgent));

				var fieldsQueryContainer = new QueryContainer();
				foreach (var field in fields)
				{
					fieldsQueryContainer = fieldsQueryContainer && _contactSearchFilterProvider.GetFieldFilter(field.Key, field.Value, true);
				}

				queryContainer = queryContainer && fieldsQueryContainer;

				var sortDescriptor = _contactSortDescriptorProvider.GetSortDescriptor(orderBy, orderAscending);

				var searchDescriptor = new SearchDescriptor<ContactESInfo>().From(recordsFrom).Size(size ?? 15)
										.Query(query => queryContainer).Sort(sort => sortDescriptor);

				var elasticClient = ElasticSearchClientProvider.GetClient();

				var result = await elasticClient.SearchAsync<ContactESInfo>(search => searchDescriptor);

				if (!result.IsValid)
				{
					throw new CRMException(result.DebugInformation, result.OriginalException);
				}

				return new Tuple<IEnumerable<ContactESInfo>, int>(result.Documents, (int)result.Total);
			}
			catch (Exception ex)
			{
				throw new CRMException(ex);
			}
		}

		public async Task<IEnumerable<ContactTypeInfo>> GetContactTypesAsync(int? idWebsite = null)
		{
			return await QueryAsync<ContactTypeInfo>("usp_Configuration_ContactTypes", new { IdWebsite = idWebsite });
		}

		public async Task<IEnumerable<ContactTypeInfo>> GetContactTypesByIdContactAsync(int idContact)
		{
			return await QueryAsync<ContactTypeInfo>("usp_GetContactTypesByIdContact", new { IdContact = idContact });
		}

		public async Task<IEnumerable<ContactInfo>> GetContactsByParentContactIdAsync(int idContact)
		{
			return await QueryAsync<ContactInfo>("usp_CRM_GetContactByParentContactId", new { IdParentContact = idContact });
		}

		public async Task<IEnumerable<ContactPhoneTypeInfo>> GetContactPhoneTypesAsync()
		{
			return await QueryAsync<ContactPhoneTypeInfo>("usp_GetContactPhoneTypes");
		}

		public async Task<IEnumerable<ContactRelationshipTypeInfo>> GetContactRelationshipTypesAsync()
		{
			return await QueryAsync<ContactRelationshipTypeInfo>("usp_CRM_GetContactRelationshipTypes");
		}

		public async Task<IEnumerable<ContactCompanyInfo>> GetContactCompaniesByIdWebsiteAsync(int idWebsite)
		{
			return await QueryAsync<ContactCompanyInfo>("usp_GetContactCompaniesByIdWebsite", new { IdWebsite = idWebsite });
		}

		public async Task<IEnumerable<ContactInfo>> GetShowingAgentsAsync(int idAccountGroup, int idAccount)
		{
			return await QueryAsync<ContactInfo>("usp_Listing_GetShowingAgents", new { IdAccountGroup = idAccountGroup, IdAccount = idAccount });
		}

		public async Task<ContactFamilyMemberInfo> ConvertContactFamilyMemberToContactAsync(int idContactFamilyMember, string firstName, string lastName, string email, IEnumerable<ContactTypeInfo> contactTypes)
		{
			return await QueryFirstOrDefaultAsync<ContactFamilyMemberInfo>("usp_CRM_ConvertFamilyMemberToContact",
				new
				{
					IdContactFamilyMember = idContactFamilyMember,
					FirstName = firstName,
					LastName = lastName,
					Email = email,
					ContactTypes = contactTypes.AsTableValuedParameter(TVPType.ContactType, TVPColumnDefinition.ContactType),
				});
		}

		private async Task<ContactInfo> GetContactAsync(string sql, object parameters, bool includeCustomerInfo = false, bool isAdminMode = false)
		{
			ContactInfo result;

			using (var connection = new SqlConnection(SqlConfigurationProvider.ConnectionString))
			{
				connection.StatisticsEnabled = true;

				await connection.OpenAsync();

				try
				{
					using (var resultSets = await connection.QueryMultipleAsync(sql, parameters, null, SqlConfigurationProvider.SqlTimeout, CommandType.StoredProcedure))
					{
						result = (await resultSets.ReadAsync<ContactInfo>()).FirstOrDefault();
						if (result != null)
						{
							result.ContactTypes = (await resultSets.ReadAsync<ContactTypeInfo>()).ToList();
							result.Phones = (await resultSets.ReadAsync<ContactPhoneInfo>()).ToList();
							result.Emails = (await resultSets.ReadAsync<ContactEmailInfo>()).ToList();
							result.Addresses = (await resultSets.ReadAsync<ContactAddressInfo>()).ToList();
							result.Listings = (await resultSets.ReadAsync<ContactListingInfo>()).ToList();
							result.FamilyMembers = (await resultSets.ReadAsync<ContactFamilyMemberInfo>()).ToList();
							result.Company = (await resultSets.ReadAsync<ContactCompanyInfo>()).FirstOrDefault();
							result.Locations = (await resultSets.ReadAsync<ContactLocationInfo>()).ToList();
							result.Areas = (await resultSets.ReadAsync<ContactAreaInfo>()).ToList();
							result.PropertyTypes = (await resultSets.ReadAsync<PropertyTypeInfo>()).ToList();
							result.LifeStyles = (await resultSets.ReadAsync<LifeStyleInfo>()).ToList();
							result.Channels = (await resultSets.ReadAsync<ChannelInfo>()).ToList();
							result.ClientCustomerTypes = (await resultSets.ReadAsync<ClientCustomerTypeInfo>()).ToList();
							result.PropertyDescriptionTypes = (await resultSets.ReadAsync<PropertyDescriptionTypeInfo>()).ToList();
							result.Preference = (await resultSets.ReadAsync<ContactPreferenceInfo>()).FirstOrDefault();
							result.SellerPreference = (await resultSets.ReadAsync<SellerPreferenceInfo>()).FirstOrDefault();
							result.RenterPreference = (await resultSets.ReadAsync<RenterPreferenceInfo>()).FirstOrDefault();
							result.LandlordPreference = (await resultSets.ReadAsync<LandlordPreferenceInfo>()).FirstOrDefault();

							if (!isAdminMode) result.ContactInquiries = (await resultSets.ReadAsync<ContactInquiryInfo>()).ToList();
							if (!isAdminMode) result.ChildContacts = (await resultSets.ReadAsync<ContactInfo>()).ToArray();
							if (!isAdminMode) result.SavedListings = (await resultSets.ReadAsync<ListingInfo>()).ToList();
							if (!isAdminMode) result.SavedSearches = (await resultSets.ReadAsync<SavedSearchInfo>()).ToList();
							if (!isAdminMode) result.CalendarEvents = (await resultSets.ReadAsync<CalendarEventInfo>()).ToList();
							if (!isAdminMode) result.ListingSearchCampaigns = (await resultSets.ReadAsync<ListingSearchCampaignInfo>()).ToList();
							if (!isAdminMode) result.DripMarketingCampaigns = (await resultSets.ReadAsync<DripMarketingCampaignInfo>()).ToList();
							if (!isAdminMode) result.Activities = (await resultSets.ReadAsync<ContactActivityInfo>()).ToList();

							result.ContactTags = (await resultSets.ReadAsync<ContactTagInfo>()).ToList();

							result.SecondaryOwners = (await resultSets.ReadAsync<SecondaryOwnerInfo>()).ToList();

							if (includeCustomerInfo)
							{
								result.LaunchStatuses = (await resultSets.ReadAsync<LaunchStatusInfo>()).ToList();
								result.UploadedProtectedFiles = (await resultSets.ReadAsync<UploadedProtectedFileInfo>()).ToList();
							}

							result.ExternalSyncInfo = (await resultSets.ReadFirstAsync<ExternalSyncInfo>());
						}
					}
				}
				catch (Exception ex)
				{
					throw new CRMException(QueryStatsMessageProvider.GetStatsMessage(sql, parameters), ex);
				}

				ExceptionLogger.LogInfo(new CRMException(QueryStatsMessageProvider.GetStatsMessage(sql, parameters, connection.RetrieveStatistics())));
			}

			return result;
		}

		public async Task<IEnumerable<Dictionary<string, string>>> GetContactsViewedEneListingsByIdsAsync(int idWebsite, IEnumerable<string> ids)
		{
			return await GetEndecaRecordsAsync(idWebsite, ids, new List<string>
			{
				"Address",
				"Price",
				"Bedroom",
				"BathsFull",
				"IdListing"
			}, PipelineType.ExpiredListings);
		}

		public async Task ConvertContactToLeadAsync(int idContact, IEnumerable<ContactTypeInfo> contactTypes, string authenticationToken)
		{
			await ExecuteAsync("usp_CRM_ConvertContactToLead", new
			{
				IdContact = idContact,
				ContactTypes = contactTypes.AsTableValuedParameter(TVPType.ContactType, TVPColumnDefinition.ContactType),
				AuthenticationToken = authenticationToken,
			});
		}

		public async Task<IEnumerable<ContactTagInfo>> GetContactTagsAsync(int idAppUser, bool includePredefined = true, bool includeCompany = true, bool includeCompanySendOnly = false, bool includeCreatedByInfo = false)
		{
			return await QueryAsync<ContactTagInfo>("usp_CRM_GetContactTags", new
			{
				IdAppUser = idAppUser,
				IncludePredefined = includePredefined,
				IncludeCompany = includeCompany,
				IncludeCompanySendOnly = includeCompanySendOnly,
				IncludeCreatedByInfo = includeCreatedByInfo
			});
		}

		public async Task<IEnumerable<ContactTagInfo>> GetContactTagsForDripAsync(int idAppUser, IEnumerable<StringValueInfo> idAgents, bool onBehalfOfMultipleAgents = false)
		{
			return await QueryAsync<ContactTagInfo>("usp_CRM_GetContactTagsForDrip", new
			{
				IdAppUser = idAppUser,
				OnBehalfOfMultipleAgents = onBehalfOfMultipleAgents,
				IdAgents = (idAgents ?? new List<StringValueInfo>()).AsTableValuedParameter(TVPType.String, TVPColumnDefinition.StringType)
			});
		}


		public async Task<ContactTagInfo> CreateContactTagAsync(ContactTagInfo contactTagInfo, int idAppUser)
		{

			ContactTagInfo result = await QueryFirstOrDefaultAsync<ContactTagInfo>("usp_CRM_CreateContactTag",
				new
				{
					Name = contactTagInfo.Name,
					IsPredefined = contactTagInfo.IsPredefined,
					IsCompany = contactTagInfo.IsCompany,
					IsCompanySendOnly = contactTagInfo.IsCompanySendOnly,
					IsRestricted = contactTagInfo.IsRestricted,
					IdAppUser = idAppUser
				});

			return result;

		}

		public async Task<ContactTagResultInfo> UpdateContactTagAsync(ContactTagInfo contactTagInfo, int idAppUser)
		{
			return await QueryFirstOrDefaultAsync<ContactTagResultInfo>("usp_CRM_UpdateContactTag",
				new
				{
					IdTag = contactTagInfo.IdTag,
					Name = contactTagInfo.Name,
					IsPredefined = contactTagInfo.IsPredefined,
					IsCompany = contactTagInfo.IsCompany,
					IsCompanySendOnly = contactTagInfo.IsCompanySendOnly,
					IsRestricted = contactTagInfo.IsRestricted,
					IdAppUser = idAppUser
				});
		}

		public async Task RemoveContactTagsAsync(IEnumerable<IntValueInfo> idTags, int idAppUser)
		{
			await ExecuteAsync("usp_CRM_RemoveContactTag",
				new
				{
					IdTags = (idTags ?? new List<IntValueInfo>()).AsTableValuedParameter(TVPType.Int, TVPColumnDefinition.IntType),
					IdAppUser = idAppUser
				});

		}

		public async Task FlagContactsAsync(IEnumerable<StringValueInfo> flags, IEnumerable<IntValueInfo> idContacts, int idAppUserContext)
		{
			await ExecuteAsync("usp_CRM_BatchUpdateContactFlag",
				new
				{
					Flags = (flags ?? new List<StringValueInfo>()).AsTableValuedParameter(TVPType.String, TVPColumnDefinition.StringType),
					IdContacts = (idContacts ?? new List<IntValueInfo>()).AsTableValuedParameter(TVPType.Int, TVPColumnDefinition.IntType),
					IdAppUserContext = idAppUserContext
				});

		}

		public async Task RemoveTagFromAllContactsAsync(int idTag, int idAppUser)
		{
			await ExecuteAsync("usp_Remove_ContactTag_All",
				new
				{
					Tag = idTag,
					IdAppUser = idAppUser
				});

		}

		public async Task TagContactsAsync(IEnumerable<IntValueInfo> idTags, IEnumerable<IntValueInfo> idContacts,
			string authenticationToken)
		{

			await ExecuteAsync("usp_CRM_BatchUpdateContactTag",
				new
				{
					AuthenticationToken = authenticationToken,
					Tags = (idTags ?? new List<IntValueInfo>()).AsTableValuedParameter(TVPType.Int, TVPColumnDefinition.IntType),
					IdContacts = (idContacts ?? new List<IntValueInfo>()).AsTableValuedParameter(TVPType.Int, TVPColumnDefinition.IntType),
				});

		}

		public async Task<IEnumerable<ContactInfo>> GetMatchingResidentialBuyersResultsByIdListingAsync(string idListing, int idAppUserContext)
		{
			var contacts = await QueryAsync<dynamic>("usp_CRM_GetMatchingResidentialBuyersResultsByIdListing", new
			{
				IdListing = idListing,
				IdAppUserContext = idAppUserContext
			});

			return Slapper.AutoMapper.MapDynamic<ContactInfo>(contacts);
		}

		public async Task<IEnumerable<ContactTagInfo>> GetTagsByKeysAsync(IEnumerable<StringValueInfo> keys)
		{
			return await QueryAsync<ContactTagInfo>("usp_CRM_GetTagsByKeys", new
			{
				Keys = (keys ?? new List<StringValueInfo>()).AsTableValuedParameter(TVPType.String, TVPColumnDefinition.StringType),
			});
		}

		public async Task<IEnumerable<ContactTagInfo>> GetTagsByIdsAsync(IEnumerable<IntValueInfo> ids)
		{
			return await QueryAsync<ContactTagInfo>("usp_CRM_GetTagsByIds", new
			{
				Ids = (ids ?? new List<IntValueInfo>()).AsTableValuedParameter(TVPType.Int, TVPColumnDefinition.IntType),
			});
		}


		public async Task<IEnumerable<ETeamMemberInfo>> GetETeamMembersAsync(int idAppUser)
		{
			return await QueryAsync<ETeamMemberInfo>("usp_CRM_GetETeamMembers ", new
			{
				IdAppUser = idAppUser
			});

		}

		public async Task<IEnumerable<ContactConsultantInfo>> GetConsultantsAsync(int idAppUserContext)
		{
			return await QueryAsync<ContactConsultantInfo>("usp_CRM_GetConsultants", new
			{
				IdAppUserContext = idAppUserContext
			});

		}

		public async Task<IEnumerable<ContactConsultantInfo>> GetGTSConsultantsAsync(int idAppUserContext)
		{
			return await QueryAsync<ContactConsultantInfo>("usp_GTS_GetConsultants", new
			{
				IdAppUserContext = idAppUserContext
			});

		}

		public async Task IndexAsync(ContactESInfo contactInfo)
		{
			await base.IndexAsync(contactInfo);
		}

		public async Task IndexManyAsync(IEnumerable<ContactESInfo> contacts)
		{
			await base.IndexManyAsync(contacts);
		}

		public async Task UpdateAsync(ContactESInfo contactInfo, string script, Dictionary<string, object> scriptParams)
		{
			await base.UpdateAsync(contactInfo, script, scriptParams);
		}

		public async Task UpdatePartialAsync(int id, object partialDocument)
		{
			await base.UpdatePartialAsync<ContactESInfo>(id, partialDocument);
		}

		public async Task DeleteAsync(ContactESInfo contactInfo)
		{
			await base.DeleteAsync(contactInfo);
		}

		public async Task DeleteByIdAsync(int idContact)
		{
			await base.DeleteByQueryAsync<ContactESInfo>(selector => selector.Query(query => query.Term(term => term.Field(field => field.Id).Value(idContact))));
		}

		public async Task UpdateLastActiveDateAsync(int idContact, DateTime dateTime)
		{
			await UpdatePartialAsync<ContactESInfo>(idContact, new { Date = new { LastActive = dateTime } });
		}

		public async Task DisassociateTagsFromContactsAsync(IEnumerable<string> tagKeys)
		{
			await UpdateByQueryAsync<ContactESInfo>(selector =>
			{
				var formattedTags = string.Join(",", tagKeys.ToList().ConvertAll(item => $"'{item}'"));
				
				selector.Script($"ctx._source.tags.removeAll([{formattedTags}])");

				selector.Query(descriptor => descriptor.Terms(term => term.Field(field => field.Tags).Terms(tagKeys)));

				return selector;
			});
		}

		public async Task<IEnumerable<ContactChangeLogInfo>> GetUnprocessedContactChangeLogsAsync()
		{
			return await QueryAsync<ContactChangeLogInfo>("usp_CRM_GetUnprocessedContactChangeLogs");
		}

		public Task<int> UpdateContactChangeLogStatusAsync(int idContactChangeLog, bool isProcessed)
		{
			return ExecuteAsync("usp_CRM_UpdateContactChangeLogStatus", new { IdContactChangeLog = idContactChangeLog, IsProcessed = isProcessed });
		}

		public async Task<IEnumerable<ContactInquiryDataInfo>> GetInquiryDataByIdContactsAsync(IEnumerable<IntValueInfo> idContacts)
		{
			return await QueryAsync<ContactInquiryDataInfo>("usp_CRM_GetInquiryDataByIdContacts", new
			{
				IdContacts = (idContacts ?? new List<IntValueInfo>()).AsTableValuedParameter(TVPType.Int, TVPColumnDefinition.IntType),
			});
		}

		public async Task<IEnumerable<ActivityQuestionInfo>> GetActivityQuestionsByTypeAsync(int activityType)
		{
			return await QueryAsync<ActivityQuestionInfo>("usp_CRM_GetActivityQuestionsByType", new
			{
				ActivityType = activityType
			});
		}

		public async Task<int> AddLeadActivityAsync(int idAppUser, int idContact, int idLead, int activityType, string idAgent, string comments, string idRecord, IEnumerable<ActivityTypeQuestionAnswersInfo> activityTypeQuestionAnswers)
		{
			return await ExecuteAsync("usp_CRM_AppendLeadActivity", new
			{
				IdContact = idContact,
				IdAppUser = idAppUser,
				IdLead = idLead,
				ActivityType = activityType,
				IdAgent = idAgent,
				Comments = comments,
				IdRecord = idRecord,
				ActivityTypeQuestionAnswerTVP = (activityTypeQuestionAnswers ?? new List<ActivityTypeQuestionAnswersInfo>()).AsTableValuedParameter(TVPType.ActivityTypeQuestionAnswer, TVPColumnDefinition.ActivityTypeQuestionAnswerType),
			});
		}

		public async Task<IEnumerable<ContactActivityInfo>> GetLastActivityInfoByIdContactsAsync(IEnumerable<IntValueInfo> idContacts)
		{
			return await QueryAsync<ContactActivityInfo>("usp_CRM_GetLastActivityInfoByIdContacts ", new
			{
				IdContacts = (idContacts ?? new List<IntValueInfo>()).AsTableValuedParameter(TVPType.Int, TVPColumnDefinition.IntType),
			});
		}

		public async Task<IEnumerable<ContactCompanyInfo>> GetContactCompaniesByIdsAsync(IEnumerable<IntValueInfo> ids)
		{
			return await QueryAsync<ContactCompanyInfo>("usp_CRM_GetContactCompaniesByIds", new
			{
				Ids = (ids ?? new List<IntValueInfo>()).AsTableValuedParameter(TVPType.Int, TVPColumnDefinition.IntType),
			});
		}

		public async Task<WidgetsStatsInfo> GetWidgetsStatsByIdAppUserAsync(int idAppUser)
		{
			return await QueryFirstOrDefaultAsync<WidgetsStatsInfo>("usp_CRM_GetWidgetsStats", new
			{
				IdAppUser = idAppUser
			});
		}

		public async Task BulkUpdateContactESStatusAsync(IEnumerable<int> idContacts, string contactStatusKey)
		{
			await UpdateByQueryAsync<ContactESInfo>(selector =>
			{
				selector.Script($"ctx._source.contactStatus='{contactStatusKey}'");

				selector.Query(descriptor => descriptor.Terms(term => term.Field(field => field.Id).Terms(idContacts)));

				return selector;
			});
		}

		public async Task BulkUpdateContactStatusAsync(IEnumerable<IntValueInfo> idContacts, int idContactStatus, int idAppUser)
		{
			await ExecuteAsync("usp_CRM_BulkUpdateContacts_ContactStatus",
				new
				{
					IdContacts = (idContacts ?? new List<IntValueInfo>()).AsTableValuedParameter(TVPType.Int, TVPColumnDefinition.IntType),
					IdContactStatus = idContactStatus,
					IdAppUser = idAppUser
				});
		}

		public async Task BulkUpdateContactESTypesAsync(IEnumerable<int> idContacts, IEnumerable<string> contactTypeKeys)
		{
			await UpdateByQueryAsync<ContactESInfo>(selector =>
			{
				var formattedTypes = string.Join(",", contactTypeKeys.ToList().ConvertAll(item => $"'{item}'"));

				var contactTypeField = "'types'";

				selector.Script($"if(ctx._source.containsKey({ contactTypeField })) {{ ctx._source.types.addAll([{ formattedTypes }]); ctx._source.types = ctx._source.types.stream().distinct().collect(Collectors.toList()); }} else {{ ctx._source.types = [{ formattedTypes }] }}");

				selector.Query(descriptor => descriptor.Terms(term => term.Field(field => field.Id).Terms(idContacts)));

				return selector;
			});
		}

		public async Task BulkUpdateContactTypesAsync(IEnumerable<IntValueInfo> idContacts, IEnumerable<ContactTypeInfo> contactTypes, int idAppUser)
		{

			await ExecuteAsync("usp_CRM_BulkUpdateContacts_ContactTypes",
					new
					{
						IdContacts = (idContacts ?? new List<IntValueInfo>()).AsTableValuedParameter(TVPType.Int, TVPColumnDefinition.IntType),
						ContactTypes = (contactTypes ?? new List<ContactTypeInfo>()).AsTableValuedParameter(TVPType.ContactType, TVPColumnDefinition.ContactType),
						IdAppUser = idAppUser
					});
		}

		public async Task BulkUpdateContactESAgentAsync(IEnumerable<int> idContacts, int idAccountGroup, int idAccount, string accountHierarchy, string idAgent, string agentName)
		{
			await UpdateByQueryAsync<ContactESInfo>(selector =>
			{
				selector.Script($"ctx._source.account = '{ accountHierarchy }'; ctx._source.idAccount = { idAccount }; ctx._source.idAccountGroup = { idAccountGroup }; ctx._source.idAgent = '{idAgent}'; ctx._source.agentName = '{agentName}';");
				
				selector.Query(descriptor => descriptor.Terms(term => term.Field(field => field.Id).Terms(idContacts)));

				return selector;
			});
		}

		public async Task BulkUpdateContactAgentAsync(IEnumerable<IntValueInfo> idContacts, int idAppUser, string idAgent)
		{

			await ExecuteAsync("usp_CRM_BulkUpdateContacts_Agent",
					new
					{
						IdContacts = (idContacts ?? new List<IntValueInfo>()).AsTableValuedParameter(TVPType.Int, TVPColumnDefinition.IntType),
						IdAppUser = idAppUser,
						IdAgent = idAgent
					});
		}

		public async Task LogUnsubscribedContact(int idAppUser, int idContact)
		{
			await ExecuteAsync("usp_CRM_LogUnsubscribedContact", new {IdContact = idContact, IdAppUser = idAppUser});
		}
	}
}
