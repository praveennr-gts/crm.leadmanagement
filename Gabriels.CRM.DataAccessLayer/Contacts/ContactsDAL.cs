using Dapper;
using Gabriels.CRM.Common.Constants;
using Gabriels.CRM.Common.Logging;
using Gabriels.CRM.DataAccessLayer.Base;
using Gabriels.CRM.DataAccessLayer.Contacts.Metas;
using Gabriels.CRM.DataAccessLayer.Entities.Account;
using Gabriels.CRM.DataAccessLayer.Entities.Calendar;
using Gabriels.CRM.DataAccessLayer.Entities.Campaigns;
using Gabriels.CRM.DataAccessLayer.Entities.Common;
using Gabriels.CRM.DataAccessLayer.Entities.Configuration;
using Gabriels.CRM.DataAccessLayer.Entities.Contacts;
using Gabriels.CRM.DataAccessLayer.Entities.ContactsES;
using Gabriels.CRM.DataAccessLayer.Entities.Files;
using Gabriels.CRM.DataAccessLayer.Entities.Listings;
using Gabriels.CRM.DataAccessLayer.Utilities;
using Gabriels.CRM.DataAccessLayerContracts.Base.Configuration.ElasticSearch;
using Gabriels.CRM.DataAccessLayerContracts.Base.Configuration.Sql;
using Gabriels.CRM.DataAccessLayerContracts.Contacts;
using Gabriels.CRM.DataAccessLayerContracts.Instrumentation;
using Nest;
using Slapper;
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
		private readonly IContactSortDescriptorProvider _contactSortDescriptorProvider;
		private readonly IContactSearchFilterProvider _contactSearchFilterProvider;

		public ContactsDAL(ISqlConfigurationProvider sqlConfigurationProvider, IQueryStatsMessageProvider queryStatsMessageProvider, IElasticSearchClientProvider elasticSearchClientProvider, IElasticSearchConfigurationProvider elasticSearchConfigurationProvider, IContactSortDescriptorProvider contactSortDescriptorProvider, IContactSearchFilterProvider contactSearchFilterProvider)
			: base(sqlConfigurationProvider, queryStatsMessageProvider, elasticSearchClientProvider, elasticSearchConfigurationProvider)
		{
			_contactSortDescriptorProvider = contactSortDescriptorProvider;
			_contactSearchFilterProvider = contactSearchFilterProvider;
		}

		public async Task<ContactInfo> GetContactByIdContactAsync(int idContact, int? idAppUserContext = null,
			bool includeCustomerInfo = false, bool isAdminMode = false)
		{
			return await GetContactAsync("usp_CRM_GetContactById",
				new
				{
					IdContact = idContact,
					IdAppUserContext = idAppUserContext, 
					IncludeCustomerInfo = includeCustomerInfo,
					IsAdminMode = isAdminMode
				}, 
				includeCustomerInfo, 
				isAdminMode);
		}

		public async Task<IEnumerable<DeletedContactInfo>> GetBulkContactsByIdContactAsync(
			IEnumerable<IntValueInfo> idContacts)
		{
			return await QueryAsync<DeletedContactInfo>("usp_CRM_GetBulkContactsByIdContact", new
			{
				IdContact = (idContacts ?? new List<IntValueInfo>()).AsTableValuedParameter(
					TVPType.Int, TVPColumnDefinition.IntType)
			});
		}

		public async Task<ContactInfo> GetContactByIdLeadAsync(int idLead, int idAppUserContext = 0,
			bool isAdminMode = false)
		{
			return await GetContactAsync("usp_CRM_GetContactByIdLead", new
			{
				idLead = idLead,
				IdAppUserContext = idAppUserContext,
				IsAdminMode = isAdminMode
			}, isAdminMode: isAdminMode);
		}

		public async Task<int> UpdateContactExternalSyncId(int idContact, string externalSyncId, int syncProviderType)
		{
			return await ExecuteAsync("usp_CRM_UpdateContactExternalSyncId", new
			{
				IdContact = idContact,
				ExternalSyncId = externalSyncId,
				SyncProviderType = syncProviderType
			});
		}

		public async Task<int> DeleteContactExternalSyncId(int idContact, int syncProviderType,
			string externalSyncId = null)
		{
			return await ExecuteAsync("usp_CRM_DeleteContactExternalSyncId", new
			{
				IdContact = idContact,
				ExternalSyncId = externalSyncId,
				SyncProviderType = syncProviderType
			});
		}

		public async Task<int> BulkDeleteContactsExternalSyncId(IEnumerable<IntValueInfo> idContacts,
			int syncProviderType, string externalSyncId = null)
		{
			return await ExecuteAsync("usp_CRM_BulkDeleteContactsExternalSyncId", new
			{
				IdContact = (idContacts ?? new List<IntValueInfo>()).AsTableValuedParameter(TVPType.Int,
					TVPColumnDefinition.IntType),
				ExternalSyncId = externalSyncId,
				SyncProviderType = syncProviderType
			});
		}

		public async Task<ContactResultInfo> CreateContactAsync(ContactInfo contactInfo, int idWebsite, int idAppUserContext, int idAccountGroup, int idAccount, string idAgent)
		{
			return await QueryFirstOrDefaultAsync<ContactResultInfo>("usp_CRM_CreateContact", new
			{
				IdAppUserContext = idAppUserContext,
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
				IdCompany = contactInfo.Company?.IdCompany,
				CompanyName = contactInfo.Company?.Name,
				CompanyEmployeeCount = contactInfo.Company?.EmployeeCount,
				ContactPhones = (contactInfo.Phones ?? new List<ContactPhoneInfo>()).AsTableValuedParameter(TVPType.ContactPhone, TVPColumnDefinition.ContactPhone),
				ContactEmails = (contactInfo.Emails ?? new List<ContactEmailInfo>()).AsTableValuedParameter(TVPType.ContactEmail, TVPColumnDefinition.ContactEmail),
				ContactAddresses = (contactInfo.Addresses ?? new List<ContactAddressInfo>()).AsTableValuedParameter(TVPType.ContactAddress, TVPColumnDefinition.ContactAddress),
				ContactListings = (contactInfo.Listings ?? new List<ContactListingInfo>()).AsTableValuedParameter(TVPType.ContactListing, TVPColumnDefinition.ContactListing),
				ContactFamilyMembers = (contactInfo.FamilyMembers ?? new List<ContactFamilyMemberInfo>()).AsTableValuedParameter(TVPType.ContactFamilyMember, TVPColumnDefinition.ContactFamilyMember),
				ContactTypes = (contactInfo.ContactTypes ?? new List<ContactTypeInfo>()).AsTableValuedParameter(TVPType.ContactType, TVPColumnDefinition.ContactType),
				ContactLocations = (contactInfo.Locations ?? new List<ContactLocationInfo>()).AsTableValuedParameter(TVPType.ContactLocation, TVPColumnDefinition.ContactLocation),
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

				Bedrooms = contactInfo.Preference?.Bedrooms,
				Bathrooms = contactInfo.Preference?.Bathrooms,
				MinPriceResidential = contactInfo.Preference?.MinPriceResidential,
				MaxPriceResidential = contactInfo.Preference?.MaxPriceResidential,
				MinSqFtResidential = contactInfo.Preference?.MinSqFtResidential,
				MaxSqFtResidential = contactInfo.Preference?.MaxSqFtResidential,
				MinPriceCommercial = contactInfo.Preference?.MinPriceCommercial,
				MaxPriceCommercial = contactInfo.Preference?.MaxPriceCommercial,
				MinSqFtCommercial = contactInfo.Preference?.MinSqFtCommercial,
				MaxSqFtCommercial = contactInfo.Preference?.MaxSqFtCommercial,
				LotAcreage = contactInfo.Preference?.LotAcreage,
				IsDoormanRequired = contactInfo.Preference?.IsDoormanRequired,
				PetsAllowed = contactInfo.Preference?.PetsAllowed,
				IsPrimaryResidence = contactInfo.Preference?.IsPrimaryResidence,
				IsIncomeProperty = contactInfo.Preference?.IsIncomeProperty,
				IdLevelOfInterest = contactInfo.Preference?.IdLevelOfInterest,
				IsCurrentlyRenting = contactInfo.Preference?.IsCurrentlyRenting,
				MinCeilingHeight = contactInfo.Preference?.MinCeilingHeight,
				MaxCeilingHeight = contactInfo.Preference?.MaxCeilingHeight,
				HasLoadingDock = contactInfo.Preference?.HasLoadingDock,
				MinPercentageOfOffice = contactInfo.Preference?.MinPercentageOfOffice,
				MaxPercentageOfOffice = contactInfo.Preference?.MaxPercentageOfOffice,
				MinCapRate = contactInfo.Preference?.MinCapRate,
				MaxCapRate = contactInfo.Preference?.MaxCapRate,
				ResidentialBudget = contactInfo.Preference?.ResidentialBudget,
				CommercialBudget = contactInfo.Preference?.CommercialBudget,
				IdPropertyPurpose = contactInfo.Preference?.IdPropertyPurpose,

				LandlordPreference = new List<LandlordPreferenceInfo> { contactInfo.LandlordPreference != null
									? contactInfo.LandlordPreference
									: new LandlordPreferenceInfo() }
					.AsTableValuedParameter(TVPType.ContactPreference, TVPColumnDefinition.ContactPreference),
				LandlordListingPreference = (contactInfo.LandlordPreference != null
											? contactInfo.LandlordPreference.ListingPreferences
											: new LandlordPreferenceInfo().ListingPreferences)
					.AsTableValuedParameter(TVPType.ContactListingPreference, TVPColumnDefinition.ContactListingPreference),

				RenterPreference = new List<RenterPreferenceInfo> { contactInfo.RenterPreference != null
									? contactInfo.RenterPreference
									: new RenterPreferenceInfo() }
					.AsTableValuedParameter(TVPType.ContactPreference, TVPColumnDefinition.ContactPreference),
				RenterListingPreference = (contactInfo.RenterPreference != null
											? contactInfo.RenterPreference.ListingPreferences
											: new RenterPreferenceInfo().ListingPreferences)
					.AsTableValuedParameter(TVPType.ContactListingPreference, TVPColumnDefinition.ContactListingPreference),

				SellerPreference = new List<SellerPreferenceInfo> { contactInfo.SellerPreference != null
									? contactInfo.SellerPreference
									: new SellerPreferenceInfo() }
					.AsTableValuedParameter(TVPType.ContactPreference, TVPColumnDefinition.ContactPreference),
				SellerListingPreference = (contactInfo.SellerPreference != null
											? contactInfo.SellerPreference.ListingPreferences
											: new SellerPreferenceInfo().ListingPreferences)
					.AsTableValuedParameter(TVPType.ContactListingPreference, TVPColumnDefinition.ContactListingPreference)
			});
		}

		public async Task<ContactResultInfo> UpdateContactAsync(ContactInfo contactInfo, int idWebsite, int idAppUserContext)
		{
			return await QueryFirstOrDefaultAsync<ContactResultInfo>("usp_CRM_UpdateContact", (object)(new
			{
				IdContact = contactInfo.IdContact,
				SubscribedToEmails = contactInfo.SubscribedToEmails,
				FirstName = contactInfo.FirstName,
				LastName = contactInfo.LastName,
				ExtraInfo = contactInfo.ExtraInfo,
				Active = contactInfo.Active,
				IdAgent = contactInfo.IdAgent,
				IdAppUserContext = idAppUserContext,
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
				IdCompany = contactInfo.Company?.IdCompany,
				CompanyName = contactInfo.Company?.Name,
				CompanyEmployeeCount = contactInfo.Company?.EmployeeCount,
				ContactPhones = (contactInfo.Phones ?? new List<ContactPhoneInfo>()).AsTableValuedParameter(TVPType.ContactPhone, TVPColumnDefinition.ContactPhone),
				ContactEmails = (contactInfo.Emails ?? new List<ContactEmailInfo>()).AsTableValuedParameter(TVPType.ContactEmail, TVPColumnDefinition.ContactEmail),
				ContactAddresses = (contactInfo.Addresses ?? new List<ContactAddressInfo>()).AsTableValuedParameter(TVPType.ContactAddress, TVPColumnDefinition.ContactAddress),
				ContactListings = (contactInfo.Listings ?? new List<ContactListingInfo>()).AsTableValuedParameter(TVPType.ContactListing, TVPColumnDefinition.ContactListing),
				ContactFamilyMembers = (contactInfo.FamilyMembers ?? new List<ContactFamilyMemberInfo>()).AsTableValuedParameter(TVPType.ContactFamilyMember, TVPColumnDefinition.ContactFamilyMember),
				ContactTypes = (contactInfo.ContactTypes ?? new List<ContactTypeInfo>()).AsTableValuedParameter(TVPType.ContactType, TVPColumnDefinition.ContactType),
				ContactLocations = (contactInfo.Locations ?? new List<ContactLocationInfo>()).AsTableValuedParameter(TVPType.ContactLocation, TVPColumnDefinition.ContactLocation),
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
				SharedIdAppUsers = (contactInfo.SharedIdAppUsers ?? new List<IntValueInfo>()).AsTableValuedParameter(TVPType.Int, TVPColumnDefinition.IntType),

				Bedrooms = contactInfo.Preference?.Bedrooms,
				Bathrooms = contactInfo.Preference?.Bathrooms,
				MinPriceResidential = contactInfo.Preference?.MinPriceResidential,
				MaxPriceResidential = contactInfo.Preference?.MaxPriceResidential,
				MinSqFtResidential = contactInfo.Preference?.MinSqFtResidential,
				MaxSqFtResidential = contactInfo.Preference?.MaxSqFtResidential,
				MinPriceCommercial = contactInfo.Preference?.MinPriceCommercial,
				MaxPriceCommercial = contactInfo.Preference?.MaxPriceCommercial,
				MinSqFtCommercial = contactInfo.Preference?.MinSqFtCommercial,
				MaxSqFtCommercial = contactInfo.Preference?.MaxSqFtCommercial,
				LotAcreage = contactInfo.Preference?.LotAcreage,
				IsDoormanRequired = contactInfo.Preference?.IsDoormanRequired,
				PetsAllowed = contactInfo.Preference?.PetsAllowed,
				IsPrimaryResidence = contactInfo.Preference?.IsPrimaryResidence,
				IsIncomeProperty = contactInfo.Preference?.IsIncomeProperty,
				IdLevelOfInterest = contactInfo.Preference?.IdLevelOfInterest,
				IsCurrentlyRenting = contactInfo.Preference?.IsCurrentlyRenting,
				MinCeilingHeight = contactInfo.Preference?.MinCeilingHeight,
				MaxCeilingHeight = contactInfo.Preference?.MaxCeilingHeight,
				HasLoadingDock = contactInfo.Preference?.HasLoadingDock,
				MinPercentageOfOffice = contactInfo.Preference?.MinPercentageOfOffice,
				MaxPercentageOfOffice = contactInfo.Preference?.MaxPercentageOfOffice,
				MinCapRate = contactInfo.Preference?.MinCapRate,
				MaxCapRate = contactInfo.Preference?.MaxCapRate,
				ResidentialBudget = contactInfo.Preference?.ResidentialBudget,
				CommercialBudget = contactInfo.Preference?.CommercialBudget,
				IdPropertyPurpose = contactInfo.Preference?.IdPropertyPurpose,

				LandlordPreference = new List<LandlordPreferenceInfo> { contactInfo.LandlordPreference != null
									? contactInfo.LandlordPreference
									: new LandlordPreferenceInfo() }
					.AsTableValuedParameter(TVPType.ContactPreference, TVPColumnDefinition.ContactPreference),
				LandlordListingPreference = (contactInfo.LandlordPreference != null
											? contactInfo.LandlordPreference.ListingPreferences
											: new LandlordPreferenceInfo().ListingPreferences)
					.AsTableValuedParameter(TVPType.ContactListingPreference, TVPColumnDefinition.ContactListingPreference),

				RenterPreference = new List<RenterPreferenceInfo> { contactInfo.RenterPreference != null
									? contactInfo.RenterPreference
									: new RenterPreferenceInfo() }
					.AsTableValuedParameter(TVPType.ContactPreference, TVPColumnDefinition.ContactPreference),
				RenterListingPreference = (contactInfo.RenterPreference != null
											? contactInfo.RenterPreference.ListingPreferences
											: new RenterPreferenceInfo().ListingPreferences)
					.AsTableValuedParameter(TVPType.ContactListingPreference, TVPColumnDefinition.ContactListingPreference),

				SellerPreference = new List<SellerPreferenceInfo> { contactInfo.SellerPreference != null
									? contactInfo.SellerPreference
									: new SellerPreferenceInfo() }
					.AsTableValuedParameter(TVPType.ContactPreference, TVPColumnDefinition.ContactPreference),
				SellerListingPreference = (contactInfo.SellerPreference != null
											? contactInfo.SellerPreference.ListingPreferences 
											: new SellerPreferenceInfo().ListingPreferences)
					.AsTableValuedParameter(TVPType.ContactListingPreference, TVPColumnDefinition.ContactListingPreference)			
			}));
		}

		public async Task<int> DeleteContactAsync(int? idAppUserContext, int idContact, bool isAdmin, bool markAsSpam)
		{
			return idAppUserContext.HasValue
				? await ExecuteAsync("usp_CRM_DeleteContact", new
				{
					IdAppUserContext = idAppUserContext.Value,
					IdContact = idContact,
					IsAdminMode = isAdmin,
					MarkAsSpam = markAsSpam
				})
				: await ExecuteAsync("usp_CRM_DeleteContact", new
				{
					IdContact = idContact,
					IsAdminMode = isAdmin,
					MarkAsSpam = markAsSpam
				});
		}

		public async Task<int> BulkDeleteContactsAsync(IEnumerable<IntValueInfo> idContacts,
			int? idAppUserContext = null, bool isAdminMode = false, bool markAsSpam = false)
		{
			return await ExecuteAsync("usp_CRM_BulkDeleteContacts", new
			{
				IdContact = (idContacts ?? new List<IntValueInfo>()).AsTableValuedParameter(TVPType.Int,
					TVPColumnDefinition.IntType),
				IdAppUserContext = idAppUserContext,
				IsAdminMode = isAdminMode,
				MarkAsSpam = markAsSpam
			});
		}

		public async Task<IEnumerable<ContactFamilyMemberInfo>> GetContactFamilyMembersByIdContactAsync(int idContact)
		{
			return await QueryAsync<ContactFamilyMemberInfo>("usp_GetContactFamilyMembersByIdContact",
				new {IdContact = idContact});
		}

		public async Task<IEnumerable<ContactNoteESInfo>> GetAllContactNotesByIdContactAsync(int idContact)
		{
			return await QueryAsync<ContactNoteESInfo>("usp_CRM_GetAllContactNotesByIdContact",
				new {IdContact = idContact});
		}

		public async Task AddContactNoteAsync(int idAppUser, ContactNoteInfo contactNote)
		{
			await ExecuteAsync("usp_CRM_AddContactNote",
				new {IdAppUser = idAppUser, IdContact = contactNote.IdContact, Note = contactNote.Note});

		}

		public async Task UpdateContactNoteAsync(ContactNoteInfo contactNote)
		{
			await ExecuteAsync("usp_CRM_UpdateContactNote",
				new {IdContactNote = contactNote.IdContactNote, Note = contactNote.Note});
		}

		public async Task DeleteContactNoteAsync(int idContactNote)
		{
			await ExecuteAsync("usp_CRM_DeleteContactNote", new { IdContactNote = idContactNote });
		}

		public async Task<Tuple<IEnumerable<ContactNoteInfo>, int>> GetContactNotesAsync(int idContact,
			int idAppUserContext, int recordsFrom = 0, int? recordsTo = null)
		{
			var result = await QueryMultipleAsync<ContactNoteInfo, int>("usp_CRM_GetContactsNotes", new
			{
				IdContact = idContact,
				IdAppUserContext = idAppUserContext,
				RecordsFrom = recordsFrom + 1,
				RecordsTo = recordsTo
			});

			return new Tuple<IEnumerable<ContactNoteInfo>, int>(result.Item1, result.Item2.FirstOrDefault());
		}

		public async Task<Tuple<IEnumerable<ContactESInfo>, int>> SearchContactsByIdsAsync(
			IEnumerable<int> idContacts, int recordsFrom = 0, int size = 10)
		{
			try
			{
				var searchDescriptor = new SearchDescriptor<ContactESInfo>().From(recordsFrom).Size(size)
					.Query(query => _contactSearchFilterProvider.GetIdContactsFilter(idContacts));

				var elasticClient = ElasticSearchClientProvider.GetClient();
				var result = await elasticClient.SearchAsync<ContactESInfo>(search => searchDescriptor);

				if (!result.IsValid)
				{
					throw new CRMException($"ElasticSearch DebugInformation: {result.DebugInformation}", result.OriginalException);
				}

				ExceptionLogger.LogInfo(new CRMException($"ElasticSearch DebugInformation: {result.DebugInformation}"));

				return new Tuple<IEnumerable<ContactESInfo>, int>(result.Documents, (int)result.Total);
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
					throw new CRMException($"ElasticSearch DebugInformation: {result.DebugInformation}", result.OriginalException);
				}

				ExceptionLogger.LogInfo(new CRMException($"ElasticSearch DebugInformation: {result.DebugInformation}"));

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
														IEnumerable<int> secondaryOwnerIdAppUsers,
														Dictionary<string, object> fields,
														int recordsFrom,
														int? size,
														string orderBy,
														bool orderAscending)
		{
			try
			{
				var queryContainer =
					_contactSearchFilterProvider.GetAccountHierarchyFilter(accountHierarchy) &&
					(string.IsNullOrEmpty(idAgent)
						? _contactSearchFilterProvider.GetUnassignedAgentFilter()
						: _contactSearchFilterProvider.GetRequiredAgentFilter(idAgent));

				if (secondaryOwnerIdAppUsers.Any())
					queryContainer = queryContainer && _contactSearchFilterProvider.GetConsultantsFilter(secondaryOwnerIdAppUsers, true);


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
					throw new CRMException($"ElasticSearch DebugInformation: {result.DebugInformation}", result.OriginalException);
				}

				ExceptionLogger.LogInfo(new CRMException($"ElasticSearch DebugInformation: {result.DebugInformation}"));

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

		public async Task<IEnumerable<ContactCompanyInfo>> GetContactCompaniesBySearchTermAsync(int idWebsite, string name, int count)
		{
			return await QueryAsync<ContactCompanyInfo>("usp_CRM_GetContactCompaniesBySearchTerm",
				new { IdWebsite = idWebsite, Name = name, Count = count });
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
							result.PropertyTypes = (await resultSets.ReadAsync<PropertyTypeInfo>()).ToList();
							result.LifeStyles = (await resultSets.ReadAsync<LifeStyleInfo>()).ToList();
							result.Channels = (await resultSets.ReadAsync<ChannelInfo>()).ToList();
							result.ClientCustomerTypes = (await resultSets.ReadAsync<ClientCustomerTypeInfo>()).ToList();
							result.PropertyDescriptionTypes = (await resultSets.ReadAsync<PropertyDescriptionTypeInfo>()).ToList();
							result.Preference = (await resultSets.ReadAsync<ContactPreferenceInfo>()).FirstOrDefault();

							result.SellerPreference = new SellerPreferenceInfo
							{
								ListingPreferences = (await resultSets.ReadAsync<ListingPreferenceInfo>()).ToList()
							};
							result.SellerPreference.IdLevelOfInterest = (await resultSets.ReadAsync<int?>()).FirstOrDefault();
							result.RenterPreference = new RenterPreferenceInfo
							{
								ListingPreferences = (await resultSets.ReadAsync<ListingPreferenceInfo>()).ToList()
							};
							result.RenterPreference.Budget = (await resultSets.ReadAsync<decimal?>()).FirstOrDefault();
							result.RenterPreference.IdLevelOfInterest = (await resultSets.ReadAsync<int?>()).FirstOrDefault();
							result.LandlordPreference = new LandlordPreferenceInfo
							{
								ListingPreferences = (await resultSets.ReadAsync<ListingPreferenceInfo>()).ToList()
							};
							result.LandlordPreference.IdLevelOfInterest = (await resultSets.ReadAsync<int?>()).FirstOrDefault();

							if (!isAdminMode) result.ContactInquiries = (await resultSets.ReadAsync<ContactInquiryInfo>()).ToList();
							if (!isAdminMode) result.ChildContacts = (await resultSets.ReadAsync<ContactInfo>()).ToArray();
							if (!isAdminMode) result.SavedListings = (await resultSets.ReadAsync<ListingInfo>()).ToList();
							if (!isAdminMode) result.SavedSearches = (await resultSets.ReadAsync<SavedSearchInfo>()).ToList();
							if (!isAdminMode) result.CalendarEvents = (await resultSets.ReadAsync<CalendarEventInfo>()).ToList();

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
							result.SharedIdAppUsers = (await resultSets.ReadAsync<IntValueInfo>()).ToList();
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

		public async Task ConvertContactToLeadAsync(int idContact, IEnumerable<ContactTypeInfo> contactTypes, int idAppUserContext)
		{
			await ExecuteAsync("usp_CRM_ConvertContactToLead", new
			{
				IdContact = idContact,
				ContactTypes = contactTypes.AsTableValuedParameter(TVPType.ContactType, TVPColumnDefinition.ContactType),
				IdAppUserContext = idAppUserContext,
			});
		}

		public async Task<IEnumerable<ContactTagInfo>> GetContactTagsAsync(int idAppUserContext, bool includePredefined = true, bool includeCompany = true, bool includeCompanySendOnly = true, bool includeCreatedByInfo = false)
		{
			return await QueryAsync<ContactTagInfo>("usp_CRM_GetContactTags", new
			{
				IdAppUserContext = idAppUserContext,
				IncludePredefined = includePredefined,
				IncludeCompany = includeCompany,
				IncludeCompanySendOnly = includeCompanySendOnly,
				IncludeCreatedByInfo = includeCreatedByInfo
			});
		}

		public async Task<IEnumerable<ContactTagInfo>> GetContactTagsForDripAsync(int idAppUserContext, IEnumerable<StringValueInfo> idAgents, bool onBehalfOfMultipleAgents = false)
		{
			return await QueryAsync<ContactTagInfo>("usp_CRM_GetContactTagsForDrip", new
			{
				IdAppUserContext = idAppUserContext,
				OnBehalfOfMultipleAgents = onBehalfOfMultipleAgents,
				IdAgents = (idAgents ?? new List<StringValueInfo>()).AsTableValuedParameter(TVPType.String, TVPColumnDefinition.StringType)
			});
		}

		public async Task<IEnumerable<ContactTagInfo>> GetCompanySendOnlyContactTagsAsync(int idAppUserContext)
		{
			return await QueryAsync<ContactTagInfo>("usp_CRM_GetCompanySendOnlyContactTags", new
			{
				IdAppUserContext = idAppUserContext
			});
		}

		public async Task<ContactTagInfo> CreateContactTagAsync(ContactTagInfo contactTagInfo, int idAppUserContext)
		{

			ContactTagInfo result = await QueryFirstOrDefaultAsync<ContactTagInfo>("usp_CRM_CreateContactTag",
				new
				{
					Name = contactTagInfo.Name,
					IsPredefined = contactTagInfo.IsPredefined,
					IsCompany = contactTagInfo.IsCompany,
					IsCompanySendOnly = contactTagInfo.IsCompanySendOnly,
					IsRestricted = contactTagInfo.IsRestricted,
					IdAppUserContext = idAppUserContext
				});

			return result;

		}

		public async Task<ContactTagResultInfo> UpdateContactTagAsync(ContactTagInfo contactTagInfo, int idAppUserContext)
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
					IdAppUserContext = idAppUserContext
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
			int idAppUserContext)
		{

			await ExecuteAsync("usp_CRM_BatchUpdateContactTag",
				new
				{
					IdAppUserContext = idAppUserContext,
					Tags = (idTags ?? new List<IntValueInfo>()).AsTableValuedParameter(TVPType.Int, TVPColumnDefinition.IntType),
					IdContacts = (idContacts ?? new List<IntValueInfo>()).AsTableValuedParameter(TVPType.Int, TVPColumnDefinition.IntType),
				});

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


		public async Task<IEnumerable<ETeamMemberInfo>> GetETeamMembersAsync(int idAppUserContext)
		{
			return await QueryAsync<ETeamMemberInfo>("usp_CRM_GetETeamMembers ", new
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

		//TODO: remove unused method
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

		public async Task DeleteByIdAsync(string idAgent, int idContact, bool isAdmin)
		{
			if (isAdmin)
			{
				await DeleteByQueryAsync<ContactESInfo>(selector => selector.Query(
					query => query.Term(term => term.Field(field => field.Id).Value(idContact))));
			}
			else
			{
				await DeleteByQueryAsync<ContactESInfo>(selector => selector.Query(
					query => query.Bool(bool1 => bool1.Must(must =>
						must.Term(term => term.Field(field => field.Id).Value(idContact)) &&
						must.Term(term => term.Field(field => field.IdAgent).Value(idAgent))))));
			}
		}

		public async Task BulkDeleteByIdAsync(string idAgent, List<int> idContacts, bool isAdmin)
		{
			if (isAdmin)
			{
				await DeleteByQueryAsync<ContactESInfo>(selector => selector.Query(
					query => query.Terms(term => term.Field(field => field.Id).Terms(idContacts.ToArray()))));
			}
			else
			{
				await DeleteByQueryAsync<ContactESInfo>(selector => selector.Query(
					query => query.Bool(bool1 => bool1.Must(must =>
						must.Terms(term => term.Field(field => field.Id).Terms(idContacts.ToArray())) &&
						must.Term(term => term.Field(field => field.IdAgent).Value(idAgent))))));
			}
		}

		public async Task UpdateLastActiveDateAsync(int idContact, DateTime dateTime)
		{
			await UpdatePartialAsync<ContactESInfo>(idContact, new 
			{
				date = new { LastActive = dateTime }
			});
		}

		public async Task DisassociateTagsFromContactsAsync(IEnumerable<string> tagKeys)
		{
			await UpdateByQueryAsync<ContactESInfo>(selector =>
			{
				var keys = tagKeys.ToList();

				var formattedTags = string.Join(",", keys.ToList().ConvertAll(item => $"'{item}'"));

				selector.Script($"ctx._source.tags.removeAll([{formattedTags}])");

				selector.Query(descriptor => descriptor.Terms(term => term.Field(field => field.Tags).Terms(keys)));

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

		public async Task BulkUpdateContactESStatusAsync(IEnumerable<int> idContacts, string contactStatusKey, DateTime dateLastActive)
		{
            await UpdateByQueryAsync<ContactESInfo>(selector =>
            {                
                selector.Script($"ctx._source.contactStatus='{contactStatusKey}';ctx._source.date.lastActive='{dateLastActive.ToString(DateTimeFormats.ESDateFormatString)}'");
                
                selector.Query(descriptor => descriptor.Terms(term => term.Field(field => field.Id).Terms(idContacts)));

                return selector.Refresh(true);
            });
        }

		public async Task<DateTime> BulkUpdateContactStatusAsync(IEnumerable<IntValueInfo> idContacts, int idContactStatus, int idAppUser)
		{
			return await QueryFirstOrDefaultAsync<DateTime>("usp_CRM_BulkUpdateContacts_ContactStatus",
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

		public async Task BulkUpdateContactTypesAsync(IEnumerable<IntValueInfo> idContacts,
			IEnumerable<ContactTypeInfo> contactTypes, int idAppUser)
		{
			await ExecuteAsync("usp_CRM_BulkUpdateContacts_ContactTypes", new
			{
				IdContacts = (idContacts ?? new List<IntValueInfo>()).AsTableValuedParameter(
					TVPType.Int, TVPColumnDefinition.IntType),
				ContactTypes = (contactTypes ?? new List<ContactTypeInfo>()).AsTableValuedParameter(
					TVPType.ContactType, TVPColumnDefinition.ContactType),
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

		public async Task BulkUpdateContactAgentAsync(IEnumerable<IntValueInfo> idContacts, int idAppUser,
			string idAgent)
		{
			await ExecuteAsync("usp_CRM_BulkUpdateContacts_Agent", new
			{
				IdContacts =
					(idContacts ?? new List<IntValueInfo>()).AsTableValuedParameter(TVPType.Int,
						TVPColumnDefinition.IntType),
				IdAppUser = idAppUser,
				IdAgent = idAgent
			});
		}

		public async Task BulkUpdateContactExternalSyncIdAsync(IEnumerable<ContactBulkSyncInfo> contactsBulkSync)
		{
			await ExecuteAsync("usp_CRM_BulkUpdateContactExternalSyncId",
				new
				{
					ContactBulkSync = (contactsBulkSync ?? new List<ContactBulkSyncInfo>())
						.AsTableValuedParameter(TVPType.ContactBulkSync, TVPColumnDefinition.ContactBulkSync)
				});
		}

		public async Task LogUnsubscribedContact(int idAppUser, int idContact)
		{
			await ExecuteAsync("usp_CRM_LogUnsubscribedContact", new { IdContact = idContact, IdAppUser = idAppUser });
		}

		public async Task<IEnumerable<ActivityTypeInfo>> GetActivityTypesAsync(int idAccountGroup, int idAccount, string idAgent, bool isCustomer, bool isCompanyLead, string idTeam)
		{
			return await QueryAsync<ActivityTypeInfo>("usp_Configuration_LeadActivity", new
			{
				IdAccountGroup = idAccountGroup,
				IdAccount = idAccount,
				IdAgent = idAgent,
				IsCustomer = isCustomer,
				IsCompanyLead = isCompanyLead,
				IdTeam = idTeam
			});
		}

		public async Task<IEnumerable<int>> GetContactsByIdCampaign(int idCampaign, int idAppUserContext)
		{
			return await QueryAsync<int>("usp_CRM_GetContactIdsByIdCampaign", new { IdCampaign = idCampaign, IdAppUserContext = idAppUserContext });
		}

		public async Task<IEnumerable<ContactPhoneInfo>> GetContactPhonesByIdContactAsync(int idContact)
		{
			return await QueryAsync<ContactPhoneInfo>("usp_GetContactPhonesByIdContact", new {IdContact = idContact});
		}

		public async Task BulkUpdateContactSharedAgentAsync(int idAppUserContext, IEnumerable<IntValueInfo> idContacts,
			IEnumerable<IntValueInfo> sharedIdAppUsers)
		{
			await ExecuteAsync("usp_CRM_BulkUpdateContactsSharedAgents", new
			{
				IdAppUserContext = idAppUserContext,
				IdContacts = (idContacts ?? new List<IntValueInfo>()).AsTableValuedParameter(TVPType.Int,
					TVPColumnDefinition.IntType),
				SharedIdAppUsers = (sharedIdAppUsers ?? new List<IntValueInfo>()).AsTableValuedParameter(TVPType.Int,
					TVPColumnDefinition.IntType)
			});
		}

		public async Task UpdateContactSharedAgentAsync(int idAppUserContext, int idContact, IEnumerable<IntValueInfo> sharedIdAppUsers)
		{
			await ExecuteAsync("usp_CRM_UpdateContactSharedIdAppUser", new
			{
				IdAppUserContext = idAppUserContext,
				IdContact = idContact,
				SharedIdAppUsers = (sharedIdAppUsers ?? new List<IntValueInfo>()).AsTableValuedParameter(TVPType.Int,
					TVPColumnDefinition.IntType)
			});
		}

		public async Task<IEnumerable<AgentInfo>> GetAgentsDetailsBySharedIdAppUsersAsync(int idAppUser, IEnumerable<IntValueInfo> sharedIdAppUsers)
		{
			return await QueryAsync<AgentInfo>("usp_CRM_GetAgentsDetailsBySharedIdAppUsers", new
			{
				IdAppUser = idAppUser,
				SharedIdAppUsers = (sharedIdAppUsers ?? new List<IntValueInfo>()).AsTableValuedParameter(TVPType.Int,
					TVPColumnDefinition.IntType)
			});
		}

		#region Contact Listing Preference Info 

		public async Task AddUpdateContactListingPreference(int idContact, string preferenceType, ListingPreferenceInfo listingPreferenceInfo)
		{
			await ExecuteAsync("usp_CRM_AddUpdateContactListingPreference", new
			{
				IdContact = idContact,
				PreferenceType = preferenceType,
				ContactListingPreference = new List<ListingPreferenceInfo> { listingPreferenceInfo }.AsTableValuedParameter(TVPType.ContactListingPreference, TVPColumnDefinition.ContactListingPreference)
			});
		}

		public async Task DeleteContactListingPreference(int idListingPreference, string preferenceType)
		{
			await ExecuteAsync("usp_CRM_DeleteContactListingPreference", new { IdListingPreference = idListingPreference, PreferenceType = preferenceType });
		}

		
		public async Task<int> AddLeadListingAssociationAsync(int idLead, string message, string idListing, string title, string propertyThumbnail, string channel)
		{
			return await ExecuteAsync("usp_CRM_AppendLeadRecordAssociation", new { 
				IdLead = idLead,
				Message = message, 
				IdRecord = idListing,
				Title = title,
				PropertyThumbnail = propertyThumbnail,
				Channel = channel
			});
		}

		public async Task<int> DeleteLeadListingAssociationAsync(int idLeadRecordAssociation, int idAppUserContext)
		{
			return await ExecuteAsync("usp_CRM_DeleteLeadRecordAssociation", new
			{
				IdLeadRecordAssociation = idLeadRecordAssociation,
				IdAppUserContext = idAppUserContext
			});
		}

		public async Task<int> ReassignLeadAsync(int idAppUserContext, int idLead, string idAgent, string comments,
			bool shouldNotifyAgentByEmail, int? idAppUserCityRealtyMember, int? idAppUserClearingCenterMember)
		{
			return await ExecuteAsync("usp_CRM_ReassignLead", new
			{
				IdAppUserContext = idAppUserContext,
				IdLead = idLead,
				IdAgent = idAgent,
				Comments = comments,
				ShouldNotifyAgentByEmail= shouldNotifyAgentByEmail,
				IdAppUserCityRealtyMember = idAppUserCityRealtyMember,
				IdAppUserClearingCenterMember = idAppUserClearingCenterMember
			});
		}

		#endregion Contact Preference Info 

		/// <summary>
		/// Deleted contacts are being retrieved from the DB, for now.
		/// We don't have deleted contacts in ES...
		/// </summary>
		/// <param name="idAppUserContext"></param>
		/// <param name="idAgent"></param>
		/// <param name="startDate"></param>
		/// <param name="endDate"></param>
		/// <returns></returns>
		public async Task<IEnumerable<ContactInfo>> GetDeletedContactsAsync(int idAppUserContext, DateTime startDate,
			DateTime endDate, string idAgent = "")
		{
			return await QueryAsync<ContactInfo>("usp_CRM_GetDeletedContacts", new
			{
				IdAppUserContext = idAppUserContext,
				IdAgent = idAgent,
				StartDateModified = startDate,
				EndDateModified = endDate
			});
		}

		public async Task<Tuple<IEnumerable<SpamEmailInfo>, int>> GetSpamEmailsWithContactCountAsync(int idAppUserContext, string accountHierarchy, int recordsFrom, int recordsTo, string orderBy, bool orderAscending, string searchTerm)
		{
			var resultSets =  await QueryMultipleAsync<dynamic, int>("usp_CRM_GetSpamEmailsWithContactCount", new
			{
				IdAppUserContext = idAppUserContext,
				AccountHierarchy = accountHierarchy,
				RecordsFrom = recordsFrom,
				RecordsTo = recordsTo,
				OrderBy = orderBy,
				OrderAscending = orderAscending,
				SearchTerm = searchTerm
			});

			return new Tuple<IEnumerable<SpamEmailInfo>, int>(AutoMapper.MapDynamic<SpamEmailInfo>(resultSets.Item1), resultSets.Item2.FirstOrDefault());
		}

		public async Task<IEnumerable<string>> GetSpamEmailsAsync(int idAppUserContext, string accountHierarchy)
		{
			return await QueryAsync<string>("usp_CRM_GetSpamEmails", new
			{
				IdAppUserContext = idAppUserContext,
				AccountHierarchy = accountHierarchy
			});
		}

		public async Task<int> MarkEmailsAsSpamAsync(int idAppUserContext, string accountHierarchy, IEnumerable<StringValueInfo> emails, bool isSpam)
		{
			return await ExecuteAsync("usp_CRM_AddUpdateSpamEmails", new
			{
				IdAppUserContext = idAppUserContext,
				AccountHierarchy = accountHierarchy,
				Emails = (emails ?? new List<StringValueInfo>()).AsTableValuedParameter(TVPType.String, TVPColumnDefinition.StringType),
				IsSpam = isSpam
			});
		}

		public async Task<int> CheckContactIsSpamAsync(int idAppUserContext, string accountHierarchy, int idContact)
		{
			return await QueryFirstOrDefaultAsync<int>("usp_CRM_CheckContactIsSpam", new
			{
				IdAppUserContext = idAppUserContext,
				AccountHierarchy = accountHierarchy,
				IdContact = idContact
			});
		}
	}
}
