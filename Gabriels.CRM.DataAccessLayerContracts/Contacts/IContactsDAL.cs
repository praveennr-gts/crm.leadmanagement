using Autofac.Extras.DynamicProxy;
using Gabriels.CRM.Common.Interceptors.Setup;
using Gabriels.CRM.DataAccessLayer.Entities.Account;
using Gabriels.CRM.DataAccessLayer.Entities.Common;
using Gabriels.CRM.DataAccessLayer.Entities.Contacts;
using Gabriels.CRM.DataAccessLayer.Entities.ContactsES;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Gabriels.CRM.DataAccessLayerContracts.Contacts
{
	[Intercept(InterceptorService.Security)]
	public partial interface IContactsDAL
	{
		Task<ContactInfo> GetContactByIdContactAsync(int idContact, int? idAppUserContext = null,
			bool includeCustomerInfo = false, bool isAdminMode = false);

		Task<IEnumerable<DeletedContactInfo>> GetBulkContactsByIdContactAsync(IEnumerable<IntValueInfo> idContacts);

		Task<ContactInfo> GetContactByIdLeadAsync(int idLead, int idAppUserContext = 0, bool isAdminMode = false);

		Task<int> UpdateContactExternalSyncId(int idContact, string externalSyncId, int syncProviderType);

		Task<int> DeleteContactExternalSyncId(int idContact, int syncProviderType, string externalSyncId = null);
		
		Task<int> BulkDeleteContactsExternalSyncId(IEnumerable<IntValueInfo> idContacts,
			int syncProviderType, string externalSyncId = null);

		Task<ContactResultInfo> CreateContactAsync(ContactInfo contactInfo, int idWebsite, int idAppUser,
			int idAccountGroup, int idAccount, string idAgent);

		Task<ContactResultInfo> UpdateContactAsync(ContactInfo contactInfo, int idWebsite, int idAppUserContext);

		Task<int> DeleteContactAsync(int? idAppUserContext, int idContact, bool isAdmin, bool markAsSpam);

		Task<int> BulkDeleteContactsAsync(IEnumerable<IntValueInfo> idContacts,
			int? idAppUserContext = null, bool isAdminMode = false, bool markAsSpam = false);
		
		Task<IEnumerable<ContactFamilyMemberInfo>> GetContactFamilyMembersByIdContactAsync(int idContact);

		Task<IEnumerable<ContactNoteESInfo>> GetAllContactNotesByIdContactAsync(int idContact);

		Task AddContactNoteAsync(int idAppUser, ContactNoteInfo contactNote);

		Task UpdateContactNoteAsync(ContactNoteInfo contactNote);

		Task DeleteContactNoteAsync(int idContactNote);

		Task<Tuple<IEnumerable<ContactNoteInfo>, int>> GetContactNotesAsync(int idContact, int idAppUserContext,
			int recordsFrom = 0, int? recordsTo = null);

		Task<Tuple<IEnumerable<ContactESInfo>, int>> SearchContactsByIdsAsync(
			IEnumerable<int> idContacts,
			int recordsFrom = 0,
			int size = 10);

		Task<Tuple<IEnumerable<ContactESInfo>, int>> SearchFollowUpContactsAsync(
			string accountHierarchy,
			string idAgent,
			DateTime? startLastActiveDate,
			DateTime endLastActiveDate,
			int recordsFrom,
			int? size,
			string orderBy,
			bool orderAscending,
			string contactStatus);

		Task<Tuple<IEnumerable<ContactESInfo>, int>> SearchContactsByFields(
			string accountHierarchy,
			string idAgent,
			IEnumerable<int> secondaryOwnerIdAppUsers,
			Dictionary<string, object> fields,
			int recordsFrom,
			int? size,
			string orderBy,
			bool orderAscending);

		Task<IEnumerable<ContactTypeInfo>> GetContactTypesAsync(int? idWebsite = null);

		Task<IEnumerable<ContactTypeInfo>> GetContactTypesByIdContactAsync(int idContact);

		Task<IEnumerable<ContactInfo>> GetContactsByParentContactIdAsync(int idContact);

		Task<IEnumerable<ContactPhoneTypeInfo>> GetContactPhoneTypesAsync();

		Task<IEnumerable<ContactRelationshipTypeInfo>> GetContactRelationshipTypesAsync();

		Task<IEnumerable<ContactCompanyInfo>> GetContactCompaniesBySearchTermAsync(int idWebsite, string name,
			int count);

		Task<IEnumerable<ContactInfo>> GetShowingAgentsAsync(int idAccountGroup, int idAccount);

		Task<ContactFamilyMemberInfo> ConvertContactFamilyMemberToContactAsync(int idContactFamilyMember,
			string firstName, string lastName,
			string email, IEnumerable<ContactTypeInfo> contactTypes);

		Task ConvertContactToLeadAsync(int idContact, IEnumerable<ContactTypeInfo> contactTypes,
			int idAppUserContext);

		Task<IEnumerable<ContactTagInfo>> GetContactTagsAsync(int idAppUserContext, bool includePredefined = true,
			bool includeCompany = true, bool includeCompanySendOnly = true, bool includeCreatedByInfo = false);

		Task<IEnumerable<ContactTagInfo>> GetContactTagsForDripAsync(int idAppUserContext,
			IEnumerable<StringValueInfo> idAgents, bool onBehalfOfMultipleAgents = false);

		Task<IEnumerable<ContactTagInfo>> GetCompanySendOnlyContactTagsAsync(int idAppUserContext);

		Task<ContactTagInfo> CreateContactTagAsync(ContactTagInfo contactTagInfo, int idAppUserContext);

		Task<ContactTagResultInfo> UpdateContactTagAsync(ContactTagInfo contactTagInfo, int idAppUserContext);

		Task RemoveContactTagsAsync(IEnumerable<IntValueInfo> idTags, int idAppUser);

		Task TagContactsAsync(IEnumerable<IntValueInfo> idTags, IEnumerable<IntValueInfo> idContacts,
			int idAppUserContext);

		Task FlagContactsAsync(IEnumerable<StringValueInfo> flags, IEnumerable<IntValueInfo> idContacts,
			int idAppUserContext);

		Task RemoveTagFromAllContactsAsync(int idTag, int idAppUser);

		Task<IEnumerable<ContactTagInfo>> GetTagsByKeysAsync(IEnumerable<StringValueInfo> keys);

		Task<IEnumerable<ContactTagInfo>> GetTagsByIdsAsync(IEnumerable<IntValueInfo> ids);

		Task<IEnumerable<ETeamMemberInfo>> GetETeamMembersAsync(int idAppUserContext);

		Task<IEnumerable<ContactConsultantInfo>> GetGTSConsultantsAsync(int idAppUserContext);

		Task IndexAsync(ContactESInfo contactInfo);

		Task IndexManyAsync(IEnumerable<ContactESInfo> contacts);

		//TODO: remove unused method
		Task UpdateAsync(ContactESInfo contactInfo, string script, Dictionary<string, object> scriptParams);

		Task UpdatePartialAsync(int id, object partialDocument);

		//TODO: remove unused method
		Task DeleteAsync(ContactESInfo contactInfo);

		Task DeleteByIdAsync(string idAgent, int idContact, bool isAdmin);

		Task BulkDeleteByIdAsync(string idAgent, List<int> idContacts, bool isAdmin);

		Task UpdateLastActiveDateAsync(int idContact, DateTime dateTime);

		Task DisassociateTagsFromContactsAsync(IEnumerable<string> tagKeys);

		Task<IEnumerable<ContactChangeLogInfo>> GetUnprocessedContactChangeLogsAsync();

		Task<int> UpdateContactChangeLogStatusAsync(int idContactChangeLog, bool isProcessed);

		Task<IEnumerable<ContactInquiryDataInfo>> GetInquiryDataByIdContactsAsync(IEnumerable<IntValueInfo> idContacts);

		Task<IEnumerable<ActivityQuestionInfo>> GetActivityQuestionsByTypeAsync(int activityType);

		Task<int> AddLeadActivityAsync(int idAppUser, int idContact, int idLead, int activityType, string idAgent,
			string comments, string idRecord, IEnumerable<ActivityTypeQuestionAnswersInfo> activityTypeQuestionAnswers);

		Task<IEnumerable<ContactActivityInfo>> GetLastActivityInfoByIdContactsAsync(
			IEnumerable<IntValueInfo> idContacts);

		Task<IEnumerable<ContactCompanyInfo>> GetContactCompaniesByIdsAsync(IEnumerable<IntValueInfo> ids);

		Task<WidgetsStatsInfo> GetWidgetsStatsByIdAppUserAsync(int idAppUser);

		Task BulkUpdateContactESStatusAsync(IEnumerable<int> idContacts, string contactStatusKey);

		Task BulkUpdateContactStatusAsync(IEnumerable<IntValueInfo> idContacts, int idContactStatus, int idAppUser);

		Task BulkUpdateContactESTypesAsync(IEnumerable<int> idContacts, IEnumerable<string> contactTypeKeys);

		Task BulkUpdateContactTypesAsync(IEnumerable<IntValueInfo> idContacts,
			IEnumerable<ContactTypeInfo> contactTypes, int idAppUser);

		Task BulkUpdateContactESAgentAsync(IEnumerable<int> idContacts, int idAccountGroup, int idAccount,
			string accountHierarchy, string idAgent, string agentName);

		Task BulkUpdateContactAgentAsync(IEnumerable<IntValueInfo> idContacts, int idAppUser, string idAgent);

		Task BulkUpdateContactExternalSyncIdAsync(IEnumerable<ContactBulkSyncInfo> contactsBulkSync);

		Task LogUnsubscribedContact(int userIdAppUser, int idContact);

		Task<IEnumerable<ActivityTypeInfo>> GetActivityTypesAsync(int idAccountGroup, int idAccount, string idAgent,
			bool isCustomer, bool isCompanyLead, string idTeam);

		Task<IEnumerable<int>> GetContactsByIdCampaign(int idCampaign, int idAppUserContext);

		Task<IEnumerable<ContactPhoneInfo>> GetContactPhonesByIdContactAsync(int idContact);

		Task BulkUpdateContactSharedAgentAsync(int idAppUserContext, IEnumerable<IntValueInfo> idContacts,
			IEnumerable<IntValueInfo> sharedIdAppUsers);

		Task UpdateContactSharedAgentAsync(int idAppUserContext, int idContact, IEnumerable<IntValueInfo> sharedIdAppUsers);

		Task<IEnumerable<AgentInfo>> GetContactSharedAgentsByIdContact(int idAppUserContext, int idContact);

		Task<IEnumerable<AgentInfo>> GetAgentsDetailsBySharedIdAppUsersAsync(int idAppUser, IEnumerable<IntValueInfo> sharedIdAppUsers);

		Task AddUpdateContactListingPreference(int idContact, string preferenceType, ListingPreferenceInfo listingPreferenceInfo);

		Task DeleteContactListingPreference(int idListingPreference, string preferenceType);

		Task<int> AddLeadListingAssociationAsync(int idLead, string message, string idListing, string title, string propertyThumbnail, string channel);

		Task<int> DeleteLeadListingAssociationAsync(int idLeadRecordAssociation, int idAppUserContext);

		Task<int> ReassignLeadAsync(int idAppUserContext, int idLead, string idAgent, string comments, bool shouldNotifyAgentByEmail, int? idAppUserCityRealtyMember);
		
		Task<IEnumerable<ContactInfo>> GetDeletedContactsAsync(int idAppUserContext, DateTime startDate,
			DateTime endDate, string idAgent = "");

		Task<Tuple<IEnumerable<SpamEmailInfo>, int>> GetSpamEmailsWithContactCountAsync(int idAppUserContext, string accountHierarchy, int recordsFrom, int recordsTo, string orderBy, bool orderAscending, string searchTerm);

		Task<IEnumerable<string>> GetSpamEmailsAsync(int idAppUserContext, string accountHierarchy);

		Task<int> MarkEmailsAsSpamAsync(int idAppUserContext, string accountHierarchy, IEnumerable<StringValueInfo> emails, bool isSpam);

		Task<int> CheckContactIsSpamAsync(int idAppUserContext, string accountHierarchy, int idContact);
	}
}
