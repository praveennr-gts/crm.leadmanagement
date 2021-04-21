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
					IdWebsite = Base.IdWebsite
				},
				IdAppUser = Base.IdAppUser,
				Token = Base.AuthenticationToken,
				CurrentContext = new Context
				{
					AccountHierarchy = Base.AccountHierarchy,
					IdAgent = Base.IdAgent,
					IdAccount = Base.IdAccount,
					IdAccountGroup = Base.IdAccountGroup
				}
				// more fields maybe be required - depends on what we will need to pass to EWS/BL...
			};
			appUser.CurrentContext.IdAppUserContext = Base.IdAppUserContext;
			return appUser;
		
		}
	}
}