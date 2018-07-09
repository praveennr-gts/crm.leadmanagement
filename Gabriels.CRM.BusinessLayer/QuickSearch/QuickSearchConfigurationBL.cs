using System.Linq;
using System.Threading.Tasks;
using System.Web.Script.Serialization;
using Gabriels.CRM.BusinessLayer.Base;
using Gabriels.CRM.BusinessLayer.Entities.QuickSearch;
using Gabriels.CRM.Common.Authorization;
using Gabriels.CRM.DataAccessLayerContracts.QuickSearch;

namespace Gabriels.CRM.BusinessLayer.QuickSearch
{
	public class QuickSearchConfigurationBL : BaseBL, IQuickSearchConfigurationBL
	{
		private readonly IQuickSearchConfigurationDAL _quickSearchConfigurationDAL;
		private readonly IApplicationUserProvider _applicationUserProvider;
		private readonly IAuthorizationManager _authorizationManager;

		public QuickSearchConfigurationBL(IQuickSearchConfigurationDAL quickSearchConfigurationDAL, IApplicationUserProvider applicationUserProvider, IAuthorizationManager authorizationManager)
		{
			_quickSearchConfigurationDAL = quickSearchConfigurationDAL;
			_applicationUserProvider = applicationUserProvider;
			_authorizationManager = authorizationManager;
		}

		public async Task<QuickSearchConfiguration> GetQuickSearchConfigurationAsync()
		{
			var quickSearchConfigInfo = await _quickSearchConfigurationDAL.GetQuickSearchConfigurationAsync(_applicationUserProvider.GetApplicationUser().Website.IdWebsite);

			var quickSearchConfig = (QuickSearchConfiguration)new JavaScriptSerializer().Deserialize(quickSearchConfigInfo.Json, typeof(QuickSearchConfiguration));

			if (quickSearchConfig != null)
			{
				foreach (var section in quickSearchConfig.Sections)
				{
					section.Searchers.ToList().RemoveAll(item => !_authorizationManager.IsUserAuthorized(item.Permissions));
				}
				quickSearchConfig.QuickLinks.ToList().RemoveAll(item => !_authorizationManager.IsUserAuthorized(item.Permissions));
			}

			return quickSearchConfig;
		}		
	}
}
