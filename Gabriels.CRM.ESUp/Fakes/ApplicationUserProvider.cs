using Gabriels.CRM.BusinessLayer.Entities.Account;
using Gabriels.CRM.BusinessLayer.Entities.Authorization;
using Gabriels.CRM.Common.Authorization;

namespace Gabriels.CRM.ESUp.Fakes
{
	public class ApplicationUserProvider : IApplicationUserProvider
	{
		public ApplicationUser GetApplicationUser()
		{
			return new ApplicationUser()
			{
				Website = new Website(),
				CurrentContext = new Context()
			};
		}
	}
}