using Autofac.Extras.DynamicProxy;
using Gabriels.CRM.BusinessLayer.Entities.UINotifications;
using Gabriels.CRM.Common.Interceptors.Setup;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Gabriels.CRM.BusinessLayer.UINotifications
{
	[Intercept(InterceptorService.Security)]
	public interface IUINotificationBL
	{
		Task<IEnumerable<UINotification>> GetUINotificationsAsync(bool updateNewToUnread);
		Task<bool> UpdateUINotificationStatusAsync(int idUINotificationType, int status);
	}
}
