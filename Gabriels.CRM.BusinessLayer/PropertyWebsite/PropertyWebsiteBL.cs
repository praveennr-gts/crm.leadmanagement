using Gabriels.CRM.BusinessLayer.Base;
using Gabriels.CRM.BusinessLayer.Entities.PropertyWebsite;
using Gabriels.CRM.BussinesLayer.Entities.Listings.ListingsES.Listing;
using Gabriels.CRM.Common.Authorization;
using Gabriels.CRM.Common.Entities.Enums;
using Gabriels.CRM.Common.Logging;
using Gabriels.CRM.Common.Serialization;
using Gabriels.CRM.DataAccessLayer.Entities.Common;
using Gabriels.CRM.DataAccessLayerContracts.Account;
using Gabriels.CRM.DataAccessLayerContracts.PropertyWebsite;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Gabriels.CRM.BusinessLayer.PropertyWebsite
{
	public class PropertyWebsiteBL : BaseBL, IPropertyWebsiteBL
	{
		private readonly IPropertyWebsiteDAL _propertyWebsiteDAL;
		private readonly IApplicationUserProvider _applicationUserProvider;
		private readonly IAccountDAL _accountDAL;

		public PropertyWebsiteBL(IPropertyWebsiteDAL propertyWebsiteDAL,
			IApplicationUserProvider applicationUserProvider)
		{
			_propertyWebsiteDAL = propertyWebsiteDAL;
			_applicationUserProvider = applicationUserProvider;
		}

		public PropertyWebsiteBL(IPropertyWebsiteDAL propertyWebsiteDAL,
			IApplicationUserProvider applicationUserProvider, IAccountDAL accountDAL)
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

		public async Task<PropertyWebsiteData> CreatePropertyWebsiteRequestAsync(PropertyWebsiteRequestType requestType,
			string idListing, string listingAddress, string domainName, int idTemplate, string primaryColor, string subscriptionId = "")
		{
			var user = _applicationUserProvider.GetApplicationUser();
			var result = await _propertyWebsiteDAL.CreatePropertyWebsiteRequestAsync(requestType, user.IdAppUser,
				idListing, listingAddress, domainName, idTemplate, primaryColor, subscriptionId);
			return Mapper.Map<PropertyWebsiteData>(result);
		}

		public async Task<PropertyWebsiteData> ExtendPropertyWebsiteExpirationDateAsync(int idPropertyWebsite,
			string idListing, string listingAddress)
		{
			var user = _applicationUserProvider.GetApplicationUser();
			var idAppUserContext = user.CurrentContext.IdAppUserContext;
			var result = await _propertyWebsiteDAL.ExtendPropertyWebsiteExpirationDateAsync(
				idAppUserContext, idPropertyWebsite);

			if (result == null)
			{
				return null;
			}

			var nameParts = new List<string>
			{
				user.FirstName, user.LastName
			};
			nameParts.RemoveAll(string.IsNullOrEmpty);

			var renderData = new Dictionary<string, object>
			{
				{ "Name", string.Join(" ", nameParts.ToArray()) },
				{ "RequestDate", DateTime.Now.ToString("yyyy-dd-MM HH:mm") },
				{ "RequestType", "extend property website" },
				{ "ExtendPropertyWebsiteRequest", true },
				{ "PropertyWebsiteUrl", result.WebsiteUrl },
				{ "ListingDetailURL", $"https://{user.Website.WebsiteUrl}/ListingDetail/{idListing}" },
				{ "ListingAddress", listingAddress }
			};
			var notificationData = new JSSerializer().Serialize(renderData);

			const int idNotificationType = 8;
			try
			{
				await _accountDAL.AddEmailNotification(user.CurrentContext.IdAppUserContext, idNotificationType,
					notificationData, string.Empty);
			}
			catch (Exception ex)
			{
				ExceptionLogger.LogException(new CRMException(
					$"NotificationController AddEmailNotification - Error adding notification record [NotificationData] {notificationData} [IdAppUserContext] {idAppUserContext}",
					ex));
			}

			return Mapper.Map<PropertyWebsiteData>(result);
		}

		public async Task<Tuple<PropertyWebsiteData, ListingES>> GetPropertyWebsiteForMainNavAsync(
			IEnumerable<ListingES> listingsES, bool? withPW)
		{
			var listings = listingsES.ToList();
			var idListings = listings.Select(i => i.IdListing).ToList()
				.ConvertAll(id => new StringValueInfo { Value = id });
			var listingsWithPW = (await _propertyWebsiteDAL.GetPropertyWebsiteForMainNavAsync(idListings)).ToList();

			if (withPW == true || (withPW == null && listingsWithPW.Count >= listings.Count))
			{
				if (!listingsWithPW.Any())
				{
					return new Tuple<PropertyWebsiteData, ListingES>(null, null);
				}

				var l = listingsWithPW.OrderByDescending(i => i.DateCreated).FirstOrDefault();
				var listingES = listings.FirstOrDefault(i => i.IdListing == l?.IdListing);
				var result = await _propertyWebsiteDAL.GetPropertyWebsiteAsync(l?.IdListing);
				return new Tuple<PropertyWebsiteData, ListingES>(Mapper.Map<PropertyWebsiteData>(result), listingES);
			}

			if (listingsWithPW.Count == 0)
			{
				return new Tuple<PropertyWebsiteData, ListingES>(null,
					listings.OrderByDescending(i => i.DateLastUpdated).FirstOrDefault());
			}

			var ids = listingsWithPW.Select(i => i.IdListing.ToLower()).ToList();
			return new Tuple<PropertyWebsiteData, ListingES>(null,
				listings.Where(l => ids.IndexOf(l.IdListing.ToLower()) == -1).OrderByDescending(i => i.DateLastUpdated)
					.FirstOrDefault());
		}
	}
}
