using Gabriels.CRM.DataAccessLayer.Base;
using Gabriels.CRM.DataAccessLayer.Entities.UINotifications;
using Gabriels.CRM.DataAccessLayerContracts.Base.Configuration.Sql;
using Gabriels.CRM.DataAccessLayerContracts.Instrumentation;
using Gabriels.CRM.DataAccessLayerContracts.UINotifications;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Gabriels.CRM.DataAccessLayer.UINotifications
{
	public class UINotificationDAL : BaseDataAccessLayer, IUINotificationDAL
	{
		public UINotificationDAL(ISqlConfigurationProvider sqlConfigurationProvider, IQueryStatsMessageProvider queryStatsMessageProvider) :
			base(sqlConfigurationProvider, queryStatsMessageProvider)
		{
		}
		public async Task<IEnumerable<UINotificationInfo>> GetUINotificationsAsync(int IdAppUserContext, bool updateNewToUnread)
		{
			return await QueryAsync<UINotificationInfo>("usp_CRM_GetAppUser_UINotification ", new { 
				IdAppUserContext = IdAppUserContext,
				UpdateNewToUnread = updateNewToUnread
			});
		}

		public async Task<int> UpdateUINotificationStatusAsync(int idAppUserContext, int idUINotificationType, int status)
		{
			return await ExecuteAsync("usp_CRM_UpdateAppUser_UINotification", new
			{
				IdAppUserContext = idAppUserContext,
				IdUINotificationType = idUINotificationType,
				Status = status
			});
		}
	}
}
