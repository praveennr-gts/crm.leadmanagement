using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text.RegularExpressions;
using Gabriels.CRM.Common.Constants;
using Gabriels.CRM.Common.Entities.Enums;
using Gabriels.CRM.DataAccessLayer.Entities.RecordES.Listing;
using Gabriels.CRM.DataAccessLayer.Listings.Search;
using Nest;

namespace Gabriels.CRM.DataAccessLayer.Listings.Metas
{
	class ListingSearchFilterProvider : IListingSearchFilterProvider
	{
		private static readonly Regex USZipRegex = new Regex(@"^[0-9]{5}$", RegexOptions.IgnoreCase | RegexOptions.Compiled);
		private static readonly Regex CanRegex = new Regex(@"^[ABCEGHJKLMNPRSTVXY]\d[ABCEGHJKLMNPRSTVWXYZ] ?\d[ABCEGHJKLMNPRSTVWXYZ]\d$", RegexOptions.IgnoreCase | RegexOptions.Compiled);

		private static readonly TextInfo TextInfo = CultureInfo.InvariantCulture.TextInfo;

		private readonly IListingsFieldSuffixProvider _fieldSuffixProvider;
		public ListingSearchFilterProvider(IListingsFieldSuffixProvider fieldSuffixProvider)
		{
			_fieldSuffixProvider = fieldSuffixProvider;
		}

		public QueryContainer GetAccountsHierarchyFilter(string[] accountsHierarchy)
		{
			if (accountsHierarchy == null || accountsHierarchy.Length == 0)
			{
				return null;
			}

			return new QueryContainerDescriptor<ListingESInfo>().Terms(term => term.Field(field => field.Account).Terms(accountsHierarchy));
		}

		public QueryContainer GetIdAgentsFilter(string[] idAgents)
		{
			if (idAgents == null || idAgents.Length == 0)
			{
				return null;
			}

			return new QueryContainerDescriptor<ListingESInfo>().Terms(term => term.Field(field => field.Agents.Select(a => a.Id)).Terms(idAgents));
		}

		public QueryContainer GetIdAgentsSharedFilter(string[] idAgentArray)
		{
			if (idAgentArray == null || idAgentArray.Length == 0)
			{
				return null;
			}

			return new QueryContainerDescriptor<ListingESInfo>().Terms(term =>
				       term.Field(field => field.Meta.IdAgentsShared).Terms(idAgentArray)) &&
			       new QueryContainerDescriptor<ListingESInfo>().Bool(b => b.MustNot(query =>
				       query.Terms(term => term.Field(field => field.Agents.Select(a => a.Id)).Terms(idAgentArray))));
		}

		public QueryContainer GetExistBrokerIdFilter(bool existBrokerId)
		{
			if (!existBrokerId)
				return new QueryContainerDescriptor<ListingESInfo>().Bool(b => b.MustNot(query => query.Exists(exists => exists.Field(field => field.Broker.Id))));
			
			return new QueryContainerDescriptor<ListingESInfo>().Exists(exists => exists.Field(field => field.Broker.Id));
		}

		public QueryContainer GetExistAgentIdFilter(bool existAgentId)
		{
			if (!existAgentId)
				return new QueryContainerDescriptor<ListingESInfo>().Bool(b => b.MustNot(query => query.Exists(exists => exists.Field(field => field.Agents.Select(a => a.Id)))));

			return new QueryContainerDescriptor<ListingESInfo>().Exists(exists => exists.Field(field => field.Agents.Select(a => a.Id)));
		}

		public QueryContainer GetChannelsFilter(string[] channels)
		{
			if (channels == null || channels.Length == 0)
			{
				return null;
			}

			return new QueryContainerDescriptor<ListingESInfo>().Terms(term => term.Field(field => field.Meta.Type).Terms(channels));
		}

