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

		public async Task<IEnumerable<ContactESInfo>> GetAsync(string accountHierarchy, string idAgent,
			DateTime startDate, DateTime endDate)
		{
			try
			{
				var queryContainer = _contactSearchFilterProvider.GetAccountHierarchyFilter(accountHierarchy) &&
				                     _contactSearchFilterProvider.GetRequiredAgentFilter(idAgent) &&
				                     _contactSearchFilterProvider.GetDateModifiedFilter(startDate, endDate);

				var searchDescriptor = new SearchDescriptor<ContactESInfo>()
					.Query(query => queryContainer);

				var elasticClient = ElasticSearchClientProvider.GetClient();
				var result = await _scrollAsyncUtility.ScrollAsync(searchDescriptor);

				return result;
			}
			catch (Exception ex)
			{
				throw new CRMException(ex);
			}
		}

		public async Task<IEnumerable<ContactESInfo>> GetWithScrollingAsync(string accountHierarchy, string idAgent,
			DateTime startDate, DateTime endDate)
		{
			try
			{
				var queryContainer = _contactSearchFilterProvider.GetAccountHierarchyFilter(accountHierarchy) &&
				                     _contactSearchFilterProvider.GetRequiredAgentFilter(idAgent) &&
				                     _contactSearchFilterProvider.GetDateModifiedFilter(startDate, endDate);

				var searchDescriptor = new SearchDescriptor<ContactESInfo>().From(0).Size(0)
					.Query(query => queryContainer);

				var elasticClient = ElasticSearchClientProvider.GetClient();
				var result = await elasticClient.SearchAsync<ContactESInfo>(search => searchDescriptor);

				if (result.IsValid)
				{
					return new List<ContactESInfo>(result.Documents);
				}

				throw new CRMException(result.DebugInformation, result.OriginalException);
			}
			catch (Exception ex)
			{
				throw new CRMException(ex);
			}
		}
	}
}
