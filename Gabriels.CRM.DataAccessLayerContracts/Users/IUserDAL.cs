using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Gabriels.CRM.DataAccessLayer.Entities.Users;

namespace Gabriels.CRM.DataAccessLayerContracts.Users
{
	public interface IUserDAL
	{
		Task<string> GetTempAuthenticationTokenAsync(int idAppUserPassed, string authenticationToken);
		Task<IDictionary<string, object>> GetRenderContextAsync(int idAppUserContext);
		Task<SsoCredentialsInfo> GetSsoLoginCredentialsAsync(int ssoProvider, string authenticationToken);
		Task<string> GetAgentCmsWebsiteUrlAsync(string authenticationToken);
	}
}
