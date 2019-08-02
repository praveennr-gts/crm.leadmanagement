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
		private readonly IFieldSuffixProvider _fieldSuffixProvider;

		public MatchingRentersFromOtherAgentsResultsGetter(IElasticSearchClientProvider elasticSearchClientProvider, IContactSearchFilterProvider contactSearchFilterProvider, IFieldSuffixProvider fieldSuffixProvider)
		{
			_elasticSearchClientProvider = elasticSearchClientProvider;
			_contactSearchFilterProvider = contactSearchFilterProvider;
			_fieldSuffixProvider = fieldSuffixProvider;

		}
		public async Task<IDictionary<string, long?>> GetAsync(int idAccountGroup, int? idAccount, string idAgent, DateTime? startDate, LandlordESInfo landlordESInfo)
		{
			var accountFilter = _contactSearchFilterProvider.GetAccountFilter(idAccountGroup, idAccount.HasValue ? idAccount.Value : 0);
					
			var matchingRenterPreference = _contactSearchFilterProvider.GetMatchedRenterPreferenceFilter(landlordESInfo);

			var otherAgentRequiredFilter = _contactSearchFilterProvider.GetRequiredOtherAgentFilter(idAgent);

			var queryContainer = accountFilter && otherAgentRequiredFilter && matchingRenterPreference;

			if (startDate.HasValue)
			{
				queryContainer = queryContainer && _contactSearchFilterProvider.GetDateCreatedFilter(startDate, DateTime.Now);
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
																	selector => selector.Field(field => field.Account.Suffix(_fieldSuffixProvider.Keyword)).Size(int.MaxValue)));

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

