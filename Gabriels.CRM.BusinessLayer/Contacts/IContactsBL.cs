using Autofac.Extras.DynamicProxy;
using Gabriels.CRM.BusinessLayer.Entities.Account;
using Gabriels.CRM.BusinessLayer.Entities.Common;
using Gabriels.CRM.BusinessLayer.Entities.Configuration;
using Gabriels.CRM.BusinessLayer.Entities.Contacts;
using Gabriels.CRM.Common.Interceptors.Setup;
using Gabriels.CRM.DataAccessLayer.Entities.ContactsES;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Gabriels.CRM.BusinessLayer.Contacts
{
	[Intercept(InterceptorService.Security)]
	public interface IContactsBL
	{
		Task<Contact> GetContactByIdContactAsync(int idContact, bool includeCustomerInfo = false,
			bool isAdminMode = false);

		Task<IEnumerable<Contact>> GetBulkContactsByIdContactAsync(IList<int> idContacts);

		Task<Contact> GetContactByIdLeadAsync(int idLead);

		Task<int> UpdateContactExternalSyncId(int idContact, string externalSyncId, int syncProviderType);

		Task<int> DeleteContactExternalSyncId(int idContact, int syncProviderType, string externalSyncId = null);

		Task<int> BulkDeleteContactsExternalSyncId(List<int> idContacts, int syncProviderType,
			string externalSyncId = null);

		Task<ContactResult> CreateContactAsync(Contact contact, bool syncWithReSource = false);

		Task<ContactResult> UpdateContactAsync(Contact contact, bool syncWithReSource = false);

		Task<bool> DeleteContactAsync(int idContact, bool isAdminMode = false, bool markAsSpam = false);

		Task<bool> BulkDeleteContactsAsync(IList<string> idContacts, bool isAdminMode = false, bool markAsSpam = false);

		Task<bool> BulkDeleteContactsAsync(IList<int> idContacts, bool isAdminMode = false, bool markAsSpam = false);

		Task<List<Contact>> DeleteSharedContactsAsync(IList<Contact> contacts, bool isAdminMode = false,
			bool markAsSpam = false);

		Task<IEnumerable<ContactFamilyMember>> GetContactFamilyMembersByIdContactAsync(int idContact);

		Task AddContactNoteAsync(ContactNote contactNote);

		Task UpdateContactNoteAsync(ContactNote contactNote);

		Task DeleteContactNoteAsync(int idContactNote);

		Task<Tuple<IEnumerable<ContactNote>, int>> GetContactNotesAsync(int idContact, int recordsFrom = 0,
			int? recordsTo = null);

		Task<Tuple<IEnumerable<ContactFollowUp>, int>> SearchFollowUpContactsAsync(
			string status,
			bool followUpToday,
			int recordsFrom = 0,
			int? recordsTo = null,
			string orderBy = "dateassigned",
			bool orderAscending = false);

		Task<IEnumerable<ContactType>> GetContactTypesAsync(int? idWebsite = null);

		Task<IEnumerable<ContactType>> GetContactTypesByIdContactAsync(int idContact);

		Task<IEnumerable<Contact>> GetContactsByParentContactIdAsync(int idContact);

		Task<IEnumerable<ContactPhoneType>> GetContactPhoneTypesAsync();

		Task<IEnumerable<ContactRelationshipType>> GetContactRelationshipTypesAsync();

		Task<IEnumerable<ContactCompany>> GetContactCompaniesBySearchTermAsync(string name, int count);

		Task<IEnumerable<Contact>> GetShowingAgentsAsync();

		Task ConvertContactToLeadAsync(int idContact, IEnumerable<ContactType> contactTypes);

		Task<Tuple<IEnumerable<Entities.Listings.Listing>, int>> GetMatchedListingsAsync(decimal? minPrice,
			decimal? maxPrice, int? bedrooms, int? bathrooms, IEnumerable<ContactLocation> locations,
			IEnumerable<PropertyType> propertyTypes, IEnumerable<Channel> channels, int recordsFrom, int recordsTo);

		Task<IEnumerable<ContactTag>> GetContactTagsForDripAsync(IEnumerable<StringValue> idAgents = null,
			bool onBehalfOfMultipleAgents = false);

		Task<IEnumerable<ContactTag>> GetCompanySendOnlyContactTagsAsync();

		Task<ContactTag> CreateContactTagAsync(ContactTag contactTag);

		Task<ContactTagResult> UpdateContactTagAsync(ContactTag contactTag);

		Task RemoveTagsAsync(IEnumerable<IntValue> idTags);

		Task RemoveTagFromAllContactsAsync(int idTag);

		Task TagContactsAsync(IEnumerable<IntValue> idTags, IEnumerable<IntValue> idContacts);

		Task FlagContactsAsync(IEnumerable<StringValue> flags, IEnumerable<IntValue> idContacts);

		Task<IEnumerable<ETeamMember>> GetETeamMembersAsync();

		Task<IEnumerable<ContactConsultant>> GetGTSConsultantsAsync();

		Task<IEnumerable<int>> GetContactsIdsAsync(int pageNumber, int recordsPerPage);

		Task IndexByIdContactAsync(int idContact);

		Task IndexByIdLeadAsync(int idLead);

		Task UpdatePartialByIdContactAsync(int idContact);

		Task UpdatePartialByIdLeadAsync(int idLead);

		Task IndexMany(IEnumerable<ContactESInfo> contacts);

		Task UpdateLastActiveDateAsync(int idContact, DateTime? dateTime = null);

		Task<IEnumerable<ContactChangeLog>> GetUnprocessedContactChangeLogsAsync();

		Task<bool> UpdateContactChangeLogStatusAsync(int idContactChangeLog, bool isProcessed);

		Task<IEnumerable<ActivityQuestion>> GetActivityQuestionsByTypeAsync(int activityType);

		Task<bool> AddLeadActivityAsync(int idContact, int idLead, int activityType, string comments,
			string idRecord, string idAgent, IEnumerable<ActivityTypeQuestionAnswer> activityTypeQuestionAnswers);

		Task<WidgetsStats> GetWidgetsStatsAsync(int idAppUser);

		Task<IEnumerable<ActivityType>> GetActivityTypesAsync(bool isCustomer, bool isCompanyLead,
			string idTeam = null);

		Task UpdateContactSharedAgentAsync(int idContact, IEnumerable<IntValue> idAppUsers);

		Task<IEnumerable<Agent>> GetAgentsDetailsBySharedIdAppUsersAsync(IEnumerable<IntValue> idAppUsers);

		Task AddUpdateContactListingPreference(int idContact, ListingPreference listingPreference,
			string preferenceType);

		Task DeleteContactListingPreference(int idListingPreference, string preferenceType);

		Task<bool> AddLeadListingAssociationAsync(int idLead, string message, string idListing, string title,
			string propertyThumbnail, string channel);

		Task<bool> DeleteLeadListingAssociationAsync(int idLeadRecordAssociation);

		Task<bool> ReassignLeadAsync(int idLead, string idAgent, string comments, bool shouldNotifyAgentByEmail,
			int? idAppUserCityRealtyMember = null, int? idAppUserClearingCenterConsultant = null);

		Task ReassignLeadESAsync(Contact contact);

		Task<Tuple<IEnumerable<SpamEmail>, int>> GetSpamEmailsWithContactCountAsync(int recordsFrom, int recordsTo,
			string orderBy, bool orderAscending, string searchTerm);

		Task<IEnumerable<string>> GetSpamEmailsAsync();

		Task<bool> MarkEmailsAsSpamAsync(IEnumerable<StringValue> emails, bool isSpam);

		Task<bool> CheckContactIsSpamAsync(int idContact);
	}
}
