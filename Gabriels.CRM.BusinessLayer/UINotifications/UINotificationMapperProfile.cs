using AutoMapper;
using Gabriels.CRM.BusinessLayer.Entities.UINotifications;
using Gabriels.CRM.DataAccessLayer.Entities.UINotifications;

namespace Gabriels.CRM.BusinessLayer.UINotifications
{
	public class UINotificationMapperProfile : Profile
	{
		public UINotificationMapperProfile()
		{
			CreateMap<UINotificationInfo, UINotification>();
		}
	}
}
