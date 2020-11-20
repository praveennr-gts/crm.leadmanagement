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
using Gabriels.CRM.DataAccessLayerContracts.Account;
using Gabriels.CRM.Common.Serialization;
using Gabriels.CRM.Common.Logging;

namespace Gabriels.CRM.BusinessLayer.PropertyWebsite
{
	public class PropertyWebsiteBL: BaseBL, IPropertyWebsiteBL
	{
		private readonly IPropertyWebsiteDAL _propertyWebsiteDAL;
		private readonly IApplicationUserProvider _applicationUserProvider;
		private readonly IAccountDAL _accountDAL;

		public PropertyWebsiteBL(IPropertyWebsiteDAL propertyWebsiteDAL, IApplicationUserProvider applicationUserProvider)
		{
			_propertyWebsiteDAL = propertyWebsiteDAL;
			_applicationUserProvider = applicationUserProvider;
			
		}
		public PropertyWebsiteBL(IPropertyWebsiteDAL propertyWebsiteDAL, IApplicationUserProvider applicationUserProvider, IAccountDAL accountDAL)
		{
			_propertyWebsiteDAL = propertyWebsiteDAL;
			_applicationUserProvider = applicationUserProvider;
			_accountDAL = accountDAL;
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

		public async Task<PropertyWebsiteData> ExtendPropertyWebsiteExpirationDateAsync(int idPropertyWebsite, string idListing, string listingAddress )
		{
			var user = _applicationUserProvider.GetApplicationUser();
			var idAppUserContext = user.CurrentContext.IdAppUserContext;
			var result = await _propertyWebsiteDAL.ExtendPropertyWebsiteExpirationDateAsync(idAppUserContext, idPropertyWebsite);
			if (result != null)
			{
				
				var nameParts = new List<string>
				{
					user.FirstName, user.LastName
				};
				nameParts.RemoveAll(string.IsNullOrEmpty);

				var renderData = new Dictionary<string, object>
				{
					{ "Name", string.Join(" ", nameParts.ToArray()) },
					{ "RequestDate", DateTime.Now.ToShortDateString() },
					{ "RequestType", 8 },
					{ "ExtendPropertyWebsiteRequest", true },
					{ "PropertyWebsiteUrl", result.WebsiteUrl },
					{ "ListingDetailURL", String.Format("https://{0}/ListingDetail/{1}", user.Website.WebsiteUrl, idListing )},
					{ "ListingAddress", listingAddress }
				};
				var notificationData = new JSSerializer().Serialize(renderData);

				var idNotificationType = 8;
				try
				{
					await _accountDAL.AddEmailNotification(user.CurrentContext.IdAppUserContext, idNotificationType, notificationData, "");
				}
				catch (Exception ex)
				{
					ExceptionLogger.LogException(new CRMException(
						$"NotificationController AddEmailNotification  Error adding notification record [NotificationData]  {notificationData} [IdAppUserContext] {idAppUserContext}",
						ex));
				}
			}

			return Mapper.Map<PropertyWebsiteData>(result);
		}

	}
}
