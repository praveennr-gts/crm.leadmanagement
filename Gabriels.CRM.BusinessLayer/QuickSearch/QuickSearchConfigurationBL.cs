using System.Linq;
using System.Threading.Tasks;
using Gabriels.CRM.BusinessLayer.Base;
using Gabriels.CRM.BusinessLayer.Entities.QuickSearch;
using Gabriels.CRM.Common.Authorization;
using Gabriels.CRM.Common.ContextDataProvider;
using Gabriels.CRM.Common.Serialization;
using Gabriels.CRM.DataAccessLayerContracts.QuickSearch;

namespace Gabriels.CRM.BusinessLayer.QuickSearch
{
	public class QuickSearchConfigurationBL : BaseBL, IQuickSearchConfigurationBL
	{
		private readonly IQuickSearchConfigurationDAL _quickSearchConfigurationDAL;
		private readonly IApplicationUserProvider _applicationUserProvider;
		private readonly IAuthorizationManager _authorizationManager;
		private readonly IJSSerializer _jsSerializer;
		private readonly IDynamicDataProviderFactory _dynamicDataProviderFactory;

		private const string quickSearchConfigurationCacheKeyFormat = "quickSearchConfig_idAppUserContext_{0}";

		public QuickSearchConfigurationBL(IQuickSearchConfigurationDAL quickSearchConfigurationDAL, IApplicationUserProvider applicationUserProvider, IAuthorizationManager authorizationManager, IJSSerializer jsSerializer, IDynamicDataProviderFactory dynamicDataProviderFactory)
		{
			_quickSearchConfigurationDAL = quickSearchConfigurationDAL;
			_applicationUserProvider = applicationUserProvider;
			_authorizationManager = authorizationManager;
			_jsSerializer = jsSerializer;
			_dynamicDataProviderFactory = dynamicDataProviderFactory;
		}

		public async Task<QuickSearchConfiguration> GetQuickSearchConfigurationAsync()
		{
			var quickSearchConfigurationCacheKey = string.Format(quickSearchConfigurationCacheKeyFormat, _applicationUserProvider.GetApplicationUser().CurrentContext.IdAppUserContext);

			var quickSearchConfig = (QuickSearchConfiguration)_dynamicDataProviderFactory.CacheDataProvider[quickSearchConfigurationCacheKey];

			if (quickSearchConfig != null) return quickSearchConfig;

			var quickSearchConfigInfo = await _quickSearchConfigurationDAL.GetQuickSearchConfigurationAsync(_applicationUserProvider.GetApplicationUser().Website.IdWebsite);

			if (quickSearchConfigInfo == null || string.IsNullOrEmpty(quickSearchConfigInfo.Json)) return null;

			quickSearchConfig = _jsSerializer.Deserialize<QuickSearchConfiguration>(quickSearchConfigInfo.Json);

			if (quickSearchConfig.Sections != null)
			{
				foreach (var section in quickSearchConfig.Sections)
				{
					var searchers = section.Searchers.ToList();
					searchers.RemoveAll(item => !_authorizationManager.IsUserAuthorized(item.Permissions));
					section.Searchers = searchers;
				}
			}

			if (quickSearchConfig.QuickLinks != null)
			{
				var quickLinks = quickSearchConfig.QuickLinks.ToList();
				quickLinks.RemoveAll(item => !_authorizationManager.IsUserAuthorized(item.Permissions));
				quickSearchConfig.QuickLinks = quickLinks;
			}

			_dynamicDataProviderFactory.CacheDataProvider[quickSearchConfigurationCacheKey] = quickSearchConfig;

			return quickSearchConfig;
		}
	}
}
