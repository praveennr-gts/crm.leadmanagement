using Gabriels.CRM.Common.Logging;
using Gabriels.CRM.DataAccessLayer.Base;
using Gabriels.CRM.DataAccessLayer.Contacts.Metas;
using Gabriels.CRM.DataAccessLayerContracts.Base.Configuration.ElasticSearch;
using Gabriels.CRM.DataAccessLayerContracts.Base.Configuration.Sql;
using Gabriels.CRM.DataAccessLayerContracts.Contacts.Utilities;
using Gabriels.CRM.DataAccessLayerContracts.Instrumentation;
using Nest;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Gabriels.CRM.DataAccessLayer.Contacts.Utilities
{
	internal class ScrollApiUtility : BaseDataAccessLayer, IScrollApiUtility
	{
		private readonly IContactSortDescriptorProvider _contactSortDescriptorProvider;
		private readonly IContactSearchFilterProvider _contactSearchFilterProvider;

		public ScrollApiUtility(ISqlConfigurationProvider sqlConfigurationProvider,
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

		public async Task<IEnumerable<T>> GetWithBufferScrollAsync<T>(SearchDescriptor<T> searchDescriptor,
			string scrollTimeout = "60s", int scrollPageStart = 0, int scrollPageSize = 1000) where T : class
		{
			var elasticClient = ElasticSearchClientProvider.GetClient();
			var searchResponse = await elasticClient.SearchAsync<T>(sd => searchDescriptor.Scroll(scrollTimeout)
				.Take(scrollPageSize).From(scrollPageStart));

			var results = new List<T>();

			while (true)
			{
				if (!searchResponse.IsValid || string.IsNullOrEmpty(searchResponse.ScrollId))
				{
					if (!string.IsNullOrEmpty(searchResponse.ScrollId))
					{
						await elasticClient.ClearScrollAsync(new ClearScrollRequest(searchResponse.ScrollId));
					}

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

		public async Task<Tuple<IEnumerable<T>, string, long>> GetAsync<T>(SearchDescriptor<T> searchDescriptor,
			string scrollTimeout, int scrollPageStart, int scrollPageSize) where T : class
		{
			var elasticClient = ElasticSearchClientProvider.GetClient();
			// using [from] is not allowed in a scroll context
			var searchResponse = scrollPageStart == 0
				? await elasticClient.SearchAsync<T>(sd => searchDescriptor.Scroll(scrollTimeout).Take(scrollPageSize).From(scrollPageStart).TrackTotalHits())
				: await elasticClient.SearchAsync<T>(search => searchDescriptor);

			return await ProcessSearchResponseAsync(searchResponse, elasticClient);
		}

		public async Task<Tuple<IEnumerable<T>, string, long>> GetWithScrollAsync<T>(string scrollId,
			string scrollTimeout) where T : class
		{
			var elasticClient = ElasticSearchClientProvider.GetClient();
			var searchResponse = await elasticClient.ScrollAsync<T>(scrollTimeout, scrollId);

			return await ProcessSearchResponseAsync(searchResponse, elasticClient);
		}

		private static async Task<Tuple<IEnumerable<T>, string, long>> ProcessSearchResponseAsync<T>(
			ISearchResponse<T> searchResponse, IElasticClient elasticClient)
			where T : class
		{
			if (!searchResponse.IsValid)
			{
				if (!string.IsNullOrEmpty(searchResponse.ScrollId))
				{
					await elasticClient.ClearScrollAsync(new ClearScrollRequest(searchResponse.ScrollId));
				}

				throw new CRMException(searchResponse.DebugInformation, searchResponse.OriginalException);
			}

			Tuple<IEnumerable<T>, string, long> results;
			if (searchResponse.Documents == null || !searchResponse.Documents.Any())
			{
				await elasticClient.ClearScrollAsync(new ClearScrollRequest(searchResponse.ScrollId));
				results = new Tuple<IEnumerable<T>, string, long>(null, searchResponse.ScrollId, searchResponse.Total);
			}
			else
			{
				results = new Tuple<IEnumerable<T>, string, long>(searchResponse.Documents, searchResponse.ScrollId, searchResponse.Total);
			}

			return results;
		}
	}
}
