using Gabriels.CRM.BusinessLayer.Base;
using Gabriels.CRM.BusinessLayer.DXService;
using Gabriels.CRM.BusinessLayer.Entities.Account;
using Gabriels.CRM.BusinessLayer.Entities.DX;
using Gabriels.CRM.BusinessLayer.Entities.Listings;
using Gabriels.CRM.BusinessLayer.Entities.Listings.ListingsES.Listing;
using Gabriels.CRM.Common.Authorization;
using Gabriels.CRM.Common.Entities.DataMiddleware;
using Gabriels.CRM.Common.Entities.Enums;
using Gabriels.CRM.Common.Logging;
using Gabriels.CRM.Common.Utilities;
using Gabriels.CRM.DataAccessLayerContracts.Base.Configuration.ElasticSearch;
using Gabriels.CRM.DataAccessLayerContracts.Configuration;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Globalization;
using System.Linq;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using Filter = Gabriels.CRM.BusinessLayer.DXService.Filter;
using Operator = Gabriels.CRM.BusinessLayer.DXService.Operator;

namespace Gabriels.CRM.BusinessLayer.DXServiceProxy
{
	public class DXServiceProxyBL : BaseBL, IDXServiceProxyBL
	{
		private static readonly Regex UsZipRegex = new Regex(@"^[0-9]{5}$",
			RegexOptions.IgnoreCase | RegexOptions.Compiled);

		private readonly IApplicationUserProvider _applicationUserProvider;
		private readonly IDXServiceProviderBL _dxServiceProvider;
		private readonly IElasticSearchConfigurationProvider _elasticSearchConfigurationProvider;
		private readonly IConfigurationDAL _configurationDAL;

		//TODO - Refactor ConfigurationManager.AppSettings usage: This needs to be moved in a Configuration Provider => see CRMListingsSqlConfigurationProvider as an example
		private static readonly int _bwsWebsiteIdStartsFrom = Convert.ToInt32(ConfigurationManager.AppSettings["BWSwebsiteIdStartsFrom"]);
        private static readonly int _gtsWebsiteIdBWS = Convert.ToInt32(ConfigurationManager.AppSettings["GtsWebsiteIdBWS"]);

        public DXServiceProxyBL(IApplicationUserProvider applicationUserProvider,
			IDXServiceProviderBL dxServiceProvider,
			IElasticSearchConfigurationProvider elasticSearchConfigurationProvider,
			IConfigurationDAL configurationDAL)
		{
			_applicationUserProvider = applicationUserProvider;
			_dxServiceProvider = dxServiceProvider;
			_elasticSearchConfigurationProvider = elasticSearchConfigurationProvider;
			_configurationDAL = configurationDAL;
		}

		public async Task<IEnumerable<LocationSuggestResult>> GetRegionsByNameWithCountAsync(string term,
			List<int> regionLevels, bool useClientIdWebsite, int maxResults = 50)
		{
			var currentUser = _applicationUserProvider.GetApplicationUser();
			var idWebsite = useClientIdWebsite ? currentUser.Website.ClientIdWebsite : currentUser.Website.IdWebsite;
			var levels = regionLevels.Select(Convert.ToByte).ToArray();

			var connectionInfo = _elasticSearchConfigurationProvider.GetConnectionDetails(ElasticSearchType.Listings);
			if (string.IsNullOrEmpty(connectionInfo.Index) || string.IsNullOrEmpty(connectionInfo.Host))
			{
				ExceptionLogger.LogInfo(new CRMException(
					$"Connection info not set: connectionInfo.Index = {connectionInfo.Index}; connectionInfo.Host = {connectionInfo.Host};"));
				return new List<LocationSuggestResult>();
			}

			var regionsByNameWithCountRequest = new RegionsByNameWithCountRequest
			{
				SearchTerm = term,
				SrLevels = levels,
				MaxResultsNumber = maxResults,
				Offset = 0,
				WithCountRequestData = await GetWithCountRequestData(idWebsite, connectionInfo, currentUser),
				OverrideContext = GetOverrideContext(currentUser.CurrentContext.IdAccountGroup,
					idWebsite, currentUser.PortNumber)
			};

			try
			{
				var dxServiceClient = await _dxServiceProvider.GetDXServiceInstanceAsync();
				var response = await dxServiceClient.GetRegionsByNameWithCountAsync(regionsByNameWithCountRequest);

				if (response?.Result != null && response.Diagnostics.Success)
				{
					return GetLocationsSuggestResultFromRenoRegionAsync(response.Result.Select(r => r.Region));
				}

				var message = "The response from DX service for GetRegionsByNameWithCountAsync is " +
				              (response != null
					              ? !response.Diagnostics.Success
						              ? $"unsuccessful: UnsuccessfulReason = {response.Diagnostics.UnsuccessfulReason}"
						              : "empty"
					              : "null");
				ExceptionLogger.LogInfo(new CRMException(message));

				return new List<LocationSuggestResult>();
			}
			catch (Exception ex)
			{
				ExceptionLogger.LogException(new CRMException(
					$"DX service for GetRegionsByNameWithCountAsync exception: message = {ex.Message}", ex));
				return new List<LocationSuggestResult>();
			}
		}

