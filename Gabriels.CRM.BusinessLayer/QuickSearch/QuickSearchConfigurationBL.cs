using System.Linq;
using System.Threading.Tasks;
using System.Web.Script.Serialization;
using Gabriels.CRM.BusinessLayer.Base;
using Gabriels.CRM.BusinessLayer.Entities.QuickSearch;
using Gabriels.CRM.Common.Authorization;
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

		public QuickSearchConfigurationBL(IQuickSearchConfigurationDAL quickSearchConfigurationDAL, IApplicationUserProvider applicationUserProvider, IAuthorizationManager authorizationManager, IJSSerializer jsSerializer)
		{
			_quickSearchConfigurationDAL = quickSearchConfigurationDAL;
			_applicationUserProvider = applicationUserProvider;
			_authorizationManager = authorizationManager;
			_jsSerializer = jsSerializer;
		}

		public async Task<QuickSearchConfiguration> GetQuickSearchConfigurationAsync()
		{
			var quickSearchConfigInfo = await _quickSearchConfigurationDAL.GetQuickSearchConfigurationAsync(_applicationUserProvider.GetApplicationUser().Website.IdWebsite);

			if (quickSearchConfigInfo == null || string.IsNullOrEmpty(quickSearchConfigInfo.Json)) return null;

			var quickSearchConfig = _jsSerializer.Deserialize<QuickSearchConfiguration>(quickSearchConfigInfo.Json);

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

			return quickSearchConfig;
		}
	}
}
