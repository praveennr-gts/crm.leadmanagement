using System.Diagnostics;
using Gabriels.CRM.BusinessLayer.Account;
using Gabriels.CRM.BusinessLayer.Entities.Account;
using Gabriels.CRM.Common.Authorization;
using Gabriels.CRM.Common.ContextDataProvider;
using Gabriels.CRM.Common.Utilities;
using System.Web;

namespace Gabriels.CRM.ApplicationService
{
	public class ApplicationUserProvider : IApplicationUserProvider
	{
		private readonly IAccountBL _accountBL;
		private readonly IDynamicDataProviderFactory _dynamicDataProviderFactory;

		public ApplicationUserProvider()
		{
		}

		public ApplicationUserProvider(IAccountBL accountBL, IDynamicDataProviderFactory dynamicDataProviderFactory)
		{
			_accountBL = accountBL;
			_dynamicDataProviderFactory = dynamicDataProviderFactory;
		}

		public ApplicationUser GetApplicationUser()
		{
			var idWebsite = 0;
			var externalAuthenticationToken = string.Empty;
			if (HttpContext.Current != null)
			{
				var requestQueryString = HttpContext.Current.Request.QueryString;
				if (requestQueryString.HasKeys() && !string.IsNullOrEmpty(requestQueryString["idWebsite"]))
				{
					int.TryParse(requestQueryString["idWebsite"], out idWebsite);
				}

				if (requestQueryString.HasKeys() &&
				    !string.IsNullOrEmpty(requestQueryString["ExternalAuthenticationToken"]))
				{
					externalAuthenticationToken = requestQueryString["ExternalAuthenticationToken"];
					var applicationUser = AsyncPump.Run(() => _accountBL
						.GetApplicationUserInfoByExternalTokenAsync(externalAuthenticationToken));
					_dynamicDataProviderFactory.CacheDataProvider[$"applicationUser_{externalAuthenticationToken}"] =
						applicationUser;
				}
			}

			var appUser = !string.IsNullOrWhiteSpace(externalAuthenticationToken)
				? (ApplicationUser) _dynamicDataProviderFactory.CacheDataProvider[
					$"applicationUser_{externalAuthenticationToken}"]
				: null;
			return appUser ?? new ApplicationUser
			{
				Website = new Website
				{
					IdWebsite = idWebsite,
					ClientIdWebsite = idWebsite
				}
			};
		}
	}
}

