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

		public async Task<IEnumerable<LocationSuggestResult>> GetRegionsByNameWithCountAsync(String term, String channel, List<Int32> regionLevels, int maxResults = 50)
		{
			var currentUser = _applicationUserProvider.GetApplicationUser();
			var idWebsite = currentUser.Website.IdWebsite;
			var levels = regionLevels.Select(Convert.ToByte).ToArray();

			var connectionInfo = await _endecaConfigurationProvider.GetConnectionInfoAsync(idWebsite, PipelineType.ActiveListings);
			if (connectionInfo == null)
				return new List<LocationSuggestResult>();

			var pipeline = new Pipeline
			{
				EndecaHost = connectionInfo.Host,
				EndecaPort = connectionInfo.Port
			};

			var regionsByNameWithCountRequest = new RegionsByNameWithCountRequest
			{
				SearchTerm = term,
				SrLevels = levels,
				MaxResultsNumber = maxResults,
				WithCountRequestData = new WithCountRequestData
				{
					IdWebsite = Convert.ToUInt16(idWebsite),
					Pipeline = pipeline,
					Channel = channel,
					AdminEndecaData = new AdminEndecaData { ServiceClientId = idWebsite }
				},
				OverrideContext = await GetOverrideContextAsync(connectionInfo.Port)
			};

			var dxServiceClient = await _dxServiceProvider.GetDXServiceInstanceAsync();
			var regionsByNameWithCountResponse = await dxServiceClient.GetRegionsByNameWithCountAsync(regionsByNameWithCountRequest);

			return regionsByNameWithCountResponse.Success == false
					? new List<LocationSuggestResult>()
					: GetLocationsSuggestResultFromRenoRegion(regionsByNameWithCountResponse.Result);
		}

		public async Task<IEnumerable<LocationSuggestResult>> GetRegionsByNameAsync(String term, List<Int32> regionLevels, int maxResults = 50)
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
					IdWebsite = Convert.ToUInt16(currentUser.Website.IdWebsite),
				}
			};

			var dxServiceClient = await _dxServiceProvider.GetDXServiceInstanceAsync();
			var regionsByNameResponse = await dxServiceClient.GetRegionsByNameAsync(regionsByNameRequest);

			return regionsByNameResponse.Success == false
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
				OverrideContext = await GetOverrideContextAsync(connectionInfo.Port)
			};

			var dxServiceClient = await _dxServiceProvider.GetDXServiceInstanceAsync();

			var response = await dxServiceClient.GetRegionsByRegionIdsAsync(request);

			return response.Success ? response.Result.ToList() : new List<RenoRegion>();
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
				OverrideContext = await GetOverrideContextAsync(connectionInfo.Port)
			};

			var dxServiceClient = await _dxServiceProvider.GetDXServiceInstanceAsync();

			var response = await dxServiceClient.GetRegionsBySeoPathsAsync(request);

			return response.Success ? response.Result.ToList() : new List<RenoRegion>();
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
					IdWebsite = Convert.ToUInt16(currentUser.Website.IdWebsite),
				}				
			};

			var dxServiceClient = await _dxServiceProvider.GetDXServiceInstanceAsync();
			var zipsByNameResponse = await dxServiceClient.GetZipsByNamesAsync(zipsByNameRequest);

			return zipsByNameResponse.Success == false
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
				let locationName = GetLocationNameFromRegion(region)
				select new LocationSuggestResult
				{
					SuggestFull = locationName, DimValId = region.EndecaId, IdRegion = region.Id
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

		private async Task<OverrideContext> GetOverrideContextAsync(UInt16 port)
		{
			var currentUser = _applicationUserProvider.GetApplicationUser();

			return new OverrideContext
			{
				IdAccountGroup = Convert.ToUInt16(currentUser.IdAccountGroup),
				IdLanguage = 1,
				IdWebsite = Convert.ToUInt16(currentUser.Website.IdWebsite),
				PortNumber = port
			};
		}
	}


}
