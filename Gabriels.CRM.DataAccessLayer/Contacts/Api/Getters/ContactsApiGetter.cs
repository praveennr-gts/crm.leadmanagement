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
	public class ContactsApiGetter : BaseDataAccessLayer, IContactsApiGetter
	{
		private readonly IContactSearchFilterProvider _contactSearchFilterProvider;
		private readonly IScrollApiUtility _scrollApiUtility;

		public ContactsApiGetter(ISqlConfigurationProvider sqlConfigurationProvider,
			IQueryStatsMessageProvider queryStatsMessageProvider,
			IElasticSearchClientProvider elasticSearchClientProvider,
			IElasticSearchConfigurationProvider elasticSearchConfigurationProvider,
			IContactSearchFilterProvider contactSearchFilterProvider,
			IScrollApiUtility scrollApiUtility)
			: base(sqlConfigurationProvider, queryStatsMessageProvider, elasticSearchClientProvider,
				elasticSearchConfigurationProvider)
		{
			_scrollApiUtility = scrollApiUtility;
			_contactSearchFilterProvider = contactSearchFilterProvider;
		}

		public async Task<Tuple<IEnumerable<ContactESInfo>, string, long>> GetAsync(string accountHierarchy, string idAgent,
			DateTime startDate, DateTime endDate, string scrollTimeout = "120s", int pageStart = 0, int pageSize = 100)
		{
			try
			{
				var queryContainer = _contactSearchFilterProvider.GetAccountHierarchyFilter(accountHierarchy) &&
				                     _contactSearchFilterProvider.GetRequiredAgentFilter(idAgent) &&
				                     _contactSearchFilterProvider.GetDateModifiedFilter(startDate, endDate);
				// using [from] is not allowed in a scroll context
				var searchDescriptor = pageStart == 0
					? new SearchDescriptor<ContactESInfo>().Query(query => queryContainer)
					: new SearchDescriptor<ContactESInfo>().From(pageStart).Size(pageSize).Query(query => queryContainer);
				return await _scrollApiUtility.GetAsync(searchDescriptor, scrollTimeout, pageStart, pageSize);
			}
			catch (Exception ex)
			{
				throw new CRMException(ex);
			}
		}

		public async Task<Tuple<IEnumerable<ContactESInfo>, string, long>> GetWithScrollAsync(string scrollId, string scrollTimeout = "120s")
		{
			try
			{
				return await _scrollApiUtility.GetWithScrollAsync<ContactESInfo>(scrollId, scrollTimeout);
			}
			catch (Exception ex)
			{
				throw new CRMException(ex);
			}
		}
	}
}
