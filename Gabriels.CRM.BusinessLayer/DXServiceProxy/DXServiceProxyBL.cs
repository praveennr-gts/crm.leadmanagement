using System;
using System.Collections.Generic;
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

			if (recordType == null || recordType.Count() == 0)
				recordType = new string[] { "Listing", "Recent Sales" };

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
						FilterGroupsContainers = new FilterGroupsListContainer[]
						{
							new FilterGroupsListContainer
							{
								Groups = new FilterGroup[]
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
				OverrideContext = GetOverrideContext(connectionInfo.Port)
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

		public async Task<IEnumerable<LocationSuggestResult>> GetRegionsByNameAsync(string term, List<int> regionLevels, int maxResults = 50)
		{
			var currentUser = _applicationUserProvider.GetApplicationUser();
			var levels = regionLevels.Select(Convert.ToByte).ToArray();

			var regionsByNameRequest = new RegionsByNameRequest
			{
				SearchTerm = term,
				SrLevels = levels,
				MaxResultsNumber = maxResults,
				OverrideContext = new OverrideContext
				{
					IdAccountGroup = Convert.ToUInt16(currentUser.IdAccountGroup),
					IdLanguage = 1,
					IdWebsite = Convert.ToUInt16(currentUser.Website.ClientIdWebsite),
				}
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
			var connectionInfo = await _endecaConfigurationProvider.GetConnectionInfoAsync(currentUser.Website.IdWebsite, PipelineType.ActiveListings);

			if (connectionInfo == null)
				return new List<RenoRegion>();

			var request = new RegionsByRegionIdsRequest
			{
				RegionIds = regionIds.ToArray(),
				OverrideContext = GetOverrideContext(connectionInfo.Port)
			};

			var dxServiceClient = await _dxServiceProvider.GetDXServiceInstanceAsync();

			var response = await dxServiceClient.GetRegionsByRegionIdsAsync(request);

			return response.Diagnostics.Success ? response.Result.ToList() : new List<RenoRegion>();
		}

		public async Task<IEnumerable<RenoRegion>> GetRegionsBySeoPathsAsync(IEnumerable<string> regionSeoPaths)
		{
			if (regionSeoPaths == null || !regionSeoPaths.Any()) return new List<RenoRegion>();

			var currentUser = _applicationUserProvider.GetApplicationUser();
			var connectionInfo = await _endecaConfigurationProvider.GetConnectionInfoAsync(currentUser.Website.IdWebsite, PipelineType.ActiveListings);

			if (connectionInfo == null)
				return new List<RenoRegion>();

			var request = new RegionsBySeoPathsRequest
			{
				SeoPaths = regionSeoPaths.ToArray(),
				OverrideContext = GetOverrideContext(connectionInfo.Port)
			};

			var dxServiceClient = await _dxServiceProvider.GetDXServiceInstanceAsync();

			var response = await dxServiceClient.GetRegionsBySeoPathsAsync(request);

			return response.Diagnostics.Success ? response.Result.ToList() : new List<RenoRegion>();
		}

		public async Task<IEnumerable<LocationSuggestResult>> GetRegionsByZipAsync(string zip)
		{
			var currentUser = _applicationUserProvider.GetApplicationUser();

			var zipsByNameRequest = new ZipsByNamesRequest
			{
				ZipNames = new[] { zip },
				OverrideContext = new OverrideContext
				{
					IdAccountGroup = Convert.ToUInt16(currentUser.IdAccountGroup),
					IdLanguage = 1,
					IdWebsite = Convert.ToUInt16(currentUser.Website.ClientIdWebsite),
				}
			};

			var dxServiceClient = await _dxServiceProvider.GetDXServiceInstanceAsync();
			var zipsByNameResponse = await dxServiceClient.GetZipsByNamesAsync(zipsByNameRequest);

			return zipsByNameResponse.Diagnostics.Success == false
					? new List<LocationSuggestResult>()
					: GetLocationsSuggestResultFromRenoRegion(zipsByNameResponse.Result);
		}

		public async Task<IEnumerable<string>> GetSearchFilters(int idAccountGroup, int idWebsite)
		{
			//var connectionInfo = await _endecaConfigurationProvider.GetConnectionInfoAsync(idWebsite, PipelineType.ActiveListings);

			var dimensions = new List<string>
			{
				"PropertyType",
				"Channel",
				"LifeStyle",
				"Open_House",
				"DataSourceType",
				"PetPolicy",
				"Areas",
				"Parking",
				"Lot_Acreage"
			};
			var dimensionsNames = dimensions.Select(d => new NameWithParentName { Name = d }).ToArray();

			var dimensionsByNamesAndParentNamesRequest = new DimensionsByNamesAndParentNamesRequest
			{
				NamesAndParentNames = dimensionsNames,
				OverrideContext = new OverrideContext
				{
					IdAccountGroup = Convert.ToUInt16(idAccountGroup),
					IdLanguage = 1,
					IdWebsite = Convert.ToUInt16(idWebsite),
					//PortNumber = connectionInfo.Port
				}
			};

			var dxServiceClient = await _dxServiceProvider.GetDXServiceInstanceAsync();
			var f = await dxServiceClient.GetDimensionsByNamesAndParentNamesAsync(dimensionsByNamesAndParentNamesRequest);

			return new List<string>();
		}

		private static IEnumerable<LocationSuggestResult> GetLocationsSuggestResultFromRenoRegion(IEnumerable<RenoRegionWithCount> regionsWithCount)
		{
			return GetLocationsSuggestResultFromRenoRegion(regionsWithCount.Select(r => r.Region)).ToList();
		}

		private static IEnumerable<LocationSuggestResult> GetLocationsSuggestResultFromRenoRegion(IEnumerable<RenoRegion> regions)
		{
			return (from region in regions
					let locationName = GetLocationNameFromRegion(region)
					select new LocationSuggestResult
					{
						SuggestFull = locationName,
						DimValId = region.EndecaId,
						IdRegion = region.Id
					}).ToList();
		}

		private static string GetLocationNameFromRegion(RenoRegion region)
		{
			var locationName = region.Name;

			if (region.SRLevel.Equals(Convert.ToDouble(EndecaRegionLevels.Neighborhood)) || region.SRLevel.Equals(Convert.ToDouble(EndecaRegionLevels.Zip)))
				locationName = locationName + ", " + region.City;

			if (region.SRLevel > Convert.ToDouble(EndecaRegionLevels.State))
				locationName = locationName + ", " + region.StateAbbreviation;

			if (region.SRLevel > Convert.ToDouble(EndecaRegionLevels.Country))
				locationName = locationName + ", " + region.CountryAbbreviation;

			return locationName;
		}

		private OverrideContext GetOverrideContext(ushort port)
		{
			var currentUser = _applicationUserProvider.GetApplicationUser();

			return new OverrideContext
			{
				IdAccountGroup = Convert.ToUInt16(currentUser.IdAccountGroup),
				IdLanguage = 1,
				IdWebsite = Convert.ToUInt16(currentUser.Website.ClientIdWebsite),
				PortNumber = port
			};
		}
	}
}