using Gabriels.CRM.ApplicationService.Utilities;
using Gabriels.CRM.BusinessLayer.Account;
using Gabriels.CRM.BusinessLayer.Entities.Account;
using Gabriels.CRM.Common.Authorization;
using Gabriels.CRM.ModuleContainer;
using System.Web;
using Gabriels.CRM.Common.ContextDataProvider;

namespace Gabriels.CRM.ApplicationService
{
	public class ApplicationUserProvider : IApplicationUserProvider
	{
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

				if (requestQueryString.HasKeys() && !string.IsNullOrEmpty(requestQueryString["AuthenticationToken"]))
				{
					externalAuthenticationToken = requestQueryString["ExternalAuthenticationToken"];
					var applicationUser = AsyncPump.Run(() => Container.Resolve<IAccountBL>()
						.GetApplicationUserInfoByExternalTokenAsync(externalAuthenticationToken));
					Container.Resolve<IDynamicDataProviderFactory>()
						.CacheDataProvider[$"applicationUser_{externalAuthenticationToken}"] = applicationUser;
				}
			}

			return idWebsite != 0
				? new ApplicationUser
				{
					Website = new Website
					{
						IdWebsite = idWebsite,
						ClientIdWebsite = idWebsite
					}
				}
				: (!string.IsNullOrWhiteSpace(externalAuthenticationToken)
					? Container.Resolve<IDynamicDataProviderFactory>()
						.CacheDataProvider[$"applicationUser_{externalAuthenticationToken}"]
					: null);
		}
	}
}