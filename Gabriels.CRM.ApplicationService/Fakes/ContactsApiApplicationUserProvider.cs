using System.Web;
using Gabriels.CRM.BusinessLayer.Account;
using Gabriels.CRM.BusinessLayer.Entities.Account;
using Gabriels.CRM.Common.Authorization;
using Gabriels.CRM.ModuleContainer;

namespace Gabriels.CRM.ApplicationService
{
	public class ContactsApiApplicationUserProvider : IApplicationUserProvider
	{
		private readonly IAccountBL _accountBL;

		public ContactsApiApplicationUserProvider(IAccountBL accountBL)
		{
			_accountBL = accountBL;
		}

		public ApplicationUser GetApplicationUser()
		{
			var authenticationToken = string.Empty;
			if (HttpContext.Current != null)
			{
				var requestQueryString = HttpContext.Current.Request.QueryString;
				if (requestQueryString.HasKeys() && !string.IsNullOrEmpty(requestQueryString["AuthenticationToken"]))
				{
					authenticationToken = requestQueryString["AuthenticationToken"];
				}
			}

			//TODO Mihai
			 //await _accountBL.GetApplicationUserInfoByTokenAsync(authenticationToken);
			return null;
		}
	}
}