using Gabriels.CRM.BusinessLayer.Base;
using Gabriels.CRM.BusinessLayer.Entities.UINotifications;
using Gabriels.CRM.Common.Authorization;
using Gabriels.CRM.DataAccessLayerContracts.UINotifications;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Gabriels.CRM.BusinessLayer.UINotifications
{
	public class UINotificationBL : BaseBL, IUINotificationBL
	{
		private readonly IUINotificationDAL _uiNotificationDAL;
		private readonly IApplicationUserProvider _applicationUserProvider;

		public UINotificationBL(IUINotificationDAL uiNotificationDAL, IApplicationUserProvider applicationUserProvider)
		{
			_uiNotificationDAL = uiNotificationDAL;
			_applicationUserProvider = applicationUserProvider;
		}
		public async Task<IEnumerable<UINotification>> GetUINotificationsAsync(bool updateNewToUnread)
		{
			var user = _applicationUserProvider.GetApplicationUser();
			return Mapper.Map<IEnumerable<UINotification>>(await _uiNotificationDAL.GetUINotificationsAsync(user.CurrentContext.IdAppUserContext, updateNewToUnread));
		}

		public async Task<bool> UpdateUINotificationStatusAsync(int idUINotificationType, int status)
		{
			var user = _applicationUserProvider.GetApplicationUser();
			var result = await _uiNotificationDAL.UpdateUINotificationStatusAsync(user.CurrentContext.IdAppUserContext, idUINotificationType, status);
			return result > 0;
		}
	}
}