		public async Task<IEnumerable<LocationSuggestResult>> GetRegionsByLevelWithCountAsync(int idAccountGroup,
			int regionLevel, bool useClientIdWebsite, int maxResults = 50)
		{
			var level = Convert.ToByte(regionLevel);

			var currentUser = _applicationUserProvider.GetApplicationUser();
			var idWebsite = useClientIdWebsite ? currentUser.Website.ClientIdWebsite : currentUser.Website.IdWebsite;

			var connectionInfo = _elasticSearchConfigurationProvider.GetConnectionDetails(ElasticSearchType.Listings);
			if (string.IsNullOrEmpty(connectionInfo.Index) || string.IsNullOrEmpty(connectionInfo.Host))
			{
				ExceptionLogger.LogInfo(new CRMException(
					$"Connection info not set: connectionInfo.Index = {connectionInfo.Index}; connectionInfo.Host = {connectionInfo.Host};"));
				return new List<LocationSuggestResult>();
			}

			var regionsByLevelWithCountRequest = new RegionsByLevelWithCountRequest
			{
				SrLevel = level,
				MaxResultsNumber = maxResults,
				Offset = 0,
				WithCountRequestData = await GetWithCountRequestData(idWebsite, connectionInfo, currentUser),
				OverrideContext = GetOverrideContext(currentUser.CurrentContext.IdAccountGroup,
					idWebsite, currentUser.PortNumber)
			};

			try
			{
				var dxServiceClient = await _dxServiceProvider.GetDXServiceInstanceAsync();
				var response = await dxServiceClient.GetRegionsByLevelWithCountAsync(regionsByLevelWithCountRequest);

				return (response?.Result) != null && response.Diagnostics.Success
					? GetLocationsSuggestResultFromRenoRegionAsync(response.Result.Select(r => r.Region))
					: new List<LocationSuggestResult>();
			}
			catch (Exception ex)
			{
				ExceptionLogger.LogException(new CRMException(
					$"DX service for GetRegionsByLevelWithCountAsync exception: message = {ex.Message}", ex));
				return new List<LocationSuggestResult>();
			}
		}

		public async Task<IEnumerable<LocationSuggestResult>> GetRegionsByParentIdAndSrLevel(decimal parentId,
			int childrenRegionLevel, bool useClientIdWebsite, int maxResults = 1000, bool suggestFullName = true)
		{
			var level = Convert.ToByte(childrenRegionLevel);

			var currentUser = _applicationUserProvider.GetApplicationUser();
			var idWebsite = useClientIdWebsite ? currentUser.Website.ClientIdWebsite : currentUser.Website.IdWebsite;

			var connectionInfo = _elasticSearchConfigurationProvider.GetConnectionDetails(ElasticSearchType.Listings);
			if (string.IsNullOrEmpty(connectionInfo.Index) || string.IsNullOrEmpty(connectionInfo.Host))
			{
				ExceptionLogger.LogInfo(new CRMException(
					$"Connection info not set: connectionInfo.Index = {connectionInfo.Index}; connectionInfo.Host = {connectionInfo.Host};"));
				return new List<LocationSuggestResult>();
			}

			var regionsByParentIdAndSrLevelRequest = new RegionsByParentIdAndSrLevelRequest
			{
				ParentId = parentId,
				ChildrenSrLevel = level,
				MaxResultsNumber = maxResults,
				Offset = 0,
				OverrideContext = GetOverrideContext(currentUser.CurrentContext.IdAccountGroup,
					idWebsite, currentUser.PortNumber)
			};

			try
			{
				var dxServiceClient = await _dxServiceProvider.GetDXServiceInstanceAsync();
				var response = dxServiceClient.GetRegionsByParentIdAndSrLevelAsync(regionsByParentIdAndSrLevelRequest);

				return (response?.Result) != null && response.Result.Diagnostics.Success
					? GetLocationsSuggestResultFromRenoRegionAsync(response.Result.Result, suggestFullName)
					: new List<LocationSuggestResult>();
			}
			catch (Exception ex)
			{
				ExceptionLogger.LogException(new CRMException(
					$"DX service for GetRegionsByParentIdAndSrLevel exception: message = {ex.Message}", ex));
				return new List<LocationSuggestResult>();
			}
		}

