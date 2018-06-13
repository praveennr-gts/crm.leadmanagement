using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Threading.Tasks;
using Dapper;
using Gabriels.CRM.Common.Logging;
using Gabriels.CRM.Common.Utilities;
using Gabriels.CRM.DataAccessLayer.Base;
using Gabriels.CRM.DataAccessLayer.Entities.Configuration;
using Gabriels.CRM.DataAccessLayer.Entities.Contacts;
using Gabriels.CRM.DataAccessLayer.Utilities;
using Gabriels.CRM.DataAccessLayerContracts.Contacts;
using Gabriels.CRM.DataAccessLayerContracts.Instrumentation;

namespace Gabriels.CRM.DataAccessLayer.Contacts
{
	class ContactsDAL : BaseDataAccessLayer, IContactsDAL
	{
		public ContactsDAL(IQueryStatsMessageProvider queryStatsMessageProvider)
			: base(queryStatsMessageProvider)
		{
		}

		public async Task<ContactInfo> GetContactByIdContactAsync(int idContact, string authenticationToken)
		{
			return await GetContactAsync("usp_CRM_GetContactById", new { IdContact = idContact, AuthenticationToken = authenticationToken });
		}

		public async Task<ContactInfo> GetContactByIdLeadAsync(int idLead, string authenticationToken)
		{
			return await GetContactAsync("usp_CRM_GetContactByIdLead", new { idLead = idLead, AuthenticationToken = authenticationToken });
		}

