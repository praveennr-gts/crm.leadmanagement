using Gabriels.CRM.BusinessLayer.Entities.Account;
using Gabriels.CRM.BusinessLayer.Entities.Authorization;
using Gabriels.CRM.Common.Authorization;

namespace Gabriels.CRM.ExchangeWebServicesSync
{
	public class ApplicationUserProvider : IApplicationUserProvider
	{
		public ApplicationUser GetApplicationUser()
		{
			var appUser = new ApplicationUser
			{
				Website = new Website
				{
					IdWebsite = Base.IdWebsite, // or Base.EWSAppUser.IdWebsite
					ClientIdWebsite = Base.ClientIdWebsite // or Base.EWSAppUser.ClientIdWebsite,
				},
				AccountHierarchy = Base.AccountHierarchy,
				IdAgent = Base.IdAgent,
				IdAppUser = Base.IdAppUser,
				IdAccount = Base.IdAccount,
				IdAccountGroup = Base.IdAccountGroup,
				Token = Base.AuthenticationToken,
				CurrentContext = new Context()
				// more fields maybe be required - depends on what we will need to pass to EWS/BL...
			};
			appUser.CurrentContext.IdAppUserContext = Base.IdAppUserContext;
			return appUser;
		
		}
	}
}