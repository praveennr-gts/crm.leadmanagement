using System.Collections.Generic;
using System.Threading.Tasks;
using Gabriels.CRM.BusinessLayer.Entities.Authorization;

namespace Gabriels.CRM.BusinessLayer.Authorization
{
	public interface IAuthorizationBL
	{
		Task<IEnumerable<Context>> GetApplicationUserContextsAsync(int idAppUser);

		Task<IEnumerable<View>> GetViewsAsync();

		Task<IReadOnlyDictionary<string, View>> GetViewsDictionaryAsync();
	}
}