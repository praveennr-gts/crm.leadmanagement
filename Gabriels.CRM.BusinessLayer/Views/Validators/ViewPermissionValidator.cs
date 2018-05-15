using System;
using System.Threading.Tasks;
using Gabriels.CRM.BusinessLayer.Authorization;
using Gabriels.CRM.Common.Authorization;
using Gabriels.CRM.Common.Logging;

namespace Gabriels.CRM.BusinessLayer.Views.Validators
{
	public class ViewPermissionValidator : IViewValidator
	{
		private readonly IViewPermissionsDictionaryProvider _viewPermissionsDictionaryProvider;

		private readonly IAuthorizationManager _authorizationManager;

		public ViewPermissionValidator(IViewPermissionsDictionaryProvider viewPermissionsDictionaryProvider, IAuthorizationManager authorizationManager)
		{
			_viewPermissionsDictionaryProvider = viewPermissionsDictionaryProvider;
			_authorizationManager = authorizationManager;
		}

		public async Task<bool> IsValidAsync(string view)
		{
			var viewsDictionary = await _viewPermissionsDictionaryProvider.GetViewPermissionsDictionaryAsync();

			if (!viewsDictionary.ContainsKey(view))
			{
				ExceptionLogger.LogException(new AuthorizationException(view));
			}

			if (!string.Equals(view, "dashboard", StringComparison.CurrentCultureIgnoreCase) && !(viewsDictionary.ContainsKey(view) && _authorizationManager.IsUserAuthorized(viewsDictionary[view].PermissionKeys)))
			{
				return false;
			}

			if (string.Equals(view, "home", StringComparison.InvariantCultureIgnoreCase) || string.Equals(view, "signup", StringComparison.InvariantCultureIgnoreCase))
			{
				return false;
			}

			return true;
		}
	}
}