		public async Task<ContactResultInfo> CreateContactAsync(ContactInfo contactInfo, int idWebsite, int idAccountGroup, int idAccount, string idAgent, string authenticationToken)
		{
			return await QueryFirstOrDefaultAsync<ContactResultInfo>("usp_CRM_CreateContact",
				new
				{
					IdContactGroup = contactInfo.IdContactGroup,
					IdAgent = idAgent,
					IdAccountGroup = idAccountGroup,
					Title = contactInfo.Title,
					SubscribedToEmails = contactInfo.SubscribedToEmails,
					Name = contactInfo.Name,
					IdParentContact = contactInfo.IdParentContact,
					ExtraInfo = contactInfo.ExtraInfo,
					Tag = contactInfo.Tag,
					Consultant = contactInfo.Consultant,
					Budget = contactInfo.Budget,
					Birthday = contactInfo.Birthday,
					Anniversary = contactInfo.Anniversary,
					IdPurchaseType = contactInfo.IdPurchaseType,
					PurchaseDate = contactInfo.PurchaseDate,
					AdditionalInfo = contactInfo.AdditionalInfo,
					Website = contactInfo.Website,
					OfficeLocation = contactInfo.OfficeLocation,
					IdWebsite = idWebsite,
					contactInfo.Company.CompanyName,
					CompanyEmployeeCount = contactInfo.Company.EmployeeCount,
					ContactPhones = contactInfo.Phones.AsTableValuedParameter(TVPType.ContactPhone, TVPColumnDefinition.ContactPhone),
					ContactEmails = contactInfo.Emails.AsTableValuedParameter(TVPType.ContactEmail, TVPColumnDefinition.ContactEmail),
					ContactAddresses = contactInfo.Addresses.AsTableValuedParameter(TVPType.ContactAddress, TVPColumnDefinition.ContactAddress),
					ContactListings = contactInfo.Listings.AsTableValuedParameter(TVPType.ContactListing, TVPColumnDefinition.ContactListing),
					ContactFamilyMembers = contactInfo.FamilyMembers.AsTableValuedParameter(TVPType.ContactFamilyMember, TVPColumnDefinition.ContactFamilyMember),
					ContactTypes = contactInfo.ContactTypes.AsTableValuedParameter(TVPType.ContactType, TVPColumnDefinition.ContactType),
					ContactLocations = contactInfo.Areas.AsTableValuedParameter(TVPType.ContactLocation, TVPColumnDefinition.ContactLocation),
					ContactAreas = contactInfo.Areas.AsTableValuedParameter(TVPType.ContactArea, TVPColumnDefinition.ContactArea),
					ContactPropertyTypes = contactInfo.PropertyTypes.AsTableValuedParameter(TVPType.ContactPropertyType, TVPColumnDefinition.ContactPropertyType),
					ContactLifeStyles = contactInfo.LifeStyles.AsTableValuedParameter(TVPType.ContactLifeStyle, TVPColumnDefinition.ContactLifeStyle),
					ContactChannels = contactInfo.Channels.AsTableValuedParameter(TVPType.ContactChannel, TVPColumnDefinition.ContactChannel),
					ContactClientCustomerTypes = contactInfo.ClientCustomerTypes.AsTableValuedParameter(TVPType.ContactClientCustomerType, TVPColumnDefinition.ContactClientCustomerType),
					ContactPropertyDescriptionTypes = contactInfo.PropertyDescriptionTypes.AsTableValuedParameter(TVPType.ContactPropertyDescriptionType, TVPColumnDefinition.ContactPropertyDescriptionType),
					ContactNotes = contactInfo.Notes.AsTableValuedParameter(TVPType.ContactNoteType, TVPColumnDefinition.ContactNoteType),
					AuthenticationToken = authenticationToken,
					//IdLeadStatus = contactInfo.LeadStatus,
					IdLeadType = contactInfo.LeadType,
					LeadFlag = contactInfo.Flag,
					Comments = contactInfo.Comments,

					Bedrooms = contactInfo.Preference.Bedrooms,
					Bathrooms = contactInfo.Preference.Bathrooms,
					MinPriceResidential = contactInfo.Preference.MinPriceResidential,
					MaxPriceResidential = contactInfo.Preference.MaxPriceResidential,
					MinSqFtResidential = contactInfo.Preference.MinSqFtResidential,
					MaxSqFtResidential = contactInfo.Preference.MaxSqFtResidential,
					MinPriceCommercial = contactInfo.Preference.MinPriceCommercial,
					MaxPriceCommercial = contactInfo.Preference.MaxPriceCommercial,
					MinSqFtCommercial = contactInfo.Preference.MinSqFtCommercial,
					MaxSqFtCommercial = contactInfo.Preference.MaxSqFtCommercial,
					LotAcreage = contactInfo.Preference.LotAcreage,
					IsDoormanRequired = contactInfo.Preference.IsDoormanRequired,
					PetsAllowed = contactInfo.Preference.PetsAllowed,
					IsPrimaryResidence = contactInfo.Preference.IsPrimaryResidence,
					IsIncomeProperty = contactInfo.Preference.IsIncomeProperty,
					IdLeadStatus = contactInfo.Preference.IdLeadStatus,
					IsCurrentlyRenting = contactInfo.Preference.IsCurrentlyRenting,
					MinCeilingHeight = contactInfo.Preference.MinCeilingHeight,
					MaxCeilingHeight = contactInfo.Preference.MaxCeilingHeight,
					HasLoadingDock = contactInfo.Preference.HasLoadingDock,
					MinPercentageOfOffice = contactInfo.Preference.MinPercentageOfOffice,
					MaxPercentageOfOffice = contactInfo.Preference.MaxPercentageOfOffice,
					MinCapRate = contactInfo.Preference.MinCapRate,
					MaxCapRate = contactInfo.Preference.MaxCapRate,
				});
		}

