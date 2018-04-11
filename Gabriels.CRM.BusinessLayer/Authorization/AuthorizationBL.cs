using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Gabriels.CRM.BusinessLayer.Base;
using Gabriels.CRM.BusinessLayer.Entities.Authorization;
using Gabriels.CRM.DataAccessLayerContracts.Authorization;

namespace Gabriels.CRM.BusinessLayer.Authorization
{
	public class AuthorizationBL : BaseBL, IAuthorizationBL
	{
		private readonly IAuthorizationDAL authorizationDAL;

		public AuthorizationBL(IAuthorizationDAL authorizationDAL)
		{
			this.authorizationDAL = authorizationDAL;
		}

		public async Task<IEnumerable<Context>> GetApplicationUserContextsAsync(int idAppUser)
		{
			var contextInfos = await authorizationDAL.GetApplicationUserContextsAsync(idAppUser);

			return mapper.Map<IEnumerable<Context>>(contextInfos);
		}

		public async Task<IEnumerable<View>> GetViewsAsync()
		{
			var views = await authorizationDAL.GetViewsAsync();

			return mapper.Map<IReadOnlyCollection<View>>(views);
		}

		public async Task<IReadOnlyDictionary<string, View>> GetViewsDictionaryAsync()
		{
			var views = await GetViewsAsync();

			return views.ToDictionary(item => item.Name, item => item);
		}

		public HashSet<string> GetPermissionsFromContexts(IEnumerable<Context> contexts)
		{
			var result = new HashSet<string>();

			if (contexts == null) return result;

			foreach (var context in contexts)
			{
				foreach (var permission in context.Permissions)
				{
					if (!result.Contains(permission))
					{
						result.Add(permission);
					}
				}
			}

			return result;
		}
	}
}
