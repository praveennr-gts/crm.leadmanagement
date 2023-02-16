using Gabriels.CRM.Common.Logging;
using Gabriels.CRM.DataAccessLayer.Base;
using Gabriels.CRM.DataAccessLayer.Contacts.Metas;
using Gabriels.CRM.DataAccessLayer.Entities.ContactsES;
using Gabriels.CRM.DataAccessLayerContracts.Base.Configuration.ElasticSearch;
using Gabriels.CRM.DataAccessLayerContracts.Base.Configuration.Sql;
using Gabriels.CRM.DataAccessLayerContracts.Contacts.Getters;
using Gabriels.CRM.DataAccessLayerContracts.Instrumentation;
using Nest;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Gabriels.CRM.DataAccessLayer.Contacts.Getters
{
	class ContactsForAgentGetter : BaseDataAccessLayer, IContactsForAgentGetter
	{
		private readonly IContactSortDescriptorProvider _contactSortDescriptorProvider;
		private readonly IContactSearchFilterProvider _contactSearchFilterProvider;

		public ContactsForAgentGetter(ISqlConfigurationProvider sqlConfigurationProvider,
			IQueryStatsMessageProvider queryStatsMessageProvider,
			IElasticSearchClientProvider elasticSearchClientProvider,
			IElasticSearchConfigurationProvider elasticSearchConfigurationProvider,
			IContactSortDescriptorProvider contactSortDescriptorProvider,
			IContactSearchFilterProvider contactSearchFilterProvider)
			: base(sqlConfigurationProvider, queryStatsMessageProvider, elasticSearchClientProvider,
				elasticSearchConfigurationProvider)
		{
			_contactSortDescriptorProvider = contactSortDescriptorProvider;
			_contactSearchFilterProvider = contactSearchFilterProvider;
		}

		public async Task<Tuple<IEnumerable<ContactESInfo>, int>> GetAsync(
			int sharedIdAppUser,
			string loggedInIdAgent,
			string idAgent,
			IEnumerable<int> idContacts,
			IEnumerable<string> tags,
			IEnumerable<string> sharedTags,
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
			bool allowBrokerAccessAgentContacts,
			IEnumerable<string> teamMemberIdAgents,
			bool? syncWithResource,
			bool? excludeUnengagedContacts,
			IEnumerable<string> excludedSpamEmails,
			bool leadOnly,
			bool parentContactOnly)
		{
			try
			{
				var miscFilter = _contactSearchFilterProvider.GetIdContactsFilter(idContacts) &&
								 _contactSearchFilterProvider.GetSearchTermFilter(searchTerm) &&
								 _contactSearchFilterProvider.GetTagsFilter(tags) &&
								 _contactSearchFilterProvider.GetContactsTypesFilter(contactTypeKeys) &&
								 _contactSearchFilterProvider.GetContactsTypesFilter(excludedContactTypeKeys, true) &&
								 _contactSearchFilterProvider.GetContactStatusesFilter(contactStatusesKeys) &&
								 _contactSearchFilterProvider.GetLeadTypesFilter(leadTypeKeys) &&
								 _contactSearchFilterProvider.GetLeadFlagFilter(leadFlag) &&
								 _contactSearchFilterProvider.GetConsultantsFilter(idAppUserConsultants, secondaryOwnerAssignment) &&
								 _contactSearchFilterProvider.GetExcludedSpamEmailsFilter(excludedSpamEmails) &&
								 _contactSearchFilterProvider.GetContactsByLeadExistsFilter(leadOnly) &&
								 _contactSearchFilterProvider.GetContactsByParentExistsFilter(parentContactOnly);

				var agentFilter = _contactSearchFilterProvider.GetAgentFilter(idAgent, allowBrokerAccessAgentContacts, sharedTags);

				var teamMemberIdAgentsFilter = _contactSearchFilterProvider.GetAgentFilter(teamMemberIdAgents);

				var syncWithResourceFilter = _contactSearchFilterProvider.GetSyncWithResourceFilter(syncWithResource);

				var sharedIdAppUserContactFilter = _contactSearchFilterProvider.GetSharedIdAppUserContactFilter(sharedIdAppUser);

				var loggedInIdAgentContactFilter = _contactSearchFilterProvider.GetAgentFilter(loggedInIdAgent);

				var queryContainer = syncWithResourceFilter && miscFilter && agentFilter &&
									 (loggedInIdAgentContactFilter || sharedIdAppUserContactFilter || teamMemberIdAgentsFilter);

				if (excludeUnengagedContacts.HasValue && excludeUnengagedContacts.Value)
				{
					queryContainer = queryContainer && !_contactSearchFilterProvider.GetUnengagedContactsFilter();
				}

				var sortDescriptor = _contactSortDescriptorProvider.GetSortDescriptor(orderBy, orderAscending);

				var searchDescriptor = new SearchDescriptor<ContactESInfo>().From(recordsFrom).Size(size ?? 10)
					.Query(query => queryContainer)
					.Sort(sort => sortDescriptor)
					.TrackTotalHits();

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
	}
}