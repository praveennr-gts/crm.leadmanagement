using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Gabriels.CRM.Common.Enums;
using Gabriels.CRM.Common.Logging;
using Gabriels.CRM.DataAccessLayer.Base;
using Gabriels.CRM.DataAccessLayer.Entities.RecordES.Agent;
using Gabriels.CRM.DataAccessLayer.Listings.Search;
using Gabriels.CRM.DataAccessLayerContracts.Agents;
using Gabriels.CRM.DataAccessLayerContracts.Base.Configuration.ElasticSearch;
using Gabriels.CRM.DataAccessLayerContracts.Base.Configuration.Sql;
using Gabriels.CRM.DataAccessLayerContracts.Instrumentation;
using Nest;

namespace Gabriels.CRM.DataAccessLayer.Agents
{
	class AgentsDAL : BaseDataAccessLayer, IAgentsDAL
	{
		private IListingSearchFilterProvider _listingSearchFilterProvider;
		private IListingSortDescriptorProvider _listingSortDescriptorProvider;
		private IElasticSearchClientProvider _elasticSearchClientProvider;

		public AgentsDAL(ISqlConfigurationProvider sqlConfigurationProvider, IQueryStatsMessageProvider queryStatsMessageProvider, IElasticSearchClientProvider elasticSearchClientProvider, IElasticSearchConfigurationProvider elasticSearchConfigurationProvider, IListingSearchFilterProvider listingSearchFilterProvider, IListingSortDescriptorProvider listingSortDescriptorProvider)
			: base(sqlConfigurationProvider, queryStatsMessageProvider, elasticSearchClientProvider, elasticSearchConfigurationProvider)
		{
			_listingSearchFilterProvider = listingSearchFilterProvider;
			_listingSortDescriptorProvider = listingSortDescriptorProvider;
			_elasticSearchClientProvider = elasticSearchClientProvider;
		}

		public async Task<Tuple<IEnumerable<RawAgent>, int>> GetRecordsByIdsAsync(string accountHierarchy, string[] ids, string[] fields)
		{
			if (ids == null || ids.Length == 0)
			{
				return null;
			}

			var queryContainer = _listingSearchFilterProvider.GetIdListingArrayFilter(ids);

			if (!string.IsNullOrEmpty(accountHierarchy))
				queryContainer = queryContainer && _listingSearchFilterProvider.GetAccountsHierarchyFilter(new[] { accountHierarchy });

			var searchDescriptor = new SearchDescriptor<RawAgent>().Query(query => queryContainer);

			//if (fields == null)
			//{
			//	searchDescriptor = searchDescriptor
			//							.Source(s => s
			//								.Includes(i => i
			//									.Fields(
			//										f => f.Account,

			//										f => f.Addresses[0].City,
			//										f => f.Addresses[0].Country,
			//										f => f.Addresses[0].County,
			//										f => f.Addresses[0].CountryISO3,
			//										f => f.Addresses[0].Neighborhood,
			//										f => f.Addresses[0].State,
			//										f => f.Addresses[0].StateAbbreviation,
			//										f => f.Addresses[0].Street,
			//										f => f.Addresses[0].StreetDisplay,
			//										f => f.Addresses[0].Subdivision,
			//										f => f.Addresses[0].Zip,

			//										f => f.Advertiser.Name,

			//										f => f.Agents.Select(a => a.Id),
			//										f => f.Agents.Select(a => a.Name),
			//										f => f.Agents.Select(a => a.Contact.Email),

			//										f => f.Broker.Id,

			//										f => f.BuildingOrCommunity.UnitId,

			//										f => f.Description.Details.Full,
			//										f => f.Description.Details.Excerpt,
			//										f => f.Description.Details.Alternative,

			//										f => f.Features.Baths.Full,
			//										f => f.Features.Baths.Partial,
			//										f => f.Features.Bedrooms,
			//										f => f.Features.BuiltYear,
			//										f => f.Features.ParkingTypes,
			//										f => f.Features.PropertyType,
			//										f => f.Features.PopularFeatures,
			//										f => f.Features.DescriptionTypes,

			//										f => f._Id,
			//										f => f.Location,

			//										f => f.Media.Thumbnail,
			//										f => f.Media.Photos,
			//										f => f.Media.Floorplans,
			//										f => f.Media.VideoTour,
			//										f => f.Media.VirtualTour,

			//										f => f.Meta.MarketStatus,
			//										f => f.Meta.Type,
			//										f => f.Meta.IdWeb,
			//										f => f.Meta.IdMLS,
			//										f => f.Meta.Website,
			//										f => f.Meta.Date.Added,
			//										f => f.Meta.Date.LastUpdated,

			//										f => f.OpenHouses,

			//										f => f.Price,

			//										f => f.Size.Interior.Imperial,
			//										f => f.Size.Lot.Imperial
			//									)
			//								)
			//							);
			//}
			//else
			//{
			//	searchDescriptor = searchDescriptor.Source(s => s.Includes(i => i.Fields(fields)));
			//}

			var elasticClient = _elasticSearchClientProvider.GetClient(ElasticSearchType.Agents);
			try
			{
				var result = await elasticClient.SearchAsync<RawAgent>(search => searchDescriptor);

				if (!result.IsValid)
				{
					throw new CRMException(result.DebugInformation, result.OriginalException);
				}

				var listingsWithIds = result.Hits.Select(l =>
				{
					l.Source.Id = l.Id;
					return l.Source;
				});

				return new Tuple<IEnumerable<RawAgent>, int>(listingsWithIds, (int)result.Total);
			}
			catch (Exception ex)
			{
				throw new CRMException(ex);
			}
		}
	}
}
