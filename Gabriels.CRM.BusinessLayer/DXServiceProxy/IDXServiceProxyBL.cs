using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Gabriels.CRM.BusinessLayer.DXService;
using Gabriels.CRM.BusinessLayer.Entities.DX;

namespace Gabriels.CRM.BusinessLayer.DXServiceProxy
{
	public interface IDXServiceProxyBL
	{
		Task<IEnumerable<LocationSuggestResult>> GetLocationSuggestResultAsync(String term, String channel, List<Int32> regionLevels, int maxResults = 50);

		Task<IEnumerable<RenoRegion>> GetRegionsByRegionIdsAsync(IEnumerable<decimal> regionIds);
	}
}