		public async Task<IEnumerable<LocationSuggestResult>> GetRegionsByNameAsync(string term, List<int> regionLevels,
			bool useClientIdWebsite, int maxResults = 50, bool suggestFullName = true)
		{
			var currentUser = _applicationUserProvider.GetApplicationUser();
			var idWebsite = (useClientIdWebsite
				? currentUser?.Website?.ClientIdWebsite
				: currentUser?.Website?.IdWebsite) ?? 0;
			var levels = regionLevels.Select(Convert.ToByte).ToArray();
			var regionsByNameRequest = new RegionsByNameRequest
			{
				SearchTerm = term,
				SrLevels = levels,
				MaxResultsNumber = maxResults,
				OverrideContext = GetOverrideContext(currentUser?.CurrentContext?.IdAccountGroup ?? 0,
					idWebsite, currentUser?.PortNumber ?? 0)
			};

			try
			{
				var dxServiceClient = await _dxServiceProvider.GetDXServiceInstanceAsync();
				var response = await dxServiceClient.GetRegionsByNameAsync(regionsByNameRequest);

				return (response?.Result) != null && response.Diagnostics.Success
					? GetLocationsSuggestResultFromRenoRegionAsync(response.Result, suggestFullName)
					: new List<LocationSuggestResult>();
			}
			catch (Exception ex)
			{
				ExceptionLogger.LogException(new CRMException(
					$"DX service for GetRegionsByNameAsync exception: message = {ex.Message}", ex));
				return new List<LocationSuggestResult>();
			}
		}

		public async Task<IEnumerable<RenoRegion>> GetRegionsByRegionIdsAsync(IEnumerable<decimal> regionIds)
		{
			var ids = regionIds as decimal[] ?? regionIds.ToArray();
			if (!ids.Any())
			{
				return new List<RenoRegion>();
			}

			var currentUser = _applicationUserProvider.GetApplicationUser();
			var idWebsite = currentUser.Website.IdWebsite;

			var request = new RegionsByRegionIdsRequest
			{
				RegionIds = ids,
				OverrideContext = GetOverrideContext(currentUser.CurrentContext.IdAccountGroup,
					idWebsite, currentUser.PortNumber)
			};

			try
			{
				var dxServiceClient = await _dxServiceProvider.GetDXServiceInstanceAsync();
				var response = await dxServiceClient.GetRegionsByRegionIdsAsync(request);

				return (response?.Result) != null && response.Diagnostics.Success
					? (IEnumerable<RenoRegion>)response.Result.Where(r => r != null).ToList()
					: new List<RenoRegion>();
			}
			catch (Exception ex)
			{
				ExceptionLogger.LogException(new CRMException(
					$"DX service for GetRegionsByRegionIdsAsync exception: message = {ex.Message}", ex));
				return new List<RenoRegion>();
			}
		}

		/// <summary>
		/// return first Region from DX by IdRegion
		/// </summary>
		/// <param name="idRegion"></param>
		/// <returns></returns>
		public async Task<IEnumerable<LocationSuggestResult>> GetRegionsByRegionIdAsync(decimal idRegion)
			=> idRegion > 0
				? GetLocationsSuggestResultFromRenoRegionAsync(await GetRegionsByRegionIdsAsync(new[] { idRegion }))
				: null;

		/// <summary>
		/// return first Region from DX by IdRegion
		/// </summary>
		/// <param name="idRegion"></param>
		/// <returns></returns>
		public async Task<LocationSuggestResult> GetFirstRegionByRegionIdAsync(decimal idRegion)
			=> idRegion > 0
				? (await GetRegionsByRegionIdAsync(idRegion)).FirstOrDefault()
				: null;

