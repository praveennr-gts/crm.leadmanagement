using System.Collections.Generic;
using System.Threading.Tasks;
using Gabriels.CRM.BusinessLayer.Entities.Authorization;

namespace Gabriels.CRM.BusinessLayer.Authorization
{
	public class ViewPermissionsDictionaryProvider : IViewPermissionsDictionaryProvider
	{
		private IReadOnlyDictionary<string, View> _viewPermissionsDictionary;

		private readonly IAuthorizationBL _authorizationBL;

		public ViewPermissionsDictionaryProvider(IAuthorizationBL authorizationBL)
		{
			_authorizationBL = authorizationBL;
		}

		public async Task<IReadOnlyDictionary<string, View>> GetViewPermissionsDictionaryAsync()
		{
			return _viewPermissionsDictionary ?? (_viewPermissionsDictionary = await _authorizationBL.GetViewsDictionaryAsync());
		}
	}
}
