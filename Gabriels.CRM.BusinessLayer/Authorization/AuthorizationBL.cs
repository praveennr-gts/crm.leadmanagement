using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Threading.Tasks;
using Gabriels.CRM.BusinessLayer.Base;
using Gabriels.CRM.BusinessLayer.Entities.Authorization;
using Gabriels.CRM.DataAccessLayerContracts.Authorization;

namespace Gabriels.CRM.BusinessLayer.Authorization
{
	public class AuthorizationBL : BaseBL, IAuthorizationBL
	{
		private readonly IAuthorizationDAL _authorizationDAL;

		public AuthorizationBL(IAuthorizationDAL authorizationDAL)
		{
			_authorizationDAL = authorizationDAL;
		}

		public async Task<IEnumerable<Context>> GetApplicationUserContextsAsync(int idAppUser)
		{
			var contextInfos = await _authorizationDAL.GetApplicationUserContextsAsync(idAppUser);

			return Mapper.Map<IEnumerable<Context>>(contextInfos);
		}

		public async Task<IEnumerable<View>> GetViewsAsync()
		{
			var views = await _authorizationDAL.GetViewsAsync();

			return Mapper.Map<IReadOnlyCollection<View>>(views);
		}

		public async Task<IReadOnlyDictionary<string, View>> GetViewsDictionaryAsync()
		{
			var views = await GetViewsAsync();

			return views?.ToDictionary(item => item.Name, item => item) ??
			       (IReadOnlyDictionary<string, View>) new ReadOnlyDictionary<string, View>(
				       new Dictionary<string, View>());
		}

		public HashSet<string> GetPermissionsFromContexts(IEnumerable<Context> contexts)
		{
			var result = new HashSet<string>();

			if (contexts == null) return result;

			foreach (var context in contexts)
			{
				foreach (var permission in context.Permissions.Where(permission => !result.Contains(permission)))
				{
					result.Add(permission);
				}
			}

			return result;
		}

		public HashSet<string> GetPermissionsFromSingleContext(Context context)
		{
			var result = new HashSet<string>();

			if (context == null)
			{
				return result;
			}

			foreach (var permission in context.Permissions.Where(permission => !result.Contains(permission)))
			{
				result.Add(permission);
			}

			return result;
		}
	}
}
