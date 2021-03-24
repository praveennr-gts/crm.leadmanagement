using Gabriels.CRM.BusinessLayer.Contacts.Api;
using Gabriels.CRM.BusinessLayer.Entities.Account;
using Gabriels.CRM.BusinessLayer.Entities.Authorization;
using Gabriels.CRM.Common.Authorization;
using Gabriels.CRM.Common.ContextDataProvider;
using Gabriels.CRM.Common.Utilities;
using System.Web;

namespace Gabriels.CRM.ApplicationService
{
	public class ApplicationUserProvider : IApplicationUserProvider
	{
		private readonly IExternalAuthorizationBL _externalAuthorizationBL;
		private readonly IDynamicDataProviderFactory _dynamicDataProviderFactory;

		public ApplicationUserProvider(IExternalAuthorizationBL externalAuthorizationBL, IDynamicDataProviderFactory dynamicDataProviderFactory)
		{
			_externalAuthorizationBL = externalAuthorizationBL;
			_dynamicDataProviderFactory = dynamicDataProviderFactory;
		}

		public ApplicationUser GetApplicationUser()
		{
			var idWebsite = 0;
			var idAppUserContext = 0;
			var externalAuthenticationToken = string.Empty;
			if (HttpContext.Current != null)
			{
				var requestQueryString = HttpContext.Current.Request.QueryString;
				if (requestQueryString.HasKeys() && !string.IsNullOrEmpty(requestQueryString["idWebsite"]))
				{
					int.TryParse(requestQueryString["idWebsite"], out idWebsite);
				}

				if (requestQueryString.HasKeys() && !string.IsNullOrEmpty(requestQueryString["idAppUserContext"]))
				{
					int.TryParse(requestQueryString["idAppUserContext"], out idAppUserContext);
				}

				if (requestQueryString.HasKeys() &&
				    !string.IsNullOrEmpty(requestQueryString["ExternalAuthenticationToken"]))
				{
					externalAuthenticationToken = requestQueryString["ExternalAuthenticationToken"];
					var applicationUser = AsyncPump.Run(() => _externalAuthorizationBL
						.GetApplicationUserInfoByExternalTokenAsync(externalAuthenticationToken));
					if (applicationUser != null)
					{
						_dynamicDataProviderFactory.CacheDataProvider[$"applicationUser_{externalAuthenticationToken}"]
							= applicationUser;
					}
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
				},
				CurrentContext = new Context
				{
					IdAppUserContext = idAppUserContext
				}
			};
		}
	}
}

