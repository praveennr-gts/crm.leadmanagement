using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Gabriels.CRM.BusinessLayer.Base;
using Gabriels.CRM.BusinessLayer.DataMiddleware;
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
		private readonly IConnectionProviderBL _connectionProviderBL;


		public DXServiceProxyBL(IApplicationUserProvider applicationUserProvider, IDXServiceProviderBL dxServiceProvider, IConnectionProviderBL connectionProviderBL)
		{
			_applicationUserProvider = applicationUserProvider;
			_dxServiceProvider = dxServiceProvider;
			_connectionProviderBL = connectionProviderBL;
		}

		public async Task<IEnumerable<LocationSuggestResult>> GetLocationSuggestResult(String term, String channel, List<Int32> regionLevels, int maxResults = 50)
		{
			var currentUser = _applicationUserProvider.GetApplicationUser();
			var idWebsite = currentUser.Website.IdWebsite;
			var levels = regionLevels.Select(Convert.ToByte).ToArray();

			var connectionInfo = await _connectionProviderBL.GetConnectionInfo(idWebsite, PipelineType.ActiveListings);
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
					AdminEndecaData = new AdminEndecaData { ServiceClientId = idWebsite}
                },
				OverrideContext = new OverrideContext
				{
					IdAccountGroup =  Convert.ToUInt16(currentUser.IdAccountGroup), 
					IdLanguage = 1, 
					IdWebsite = Convert.ToUInt16(idWebsite), 
					PortNumber = pipeline.EndecaPort
				}
            };

			var dxServiceClient = await _dxServiceProvider.GetDXServiceInstance();

			var regionsByNameWithCountResponse = await dxServiceClient.GetRegionsByNameWithCountAsync(regionsByNameWithCountRequest);

			return regionsByNameWithCountResponse.Success == false 
					? new List<LocationSuggestResult>() 
					: GetLocationsSuggestResultFromRenoRegion(regionsByNameWithCountResponse.Result);
		}

		private static IEnumerable<LocationSuggestResult> GetLocationsSuggestResultFromRenoRegion(IEnumerable<RenoRegionWithCount> regionsWithCount)
		{
			var locationSuggestResults = new List<LocationSuggestResult>();

			foreach (var regionWithCount in regionsWithCount)
			{
				var locationName = GetLocationNameFromRegion(regionWithCount.Region);

				var locationSuggestResult = new LocationSuggestResult
				{
					SuggestFull = locationName,
					DimValId = regionWithCount.Region.EndecaId,
					IdRegion = regionWithCount.Region.Id
				};

				locationSuggestResults.Add(locationSuggestResult);
			}

			return locationSuggestResults;
		}

		private static string GetLocationNameFromRegion(RenoRegion region)
		{
			var locationName = region.Name;

			if (region.SRLevel.Equals(Convert.ToDouble(EndecaRegionLevels.Neighborhood)))
				locationName = locationName + ", " + region.City;

			if (region.SRLevel > Convert.ToDouble(EndecaRegionLevels.State))
				locationName = locationName + ", " + region.StateAbbreviation;

			if (region.SRLevel > Convert.ToDouble(EndecaRegionLevels.Country))
				locationName = locationName + ", " + region.CountryAbbreviation;
			
			return locationName;
		}
	}

	
}
