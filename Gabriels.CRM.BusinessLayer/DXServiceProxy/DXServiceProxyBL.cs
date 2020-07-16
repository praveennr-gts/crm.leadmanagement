using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Gabriels.CRM.BusinessLayer.Base;
using Gabriels.CRM.BusinessLayer.DXService;
using Gabriels.CRM.BusinessLayer.Entities.DX;
using Gabriels.CRM.BusinessLayer.Entities.Enums;
using Gabriels.CRM.Common.Authorization;
using Gabriels.CRM.Common.Enums;
using Gabriels.CRM.Common.Utilities;
using Gabriels.CRM.DataAccessLayerContracts.Base.Configuration.ElasticSearch;
using Gabriels.CRM.DataAccessLayerContracts.Configuration;

namespace Gabriels.CRM.BusinessLayer.DXServiceProxy
{
	public class DXServiceProxyBL : BaseBL, IDXServiceProxyBL
	{
		private readonly IApplicationUserProvider _applicationUserProvider;
		private readonly IDXServiceProviderBL _dxServiceProvider;
		private readonly IElasticSearchConfigurationProvider _elasticSearchConfigurationProvider;
		private readonly IConfigurationDAL _configurationDAL;


		public DXServiceProxyBL(IApplicationUserProvider applicationUserProvider, IDXServiceProviderBL dxServiceProvider, IElasticSearchConfigurationProvider elasticSearchConfigurationProvider, IConfigurationDAL configurationDAL)
		{
			_applicationUserProvider = applicationUserProvider;
			_dxServiceProvider = dxServiceProvider;
			_elasticSearchConfigurationProvider = elasticSearchConfigurationProvider;
			_configurationDAL = configurationDAL;
		}

		public async Task<IEnumerable<LocationSuggestResult>> GetRegionsByNameWithCountAsync(string term, string channel, List<int> regionLevels, IEnumerable<string> recordType = null, int maxResults = 50)
		{
			var currentUser = _applicationUserProvider.GetApplicationUser();
			var idWebsite = currentUser.Website.ClientIdWebsite;
			var levels = regionLevels.Select(Convert.ToByte).ToArray();

			var connectionInfo = _elasticSearchConfigurationProvider.GetConnectionDetails(ElasticSearchType.Listings);
			if (string.IsNullOrEmpty(connectionInfo.Index) || string.IsNullOrEmpty(connectionInfo.Host) ||
			    connectionInfo.Port == 0)
			{
				return new List<LocationSuggestResult>();
			}

			//if (recordType == null || !recordType.Any())
				recordType = new[] { MetaTypeValue.Sales, MetaTypeValue.VacationRentals };

			var customSiteVariables = await _configurationDAL.GetCustomSiteVariablesAsync(idWebsite);
			int serviceClientId;
			int glsWLevel;
			var filters = recordType.Select(type => new Filter
					{Predicate = Predicate.Equals, Key = "meta.type", Value = type, SurroundValueWithQuotes = true})
				.ToArray();
			var filtersUniqueKey = filters.Select(f => GenerateUniqueKey(f.Key, f.Predicate, f.Value, f.SurroundValueWithQuotes));

			var regionsByNameWithCountRequest = new RegionsByNameWithCountRequest
			{
				SearchTerm = term,
				SrLevels = levels,
				MaxResultsNumber = maxResults,
				Offset = 0,
				WithCountRequestData = new WithCountRequestData
				{
					IdWebsite = Convert.ToUInt16(idWebsite),
					Channel = MetaTypeValue.Sales,
					ConnectionInfo = new WithCountRequestConnectionInfo
					{
						Host = connectionInfo.Host,
						Port = connectionInfo.Port,
						Index = connectionInfo.Index
					},
					Client = new WithCountRequestClient
					{

						AccountGroupId = currentUser.IdAccountGroup,
						ServiceClientId = int.TryParse(customSiteVariables.ServiceClientId, out serviceClientId) ? serviceClientId : idWebsite,
						ServiceAccountHierarchy = currentUser.WebsiteAccountHierarchy,
						BackfillClientIds = customSiteVariables.ListingsBackfillProviderClientIds,
						GlsIdClient = !string.IsNullOrEmpty(customSiteVariables.GLS_IdClient) ? customSiteVariables.GLS_IdClient : null,
						GlsWLevel = !string.IsNullOrEmpty(customSiteVariables.GLS_WLevel) && int.TryParse(customSiteVariables.GLS_WLevel, out glsWLevel) && glsWLevel > 0 ? glsWLevel : -1,
						RegionsDataSource = RegionsDataSource.AllMappedLocations
					},
					DataSource = WithCountRequestDataSource.ElasticSearch,
					Filters = new FiltersWithKeyContainer
					{
						FilterGroupsContainers = new[]
						{
							new FilterGroupsListContainer
							{
								Groups = new[]
								{
									new FilterGroup
									{
										Operator = Operator.Or,
										Filters = filters,
									}
								}
							}
						},
						UniqueKey = string.Join("|", filtersUniqueKey)
					}
				},
				OverrideContext = GetOverrideContext(currentUser.IdAccountGroup, idWebsite, connectionInfo.Port)
			};
			try
			{
				var dxServiceClient = await _dxServiceProvider.GetDXServiceInstanceAsync();
				var response = await dxServiceClient.GetRegionsByNameWithCountAsync(regionsByNameWithCountRequest);

				if (response?.Result == null || !response.Diagnostics.Success)
				{
					return new List<LocationSuggestResult>();
				}

				return await GetLocationsSuggestResultFromRenoRegionAsync(response.Result.Select(r => r.Region));
			}
			catch (Exception ex)
			{
				return new List<LocationSuggestResult>();
			}
		}

