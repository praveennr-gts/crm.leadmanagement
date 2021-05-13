using System;
using System.Linq;
using Gabriels.CRM.BusinessLayer.Contacts.Api;
using Gabriels.CRM.BusinessLayer.Entities.Account;
using Gabriels.CRM.BusinessLayer.Entities.Authorization;
using Gabriels.CRM.Common.Authorization;
using Gabriels.CRM.Common.ContextDataProvider;
using Gabriels.CRM.Common.Utilities;
using Microsoft.AspNetCore.Http;

namespace Gabriels.CRM.ApplicationService
{
	public class ApplicationUserProvider : IApplicationUserProvider
	{
		private readonly IExternalAuthorizationBL _externalAuthorizationBL;
		private readonly IDynamicDataProviderFactory _dynamicDataProviderFactory;
		private readonly IHttpContextAccessor _httpContextAccessor;

		public ApplicationUserProvider(IExternalAuthorizationBL externalAuthorizationBL, IDynamicDataProviderFactory dynamicDataProviderFactory, IHttpContextAccessor httpContextAccessor)
		{
			_externalAuthorizationBL = externalAuthorizationBL;
			_dynamicDataProviderFactory = dynamicDataProviderFactory;
			_httpContextAccessor = httpContextAccessor;
		}

		public ApplicationUser GetApplicationUser()
		{
			var idWebsite = 0;
			var idAppUserContext = 0;
			var externalAuthenticationToken = string.Empty;
			if (_httpContextAccessor.HttpContext != null)
			{
				var requestQueryString = _httpContextAccessor.HttpContext.Request?.QueryString.Value?.Split('&', StringSplitOptions.RemoveEmptyEntries).ToDictionary(key => key.Split('=')[0], value => value.Split('=')[0]);
				//requestQueryString.
				//var requestQueryString = _httpContextAccessor.HttpContext.Request.QueryString.Value;
				if (requestQueryString.ContainsKey("idWebsite") && !string.IsNullOrEmpty(requestQueryString["idWebsite"]))
				{
					int.TryParse(requestQueryString["idWebsite"], out idWebsite);
				}

				if (requestQueryString.ContainsKey("idAppUserContext") && !string.IsNullOrEmpty(requestQueryString["idAppUserContext"]))
				{
					int.TryParse(requestQueryString["idAppUserContext"], out idAppUserContext);
				}

				if (requestQueryString.ContainsKey("ExternalAuthenticationToken") &&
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

