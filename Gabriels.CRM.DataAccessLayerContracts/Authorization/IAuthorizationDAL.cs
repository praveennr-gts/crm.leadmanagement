using System.Collections.Generic;
using System.Threading.Tasks;
using Gabriels.CRM.DataAccessLayer.Entities.Authorization;

namespace Gabriels.CRM.DataAccessLayerContracts.Authorization
{
	public interface IAuthorizationDAL
	{
		Task<IEnumerable<ContextInfo>> GetApplicationUserContextsAsync(int idAppUser);

		Task<IReadOnlyList<ViewInfo>> GetViewsAsync();
	}
}