		public async Task<IEnumerable<LocationSuggestResult>> GetRegionsByLevelWithCountAsync(int idAccountGroup, int idWebsite, int regionLevel, string channel = "", string recordType = "Listing", int maxResults = 500)
		{
			var level = Convert.ToByte(regionLevel);

			var connectionInfo = _elasticSearchConfigurationProvider.GetConnectionDetails(ElasticSearchType.Listings);
			if (string.IsNullOrEmpty(connectionInfo.Index) || string.IsNullOrEmpty(connectionInfo.Host) ||
			    connectionInfo.Port == 0)
			{
				return new List<LocationSuggestResult>();
			}

			var regionsByLevelWithCountRequest = new RegionsByLevelWithCountRequest
			{
				SrLevel = level,
				MaxResultsNumber = maxResults,
				Offset = 0,
				WithCountRequestData = new WithCountRequestData
				{
					IdWebsite = Convert.ToUInt16(idWebsite),
					Channel = channel,
					ConnectionInfo = new WithCountRequestConnectionInfo
					{
						Host = connectionInfo.Host,
						Port = connectionInfo.Port,
						Index = connectionInfo.Index
					},
					Client = new WithCountRequestClient
					{
						ServiceClientId = idWebsite,
						AccountGroupId = idAccountGroup,
						//GlsIdClient = -1,
						GlsWLevel = -1,
						RegionsDataSource = RegionsDataSource.AllMappedLocations
					},
					DataSource = WithCountRequestDataSource.ElasticSearch,
					Filters = new FiltersWithKeyContainer
					{
						FilterGroupsContainers = new[]
						{
							new FilterGroupsListContainer
							{
								Groups = new[]
								{
									new FilterGroup
									{
										Operator = Operator.Or,
										Filters = new [] {new Filter { Predicate = Predicate.Dimension, Key = "Record_Type",  Value = recordType }}
									}
								}
							}
						},
						UniqueKey = "Record_Type_Dimension_UniqueKey" + recordType
					}
				},
				OverrideContext = GetOverrideContext(idAccountGroup, idWebsite, connectionInfo.Port)
			};
			try
			{
				var dxServiceClient = await _dxServiceProvider.GetDXServiceInstanceAsync();
				var response = await dxServiceClient.GetRegionsByLevelWithCountAsync(regionsByLevelWithCountRequest);

				if (response?.Result == null || !response.Diagnostics.Success)
				{
					return new List<LocationSuggestResult>();
				}

				return await GetLocationsSuggestResultFromRenoRegionAsync(response.Result.Select(r => r.Region));
			}
			catch (Exception ex)
			{
				return new List<LocationSuggestResult>();
			}
		}