		public QueryContainer GetIdWebArrayFilter(string[] idWebArray)
		{
			if (idWebArray == null || idWebArray.Length == 0)
			{
				return null;
			}

			return new QueryContainerDescriptor<ListingESInfo>().Terms(term => term.Field(field => field.Meta.IdWeb).Terms(idWebArray));
		}

		public QueryContainer GetIdListingArrayFilter(string[] idListingArray)
		{
			if (idListingArray == null || idListingArray.Length == 0)
			{
				return null;
			}

			return new QueryContainerDescriptor<ListingESInfo>().Terms(term => term.Field(field => field._Id).Terms(idListingArray));
		}

		public QueryContainer GetStatusFlagsFilter(string[] statusFlagKeys)
		{
			if (statusFlagKeys == null || statusFlagKeys.Length == 0)
			{
				return null;
			}

			return new QueryContainerDescriptor<ListingESInfo>().Terms(term => term.Field(field => field.Flags.Status).Terms(statusFlagKeys));
		}

		public QueryContainer GetDataSourceTypeFilter(string dataSourceType)
		{
			if (string.IsNullOrEmpty(dataSourceType))
			{
				return null;
			}

			return new QueryContainerDescriptor<ListingESInfo>().Term(field => field.Meta.DataSourceType, dataSourceType);
		}

		public QueryContainer GetParkingTypesFilter(string[] parkingTypes)
		{
			if (parkingTypes == null || parkingTypes.Length == 0)
			{
				return null;
			}

			return new QueryContainerDescriptor<ListingESInfo>().Terms(term => term.Field(field => field.Features.ParkingTypes).Terms(parkingTypes));
		}

		public QueryContainer GetLotAcreageFilter(string lotAcreage)
		{
			if (string.IsNullOrEmpty(lotAcreage))
			{
				return null;
			}

			switch (lotAcreage)
			{
				case "Less Than 1/4 Acre":
					return new QueryContainerDescriptor<ListingESInfo>().Range(term => term.Field(field => field.Size.Lot.Imperial.Value).LessThan(0.25));
				case "1/4 Acre +":
					return new QueryContainerDescriptor<ListingESInfo>().Range(term => term.Field(field => field.Size.Lot.Imperial.Value).GreaterThanOrEquals(0.25));
				case "1/2 Acre +":
					return new QueryContainerDescriptor<ListingESInfo>().Range(term => term.Field(field => field.Size.Lot.Imperial.Value).GreaterThanOrEquals(0.5));
				case "3/4 Acre +":
					return new QueryContainerDescriptor<ListingESInfo>().Range(term => term.Field(field => field.Size.Lot.Imperial.Value).GreaterThanOrEquals(0.75));
				case "1 Acre +":
					return new QueryContainerDescriptor<ListingESInfo>().Range(term => term.Field(field => field.Size.Lot.Imperial.Value).GreaterThanOrEquals(1));
				case "2 Acre +":
					return new QueryContainerDescriptor<ListingESInfo>().Range(term => term.Field(field => field.Size.Lot.Imperial.Value).GreaterThanOrEquals(2));
				case "3 Acre +":
					return new QueryContainerDescriptor<ListingESInfo>().Range(term => term.Field(field => field.Size.Lot.Imperial.Value).GreaterThanOrEquals(3));
				case "5 Acre +":
					return new QueryContainerDescriptor<ListingESInfo>().Range(term => term.Field(field => field.Size.Lot.Imperial.Value).GreaterThanOrEquals(5));
				case "10 Acre +":
					return new QueryContainerDescriptor<ListingESInfo>().Range(term => term.Field(field => field.Size.Lot.Imperial.Value).GreaterThanOrEquals(10));
				case "100 Acre +":
					return new QueryContainerDescriptor<ListingESInfo>().Range(term => term.Field(field => field.Size.Lot.Imperial.Value).GreaterThanOrEquals(100));
			}

			return null;
		}

		public QueryContainer GetPetPoliciesFilter(string[] petPolicies)
		{
			if (petPolicies == null || petPolicies.Length == 0)
			{
				return null;
			}

			return new QueryContainerDescriptor<ListingESInfo>().Terms(term => term.Field(field => field.Features.PetPolicies).Terms(petPolicies));
		}

