using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Threading.Tasks;
using Gabriels.CRM.BusinessLayer.Base;
using Gabriels.CRM.BusinessLayer.ConfigurationProviders.Endeca;
using Gabriels.CRM.BusinessLayer.DXService;
using Gabriels.CRM.BusinessLayer.Entities.DX;
using Gabriels.CRM.BusinessLayer.Entities.Enums;
using Gabriels.CRM.Common.Authorization;
using Gabriels.CRM.Common.Utilities;

namespace Gabriels.CRM.BusinessLayer.DXServiceProxy
{
	public class DXServiceProxyBL : BaseBL, IDXServiceProxyBL
	{
		private readonly IApplicationUserProvider _applicationUserProvider;
		private readonly IDXServiceProviderBL _dxServiceProvider;
		private readonly IEndecaConfigurationProvider _endecaConfigurationProvider;


		public DXServiceProxyBL(IApplicationUserProvider applicationUserProvider, IDXServiceProviderBL dxServiceProvider, IEndecaConfigurationProvider endecaConfigurationProvider)
		{
			_applicationUserProvider = applicationUserProvider;
			_dxServiceProvider = dxServiceProvider;
			_endecaConfigurationProvider = endecaConfigurationProvider;
		}

		public async Task<IEnumerable<LocationSuggestResult>> GetRegionsByNameWithCountAsync(string term, string channel, List<int> regionLevels, IEnumerable<string> recordType = null, int maxResults = 50)
		{
			var currentUser = _applicationUserProvider.GetApplicationUser();
			var idWebsite = currentUser.Website.ClientIdWebsite;
			var levels = regionLevels.Select(Convert.ToByte).ToArray();

			var connectionInfo = await _endecaConfigurationProvider.GetConnectionInfoAsync(idWebsite, PipelineType.ActiveListings);
			if (connectionInfo == null)
				return new List<LocationSuggestResult>();

			if (recordType == null || !recordType.Any())
				recordType = new[] { "Listing", "Recent Sales" };

			var regionsByNameWithCountRequest = new RegionsByNameWithCountRequest
			{
				SearchTerm = term,
				SrLevels = levels,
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
						Index = string.Empty
					},
					Client = new WithCountRequestClient
					{
						ServiceClientId = idWebsite,
						AccountGroupId = currentUser.IdAccountGroup,
						GlsIdClient = -1,
						GlsWLevel = -1,
						RegionsDataSource = RegionsDataSource.AllMappedLocations
					},
					DataSource = WithCountRequestDataSource.Endeca,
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
										Filters = recordType.Select(type => new Filter { Predicate = Predicate.Dimension, Key = "Record_Type",  Value = type }).ToArray()
									}
								}
							}
						},
						UniqueKey = "Record_Type_Dimension_UniqueKey"
					}
				},
				OverrideContext = GetOverrideContext(currentUser.IdAccountGroup, idWebsite, connectionInfo.Port)
			};
			try
			{
				var dxServiceClient = await _dxServiceProvider.GetDXServiceInstanceAsync();
				var regionsByNameWithCountResponse = await dxServiceClient.GetRegionsByNameWithCountAsync(regionsByNameWithCountRequest);

				return regionsByNameWithCountResponse.Diagnostics.Success == false
						? new List<LocationSuggestResult>()
						: GetLocationsSuggestResultFromRenoRegion(regionsByNameWithCountResponse.Result);
			}
			catch (Exception ex)
			{
				return new List<LocationSuggestResult>();
			}
		}

		public async Task<IEnumerable<LocationSuggestResult>> GetRegionsByLevelWithCountAsync(int idAccountGroup, int idWebsite, int regionLevel, string channel = "", string recordType = "Listing", int maxResults = 500)
		{
			var level = Convert.ToByte(regionLevel);

			var connectionInfo = await _endecaConfigurationProvider.GetConnectionInfoAsync(idWebsite, PipelineType.ActiveListings);
			if (connectionInfo == null)
				return new List<LocationSuggestResult>();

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
						Index = string.Empty
					},
					Client = new WithCountRequestClient
					{
						ServiceClientId = idWebsite,
						AccountGroupId = idAccountGroup,
						GlsIdClient = -1,
						GlsWLevel = -1,
						RegionsDataSource = RegionsDataSource.AllMappedLocations
					},
					DataSource = WithCountRequestDataSource.Endeca,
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
				var regionsByLevelWithCountResponse = await dxServiceClient.GetRegionsByLevelWithCountAsync(regionsByLevelWithCountRequest);

				return regionsByLevelWithCountResponse.Diagnostics.Success == false
						? new List<LocationSuggestResult>()
						: GetLocationsSuggestResultFromRenoRegion(regionsByLevelWithCountResponse.Result);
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

			var connectionInfo = await _endecaConfigurationProvider.GetConnectionInfoAsync(idWebsite, PipelineType.ActiveListings);
			if (connectionInfo == null)
				return new List<LocationSuggestResult>();

			var regionsByNameRequest = new RegionsByNameRequest
			{
				SearchTerm = term,
				SrLevels = levels,
				MaxResultsNumber = maxResults,
				OverrideContext = GetOverrideContext(currentUser.IdAccountGroup, idWebsite, connectionInfo.Port)
			};

			var dxServiceClient = await _dxServiceProvider.GetDXServiceInstanceAsync();
			var regionsByNameResponse = await dxServiceClient.GetRegionsByNameAsync(regionsByNameRequest);

			return regionsByNameResponse.Diagnostics.Success == false
					? new List<LocationSuggestResult>()
					: GetLocationsSuggestResultFromRenoRegion(regionsByNameResponse.Result);
		}

		public async Task<IEnumerable<RenoRegion>> GetRegionsByRegionIdsAsync(IEnumerable<decimal> regionIds)
		{
			if (regionIds == null || !regionIds.Any()) return new List<RenoRegion>();

			var currentUser = _applicationUserProvider.GetApplicationUser();
			var idWebsite = currentUser.Website.ClientIdWebsite;
			var connectionInfo = await _endecaConfigurationProvider.GetConnectionInfoAsync(idWebsite, PipelineType.ActiveListings);

			if (connectionInfo == null)
				return new List<RenoRegion>();

			var request = new RegionsByRegionIdsRequest
			{
				RegionIds = regionIds.ToArray(),
				OverrideContext = GetOverrideContext(currentUser.IdAccountGroup, idWebsite, connectionInfo.Port)
			};

			var dxServiceClient = await _dxServiceProvider.GetDXServiceInstanceAsync();

			var response = await dxServiceClient.GetRegionsByRegionIdsAsync(request);

			return response.Diagnostics.Success ? response.Result.ToList() : new List<RenoRegion>();
		}

		public async Task<IEnumerable<LocationSuggestResult>> GetRegionsBySeoPathsAsync(IEnumerable<string> regionSeoPaths)
		{
			if (regionSeoPaths == null || !regionSeoPaths.Any()) return new List<LocationSuggestResult>();

			var currentUser = _applicationUserProvider.GetApplicationUser();
			var idWebsite = currentUser.Website.ClientIdWebsite;
			var connectionInfo = await _endecaConfigurationProvider.GetConnectionInfoAsync(idWebsite, PipelineType.ActiveListings);

			if (connectionInfo == null)
				return new List<LocationSuggestResult>();

			var request = new RegionsBySeoPathsRequest
			{
				SeoPaths = regionSeoPaths.ToArray(),
				OverrideContext = GetOverrideContext(currentUser.IdAccountGroup, idWebsite, connectionInfo.Port)
			};

			var dxServiceClient = await _dxServiceProvider.GetDXServiceInstanceAsync();

			var response = await dxServiceClient.GetRegionsBySeoPathsAsync(request);

			return response.Diagnostics.Success
				? GetLocationsSuggestResultFromRenoRegion(response.Result)
				: new List<LocationSuggestResult>();
		}

		public async Task<IEnumerable<LocationSuggestResult>> GetRegionsByZipAsync(string zip)
		{
			var currentUser = _applicationUserProvider.GetApplicationUser();
			var idWebsite = currentUser.Website.ClientIdWebsite;
			var connectionInfo = await _endecaConfigurationProvider.GetConnectionInfoAsync(idWebsite, PipelineType.ActiveListings);

			var zipsByNameRequest = new ZipsByNamesRequest
			{
				ZipNames = new[] { zip },
				OverrideContext = GetOverrideContext(currentUser.IdAccountGroup, idWebsite, connectionInfo.Port)
			};

			var dxServiceClient = await _dxServiceProvider.GetDXServiceInstanceAsync();
			var zipsByNameResponse = await dxServiceClient.GetZipsByNamesAsync(zipsByNameRequest);

			return zipsByNameResponse.Diagnostics.Success == false
					? new List<LocationSuggestResult>()
					: GetLocationsSuggestResultFromRenoRegion(zipsByNameResponse.Result);
		}

		private static IEnumerable<LocationSuggestResult> GetLocationsSuggestResultFromRenoRegion(IEnumerable<RenoRegionWithCount> regionsWithCount)
		{
			return GetLocationsSuggestResultFromRenoRegion(regionsWithCount.Select(r => r.Region)).ToList();
		}

		private static IEnumerable<LocationSuggestResult> GetLocationsSuggestResultFromRenoRegion(IEnumerable<RenoRegion> regions)
		{
			return (from region in regions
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
			var locationIdRegionsFull = region.SRLevel.Equals(Convert.ToDouble(EndecaRegionLevels.Zip))
				? region.Name
				: region.Id.ToString(CultureInfo.InvariantCulture);
			var locationName = region.Name;

			if (region.SRLevel.Equals(Convert.ToDouble(EndecaRegionLevels.Neighborhood)) ||
				region.SRLevel.Equals(Convert.ToDouble(EndecaRegionLevels.Zip)))
			{
				locationIdRegionsFull = region.CityRegionId + "/" + locationIdRegionsFull;
				locationName = locationName + ", " + region.City;
			}

			if (region.SRLevel > Convert.ToDouble(EndecaRegionLevels.State))
			{
				locationIdRegionsFull = region.StateRegionId + "/" + locationIdRegionsFull;
				locationName = locationName + ", " + region.StateAbbreviation;
			}

			if (region.SRLevel > Convert.ToDouble(EndecaRegionLevels.Country))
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
	}
}