using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Autofac.Extras.DynamicProxy;
using Gabriels.CRM.Common.Interceptors.Setup;
using Gabriels.CRM.DataAccessLayer.Entities.Common;
using Gabriels.CRM.DataAccessLayer.Entities.Contacts;
using Gabriels.CRM.DataAccessLayer.Entities.ContactsES;

namespace Gabriels.CRM.DataAccessLayerContracts.Contacts
{
	[Intercept(InterceptorService.Security)]
	public partial interface IContactsDAL
	{
		Task<ContactInfo> GetContactByIdContactAsync(int idContact, int idAppUser = 0, bool includeCustomerInfo = false, bool isAdminMode = false);
		
		Task<ContactInfo> GetContactByIdLeadAsync(int idLead, int idAppUser = 0, bool isAdminMode = false);

		Task<ContactResultInfo> CreateContactAsync(ContactInfo contactInfo, int idWebsite, int idAppUser, int idAccountGroup,
			int idAccount, string idAgent);

		Task<ContactResultInfo> UpdateContactAsync(ContactInfo contactInfo, int idWebsite, int idAppUser);

		Task<int> DeleteContactAsync(int idContact);
		
		Task<IEnumerable<ContactFamilyMemberInfo>> GetContactFamilyMembersByIdContactAsync(int idContact);
		
		Task AddContactNoteAsync(int idAppUser, ContactNoteInfo contactNote);
		
		Task UpdateContactNoteAsync(ContactNoteInfo contactNote);
		
		Task DeleteContactNoteAsync(int idContactNote);

		Task<Tuple<IEnumerable<ContactNoteInfo>, int>> GetContactNotesAsync(int idContact, int idAppUser, int recordsFrom = 0,
			int? recordsTo = null);

		Task<IEnumerable<ContactInfo>> GetContactsWithFilterAsync(
																	bool enableAgentContactGroup,
																	int idAccountGroup,
																	int idAccount,
																	string idAgent,
																	string idContacts,
																	int? idContactGroup,
																	string tag,
																	int recordsFrom,
																	int? recordsTo,
																	string searchTerm,
																	string orderBy,
																	bool orderAscending,
																	bool? includeCompanyDetails,
																	IEnumerable<ContactTypeInfo> contactTypes,
																	IEnumerable<ContactTypeInfo> excludedContactTypes,
																	IEnumerable<IntValueInfo> leadStatuses,
																	IEnumerable<IntValueInfo> leadTypes,
																	string leadFlag,
																	int? idAppUserConsultant);

		Task<Tuple<IEnumerable<ContactESInfo>, int>> SearchContactsAsync(
		bool enableAgentContactGroup,
		int idAccountGroup,
		int idAccount,
		string idAgent,
		int? idAppUserAgent, 
		IEnumerable<int> idContacts,
		string contactGroupKey,
		IEnumerable<string> tags,
		int recordsFrom,
		int? size,
		string searchTerm,
		string orderBy,
		bool orderAscending,
		IEnumerable<string> contactTypeKeys,
		IEnumerable<string> excludedContactTypeKeys,
		IEnumerable<string> leadStatusKeys,
		IEnumerable<string> leadTypeKeys,
		string leadFlag,
		int? idAppUserConsultant,
		bool allowAccessAgentContacts,
		bool allowAccessBrokerContacts,
		IEnumerable<string> teamMemberIdAgents);

		Task<Tuple<IEnumerable<ContactESInfo>, int>> SearchContactsByIdsAsync(
														IEnumerable<int> idContacts,
														int recordsFrom,
														int? size);

		Task<Tuple<IEnumerable<ContactESInfo>, int>> SearchContactsByAgentAndDateAssignedAsync(
														int idAccountGroup,
														int idAccount,
														string idAgent,
														DateTime startAssignedDate,
														DateTime endAssignedDate,
														int recordsFrom,
														int? size,
														string orderBy,
														bool orderAscending);

		Task<Tuple<IEnumerable<ContactESInfo>, int>> SearchFollowUpContactsAsync(
														int idAccountGroup,
														int idAccount,
														string idAgent,
														DateTime? startLastActiveDate,
														DateTime endLastActiveDate,
														int recordsFrom,
														int? size,
														string orderBy,
														bool orderAscending,
														string leadStatus);

