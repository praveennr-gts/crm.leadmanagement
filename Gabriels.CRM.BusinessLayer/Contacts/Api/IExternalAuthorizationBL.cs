using System.Collections.Generic;
using Gabriels.CRM.BusinessLayer.Entities.Account;
using System.Threading.Tasks;

namespace Gabriels.CRM.BusinessLayer.Contacts.Api
{
	public interface IExternalAuthorizationBL
	{
		Task<IEnumerable<ApplicationUser>> GetApplicationUsersByIdAgentsAsync(IEnumerable<string> idAgents);

		Task<ApplicationUser> GetApplicationUserInfoByExternalTokenAsync(string token);
	}
}
