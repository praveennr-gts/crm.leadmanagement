using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using Gabriels.CRM.BusinessLayer.Base;
using Gabriels.CRM.BusinessLayer.DXService;
using Gabriels.CRM.BusinessLayer.Entities.Account;
using Gabriels.CRM.BusinessLayer.Entities.DataMiddleware;
using Gabriels.CRM.BusinessLayer.Entities.DX;
using Gabriels.CRM.Common.Authorization;
using Gabriels.CRM.Common.Enums;
using Gabriels.CRM.Common.Logging;
using Gabriels.CRM.Common.Utilities;
using Gabriels.CRM.DataAccessLayerContracts.Base.Configuration.ElasticSearch;
using Gabriels.CRM.DataAccessLayerContracts.Configuration;

namespace Gabriels.CRM.BusinessLayer.DXServiceProxy
{
	public class DXServiceProxyBL : BaseBL, IDXServiceProxyBL
	{
		private static readonly Regex UsZipRegex =
			new Regex(@"^[0-9]{5}$", RegexOptions.IgnoreCase | RegexOptions.Compiled);

		private static readonly Regex CanRegex =
			new Regex(@"^[ABCEGHJKLMNPRSTVXY]\d[ABCEGHJKLMNPRSTVWXYZ] ?\d[ABCEGHJKLMNPRSTVWXYZ]\d$",
				RegexOptions.IgnoreCase | RegexOptions.Compiled);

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

		public async Task<IEnumerable<LocationSuggestResult>> GetRegionsByNameWithCountAsync(string term, List<int> regionLevels, int maxResults = 50)
		{
			var currentUser = _applicationUserProvider.GetApplicationUser();
			var idWebsite = currentUser.Website.ClientIdWebsite;
			var levels = regionLevels.Select(Convert.ToByte).ToArray();

			var connectionInfo = _elasticSearchConfigurationProvider.GetConnectionDetails(ElasticSearchType.Listings);
			if (string.IsNullOrEmpty(connectionInfo.Index) || string.IsNullOrEmpty(connectionInfo.Host) ||
				connectionInfo.Port == 0)
			{
				ExceptionLogger.LogInfo(new CRMException(
					$"Connection info not set: connectionInfo.Index = {connectionInfo.Index}; connectionInfo.Host = {connectionInfo.Host}; connectionInfo.Port = {connectionInfo.Port}"));
				return new List<LocationSuggestResult>();
			}

			var regionsByNameWithCountRequest = new RegionsByNameWithCountRequest
			{
				SearchTerm = term,
				SrLevels = levels,
				MaxResultsNumber = maxResults,
				Offset = 0,
				WithCountRequestData = await GetWithCountRequestData(idWebsite, connectionInfo, currentUser, term),
				OverrideContext = GetOverrideContext(currentUser.IdAccountGroup, idWebsite, connectionInfo.Port)
			};

			try
			{
				var dxServiceClient = await _dxServiceProvider.GetDXServiceInstanceAsync();
				var response = await dxServiceClient.GetRegionsByNameWithCountAsync(regionsByNameWithCountRequest);

				if (response?.Result == null || !response.Diagnostics.Success)
				{
					var message = "The response from DX service for GetRegionsByNameWithCountAsync is " +
								  (response == null
									  ? "null"
									  : !response.Diagnostics.Success ? $"unsuccessful: UnsuccessfulReason = {response.Diagnostics.UnsuccessfulReason}" : "empty");

					ExceptionLogger.LogInfo(new CRMException(message));

					return new List<LocationSuggestResult>();
				}

				return await GetLocationsSuggestResultFromRenoRegionAsync(response.Result.Select(r => r.Region));
			}
			catch (Exception ex)
			{
				ExceptionLogger.LogInfo(new CRMException(
					$"DX service for GetRegionsByNameWithCountAsync exception: message = {ex.Message}", ex));
				return new List<LocationSuggestResult>();
			}
		}

