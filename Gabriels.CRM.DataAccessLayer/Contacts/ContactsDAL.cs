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

using Gabriels.CRM.DataAccessLayer.Entities.Listings;
using Gabriels.CRM.DataAccessLayer.Entities.Calendar;
using Gabriels.CRM.DataAccessLayer.Entities.Campaigns;
using Gabriels.CRM.DataAccessLayer.Entities.Common;
using Gabriels.CRM.LeadCore.Utilities;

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

        public async Task<ContactResultInfo> CreateContactAsync(ContactInfo contactInfo, int idWebsite, int idAppUser, int idAccountGroup, int idAccount, string idAgent, string authenticationToken)
        {
            return await QueryFirstOrDefaultAsync<ContactResultInfo>("usp_CRM_CreateContact",
                new
                {
                    IdContactGroup = contactInfo.IdContactGroup,
                    IdAgent = idAgent,
                    IdAccountGroup = idAccountGroup,
                    IdAccount = idAccount,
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
                    AuthenticationToken = authenticationToken,
                    IdLeadStatus = contactInfo.IdLeadStatus,
                    IdLeadType = contactInfo.IdLeadType,
                    LeadFlag = contactInfo.Flag,
                    Referral = contactInfo.Referral,
                    Comments = contactInfo.Comments,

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
                });
        }

        public async Task UpdateContactAsync(ContactInfo contactInfo, int idWebsite, string authenticationToken)
        {
            await ExecuteAsync("usp_CRM_UpdateContact",
                new
                {
                    IdContact = contactInfo.IdContact,
                    SubscribedToEmails = contactInfo.SubscribedToEmails,
                    IdContactGroup = contactInfo.IdContactGroup,
                    Name = contactInfo.Name,
                    ExtraInfo = contactInfo.ExtraInfo,
                    Tag = contactInfo.Tag,
                    Active = contactInfo.Active,
                    IdAgent = contactInfo.IdAgent,
                    AuthenticationToken = authenticationToken,
                    Title = contactInfo.Title,
                    Consultant = contactInfo.Consultant,
                    Budget = contactInfo.Budget,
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
                    IdLeadStatus = contactInfo.IdLeadStatus,
                    IdLeadType = contactInfo.IdLeadType,
                    LeadFlag = contactInfo.Flag,
                    Referral = contactInfo.Referral,
                    Comments = contactInfo.Comments,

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

        public async Task<IEnumerable<ContactInfo>> GetContactsWithFilterAsync(bool enableAgentContactGroup, int idAccountGroup, int idAccount, string idAgent, string idContacts, int? idContactGroup,
                                                                         string tag, int recordsFrom, int? recordsTo, string searchTerm, string orderBy,
                                                                         bool orderAscending, bool? includeCompanyDetails,
                                                                         IEnumerable<ContactTypeInfo> contactTypes, IEnumerable<ContactTypeInfo> excludedContactTypes,
                                                                         IEnumerable<IntValueInfo> leadStatuses, IEnumerable<IntValueInfo> leadTypes, string leadFlag)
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
                ContactTypes = (contactTypes ?? new List<ContactTypeInfo>()).AsTableValuedParameter(TVPType.ContactType, TVPColumnDefinition.ContactType),
                ExcludedContactTypes = (excludedContactTypes ?? new List<ContactTypeInfo>()).AsTableValuedParameter(TVPType.ContactType, TVPColumnDefinition.ContactType),
                LeadStatuses = (leadStatuses ?? new List<IntValueInfo>()).AsTableValuedParameter(TVPType.Int, TVPColumnDefinition.IntType),
                LeadTypes = (leadTypes ?? new List<IntValueInfo>()).AsTableValuedParameter(TVPType.Int, TVPColumnDefinition.IntType),
                LeadFlag = leadFlag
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

        public async Task<ContactFamilyMemberInfo> ConvertContactFamilyMemberToContactAsync(int idContactFamilyMember, string name, string email, IEnumerable<ContactTypeInfo> contactTypes)
        {
            return await QueryFirstOrDefaultAsync<ContactFamilyMemberInfo>("usp_CRM_ConvertFamilyMemberToContact",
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


                            result.ContactInquiries = (await resultSets.ReadAsync<ContactInquiryInfo>()).ToList();
                            result.ChildContacts = (await resultSets.ReadAsync<ContactInfo>()).ToArray();
                            result.SavedListings = (await resultSets.ReadAsync<SavedListingInfo>()).ToList();
                            result.SavedSearches = (await resultSets.ReadAsync<SavedSearchInfo>()).ToList();
                            result.CalendarEvents = (await resultSets.ReadAsync<CalendarEventInfo>()).ToList();
                            result.ListingSearchCampaigns = (await resultSets.ReadAsync<ListingSearchCampaignInfo>()).ToList();
                            result.DripMarketingCampaigns = (await resultSets.ReadAsync<DripMarketingCampaignInfo>()).ToList();
                            result.Activities = (await resultSets.ReadAsync<ContactActivityInfo>()).ToList();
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
            return await GetEndecaRecords(idWebsite, ids, new List<string>
            {
                "Address",
                "AddressCity",
                "AddrStateAbbr",
                "AddrZip",
                "Price",
                "PriceUnformatted",
                "Bedroom",
                "BathsFull",
                "IdListing"
            }, Pipeline.ExpiredListings);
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

        public async Task<IEnumerable<ContactTagInfo>> GetContactTagsAsync(int idAccount, int idAccountGroup, string idAgentSelected = null)
        {
            return await QueryAsync<ContactTagInfo>("usp_CRM_GetContactTags", new
            {
                IdAccount = idAccount,
                IdAccountGroup = idAccountGroup,
                IdAgent = idAgentSelected
            });
        }

        public async Task CreateContactTagAsync(ContactTagInfo contactTagInfo, int idAppUser)
        {
            await ExecuteAsync("usp_CRM_CreateContactTag",
                new
                {
                    Name = contactTagInfo.Name,
                    IsPredefined = contactTagInfo.IsPredefined,
                    IdAppUser = idAppUser
                });
        }

        public async Task UpdateContactTagAsync(ContactTagInfo contactTagInfo, int idAppUser)
        {
            await ExecuteAsync("usp_CRM_UpdateContactTag",
                new
                {
                    IdTag = contactTagInfo.IdTag,
                    Name = contactTagInfo.Name,
                    IsPredefined = contactTagInfo.IsPredefined,
                    IdAppUser = idAppUser
                });
        }

        public async Task RemoveContactTagAsync(string idTags, int idAppUser)
        {
            await ExecuteAsync("usp_CRM_RemoveContactTag",
                new
                {
                    IdTags = idTags,
                    IdAppUser = idAppUser
                });

        }
    }
}