		public async Task<IEnumerable<LocationSuggestResult>> GetRegionsBySeoPathsAsync(
			IEnumerable<string> regionSeoPaths)
		{
			var seoPaths = regionSeoPaths as string[] ?? regionSeoPaths.ToArray();
			if (!seoPaths.Any())
			{
				return new List<LocationSuggestResult>();
			}

			var currentUser = _applicationUserProvider.GetApplicationUser();
			var idWebsite = currentUser.Website.IdWebsite;

			var request = new RegionsBySeoPathsRequest
			{
				SeoPaths = seoPaths,
				OverrideContext = GetOverrideContext(currentUser.CurrentContext.IdAccountGroup,
					idWebsite, currentUser.PortNumber)
			};

			try
			{
				var dxServiceClient = await _dxServiceProvider.GetDXServiceInstanceAsync();
				var response = await dxServiceClient.GetRegionsBySeoPathsAsync(request);

				return (response?.Result) != null && response.Diagnostics.Success
					? GetLocationsSuggestResultFromRenoRegionAsync(response.Result)
					: new List<LocationSuggestResult>();
			}
			catch (Exception ex)
			{
				ExceptionLogger.LogException(new CRMException(
					$"DX service for GetRegionsBySeoPathsAsync exception: message = {ex.Message}", ex));
				return new List<LocationSuggestResult>();
			}
		}

		/// <summary>
		/// return all Regions from DX by SeoPath
		/// </summary>
		/// <param name="seoPath"></param>
		/// <returns></returns>
		public async Task<IEnumerable<LocationSuggestResult>> GetRegionsBySeoPathsAsync(string seoPath)
			=> !string.IsNullOrWhiteSpace(seoPath)
				? await GetRegionsBySeoPathsAsync(new[] { seoPath })
				: null;

		/// <summary>
		/// return first Region from DX by SeoPath
		/// </summary>
		/// <param name="seoPath"></param>
		/// <returns></returns>
		public async Task<LocationSuggestResult> GetFirstRegionBySeoPathsAsync(string seoPath)
			=> !string.IsNullOrWhiteSpace(seoPath)
				? (await GetRegionsBySeoPathsAsync(seoPath)).FirstOrDefault()
				: null;

		public async Task<IEnumerable<LocationSuggestResult>> GetRegionsByZipAsync(string zip, bool useClientIdWebsite)
		{
			var currentUser = _applicationUserProvider.GetApplicationUser();
			var idWebsite = useClientIdWebsite ? currentUser.Website.ClientIdWebsite : currentUser.Website.IdWebsite;

			var zipsByNameRequest = new ZipsByNamesRequest
			{
				ZipNames = new[] { zip },
				OverrideContext = GetOverrideContext(currentUser.CurrentContext.IdAccountGroup,
					idWebsite, currentUser.PortNumber)
			};

			try
			{
				var dxServiceClient = await _dxServiceProvider.GetDXServiceInstanceAsync();
				var response = await dxServiceClient.GetZipsByNamesAsync(zipsByNameRequest);

				return (response?.Result) != null && response.Diagnostics.Success
					? GetLocationsSuggestResultFromRenoRegionAsync(response.Result)
					: new List<LocationSuggestResult>();
			}
			catch (Exception ex)
			{
				ExceptionLogger.LogException(new CRMException(
					$"DX service for GetZipsByNameAsync exception: message = {ex.Message}", ex));
				return new List<LocationSuggestResult>();
			}
		}

		public IEnumerable<LocationSuggestResult> GetLocationsSuggestResultFromRenoRegionAsync(
			IEnumerable<RenoRegion> regions, bool suggestFullName = true)
			=> (from region in regions.Where(r => r != null)
				let location = GetLocationFromRegion(region, suggestFullName)
				select new LocationSuggestResult
				{
					SuggestFull = location.Item2,
					IdRegionsFull = location.Item1,
					IdRegion = region.Id,
					Neighborhood = region.SRLevel.Equals(Convert.ToDouble(RegionLevels.Neighborhood))
						? region.Name
						: null,
					City = region.City,
					State = region.State,
					StateAbbreviation = region.StateAbbreviation,
					Country = region.Country,
					CountryAbbreviation = region.CountryAbbreviation,
					Zip = region.SRLevel.Equals(Convert.ToDouble(RegionLevels.Zip)) ? region.Name : null,
					SeoPath = region.SEOPath,
					Url = region.SEOPath,
					SRLevel = region.SRLevel,
					RegionName = region.Name
				}).ToList();

