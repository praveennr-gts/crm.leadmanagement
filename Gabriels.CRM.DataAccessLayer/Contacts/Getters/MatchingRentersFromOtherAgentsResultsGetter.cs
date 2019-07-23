using Gabriels.CRM.Common.Logging;
using Gabriels.CRM.DataAccessLayer.Contacts.Metas;
using Gabriels.CRM.DataAccessLayer.Entities.ContactsES;
using Gabriels.CRM.DataAccessLayerContracts.Base.Configuration.ElasticSearch;
using Gabriels.CRM.DataAccessLayerContracts.Contacts.Getters;
using Nest;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;


namespace Gabriels.CRM.DataAccessLayer.Contacts.Getters
{
	class MatchingRentersFromOtherAgentsResultsGetter : IMatchingRentersFromOtherAgentsResultsGetter
	{
		private IElasticSearchClientProvider _elasticSearchClientProvider;
		private IContactSearchFilterProvider _contactSearchFilterProvider;

		public MatchingRentersFromOtherAgentsResultsGetter(IElasticSearchClientProvider elasticSearchClientProvider, IContactSearchFilterProvider contactSearchFilterProvider)
		{
			_elasticSearchClientProvider = elasticSearchClientProvider;
			_contactSearchFilterProvider = contactSearchFilterProvider;

		}
		public async Task<IDictionary<string, long?>> GetAsync(int idAccountGroup, int? idAccount, string idAgent, DateTime? startDate, LandlordESInfo landlordESInfo)
		{
			var accountFilter = _contactSearchFilterProvider.GetAccountFilter(idAccountGroup, idAccount.HasValue ? idAccount.Value : 0);
					
			var idAgentFilter = _contactSearchFilterProvider.GetAgentFilter(idAgent);

			var matchingRenterPreference = _contactSearchFilterProvider.GetMatchedRenterPreferenceFilter(landlordESInfo);

			var otherAgentRequiredFilter = _contactSearchFilterProvider.GetRequiredOtherAgentFilter(idAgent);

			var dateCreatedFilter = _contactSearchFilterProvider.GetDateCreatedFilter(startDate, DateTime.Now);			

			var queryContainer = accountFilter && otherAgentRequiredFilter && matchingRenterPreference;

			if (startDate.HasValue)
			{
				queryContainer = queryContainer && dateCreatedFilter;
			}

			var searchDescriptor = new SearchDescriptor<ContactESInfo>()
									.Source(s => s
											.Includes(i => i
												.Fields(
													f => f.IdAgent
												)
											)
										)
									.Query(query => queryContainer)
									.Aggregations(aggregation => aggregation.Terms(nameof(queryContainer),
																	selector => selector.Field(field => field.IdAgent).Size(int.MaxValue)));

			var elasticClient = _elasticSearchClientProvider.GetClient();

			var result = await elasticClient.SearchAsync<ContactESInfo>(search => searchDescriptor);

			if (!result.IsValid)
			{
				throw new CRMException(result.DebugInformation, result.OriginalException);
			}

			var dictionary = result.Aggregations.Terms(nameof(queryContainer)).Buckets.ToDictionary(z => z.Key, ss => ss.DocCount);
			
			return dictionary;

		}
	}
}

