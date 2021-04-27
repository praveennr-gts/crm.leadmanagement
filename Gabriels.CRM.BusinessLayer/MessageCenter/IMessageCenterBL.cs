using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Autofac.Extras.DynamicProxy;
using Gabriels.CRM.BusinessLayer.Entities.MessageCenter;
using Gabriels.CRM.Common.Entities.Enums;
using Gabriels.CRM.Common.Interceptors.Setup;

namespace Gabriels.CRM.BusinessLayer.MessageCenter
{
	[Intercept(InterceptorService.Security)]
	public interface IMessageCenterBL
	{
		Task<bool> PushLeadSMSMessageQueue(int idContact, string body, string toPhoneNumber);

		Task<bool> PushMessageQueue(string idAgents, string body, MessageType messageVia = MessageType.Email);

		Task<IEnumerable<MessageQueueItem>> GetAllMessageQueueItem(int filterMonthLimit = 2);
	}
}