		public async Task UpdateContactAsync(ContactInfo contactInfo, int idWebsite, string authenticationToken)
		{
			await ExecuteAsync("usp_CRM_UpdateContact",
				new
				{
					contactInfo.IdContact,
					contactInfo.SubscribedToEmails,
					contactInfo.IdContactGroup,
					contactInfo.Name,
					contactInfo.ExtraInfo,
					contactInfo.Tag,
					contactInfo.Active,
					contactInfo.IdAgent,
					AuthenticationToken = authenticationToken,
					contactInfo.Title,
					contactInfo.Consultant,
					contactInfo.Budget,
					contactInfo.Birthday,
					contactInfo.Anniversary,
					contactInfo.IdPurchaseType,
					contactInfo.PurchaseDate,
					contactInfo.AdditionalInfo,
					contactInfo.Website,
					contactInfo.OfficeLocation,
					IdWebsite = idWebsite,
					contactInfo.Company.IdCompany,
					contactInfo.Company.CompanyName,
					CompanyEmployeeCount = contactInfo.Company.EmployeeCount,
					ContactPhones = contactInfo.Phones.AsTableValuedParameter(TVPType.ContactPhone, TVPColumnDefinition.ContactPhone),
					ContactEmails = contactInfo.Emails.AsTableValuedParameter(TVPType.ContactEmail, TVPColumnDefinition.ContactEmail),
					ContactAddresses = contactInfo.Addresses.AsTableValuedParameter(TVPType.ContactAddress, TVPColumnDefinition.ContactAddress),
					ContactListings = contactInfo.Listings.AsTableValuedParameter(TVPType.ContactListing, TVPColumnDefinition.ContactListing),
					ContactFamilyMembers = contactInfo.FamilyMembers.AsTableValuedParameter(TVPType.ContactFamilyMember, TVPColumnDefinition.ContactFamilyMember),
					ContactTypes = contactInfo.ContactTypes.AsTableValuedParameter(TVPType.ContactType, TVPColumnDefinition.ContactType),
					ContactLocations = contactInfo.Areas.AsTableValuedParameter(TVPType.ContactLocation, TVPColumnDefinition.ContactLocation),
					ContactAreas = contactInfo.Areas.AsTableValuedParameter(TVPType.ContactArea, TVPColumnDefinition.ContactArea),
					ContactPropertyTypes = contactInfo.PropertyTypes.AsTableValuedParameter(TVPType.ContactPropertyType, TVPColumnDefinition.ContactPropertyType),
					ContactLifeStyles = contactInfo.LifeStyles.AsTableValuedParameter(TVPType.ContactLifeStyle, TVPColumnDefinition.ContactLifeStyle),
					ContactChannels = contactInfo.Channels.AsTableValuedParameter(TVPType.ContactChannel, TVPColumnDefinition.ContactChannel),
					ContactClientCustomerTypes = contactInfo.ClientCustomerTypes.AsTableValuedParameter(TVPType.ContactClientCustomerType, TVPColumnDefinition.ContactClientCustomerType),
					ContactPropertyDescriptionTypes = contactInfo.PropertyDescriptionTypes.AsTableValuedParameter(TVPType.ContactPropertyDescriptionType, TVPColumnDefinition.ContactPropertyDescriptionType),
					ContactNotes = contactInfo.Notes.AsTableValuedParameter(TVPType.ContactNoteType, TVPColumnDefinition.ContactNoteType),
					IdLead = contactInfo.IdLead,
					//IdLeadStatus = contactInfo.LeadStatus,
					IdLeadType = contactInfo.LeadType,
					LeadFlag = contactInfo.Flag,
					Comments = contactInfo.Comments,

					Bedrooms = contactInfo.Preference.Bedrooms,
					Bathrooms = contactInfo.Preference.Bathrooms,
					MinPriceResidential = contactInfo.Preference.MinPriceResidential,
					MaxPriceResidential = contactInfo.Preference.MaxPriceResidential,
					MinSqFtResidential = contactInfo.Preference.MinSqFtResidential,
					MaxSqFtResidential = contactInfo.Preference.MaxSqFtResidential,
					MinPriceCommercial = contactInfo.Preference.MinPriceCommercial,
					MaxPriceCommercial = contactInfo.Preference.MaxPriceCommercial,
					MinSqFtCommercial = contactInfo.Preference.MinSqFtCommercial,
					MaxSqFtCommercial = contactInfo.Preference.MaxSqFtCommercial,
					LotAcreage = contactInfo.Preference.LotAcreage,
					IsDoormanRequired = contactInfo.Preference.IsDoormanRequired,
					PetsAllowed = contactInfo.Preference.PetsAllowed,
					IsPrimaryResidence = contactInfo.Preference.IsPrimaryResidence,
					IsIncomeProperty = contactInfo.Preference.IsIncomeProperty,
					IdLeadStatus = contactInfo.Preference.IdLeadStatus,
					IsCurrentlyRenting = contactInfo.Preference.IsCurrentlyRenting,
					MinCeilingHeight = contactInfo.Preference.MinCeilingHeight,
					MaxCeilingHeight = contactInfo.Preference.MaxCeilingHeight,
					HasLoadingDock = contactInfo.Preference.HasLoadingDock,
					MinPercentageOfOffice = contactInfo.Preference.MinPercentageOfOffice,
					MaxPercentageOfOffice = contactInfo.Preference.MaxPercentageOfOffice,
					MinCapRate = contactInfo.Preference.MinCapRate,
					MaxCapRate = contactInfo.Preference.MaxCapRate,
				});
		}