		public async Task<IEnumerable<LocationSuggestResult>> GetLocationSuggestResultAsync(string keyword,
			bool suggestWithCount, string levels, bool useClientIdWebsite = false, string parentId = null,
			bool isGrouping = false)
		{
			if (!string.IsNullOrEmpty(parentId))
			{
				var result = await GetRegionsByParentIdAndSrLevel(Convert.ToDecimal(parentId),
                    Convert.ToInt32(levels), useClientIdWebsite);
                return result.Where(x => x.RegionName.ToLower().Contains(keyword.ToLower()));

            }

			var regionLevels = new List<int>();
			var maxResults = 50;
			if (!string.IsNullOrEmpty(levels))
			{
				int i;
				regionLevels.AddRange(levels.Split(',')
					.Select(level => int.TryParse(level, out i) ? i : -1)
					.Where(level => Enum.IsDefined(typeof(RegionLevels), level)));
			}
			else
			{
				regionLevels.AddRange(new List<int>
				{
					(int)RegionLevels.Country,
					(int)RegionLevels.State,
					(int)RegionLevels.City,
					(int)RegionLevels.Neighborhood
				});

				if (isGrouping)
				{
					regionLevels.Add((int)RegionLevels.StateGroup);
					regionLevels.Add((int)RegionLevels.Zip);
					regionLevels.Add((int)RegionLevels.County);
					maxResults = 1500;
				}
			}

			return regionLevels.Contains((int)RegionLevels.Zip) &&
			       UsZipRegex.IsMatch(keyword)
				? await GetRegionsByZipAsync(keyword, useClientIdWebsite)
				: suggestWithCount
					? await GetRegionsByNameWithCountAsync(keyword, regionLevels, useClientIdWebsite, maxResults)
					: await GetRegionsByNameAsync(keyword, regionLevels, useClientIdWebsite, maxResults);
		}

		private static Tuple<string, string> GetLocationFromRegion(RenoRegion region, bool suggestFullName = true)
		{
			var locationIdRegionsFull = region.SRLevel.Equals(Convert.ToDouble(RegionLevels.Zip))
				? region.Name
				: region.Id.ToString(CultureInfo.InvariantCulture);
			var locationName = region.Name;

			if (region.SRLevel.Equals(Convert.ToDouble(RegionLevels.Neighborhood)) ||
			    region.SRLevel.Equals(Convert.ToDouble(RegionLevels.Zip)))
			{
				locationIdRegionsFull = $"{region.CityRegionId}/{locationIdRegionsFull}";
				locationName = suggestFullName ? $"{locationName}, {region.City}" : locationName;
			}

			if (region.SRLevel > Convert.ToDouble(RegionLevels.State))
			{
				locationIdRegionsFull = $"{region.StateRegionId}/{locationIdRegionsFull}";
				locationName = suggestFullName ? $"{locationName}, {region.StateAbbreviation}" : locationName;
			}

			if (region.SRLevel > Convert.ToDouble(RegionLevels.Country))
			{
				locationIdRegionsFull = $"{region.CountryRegionId}/{locationIdRegionsFull}";
				locationName = suggestFullName ? $"{locationName}, {region.CountryAbbreviation}" : locationName;
			}

			return new Tuple<string, string>(locationIdRegionsFull, locationName);
		}

		private static OverrideContext GetOverrideContext(int idAccountGroup, int idWebsite, int portNumber)
			=> new OverrideContext
			{
				IdAccountGroup = idAccountGroup >= _bwsWebsiteIdStartsFrom ? Convert.ToUInt16(_gtsWebsiteIdBWS) : Convert.ToUInt16(idAccountGroup),
				IdLanguage = 1,
				IdWebsite = idWebsite >= _bwsWebsiteIdStartsFrom ? Convert.ToUInt16(_gtsWebsiteIdBWS) : Convert.ToUInt16(idWebsite),
				PortNumber = Convert.ToUInt16(portNumber)
			};

