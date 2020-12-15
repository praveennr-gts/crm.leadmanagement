using Gabriels.CRM.Common.Logging;
using Gabriels.CRM.DataAccessLayer.Base;
using Gabriels.CRM.DataAccessLayer.Contacts.Metas;
using Gabriels.CRM.DataAccessLayerContracts.Base.Configuration.ElasticSearch;
using Gabriels.CRM.DataAccessLayerContracts.Base.Configuration.Sql;
using Gabriels.CRM.DataAccessLayerContracts.Contacts.Utilities;
using Gabriels.CRM.DataAccessLayerContracts.Instrumentation;
using Nest;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Gabriels.CRM.DataAccessLayer.Contacts.Utilities
{
	class ScrollAsyncUtility : BaseDataAccessLayer, IScrollAsyncUtility
	{
		private readonly IContactSortDescriptorProvider _contactSortDescriptorProvider;
		private readonly IContactSearchFilterProvider _contactSearchFilterProvider;

		public ScrollAsyncUtility(ISqlConfigurationProvider sqlConfigurationProvider,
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

		public async Task<IEnumerable<T>> ScrollAsync<T>(SearchDescriptor<T> searchDescriptor,
			string scrollTimeout = "30s", int scrollPageStart = 0, int scrollPageSize = 1000) where T : class
		{
			var elasticClient = ElasticSearchClientProvider.GetClient();
			var searchResponse = await elasticClient.SearchAsync<T>(sd => searchDescriptor.Scroll(scrollTimeout)
				.Take(scrollPageSize).From(scrollPageStart));

			var results = new List<T>();

			while (true)
			{
				if (!searchResponse.IsValid || string.IsNullOrEmpty(searchResponse.ScrollId))
				{
					throw new CRMException(searchResponse.DebugInformation, searchResponse.OriginalException);
				}

					if (!searchResponse.Documents.Any())
					{
						break;
					}

				results.AddRange(searchResponse.Documents);
				searchResponse = await elasticClient.ScrollAsync<T>(scrollTimeout, searchResponse.ScrollId);
			}

			await elasticClient.ClearScrollAsync(new ClearScrollRequest(searchResponse.ScrollId));

			return results;
		}
	}
}