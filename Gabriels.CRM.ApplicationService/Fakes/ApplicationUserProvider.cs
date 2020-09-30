using System.Web;
using Gabriels.CRM.BusinessLayer.Entities.Account;
using Gabriels.CRM.Common.Authorization;

namespace Gabriels.CRM.ApplicationService
{
	public class ApplicationUserProvider : IApplicationUserProvider
	{
		public ApplicationUser GetApplicationUser()
		{
			var idWebsite = 0;
			if (HttpContext.Current != null)
			{
				var requestQueryString = HttpContext.Current.Request.QueryString;
				if (requestQueryString.HasKeys() && !string.IsNullOrEmpty(requestQueryString["idWebsite"]))
				{
					int.TryParse(requestQueryString["idWebsite"], out idWebsite);
				}
			}

			return new ApplicationUser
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