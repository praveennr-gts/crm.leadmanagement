using Gabriels.CRM.BusinessLayer.Entities.Account;

namespace Gabriels.CRM.Common.Authorization
{
	public interface IApplicationUserProvider
	{
		ApplicationUser GetApplicationUser();
	}
}