		public QueryContainer GetPropertyTypesFilter(string[] propertyTypes)
		{
			if (propertyTypes == null || propertyTypes.Length == 0)
			{
				return null;
			}

			return new QueryContainerDescriptor<ListingESInfo>().Terms(term => term.Field(field => field.Features.PropertyType).Terms(propertyTypes));
		}

		public QueryContainer GetAmenitiesFilter(string[] amenities)
		{
			if (amenities == null || amenities.Length == 0)
			{
				return null;
			}

			return new QueryContainerDescriptor<ListingESInfo>().Terms(term => term.Field(field => field.Features.PopularFeatures).Terms(amenities));
		}

		public QueryContainer GetLifeStyleTypesFilter(string[] lifeStyleTypes)
		{
			if (lifeStyleTypes == null || lifeStyleTypes.Length == 0)
			{
				return null;
			}

			return new QueryContainerDescriptor<ListingESInfo>().Terms(term => term.Field(field => field.Features.LifeStyleTypes).Terms(lifeStyleTypes));
		}

		public QueryContainer GetCountiesFilter(string[] counties)
		{
			if (counties == null || counties.Length == 0)
			{
				return null;
			}

			return counties[0].Contains("/")
				? new QueryContainerDescriptor<ListingESInfo>().Terms(term => term.Field(field => field.Addresses.Select(a => a.Regions.County)).Terms(counties))
				: new QueryContainerDescriptor<ListingESInfo>().Terms(term => term.Field(field => field.Addresses.Select(a => a.County.Value)).Terms(counties));
		}

		public QueryContainer GetNeighborhoodsFilter(string[] neighborhoods)
		{
			if (neighborhoods == null || neighborhoods.Length == 0)
			{
				return null;
			}

			return new QueryContainerDescriptor<ListingESInfo>().Terms(term => term.Field(field => field.Addresses.Select(region => region.Neighborhood.Suffix(_fieldSuffixProvider.Language))).Terms(neighborhoods));
		}

		public QueryContainer GetLocationsFilter(string[] locations)
		{
			if (locations == null || locations.Length == 0)
			{
				return null;
			}

			var queryLocations = new QueryContainer();
			foreach (var location in locations.Where(loc => !string.IsNullOrEmpty(loc)))
			{
				var queryLocation = new QueryContainer();
				var locationTerms = location.Split(new[] { "/" }, StringSplitOptions.RemoveEmptyEntries);
				switch (locationTerms.Length)
				{
					case 1:
						queryLocation =
							new QueryContainerDescriptor<ListingESInfo>().Term(
								field => field.Addresses.First().Regions.Country, location);
						break;
					case 2:
						queryLocation =
							new QueryContainerDescriptor<ListingESInfo>().Term(
								field => field.Addresses.First().Regions.State, location);
						break;
					case 3:
						queryLocation =
							new QueryContainerDescriptor<ListingESInfo>().Term(
								field => field.Addresses.First().Regions.City, location) ||
							new QueryContainerDescriptor<ListingESInfo>().Term(
								field => field.Addresses.First().Regions.County, location);
						break;
					case 4:
						queryLocation = USZipRegex.IsMatch(locationTerms[3]) || CanRegex.IsMatch(locationTerms[3])
							? new QueryContainerDescriptor<ListingESInfo>().Term(
								field => field.Addresses.First().Zip, locationTerms[3])
							: new QueryContainerDescriptor<ListingESInfo>().Term(
								field => field.Addresses.First().Regions.Neighborhood, location);
						break;
				}

				queryLocations = queryLocations || queryLocation;
			}

			return queryLocations;
		}

		public QueryContainer GetZipFilter(string zip)
		{
			if (!USZipRegex.IsMatch(zip) && !CanRegex.IsMatch(zip))
			{
				return null;
			}

			return new QueryContainerDescriptor<ListingESInfo>().Term(field => field.Addresses.First().Zip, zip);
		}

