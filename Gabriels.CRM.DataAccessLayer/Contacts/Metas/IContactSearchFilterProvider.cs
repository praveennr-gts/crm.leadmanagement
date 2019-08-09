using System;
using System.Collections.Generic;
using Gabriels.CRM.DataAccessLayer.Entities.Contacts;
using Gabriels.CRM.DataAccessLayer.Entities.ContactsES;
using Nest;

namespace Gabriels.CRM.DataAccessLayer.Contacts.Metas
{
	internal interface IContactSearchFilterProvider
	{
		QueryContainer GetAccountFilter(int idAccountGroup, int idAccount);

		QueryContainer GetIdAccountGroupFilter(int idAccountGroup);

		QueryContainer GetIdAccountFilter(int idAccount);

		QueryContainer GetRequiredAgentFilter(string idAgent);

		QueryContainer GetRequiredOtherAgentFilter(string idAgent);

		QueryContainer GetAgentFilter(string idAgent);

		QueryContainer GetAgentFilter(IEnumerable<string> idAgents);

		QueryContainer GetAgentFilter(int? idAppUserAgent, string idAgent, bool allowAccessAgentContacts, bool allowAccessBrokerContacts, IEnumerable<ContactTagInfo> sharedContactTagInfoCollection, bool enableAgentContactGroup);

		QueryContainer GetSecondaryOwnerFilter(int idAccountGroup, int idAccount, string idAgent);

		QueryContainer GetIdContactsFilter(IEnumerable<int> idContacts);

		QueryContainer GetSearchTermFilter(string searchTerm);

		QueryContainer GetTagsFilter(IEnumerable<string> tags);

		QueryContainer GetContactsTypesFilter(IEnumerable<string> contactTypes, bool exclude = false);

		QueryContainer GetLeadStatusesFilter(IEnumerable<string> leadStatuses);

		QueryContainer GetLeadTypesFilter(IEnumerable<string> leadTypes);

		QueryContainer GetLeadFlagFilter(string leadFlag);

		QueryContainer GetConsultantFilter(int? idAppUserConsultant, string secondaryOwnerAssignmentType);

		QueryContainer GetDateAssignedFilter(DateTime startAssignedDate, DateTime endAssignedDate);

		QueryContainer GetLastActiveDateFilter(DateTime? startLastActiveDate, DateTime endLastActiveDate);

		QueryContainer GetDateCreatedFilter(DateTime? startDate, DateTime endDate);

		QueryContainer GetFieldFilter(string name, object value, bool checkIsPrimary = false, bool exactMatch = true);

		QueryContainer GetIsLeadFilter();

		QueryContainer GetMatchedRenterPreferenceFilter(BasePreferenceESInfo preferenceInfo);

		QueryContainer GetMatchedResidentialBuyerPreferenceFilter(BasePreferenceESInfo preferenceInfo);
	}
}