using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Autofac.Extras.DynamicProxy;
using Gabriels.CRM.BusinessLayer.Entities.Common;
using Gabriels.CRM.BusinessLayer.Entities.Configuration;
using Gabriels.CRM.BusinessLayer.Entities.Contacts;
using Gabriels.CRM.BusinessLayer.Entities.Listings;
using Gabriels.CRM.Common.Interceptors.Setup;
using Gabriels.CRM.DataAccessLayer.Entities.ContactsES;

namespace Gabriels.CRM.BusinessLayer.Contacts
{
	[Intercept(InterceptorService.Security)]
	public interface IContactsBL
	{
		Task<Contact> GetContactByIdContactAsync(int idContact, bool includeCustomerInfo = false);
		
		Task<Contact> GetContactByIdLeadAsync(int idLead);
		
		Task<ContactResult> CreateContactAsync(Contact contact);
		
		Task<ContactResult> UpdateContactAsync(Contact contact);

		Task<bool> DeleteContactAsync(int idContact);

		Task<IEnumerable<ContactFamilyMember>> GetContactFamilyMembersByIdContactAsync(int idContact);
		
		Task AddContactNoteAsync(ContactNote contactNote);
		
		Task UpdateContactNoteAsync(ContactNote contactNote);
		
		Task DeleteContactNoteAsync(int idContactNote);

		Task<Tuple<IEnumerable<ContactNote>, int>> GetContactNotesAsync(int idContact, int recordsFrom = 0,
			int? recordsTo = null);

		Task<IEnumerable<Contact>> GetContactsWithFilterAsync(
																string idAgent = null, 
																string idContacts = null, 
																int? idContactGroup = null,
																string tag = null, 
																int recordsFrom = 0, 
																int? recordsTo = null, 
																string searchTerm = null, 
																string orderBy = "name",
																bool orderAscending = true, 
																bool? includeCompanyDetails = null,
																IEnumerable<ContactType> contactTypes = null, 
																IEnumerable<ContactType> excludedContactTypes = null,
																IEnumerable<IntValue> leadStatuses = null, 
																IEnumerable<IntValue> leadTypes = null, 
																string leadFlag = null,
																int? idAppUserConsultant = null);

		Task<IEnumerable<Contact>> SearchContactsAsync(
														string idAgent = null, 
														string idContacts = null, 
														int? idContactGroup = null,
														string tag = null, 
														int recordsFrom = 0, 
														int? recordsTo = null, 
														string searchTerm = null, 
														string orderBy = "name",
														bool orderAscending = true, 
														IEnumerable<ContactType> contactTypes = null, 
														IEnumerable<ContactType> excludedContactTypes = null,
														IEnumerable<IntValue> leadStatuses = null, 
														IEnumerable<IntValue> leadTypes = null, 
														string leadFlag = null, 
														int? idAppUserConsultant = null);

		Task<Tuple<IEnumerable<ContactAssignment>, int>> SearchContactsByAgentAndDateAssignedAsync(
													   string idAgent,
													   DateTime startAssignedDate,
													   DateTime endAssignedDate,
													   int recordsFrom = 0,
													   int? recordsTo = null,
													   string orderBy = "dateassigned",
													   bool orderAscending = false);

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

		Task<IEnumerable<ContactCompany>> GetContactCompaniesAsync();

		Task<IEnumerable<Contact>> GetShowingAgentsAsync();

		Task<ContactFamilyMember> ConvertContactFamilyMemberToContactAsync(int idContactFamilyMember, string name,
			string email, IEnumerable<ContactType> contactTypes);

		Task ConvertContactToLeadAsync(int idContact, IEnumerable<ContactType> contactTypes);

		Task<Tuple<IEnumerable<Listing>, long>> GetMatchedListingsAsync(decimal? minPrice, decimal? maxPrice, int? bedrooms,
			int? bathrooms, IEnumerable<ContactLocation> locations, IEnumerable<ContactArea> areas, IEnumerable<PropertyType> propertyTypes, IEnumerable<Channel> channels, 
			int recordsFrom, int recordsTo);

		Task<IEnumerable<ContactTag>> GetContactTagsAsync(bool includePredefined = true, bool includeCompany = true, bool includeCreatedByInfo = false);

		Task<IEnumerable<ContactTag>> GetContactTagsByIdAgentAsync(string idAgent = null);

		Task<ContactTag> CreateContactTagAsync(ContactTag contactTag);

		Task UpdateContactTagAsync(ContactTag contactTag);

		Task RemoveContactTagAsync(IEnumerable<IntValue> idTags);

		Task RemoveTagFromAllContactsAsync(int idTag);

		Task TagContactsAsync(IEnumerable<IntValue> idTags, IEnumerable<IntValue> idContacts);

		Task FlagContactsAsync(IEnumerable<StringValue> flags, IEnumerable<IntValue> idContacts);

		Task<ContactGroup> CreateContactGroupAsync(ContactGroup contactGroup);

		Task<IEnumerable<ContactGroup>> GetContactGroupsAsync();

		Task DeleteContactGroupAsync(int idContactGroup);

		Task MoveContactsToContactGroupAsync(IEnumerable<IntValue> idContacts, int idContactGroup);

		Task<IEnumerable<AgentMatchingResidentialBuyers>> GetMatchingResidentialBuyersResultsFromOtherAgentsAsync(int idContact);

		Task<IEnumerable<Contact>> GetOwnMatchingResidentialBuyersResultsAsync(int idContact);

		Task<IEnumerable<Contact>> GetMatchingResidentialBuyersByAgentAsync(int idAppUser, int idContact);
		
		Task<IEnumerable<AgentMatchingRenters>> GetMatchingRentersResultsFromOtherAgentsAsync(int idContact);

		Task<IEnumerable<Contact>> GetOwnMatchingRentersResultsAsync(int idContact);

		Task<IEnumerable<Contact>> GetMatchingRentersByAgentAsync(int idAppUser, int idContact);

		Task<IEnumerable<ETeamMember>> GetETeamMembersAsync(); 
		Task<IEnumerable<Contact>> GetMatchingResidentialBuyersResultsByIdListingAsync(string idListing);

		Task<IEnumerable<ContactConsultant>> GetConsultantsAsync();

		Task<IEnumerable<ContactConsultant>> GetGTSConsultantsAsync();

		bool IsElasticSearchConfigurationEnabled();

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
	}
}