		public QueryContainer GetPriceFilter(double priceMin, double priceMax)
		{
			if ((priceMin <= 0 && priceMax <= 0))
			{
				return null;
			}

			if (priceMin <= 0)
			{
				return new QueryContainerDescriptor<ListingESInfo>().Range(term => term.Field(field => field.Price.Value).LessThanOrEquals(priceMax));
			}

			if (priceMax <= 0)
			{
				return new QueryContainerDescriptor<ListingESInfo>().Range(term => term.Field(field => field.Price.Value).GreaterThanOrEquals(priceMin));
			}

			return new QueryContainerDescriptor<ListingESInfo>().Range(term => term.Field(field => field.Price.Value).GreaterThanOrEquals(priceMin).LessThanOrEquals(priceMax));
		}

		public QueryContainer GetSqFeetFilter(double sqFeetMin, double sqFeetMax)
		{
			if ((sqFeetMin <= 0 && sqFeetMax <= 0))
			{
				return null;
			}

			if (sqFeetMin <= 0)
			{
				return new QueryContainerDescriptor<ListingESInfo>().Range(term => term.Field(field => field.Size.Interior.Imperial.Value).LessThanOrEquals(sqFeetMax));
			}

			if (sqFeetMax <= 0)
			{
				return new QueryContainerDescriptor<ListingESInfo>().Range(term => term.Field(field => field.Size.Interior.Imperial.Value).GreaterThanOrEquals(sqFeetMin));
			}

			return new QueryContainerDescriptor<ListingESInfo>().Range(term => term.Field(field => field.Size.Interior.Imperial.Value).GreaterThanOrEquals(sqFeetMin).LessThanOrEquals(sqFeetMax));
		}

		public QueryContainer GetBedsFilter(int beds)
		{
			return new QueryContainerDescriptor<ListingESInfo>().Range(term => term.Field(field => field.Features.Bedrooms).GreaterThanOrEquals(beds));
		}

		public QueryContainer GetBathsFilter(int baths)
		{
			return new QueryContainerDescriptor<ListingESInfo>().Range(term => term.Field(field => field.Features.Baths.Full).GreaterThanOrEquals(baths));
		}

		public QueryContainer GetIdMLSFilter(string idMLS)
		{
			if (string.IsNullOrEmpty(idMLS))
			{
				return null;
			}

			return new QueryContainerDescriptor<ListingESInfo>().Term(field => field.Meta.IdMLS, idMLS.ToLowerInvariant());
		}

		public QueryContainer GetIdMLSArrayFilter(string [] idMLSArray)
		{
			if (idMLSArray == null || idMLSArray.Length == 0)
			{
				return null;
			}

			return new QueryContainerDescriptor<ListingESInfo>().Terms(term => term.Field(field => field.Meta.IdMLS).Terms(idMLSArray.Select(t => t.ToLowerInvariant())));
		}

		public QueryContainer GetStreetFilter(string street, bool isWildcard = false)
		{
			if (string.IsNullOrEmpty(street))
			{
				return null;
			}

            return isWildcard
                ? new QueryContainerDescriptor<ListingESInfo>().Wildcard(field => field.Addresses.First().Street, "*" + street.ToLowerInvariant() + "*")
                : new QueryContainerDescriptor<ListingESInfo>().Term(field => field.Addresses.First().Street, street.ToLowerInvariant());
        }

