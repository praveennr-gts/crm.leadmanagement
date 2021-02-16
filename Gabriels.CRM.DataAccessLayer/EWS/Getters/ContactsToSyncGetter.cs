using Gabriels.CRM.Common.Logging;
using Gabriels.CRM.DataAccessLayer.Base;
using Gabriels.CRM.DataAccessLayer.Contacts.Metas;
using Gabriels.CRM.DataAccessLayer.Entities.ContactsES;
using Gabriels.CRM.DataAccessLayerContracts.Base.Configuration.ElasticSearch;
using Gabriels.CRM.DataAccessLayerContracts.Base.Configuration.Sql;
using Gabriels.CRM.DataAccessLayerContracts.Contacts.Utilities;
using Gabriels.CRM.DataAccessLayerContracts.EWS.Getters;
using Gabriels.CRM.DataAccessLayerContracts.Instrumentation;
using Nest;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Gabriels.CRM.DataAccessLayer.EWS.Getters
{
	class ContactsToSyncGetter : BaseDataAccessLayer, IContactsToSyncGetter
    {
		private readonly IContactSearchFilterProvider _contactSearchFilterProvider;
		private readonly IScrollApiUtility _scrollApiUtility;

		public ContactsToSyncGetter(ISqlConfigurationProvider sqlConfigurationProvider,
			IQueryStatsMessageProvider queryStatsMessageProvider,
			IElasticSearchClientProvider elasticSearchClientProvider,
			IElasticSearchConfigurationProvider elasticSearchConfigurationProvider,
			IContactSearchFilterProvider contactSearchFilterProvider,
			IScrollApiUtility scrollApiUtility)
			: base(sqlConfigurationProvider, queryStatsMessageProvider, elasticSearchClientProvider, elasticSearchConfigurationProvider)
		{
			_scrollApiUtility = scrollApiUtility;
			_contactSearchFilterProvider = contactSearchFilterProvider;
		}

		public async Task<IEnumerable<ContactESInfo>> GetAsync(string accountHierarchy, string idAgent)
		{
			try
			{
				var agentFilter = _contactSearchFilterProvider.GetAccountHierarchyFilter(accountHierarchy)
				                  && _contactSearchFilterProvider.GetRequiredAgentFilter(idAgent);

				var queryContainer = agentFilter;

				var searchDescriptor = new SearchDescriptor<ContactESInfo>().Query(query => queryContainer);

				var result = await _scrollApiUtility.GetWithBufferScrollAsync(searchDescriptor);

				return result;

			}
			catch (Exception ex)
			{
				throw new CRMException(ex);
			}
		}

		public async Task<bool> ShouldSyncXcelerateToExchange(
			string accountHierarchy,
			string idAgent,
			DateTime? startDateModified,
			DateTime endDateModified)
		{
			try
			{
				var queryContainer = _contactSearchFilterProvider.GetAccountHierarchyFilter(accountHierarchy) &&
				                     _contactSearchFilterProvider.GetRequiredAgentFilter(idAgent);

				queryContainer = queryContainer &&
				                 _contactSearchFilterProvider.GetDateModifiedFilter(startDateModified, endDateModified);

				var searchDescriptor = new SearchDescriptor<ContactESInfo>().From(0).Size(0)
					.Query(query => queryContainer);

				var elasticClient = ElasticSearchClientProvider.GetClient();

				var result = await elasticClient.SearchAsync<ContactESInfo>(search => searchDescriptor);

				if (!result.IsValid)
				{
					throw new CRMException(result.DebugInformation, result.OriginalException);
				}

				return (int) result.Total > 0;
			}
			catch (Exception ex)
			{
				throw new CRMException(ex);
			}
		}
    }
}