		public async Task<IEnumerable<LocationSuggestResult>> GetRegionsByNameAsync(string term, List<int> regionLevels, int maxResults = 50)
		{
			var currentUser = _applicationUserProvider.GetApplicationUser();
			var idWebsite = currentUser.Website.ClientIdWebsite;
			var levels = regionLevels.Select(Convert.ToByte).ToArray();

			var connectionInfo = _elasticSearchConfigurationProvider.GetConnectionDetails(ElasticSearchType.Listings);
			if (string.IsNullOrEmpty(connectionInfo.Index) || string.IsNullOrEmpty(connectionInfo.Host) ||
			    connectionInfo.Port == 0)
			{
				return new List<LocationSuggestResult>();
			}

			var regionsByNameRequest = new RegionsByNameRequest
			{
				SearchTerm = term,
				SrLevels = levels,
				MaxResultsNumber = maxResults,
				OverrideContext = GetOverrideContext(currentUser.IdAccountGroup, idWebsite, connectionInfo.Port)
			};

			var dxServiceClient = await _dxServiceProvider.GetDXServiceInstanceAsync();
			var response = await dxServiceClient.GetRegionsByNameAsync(regionsByNameRequest);

			if (response?.Result == null || !response.Diagnostics.Success)
			{
				return new List<LocationSuggestResult>();
			}

			return await GetLocationsSuggestResultFromRenoRegionAsync(response.Result);
		}

		public async Task<IEnumerable<RenoRegion>> GetRegionsByRegionIdsAsync(IEnumerable<decimal> regionIds)
		{
			if (regionIds == null || !regionIds.Any()) return new List<RenoRegion>();

			var currentUser = _applicationUserProvider.GetApplicationUser();
			var idWebsite = currentUser.Website.ClientIdWebsite;

			var connectionInfo = _elasticSearchConfigurationProvider.GetConnectionDetails(ElasticSearchType.Listings);
			if (string.IsNullOrEmpty(connectionInfo.Index) || string.IsNullOrEmpty(connectionInfo.Host) ||
			    connectionInfo.Port == 0)
			{
				return new List<RenoRegion>();
			}

			var request = new RegionsByRegionIdsRequest
			{
				RegionIds = regionIds.ToArray(),
				OverrideContext = GetOverrideContext(currentUser.IdAccountGroup, idWebsite, connectionInfo.Port)
			};

			var dxServiceClient = await _dxServiceProvider.GetDXServiceInstanceAsync();

			var response = await dxServiceClient.GetRegionsByRegionIdsAsync(request);

			if (response?.Result == null || !response.Diagnostics.Success)
			{
				return new List<RenoRegion>();
			}

			return response.Result.Where(r => r != null).ToList();
		}

		public async Task<IEnumerable<LocationSuggestResult>> GetRegionsBySeoPathsAsync(IEnumerable<string> regionSeoPaths)
		{
			if (regionSeoPaths == null || !regionSeoPaths.Any()) return new List<LocationSuggestResult>();

			var currentUser = _applicationUserProvider.GetApplicationUser();
			var idWebsite = currentUser.Website.ClientIdWebsite;

			var connectionInfo = _elasticSearchConfigurationProvider.GetConnectionDetails(ElasticSearchType.Listings);
			if (string.IsNullOrEmpty(connectionInfo.Index) || string.IsNullOrEmpty(connectionInfo.Host) ||
			    connectionInfo.Port == 0)
			{
				return new List<LocationSuggestResult>();
			}

			var request = new RegionsBySeoPathsRequest
			{
				SeoPaths = regionSeoPaths.ToArray(),
				OverrideContext = GetOverrideContext(currentUser.IdAccountGroup, idWebsite, connectionInfo.Port)
			};

			var dxServiceClient = await _dxServiceProvider.GetDXServiceInstanceAsync();

			var response = await dxServiceClient.GetRegionsBySeoPathsAsync(request);

			if (response?.Result == null || !response.Diagnostics.Success)
			{
				return new List<LocationSuggestResult>();
			}

			return await GetLocationsSuggestResultFromRenoRegionAsync(response.Result);
		}

