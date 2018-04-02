using System.Collections.Generic;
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
	}
}