		public QueryContainer GetKeywordFilter(string keyword, string searchInterface)
		{
			if (string.IsNullOrEmpty(keyword))
			{
				return null;
			}

			var wildCardKeyword = "*" + keyword.ToLowerInvariant() + "*";

			var queryAddress = new QueryContainerDescriptor<ListingESInfo>().Wildcard(field => field.Addresses.First().Full.Suffix(_fieldSuffixProvider.Language).Suffix(_fieldSuffixProvider.Suggest), wildCardKeyword);
			var queryIdMLS = GetIdMLSArrayFilter(keyword.Split(',').Select(k => k.Trim()).ToArray());
			var queryKeyword = GetIdWebArrayFilter(new[] { keyword })
						|| new QueryContainerDescriptor<ListingESInfo>().Term(field => field.Meta.IdProperty, keyword)
						|| new QueryContainerDescriptor<ListingESInfo>().Wildcard(field => field.Addresses.First().StreetDisplay.Suffix(_fieldSuffixProvider.Language), wildCardKeyword)
						|| new QueryContainerDescriptor<ListingESInfo>().Wildcard(field => field.Advertiser.Name, wildCardKeyword)
						|| new QueryContainerDescriptor<ListingESInfo>().Wildcard(term => term.Field(field => field.Agents.Select(a => a.Name)).Value(wildCardKeyword))
						|| new QueryContainerDescriptor<ListingESInfo>().Wildcard(field => field.Description.Details.Full.Suffix(_fieldSuffixProvider.Language), wildCardKeyword);

			switch (searchInterface)
			{
				case "address":
					return queryAddress;
				case "idmls":
					return queryIdMLS;
				case "keyword":
					return queryKeyword;
				default:
					return queryAddress || queryIdMLS || queryKeyword;
			}
		}

		public QueryContainer GetCustomFiltersFilter(IEnumerable<CustomFilter> customFilters)
		{
			if (customFilters == null || customFilters.Count() == 0)
			{
				return null;
			}

			var query = new QueryContainer();
			var today = DateTime.Today;
			foreach (var filter in customFilters)
			{
				switch (filter)
				{
					case CustomFilter.OpenHousesPlus2Days:
					{
						query = query 
								|| new QueryContainerDescriptor<ListingESInfo>().Nested(nested => nested.Path(path => path.OpenHouses)
									.Query(q => q.Bool(b => b
										.Must(must => must
												.DateRange(term => term
													.Field(field => field.OpenHouses.First().From)
													.GreaterThanOrEquals(today.ToString(DateTimeFormats.ESDateFormatString))),
											must => must
												.DateRange(term => term
													.Field(field => field.OpenHouses.First().To)
													.LessThanOrEquals(today.AddDays(3).ToString(DateTimeFormats.ESDateFormatString)))))));
						break;
					}
					case CustomFilter.NewListingsLast7Days:
					{
						query = query 
								|| new QueryContainerDescriptor<ListingESInfo>()
							        .DateRange(range => range
								        .Field(field => field.Meta.Date.Added)
								        .LessThanOrEquals(today.ToString(DateTimeFormats.ESDateFormatString))
										.GreaterThanOrEquals(today.AddDays(-7).ToString(DateTimeFormats.ESDateFormatString)));
						break;
					}
					case CustomFilter.PriceChangesLast60Days:
					{
						query = query || new QueryContainerDescriptor<ListingESInfo>().Term(field => field.Flags.PriceChanged, true);
						break;
					}
					case CustomFilter.OpenHousesWeekend:
					{
						var daysUntilSaturday = ((int) DayOfWeek.Saturday - (int) today.DayOfWeek) % 7;
						var nextSaturday = today.AddDays(daysUntilSaturday);

						query = query 
						        || new QueryContainerDescriptor<ListingESInfo>().Nested(nested => nested.Path(path => path.OpenHouses)
									.Query(q => q.Bool(b => b
										.Must(must => must
												.DateRange(term => term
													.Field(field => field.OpenHouses.First().From)
													.GreaterThanOrEquals(nextSaturday.ToString(DateTimeFormats.ESDateFormatString))),
											must => must
												.DateRange(term => term
													.Field(field => field.OpenHouses.First().To)
													.LessThanOrEquals(nextSaturday.AddDays(2).ToString(DateTimeFormats.ESDateFormatString)))))));
						break;
					}
				}
			}

			return query;
		}

