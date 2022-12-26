using Gabriels.CRM.DataAccessLayer.Entities.ContactsES;
using Nest;
using System;
using System.Collections.Generic;

namespace Gabriels.CRM.DataAccessLayer.Contacts.Metas
{
	public interface IContactSearchFilterProvider
	{
		QueryContainer GetAccountHierarchyFilter(string accountHierarchy);

		QueryContainer GetIdAccountGroupFilter(int idAccountGroup);

		QueryContainer GetIdAccountFilter(int idAccount);

		QueryContainer GetRequiredAgentFilter(string idAgent);

		QueryContainer GetContactsByLeadExistsFilter(bool leadOnly);

		QueryContainer GetOptionalAgentFilter(string idAgent);

		QueryContainer GetUnassignedAgentFilter();

		QueryContainer GetRequiredOtherAgentFilter(string idAgent);

		QueryContainer GetAgentFilter(string idAgent);

		QueryContainer GetAgentFilter(IEnumerable<string> idAgents);

		QueryContainer GetAgentFilter(string idAgent, bool allowBrokerAccessAgentContacts, IEnumerable<string> sharedTags);

		QueryContainer GetSecondaryOwnerFilter(string accountHierarchy);

		QueryContainer GetSecondaryOwnerFilter(int idAppUser);

		QueryContainer GetNoConsultantsInSecondaryOwnerFilter(string assignmentType = null);

		QueryContainer GetExcludeAssignmentTypeFromSecondaryOwnerFilter(string excludeAssignmentType);

		QueryContainer GetIdContactsFilter(IEnumerable<int> idContacts);

		QueryContainer GetFullNameFilter(string fullName);

		QueryContainer GetSearchTermFilter(string searchTerm);

		QueryContainer GetTagsFilter(IEnumerable<string> tags);

		QueryContainer GetContactsTypesFilter(IEnumerable<string> contactTypes, bool exclude = false);

		QueryContainer GetContactStatusesFilter(IEnumerable<string> contactStatuses);

		QueryContainer GetLeadTypesFilter(IEnumerable<string> leadTypes);

		QueryContainer GetLeadFlagFilter(string leadFlag);

		QueryContainer GetCompanyLeadFlagFilter();

		QueryContainer GetConsultantsFilter(IEnumerable<int> idAppUserConsultants, bool secondaryOwnerAssignment);

		QueryContainer GetDateAssignedFilter(DateTime startAssignedDate, DateTime endAssignedDate);

		QueryContainer GetSecondaryOwnerDateAssignedFilter(DateTime startAssignedServerDate, DateTime endAssignedServerDate);

		QueryContainer GetIsAssignedThroughRoutingFilter();

		QueryContainer GetUnassignedConsultantSecondaryOwnerFilter();
		
		QueryContainer GetLastActiveDateFilter(DateTime? startLastActiveDate, DateTime endLastActiveDate);

		QueryContainer GetDateCreatedFilter(DateTime? startDate, DateTime endDate);

		QueryContainer GetDateModifiedFilter(DateTime? startDate, DateTime endDate);

		QueryContainer GetFieldFilter(string name, object value, bool checkIsPrimary = false, bool exactMatch = true);

		QueryContainer GetIsLeadFilter();

		QueryContainer GetMatchedRenterPreferenceFilter(LandlordESInfo landlordESInfo);

		QueryContainer GetMatchedResidentialBuyerPreferenceFilter(SellerESInfo sellerESInfo);

		QueryContainer GetSyncWithResourceFilter(bool? syncWithResource);

		QueryContainer GetSharedIdAppUserContactFilter(int idAppUser);

		QueryContainer GetUnengagedContactsFilter();

		QueryContainer GetExcludedSpamEmailsFilter(IEnumerable<string> excludedSpamEmails);

		QueryContainer GetFilterByTypes(string[] listingTypes, string[] propertyTypes);
	}
}