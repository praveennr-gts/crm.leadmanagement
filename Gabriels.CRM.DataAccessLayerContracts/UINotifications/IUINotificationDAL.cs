using Autofac.Extras.DynamicProxy;
using Gabriels.CRM.Common.Interceptors.Setup;
using Gabriels.CRM.DataAccessLayer.Entities.UINotifications;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Gabriels.CRM.DataAccessLayerContracts.UINotifications
{
	[Intercept(InterceptorService.Security)]
	public interface IUINotificationDAL
	{
		Task<IEnumerable<UINotificationInfo>> GetUINotificationsAsync(int IdAppUserContext, bool updateNewToUnread);
		Task<int> UpdateUINotificationStatusAsync(int idAppUserContext, int idUINotificationType, int status);
	}
}
