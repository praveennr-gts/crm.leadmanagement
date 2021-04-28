using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Autofac.Extras.DynamicProxy;
using Gabriels.CRM.Common.Interceptors.Setup;
using Gabriels.CRM.DataAccessLayer.Entities.MessageCenter;

namespace Gabriels.CRM.DataAccessLayerContracts.MessageCenter
{
	using Gabriels.CRM.Common.Entities.Enums;

	[Intercept(InterceptorService.Security)]
	public interface IMessageCenterDAL
	{
		Task<int> PushLeadSMSMessageQueue(int idContact, string body, string toPhoneNumber, int idAppUser, int idAccount, int idAccountGroup);

		Task<int> PushMessageQueue(string authenticationToken, string idAgents, string body, MessageType messageVia = MessageType.Email);

		Task<IEnumerable<MessageQueueItemInfo>> GetAllMessageQueueItem(int idAccount, int idAccountGroup, int filterMonthLimit);
	}
}