		public async Task<IEnumerable<LocationSuggestResult>> GetRegionsByLevelWithCountAsync(int idAccountGroup, int regionLevel, int maxResults = 50)
		{
			var level = Convert.ToByte(regionLevel);

			var currentUser = _applicationUserProvider.GetApplicationUser();
			var idWebsite = currentUser.Website.ClientIdWebsite;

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
				WithCountRequestData = await GetWithCountRequestData(idWebsite, connectionInfo, currentUser, level.ToString()),
				OverrideContext = GetOverrideContext(currentUser.IdAccountGroup, idWebsite, connectionInfo.Port)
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
				ExceptionLogger.LogInfo(new CRMException(
					$"DX service for GetRegionsByLevelWithCountAsync exception: message = {ex.Message}", ex));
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

			try
			{
				var dxServiceClient = await _dxServiceProvider.GetDXServiceInstanceAsync();
				var response = await dxServiceClient.GetRegionsByNameAsync(regionsByNameRequest);

				if (response?.Result == null || !response.Diagnostics.Success)
				{
					return new List<LocationSuggestResult>();
				}

				return await GetLocationsSuggestResultFromRenoRegionAsync(response.Result);
			}
			catch (Exception ex)
			{
				ExceptionLogger.LogInfo(new CRMException(
					$"DX service for GetRegionsByNameAsync exception: message = {ex.Message}", ex));
				return new List<LocationSuggestResult>();
			}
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

			try
			{
				var dxServiceClient = await _dxServiceProvider.GetDXServiceInstanceAsync();

				var response = await dxServiceClient.GetRegionsByRegionIdsAsync(request);

				if (response?.Result == null || !response.Diagnostics.Success)
				{
					return new List<RenoRegion>();
				}

				return response.Result.Where(r => r != null).ToList();
			}
			catch (Exception ex)
			{
				ExceptionLogger.LogInfo(new CRMException(
					$"DX service for GetRegionsByRegionIdsAsync exception: message = {ex.Message}", ex));
				return new List<RenoRegion>();
			}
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

			try
			{
				var dxServiceClient = await _dxServiceProvider.GetDXServiceInstanceAsync();

				var response = await dxServiceClient.GetRegionsBySeoPathsAsync(request);

				if (response?.Result == null || !response.Diagnostics.Success)
				{
					return new List<LocationSuggestResult>();
				}

				return await GetLocationsSuggestResultFromRenoRegionAsync(response.Result);
			}
			catch (Exception ex)
			{
				ExceptionLogger.LogInfo(new CRMException(
					$"DX service for GetRegionsBySeoPathsAsync exception: message = {ex.Message}", ex));
				return new List<LocationSuggestResult>();
			}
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

			try
			{
				var dxServiceClient = await _dxServiceProvider.GetDXServiceInstanceAsync();
				var response = await dxServiceClient.GetZipsByNamesAsync(zipsByNameRequest);

				if (response?.Result == null || !response.Diagnostics.Success)
				{
					return new List<LocationSuggestResult>();
				}

				return await GetLocationsSuggestResultFromRenoRegionAsync(response.Result);
			}
			catch (Exception ex)
			{
				ExceptionLogger.LogInfo(new CRMException(
					$"DX service for GetZipsByNameAsync exception: message = {ex.Message}", ex));
				return new List<LocationSuggestResult>();
			}
		}

		public async Task<IEnumerable<LocationSuggestResult>> GetLocationsSuggestResultFromRenoRegionAsync(IEnumerable<RenoRegion> regions)
		{
			return (from region in regions.Where(r => r != null)
					let location = GetLocationFromRegion(region)
					select new LocationSuggestResult
					{
						SuggestFull = location.Item2,
						IdRegionsFull = location.Item1,
						IdRegion = region.Id,
						Neighborhood = region.SRLevel.Equals(Convert.ToDouble(RegionLevels.Neighborhood)) ? region.Name : null,
						City = region.City,
						State = region.State,
						StateAbbreviation = region.StateAbbreviation,
						Country = region.Country,
						CountryAbbreviation = region.CountryAbbreviation,
						Zip = region.SRLevel.Equals(Convert.ToDouble(RegionLevels.Zip)) ? region.Name : null
					}).ToList();
		}

		public async Task<IEnumerable<LocationSuggestResult>> GetLocationSuggestResultAsync(string keyword, bool suggestWithCount, string levels)
		{
			var regionLevels = new List<int>();
			if (!string.IsNullOrEmpty(levels))
			{
				int i;
				regionLevels.AddRange(levels.Split(',').Select(level => int.TryParse(level, out i) ? i : -1)
					.Where(level => Enum.IsDefined(typeof(RegionLevels), level)));
			}
			else
			{
				regionLevels.AddRange(new List<int>
				{
					(int) RegionLevels.Country, (int) RegionLevels.State, (int) RegionLevels.City,
					(int) RegionLevels.Neighborhood
				});
			}

			return regionLevels.Contains((int)RegionLevels.Zip) &&
						  (UsZipRegex.IsMatch(keyword) || CanRegex.IsMatch(keyword))
				? await GetRegionsByZipAsync(keyword)
				: suggestWithCount
					? await GetRegionsByNameWithCountAsync(keyword, regionLevels)
					: await GetRegionsByNameAsync(keyword, regionLevels);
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

		private async Task<WithCountRequestData> GetWithCountRequestData(int idWebsite, ConnectionDetails connectionInfo, ApplicationUser currentUser, string discriminant)
		{
			var customSiteVariables = await _configurationDAL.GetCustomSiteVariablesAsync(idWebsite);
			int serviceClientId;
			int glsWLevel;
			return new WithCountRequestData
			{
				IdWebsite = Convert.ToUInt16(idWebsite),
				Channel = "undefined",
				ConnectionInfo = new WithCountRequestConnectionInfo
				{
					Host = connectionInfo.Host,
					Port = connectionInfo.Port,
					Index = connectionInfo.Index
				},
				Client = new WithCountRequestClient
				{

					AccountGroupId = currentUser.IdAccountGroup,
					ServiceClientId = int.TryParse(customSiteVariables.ServiceClientId, out serviceClientId)
						? serviceClientId
						: idWebsite,
					ServiceAccountHierarchy = currentUser.WebsiteAccountHierarchy,
					BackfillClientIds = customSiteVariables.ListingsBackfillProviderClientIds,
					GlsIdClient = !string.IsNullOrEmpty(customSiteVariables.GLS_IdClient)
						? customSiteVariables.GLS_IdClient
						: null,
					GlsWLevel = !string.IsNullOrEmpty(customSiteVariables.GLS_WLevel) &&
								int.TryParse(customSiteVariables.GLS_WLevel, out glsWLevel) && glsWLevel > 0
						? glsWLevel
						: -1,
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
									Filters = new Filter[] { }
								}
							}
						}
					},
					UniqueKey = "filtersUniqueKey_" + discriminant
				}
			};
		}
	}
}