		public QueryContainer GetLoadedDaysAgoFilter(int loadedDaysAgo)
		{
			if (loadedDaysAgo <= 0)
			{
				return null;
			}

			var today = DateTime.Today;
			return new QueryContainerDescriptor<ListingESInfo>().DateRange(
								term =>
									term.Field(field => field.Meta.Date.LastUpdated)
										.LessThanOrEquals(today.ToString(DateTimeFormats.ESDateFormatString))
										.GreaterThanOrEquals(today.AddDays(loadedDaysAgo * -1).ToString(DateTimeFormats.ESDateFormatString)));
		}

		public QueryContainer GetIdClientsFilter(int[] idClients)
		{
			if (idClients == null || idClients.Length == 0)
			{
				return null;
			}

			return new QueryContainerDescriptor<ListingESInfo>().Terms(term => term.Field(field => field.IdClient).Terms(idClients));
		}

		public QueryContainer GetMarketStatusesFilter(string[] marketStatuses)
		{
			if (marketStatuses == null || marketStatuses.Length == 0)
			{
				return null;
			}

			return new QueryContainerDescriptor<ListingESInfo>().Terms(term => term.Field(field => field.Meta.MarketStatus).Terms(marketStatuses));
		}

		public QueryContainer GetRandomRecordFilter(string accountsHierarchy)
		{
			if (string.IsNullOrEmpty(accountsHierarchy))
			{
				return null;
			}

			return new QueryContainerDescriptor<ListingESInfo>()
				.FunctionScore(fs => fs
					.Query(q => q.Term(field => field.Account, accountsHierarchy))
					.Boost(5)
					.Functions(f => f.RandomScore())
					.BoostMode(FunctionBoostMode.Multiply));
		}

		public QueryContainer GetBackfillWLevel30Filter(string[] values, bool isEqual = true)
		{
			if (values == null || values.Length == 0)
			{
				return null;
			}

			if (!isEqual)
				return new QueryContainerDescriptor<ListingESInfo>().Bool(b =>
					       b.MustNot(query =>
						       query.Terms(term => term.Field(field => field.Backfill.WLevel30).Terms(values))));

			return new QueryContainerDescriptor<ListingESInfo>().Terms(term =>
				term.Field(field => field.Backfill.WLevel30).Terms(values));
		}

		public QueryContainer GetMlsOfficeFilterQuery(string mlsOfficeIds)
		{
			if (string.IsNullOrEmpty(mlsOfficeIds))
			{
				return null;
			}

			var ids = mlsOfficeIds
				.Split(new[] { ',' }, StringSplitOptions.RemoveEmptyEntries)
				.Select(id => id.Trim())
				.ToArray();

			return new QueryContainerDescriptor<ListingESInfo>()
				.Bool(b => b
					.Should(
						sh => sh.Bool(bb => bb.Must(
							mm => mm.Exists(e => e.Field(f => f.Meta.MlsOfficeId)),
							mm => mm.Terms(e => e.Field(f => f.Meta.MlsOfficeId).Terms(ids))
							)),
						sh => sh.Bool(bb => bb.MustNot(
							mn => mn.Exists(e => e.Field(f => f.Meta.MlsOfficeId))
							))
						)
					);
        }

        public QueryContainer GeListingStatusFilter()
        {
			return new QueryContainerDescriptor<ListingESInfo>()
				 .Bool(b => b
					 .Should(
						s => s.Term(t => t.Field(f1 => f1.DeletionMark).Value(false)),
						s => s.Bool(bb => bb.MustNot(mn => mn.Exists(e => e.Field(f1 => f1.DeletionMark)))))) &&
				new QueryContainerDescriptor<ListingESInfo>()
				 .Bool(b => b
					 .Should(
						s => s.Term(t => t.Field(f1 => f1.Status).Value(true)),
						s => s.Bool(bb => bb.MustNot(mn => mn.Exists(e => e.Field(f1 => f1.Status))))));
        }
    }
}