		public async Task<IEnumerable<LocationSuggestResult>> GetRegionsByZipAsync(string zip)
		{
			var currentUser = _applicationUserProvider.GetApplicationUser();
			var idWebsite = currentUser.Website.ClientIdWebsite;

			var connectionInfo = _elasticSearchConfigurationProvider.GetConnectionDetails(ElasticSearchType.Listings);
			if (string.IsNullOrEmpty(connectionInfo.Index) || string.IsNullOrEmpty(connectionInfo.Host) ||
			    connectionInfo.Port == 0)
			{
				return new List<LocationSuggestResult>();
			}

			var zipsByNameRequest = new ZipsByNamesRequest
			{
				ZipNames = new[] { zip },
				OverrideContext = GetOverrideContext(currentUser.IdAccountGroup, idWebsite, connectionInfo.Port)
			};

			var dxServiceClient = await _dxServiceProvider.GetDXServiceInstanceAsync();
			var response = await dxServiceClient.GetZipsByNamesAsync(zipsByNameRequest);

			if (response?.Result == null || !response.Diagnostics.Success)
			{
				return new List<LocationSuggestResult>();
			}

			return await GetLocationsSuggestResultFromRenoRegionAsync(response.Result);
		}

		public async Task<IEnumerable<LocationSuggestResult>> GetLocationsSuggestResultFromRenoRegionAsync(IEnumerable<RenoRegion> regions)
		{
			return (from region in regions.Where(r => r != null)
					let location = GetLocationFromRegion(region)
					select new LocationSuggestResult
					{
						SuggestFull = location.Item2,
						IdRegionsFull = location.Item1,
						IdRegion = region.Id
					}).ToList();
		}

		private static Tuple<string, string> GetLocationFromRegion(RenoRegion region)
		{
			var locationIdRegionsFull = region.SRLevel.Equals(Convert.ToDouble(RegionLevels.Zip))
				? region.Name
				: region.Id.ToString(CultureInfo.InvariantCulture);
			var locationName = region.Name;

			if (region.SRLevel.Equals(Convert.ToDouble(RegionLevels.Neighborhood)) ||
				region.SRLevel.Equals(Convert.ToDouble(RegionLevels.Zip)))
			{
				locationIdRegionsFull = region.CityRegionId + "/" + locationIdRegionsFull;
				locationName = locationName + ", " + region.City;
			}

			if (region.SRLevel > Convert.ToDouble(RegionLevels.State))
			{
				locationIdRegionsFull = region.StateRegionId + "/" + locationIdRegionsFull;
				locationName = locationName + ", " + region.StateAbbreviation;
			}

			if (region.SRLevel > Convert.ToDouble(RegionLevels.Country))
			{
				locationIdRegionsFull = region.CountryRegionId + "/" + locationIdRegionsFull;
				locationName = locationName + ", " + region.CountryAbbreviation;
			}

			return new Tuple<string, string>(locationIdRegionsFull, locationName);
		}

		private static OverrideContext GetOverrideContext(int idAccountGroup, int idWebsite, ushort port)
		{
			return new OverrideContext
			{
				IdAccountGroup = Convert.ToUInt16(idAccountGroup),
				IdLanguage = 1,
				IdWebsite = Convert.ToUInt16(idWebsite),
				PortNumber = port
			};
		}

		private static string GenerateUniqueKey(string key, Predicate predicate, string value, bool surroundValueWithQuotes)
		{
			var sb = new StringBuilder();
			sb.Append(key);
			sb.Append(predicate);
			sb.Append(value);
			sb.Append(surroundValueWithQuotes);
			return sb.ToString();
		}
	}
}