		Task<Tuple<IEnumerable<ContactESInfo>, int>> SearchContactsByFields(
														int idAccountGroup,
														int idAccount,
														string idAgent,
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
		
		Task<IEnumerable<ContactCompanyInfo>> GetContactCompaniesByIdWebsiteAsync(int idWebsite);
		
		Task<IEnumerable<ContactInfo>> GetShowingAgentsAsync(int idAccountGroup, int idAccount);

		Task<ContactFamilyMemberInfo> ConvertContactFamilyMemberToContactAsync(int idContactFamilyMember, string name,
			string email, IEnumerable<ContactTypeInfo> contactTypes);

		Task<IEnumerable<Dictionary<string, string>>> GetContactsViewedEneListingsByIdsAsync(int idWebsite,
			IEnumerable<string> ids);

		Task ConvertContactToLeadAsync(int idContact, IEnumerable<ContactTypeInfo> contactTypes, string authenticationToken);

		Task<IEnumerable<ContactTagInfo>> GetContactTagsAsync(int idAppUser, bool includePredefined = true, bool includeCompany = true, bool includeCreatedByInfo = false, bool enableAgentContactGroup = false);
		
		Task<IEnumerable<ContactTagInfo>> GetContactTagsByIdAgentAsync(int idAppUser, string idAgentSelected);

		Task<ContactTagInfo> CreateContactTagAsync(ContactTagInfo contactTagInfo, int idAppUser);

		Task UpdateContactTagAsync(ContactTagInfo contactTagInfo, int idAppUser);

		Task RemoveContactTagAsync(IEnumerable<IntValueInfo> idTags, int idAppUser);

		Task TagContactsAsync(IEnumerable<IntValueInfo> idTags, IEnumerable<IntValueInfo> idContacts,
			string authenticationToken);

		Task FlagContactsAsync(IEnumerable<StringValueInfo> flags, IEnumerable<IntValueInfo> idContacts,
			int idAppUserContext);

		Task RemoveTagFromAllContactsAsync(int idTag, int idAppUser);

		Task<ContactGroupInfo> CreateContactGroupAsync(ContactGroupInfo contactGroupInfo, int idAppUser);

		Task<IEnumerable<ContactGroupInfo>> GetContactGroupsAsync(int idAppUser);

		Task<IEnumerable<ContactGroupInfo>> GetContactGroupsByAccountDataAsync(int idAccountGroup, int idAccount);

		Task DeleteContactGroupAsync(int idContactGroup, int idAppUser);

		Task MoveContactsToContactGroupAsync(IEnumerable<IntValueInfo> idContacts, int idContactGroup, int idAppUser);

		Task<IEnumerable<AgentMatchingResidentialBuyersInfo>> GetMatchingResidentialBuyersResultsFromOtherAgentsAsync(int idContact);
		
		Task<IEnumerable<ContactInfo>> GetOwnMatchingResidentialBuyersResultsAsync(int idContact);

		Task<IEnumerable<ContactInfo>> GetMatchingResidentialBuyersByAgentAsync(int idAppUser, int idContact);
		
		Task<IEnumerable<AgentMatchingRentersInfo>> GetMatchingRentersResultsFromOtherAgentsAsync(int idContact);

		Task<IEnumerable<ContactInfo>> GetOwnMatchingRentersResultsAsync(int idContact);

		Task<IEnumerable<ContactInfo>> GetMatchingRentersByAgentAsync(int idAppUser, int idContact);

		Task<IEnumerable<ContactInfo>> GetMatchingResidentialBuyersResultsByIdListingAsync(string idListing, int idAppUserContext);

		Task<IEnumerable<ContactTagInfo>> GetTagsByKeysAsync(IEnumerable<StringValueInfo> keys);

		Task<IEnumerable<ContactTagInfo>> GetTagsByIdsAsync(IEnumerable<IntValueInfo> ids);

		Task<IEnumerable<ContactGroupInfo>> GetContactGroupsByKeysAsync(IEnumerable<StringValueInfo> keys);

		Task<IEnumerable<ContactGroupInfo>> GetContactGroupsByIdsAsync(IEnumerable<IntValueInfo> ids);

		Task<IEnumerable<ETeamMemberInfo>> GetETeamMembersAsync(int idAppUser);

		Task<IEnumerable<ContactConsultantInfo>> GetConsultantsAsync(int idWebsite);

		Task<IEnumerable<ContactConsultantInfo>> GetGTSConsultantsAsync(int idAppUserContext);

		Task IndexAsync(ContactESInfo contactInfo);

		Task IndexManyAsync(IEnumerable<ContactESInfo> contacts);

		Task UpdateAsync(ContactESInfo contactInfo, string script, Dictionary<string, object> scriptParams);

		Task UpdatePartialAsync(int id, object partialDocument);

		Task DeleteAsync(ContactESInfo contactInfo);

		Task DeleteByIdAsync(int idContact);

		Task UpdateLastActiveDateAsync(int idContact, DateTime dateTime);

		Task<IEnumerable<ContactChangeLogInfo>> GetUnprocessedContactChangeLogsAsync();
		
		Task<int> UpdateContactChangeLogStatusAsync(int idContactChangeLog, bool isProcessed);

		Task<IEnumerable<ContactInquiryDataInfo>> GetInquiryDataByIdContactsAsync(IEnumerable<IntValueInfo> idContacts);

		Task<IEnumerable<ActivityQuestionInfo>> GetActivityQuestionsByTypeAsync(int activityType);

		Task<int> AddLeadActivityAsync(int idAppUser, int idContact, int idLead, int activityType, string idAgent,
			string comments, string idRecord, IEnumerable<ActivityTypeQuestionAnswersInfo> activityTypeQuestionAnswers);

		Task<IEnumerable<ContactActivityInfo>> GetLastActivityInfoByIdContactsAsync(IEnumerable<IntValueInfo> idContacts);
	}
}