		private async Task<WithCountRequestData> GetWithCountRequestData(int idWebsite,
			ConnectionDetails connectionInfo, ApplicationUser currentUser)
		{
			var customSiteVariables = await _configurationDAL.GetCustomSiteVariablesAsync(idWebsite);
			int serviceClientId;
			int glsWLevel;

			return new WithCountRequestData
			{
				IdWebsite = idWebsite >= _bwsWebsiteIdStartsFrom ? Convert.ToUInt16(_gtsWebsiteIdBWS) : Convert.ToUInt16(idWebsite),
                Channel = "sales",
				ConnectionInfo = new WithCountRequestConnectionInfo
				{
					Host = connectionInfo.Host,
					Index = connectionInfo.Index
                },
				Client = new WithCountRequestClient
				{

					AccountGroupId = currentUser.CurrentContext.IdAccountGroup >= _bwsWebsiteIdStartsFrom ? _gtsWebsiteIdBWS : currentUser.CurrentContext.IdAccountGroup,
					ServiceClientId = int.TryParse(customSiteVariables?.ServiceClientId, out serviceClientId)
						? serviceClientId
						: idWebsite,
					BackfillClientIds = customSiteVariables?.ListingsBackfillProviderClientIds,
					GlsIdClient = !string.IsNullOrEmpty(customSiteVariables?.GLS_IdClient)
						? customSiteVariables?.GLS_IdClient
						: null,
					GlsWLevel = !string.IsNullOrEmpty(customSiteVariables?.GLS_WLevel) &&
					            int.TryParse(customSiteVariables.GLS_WLevel, out glsWLevel) && glsWLevel > 0
						? glsWLevel
						: -1
				},
				Filters = new FiltersWithKeyContainer
				{
					FilterGroupsContainers = new[]
					{
						new FilterGroupsListContainer
						{
							Groups = new[] { new FilterGroup { Operator = Operator.Or, Filters = new Filter[] { } } }
						}
					},
					UniqueKey = string.Empty
				}
			};
		}

		public LocationSuggestResultGrouping GetLocationSuggestResultGroupedOnRegionLevels(
			IEnumerable<LocationSuggestResult> results, List<ListingQuickSearch> listings, string keyword)
		{
			var locationSuggestResults = results.ToList();
			return new LocationSuggestResultGrouping
			{
				Neighborhoods = locationSuggestResults.Where(r => r.SRLevel.Equals(
					Convert.ToDouble(RegionLevels.Neighborhood))).ToList(),
				Cities = locationSuggestResults.Where(r => r.SRLevel.Equals(
					Convert.ToDouble(RegionLevels.City))).ToList(),
				States = locationSuggestResults.Where(r => r.SRLevel.Equals(
					Convert.ToDouble(RegionLevels.State))).ToList(),
				Counties = locationSuggestResults.Where(r => r.SRLevel.Equals(
					Convert.ToDouble(RegionLevels.County))).ToList(),
				Regions = locationSuggestResults.Where(r => r.SRLevel.Equals(
					Convert.ToDouble(RegionLevels.StateGroup))).ToList(),
				Zipcode = locationSuggestResults.Where(r => r.SRLevel.Equals(
					Convert.ToDouble(RegionLevels.Zip))).ToList(),
				Address = listings.Where(
					r => (r.Address ?? "").IndexOf(keyword, StringComparison.OrdinalIgnoreCase) > -1 || (r.AddressDisplay ?? "").IndexOf(keyword, StringComparison.OrdinalIgnoreCase) > -1),
				ListingID = listings.Where(
						r => r.IdListing.IndexOf(keyword, StringComparison.OrdinalIgnoreCase) > -1 || (r.IdMLS ?? "").IndexOf(keyword, StringComparison.OrdinalIgnoreCase) > -1 || (r.IdWeb ?? "").IndexOf(keyword, StringComparison.OrdinalIgnoreCase) > -1)
			};
		}

		public IEnumerable<ListingQuickSearch> GetListingQuickSearchResultFromListings(IEnumerable<ListingES> listings)
			=> listings.Select(listing => new ListingQuickSearch()
			{
				AddrCity = listing.AddrCity,
				AddrStateAbbr = listing.AddrStateAbbr,
				Address = listing.Address,
				AddrZip = listing.AddrZip,
				AddressDisplay = listing.AddressDisplay,
				AddrCountry = listing.AddrCountry,
				IdListing = listing.IdListing,
				IdMLS = listing.IdMLS,
				IdWeb = listing.IdWeb,
				Price = listing.Price,
				PropertyThumbnailEncoded = listing.PropertyThumbnailEncoded,
			});
	}
}