		public async Task<IEnumerable<ContactFamilyMemberInfo>> GetContactFamilyMembersByIdContactAsync(int idContact)
		{
			return await QueryAsync<ContactFamilyMemberInfo>("usp_GetContactFamilyMembersByIdContact", new { IdContact = idContact });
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

		public async Task<Tuple<IEnumerable<ContactNoteInfo>, int>> GetContactNotesAsync(int idContact, int recordsFrom = 0, int? recordsTo = null)
		{
			var result = await QueryMultipleAsync<ContactNoteInfo, int>("usp_CRM_GetContactsNotes", new 
			{ 
				IdContact = idContact, 
				RecordsFrom = recordsFrom + 1,
				RecordsTo = recordsTo
			});

			return new Tuple<IEnumerable<ContactNoteInfo>, int>(result.Item1, result.Item2.FirstOrDefault());
		}

		public async Task<IEnumerable<ContactInfo>> GetContactsWithFilterAsync(bool enableAgentContactGroup, int idAccountGroup, int idAccount, string idAgent, string idContacts, int? idContactGroup,
																		 string tag, int recordsFrom, int? recordsTo, string searchTerm, string orderBy,
																		 bool orderAscending, bool? includeCompanyDetails, string contactType)
		{
			return await QueryAsync<ContactInfo>("usp_CRM_GetContactsWithFilter", new
			{
				EnableAgentContactGroup = enableAgentContactGroup,
				IdAccountGroup = idAccountGroup,
				IdAccount = idAccount,
				IdAgent = idAgent,
				IdContacts = idContacts,
				IdContactGroup = idContactGroup,
				Tag = tag,
				RecordsFrom = recordsFrom + 1,
				RecordsTo = recordsTo,
				SearchTerm = searchTerm,
				OrderBy = orderBy,
				OrderAscending = orderAscending,
				IncludeCompanyDetails = includeCompanyDetails,
				ContactType = contactType
			});
		}

		public async Task<IEnumerable<ContactTypeInfo>> GetContactTypesByIdWebsiteAsync(int idWebsite)
		{
			return await QueryAsync<ContactTypeInfo>("usp_Configuration_ContactTypes", new { IdWebsite = idWebsite });
		}

		public async Task<IEnumerable<ContactTypeInfo>> GetContactTypesByIdContactAsync(int idContact)
		{
			return await QueryAsync<ContactTypeInfo>("usp_GetContactTypesByIdContact", new { IdContact = idContact });
		}

		public async Task<IEnumerable<ContactInfo>> GetContactsByParentContactIdAsync(int idContact)
		{
			return await QueryAsync<ContactInfo>("usp_CRM_GetContactByParentContactId", new { IdContact = idContact });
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

		public async Task ConvertContactFamilyMemberToContactAsync(int idContactFamilyMember, string name, string email, IEnumerable<ContactTypeInfo> contactTypes)
		{
			await ExecuteAsync("usp_CRM_ConvertFamilyMemberToContact",
				new
				{
					IdContactFamilyMember = idContactFamilyMember,
					Name = name,
					Email = email,
					ContactTypes = contactTypes.AsTableValuedParameter(TVPType.ContactType, TVPColumnDefinition.ContactType),
				});
		}

		private async Task<ContactInfo> GetContactAsync(string sql, object parameters)
		{
			ContactInfo result;

			using (var connection = new SqlConnection(Config.CRMConnectionString))
			{
				connection.StatisticsEnabled = true;

				await connection.OpenAsync();

				try
				{
					using (var resultSets = await connection.QueryMultipleAsync(sql, parameters, null, Config.SqlTimeout, CommandType.StoredProcedure))
					{
						result = (await resultSets.ReadAsync<ContactInfo>()).FirstOrDefault();
						if (result == null) return null;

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
	}
}
