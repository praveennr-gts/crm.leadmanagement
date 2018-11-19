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

namespace Gabriels.CRM.BusinessLayer.PropertyWebsite
{
	public class PropertyWebsiteBL: BaseBL, IPropertyWebsiteBL
	{
		private readonly IPropertyWebsiteDAL _propertyWebsiteDAL;
		private readonly IApplicationUserProvider _applicationUserProvider;
		private readonly ITimeZoneBL _timeZoneBL;
		public PropertyWebsiteBL(IPropertyWebsiteDAL propertyWebsiteDAL, IApplicationUserProvider applicationUserProvider, ITimeZoneBL timeZoneBL)
		{
			_propertyWebsiteDAL = propertyWebsiteDAL;
			_applicationUserProvider = applicationUserProvider;
			_timeZoneBL = timeZoneBL;
		}

		public async Task<PropertyWebsiteData> GetPropertyWebsiteAsync(string idListing)
		{
			var result = await _propertyWebsiteDAL.GetPropertyWebsiteAsync(idListing);
			return Mapper.Map<PropertyWebsiteData>(result);
		}

	}
}
