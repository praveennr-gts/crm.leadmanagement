using Gabriels.CRM.Common.Logging;
using Gabriels.CRM.DataAccessLayer.Base;
using Gabriels.CRM.DataAccessLayer.Contacts.Metas;
using Gabriels.CRM.DataAccessLayer.Entities.ContactsES;
using Gabriels.CRM.DataAccessLayerContracts.Base.Configuration.ElasticSearch;
using Gabriels.CRM.DataAccessLayerContracts.Base.Configuration.Sql;
using Gabriels.CRM.DataAccessLayerContracts.Contacts.Api.Getters;
using Gabriels.CRM.DataAccessLayerContracts.Contacts.Utilities;
using Gabriels.CRM.DataAccessLayerContracts.Instrumentation;
using Nest;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Gabriels.CRM.DataAccessLayer.Contacts.Api.Getters
{
	class ContactsToSyncGetter : BaseDataAccessLayer, IContactsToSyncGetter
	{
		private readonly IContactSearchFilterProvider _contactSearchFilterProvider;
		private readonly IScrollAsyncUtility _scrollAsyncUtility;

		public ContactsToSyncGetter(ISqlConfigurationProvider sqlConfigurationProvider,
			IQueryStatsMessageProvider queryStatsMessageProvider,
			IElasticSearchClientProvider elasticSearchClientProvider,
			IElasticSearchConfigurationProvider elasticSearchConfigurationProvider,
			IContactSearchFilterProvider contactSearchFilterProvider,
			IScrollAsyncUtility scrollAsyncUtility)
			: base(sqlConfigurationProvider, queryStatsMessageProvider, elasticSearchClientProvider,
				elasticSearchConfigurationProvider)
		{
			_scrollAsyncUtility = scrollAsyncUtility;
			_contactSearchFilterProvider = contactSearchFilterProvider;
		}

		public async Task<Tuple<IEnumerable<ContactESInfo>, string>> GetAsync(string accountHierarchy, string idAgent,
			DateTime startDate, DateTime endDate, string scrollTimeout = "30s", int pageStart = 0, int pageSize = 100)
		{
			try
			{
				var queryContainer = _contactSearchFilterProvider.GetAccountHierarchyFilter(accountHierarchy) &&
				                     _contactSearchFilterProvider.GetRequiredAgentFilter(idAgent) &&
				                     _contactSearchFilterProvider.GetDateModifiedFilter(startDate, endDate);

				var searchDescriptor = new SearchDescriptor<ContactESInfo>().Query(query => queryContainer);
				return await _scrollAsyncUtility.GetAsync<ContactESInfo>(searchDescriptor, scrollTimeout, pageStart, pageSize);
			}
			catch (Exception ex)
			{
				throw new CRMException(ex);
			}
		}

		public async Task<Tuple<IEnumerable<ContactESInfo>, string>> GetWithScrollAsync(string scrollId, string scrollTimeout = "30s")
		{
			try
			{
				return await _scrollAsyncUtility.GetWithScrollAsync<ContactESInfo>(scrollId, scrollTimeout);
			}
			catch (Exception ex)
			{
				throw new CRMException(ex);
			}
		}
	}
}
