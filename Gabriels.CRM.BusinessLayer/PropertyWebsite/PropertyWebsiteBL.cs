using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Gabriels.CRM.BusinessLayer.Base;
using Gabriels.CRM.BusinessLayer.Entities.PropertyWebsite;
using Gabriels.CRM.BusinessLayer.Listings;
using Gabriels.CRM.BusinessLayer.TimeZone;
using Gabriels.CRM.Common.Authorization;
using Gabriels.CRM.DataAccessLayerContracts.PropertyWebsite;
using Gabriels.CRM.Common.Enums;

namespace Gabriels.CRM.BusinessLayer.PropertyWebsite
{
	public class PropertyWebsiteBL: BaseBL, IPropertyWebsiteBL
	{
		private readonly IPropertyWebsiteDAL _propertyWebsiteDAL;
		private readonly IApplicationUserProvider _applicationUserProvider;
		
		public PropertyWebsiteBL(IPropertyWebsiteDAL propertyWebsiteDAL, IApplicationUserProvider applicationUserProvider)
		{
			_propertyWebsiteDAL = propertyWebsiteDAL;
			_applicationUserProvider = applicationUserProvider;
		}

		public async Task<PropertyWebsiteData> GetPropertyWebsiteAsync(string idListing)
		{
			var result = await _propertyWebsiteDAL.GetPropertyWebsiteAsync(idListing);
			return Mapper.Map<PropertyWebsiteData>(result);
		}

		public async Task<IEnumerable<PropertyWebsiteTheme>> GetPropertyWebsiteThemesAsync()
		{
			var user = _applicationUserProvider.GetApplicationUser();
			var result = await _propertyWebsiteDAL.GetPropertyWebsiteThemesAsync(user.Website.IdWebsite);
			return Mapper.Map<IEnumerable<PropertyWebsiteTheme>>(result);
		}

		public async Task<PropertyWebsiteData> CreatePropertyWebsiteRequestAsync(PropertyWebsiteRequestType requestType, string idListing, string listingAddress, string domainName, int idTemplate)
		{
			var user = _applicationUserProvider.GetApplicationUser();
			var result = await _propertyWebsiteDAL.CreatePropertyWebsiteRequestAsync(requestType, user.IdAppUser, idListing, listingAddress, domainName, idTemplate);
			return Mapper.Map<PropertyWebsiteData>(result);
		}

		public async Task UpdatePropertyWebsiteSiteSettingsAsync(int idPropertyWebsite, int processStatus, string siteSettings)
		{
			await _propertyWebsiteDAL.UpdatePropertyWebsiteSiteSettingsAsync(idPropertyWebsite, processStatus, siteSettings);
		}

		public async Task<PropertyWebsiteData> ExtendPropertyWebsiteExpirationDateAsync(int idPropertyWebsite)
		{
			var user = _applicationUserProvider.GetApplicationUser();
			var result = await _propertyWebsiteDAL.ExtendPropertyWebsiteExpirationDateAsync(user.CurrentContext.IdAppUserContext, idPropertyWebsite);
			return Mapper.Map<PropertyWebsiteData>(result);
		}

	}
}
