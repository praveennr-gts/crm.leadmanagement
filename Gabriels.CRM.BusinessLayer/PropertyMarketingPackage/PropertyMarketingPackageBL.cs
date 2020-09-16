using System.Threading.Tasks;
using Gabriels.CRM.BusinessLayer.Base;
using Gabriels.CRM.Common.Authorization;
using Gabriels.CRM.DataAccessLayerContracts.PropertyMarketingPackage;

namespace Gabriels.CRM.BusinessLayer.PropertyMarketingPackage
{
	public class PropertyMarketingPackageBL: BaseBL, IPropertyMarketingPackageBL
	{
		private readonly IPropertyMarketingPackageDAL _propertyMarketingPackageDAL;
		private readonly IApplicationUserProvider _applicationUserProvider;

		public PropertyMarketingPackageBL(IPropertyMarketingPackageDAL propertyMarketingPackageDAL, IApplicationUserProvider applicationUserProvider)
		{
			_propertyMarketingPackageDAL = propertyMarketingPackageDAL;
			_applicationUserProvider = applicationUserProvider;
		}

		public async Task<bool> CheckIfListingHasAcceptedPackageRequest(string idListing)
		{
			return await _propertyMarketingPackageDAL.CheckIfListingHasAcceptedPackageRequest(idListing, _applicationUserProvider.GetApplicationUser().CurrentContext.IdAppUserContext);
		}
	}
}
