using System.Threading.Tasks;
using Gabriels.CRM.BusinessLayer.Base;
using Gabriels.CRM.BusinessLayer.Entities.Saml.Dotloop;
using Gabriels.CRM.DataAccessLayerContracts.Saml.Dotloop;
using Gabriels.CRM.BusinessLayer.ContextDataProvider;

namespace Gabriels.CRM.BusinessLayer.Saml.Dotloop
{
	public class DotloopServiceProviderBL : BaseBL, IDotloopServiceProviderBL
	{
		private readonly IDotloopServiceProviderDAL _dotloopServiceProviderDAL;
		private readonly IDynamicDataProviderFactory _dynamicDataProviderFactory;

		private const string DotloopServiceProviderCacheKeyFormat = "dotloopServiceProvider_idwebsite_{0}";

		public DotloopServiceProviderBL(IDotloopServiceProviderDAL dotloopServiceProviderDAL, IDynamicDataProviderFactory dynamicDataProviderFactory)
		{
			_dotloopServiceProviderDAL = dotloopServiceProviderDAL;
			_dynamicDataProviderFactory = dynamicDataProviderFactory;
		}

		public async Task<DotloopServiceProvider> GetServiceProviderByIdWebsiteAsync(int idWebsite)
		{
			var dotloopServiceProviderCacheKey = string.Format(DotloopServiceProviderCacheKeyFormat, idWebsite);
			var dotloopServiceProvider = (DotloopServiceProvider)_dynamicDataProviderFactory.CacheDataProvider[dotloopServiceProviderCacheKey];

			if (dotloopServiceProvider != null) return dotloopServiceProvider;

			var dotloopServiceProviderInfo = await _dotloopServiceProviderDAL.GetServiceProviderInfoByIdWebsiteAsync(idWebsite);
			dotloopServiceProvider = Mapper.Map<DotloopServiceProvider>(dotloopServiceProviderInfo);

			_dynamicDataProviderFactory.CacheDataProvider[dotloopServiceProviderCacheKey] = dotloopServiceProvider;

			return dotloopServiceProvider;
		}
	}
}
