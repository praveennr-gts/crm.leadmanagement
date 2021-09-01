
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Gabriels.CRM.BusinessLayer.Base;
using Gabriels.CRM.BusinessLayer.Entities.MessageCenter;
using Gabriels.CRM.BusinessLayer.TimeZone;
using Gabriels.CRM.Common.Authorization;
using Gabriels.CRM.Common.Entities.Enums;
using Gabriels.CRM.DataAccessLayerContracts.MessageCenter;

namespace Gabriels.CRM.BusinessLayer.MessageCenter
{
	public class MessageCenterBL : BaseBL, IMessageCenterBL
	{
		private readonly IMessageCenterDAL _messageCenterDAL;
		private readonly IApplicationUserProvider _applicationUserProvider;
		private readonly ITimeZoneBL _timeZoneBL;

		public MessageCenterBL(IMessageCenterDAL messageCenterDAL, IApplicationUserProvider applicationUserProvider)
		{
			_messageCenterDAL = messageCenterDAL;

			_applicationUserProvider = applicationUserProvider;
			
		}
		public MessageCenterBL(IMessageCenterDAL messageCenterDAL, IApplicationUserProvider applicationUserProvider, ITimeZoneBL timeZoneBL)
		{
			_messageCenterDAL = messageCenterDAL;

			_applicationUserProvider = applicationUserProvider;

			_timeZoneBL = timeZoneBL;
		}

		public async Task<bool> PushLeadSMSMessageQueue(int idContact, string body, string toPhoneNumber)
		{
			var user = _applicationUserProvider.GetApplicationUser();

			var result = await _messageCenterDAL.PushLeadSMSMessageQueue(idContact, body, toPhoneNumber, user.IdAppUser, user.CurrentContext.IdAccount, user.CurrentContext.IdAccountGroup);

			return result > 0;
		}

		public async Task<bool> PushMessageQueue(string idAgents, string body, MessageType messageVia = MessageType.Email)
		{
			var user = _applicationUserProvider.GetApplicationUser();

			var result = await _messageCenterDAL.PushMessageQueue(user.Token, idAgents, body, messageVia);

			return result > 0;
		}

		public async Task<IEnumerable<MessageQueueItem>> GetAllMessageQueueItem(int filterMonthLimit = 2)
		{
			var user = _applicationUserProvider.GetApplicationUser();

			var result = await _messageCenterDAL.GetAllMessageQueueItem(user.CurrentContext.IdAccount, user.CurrentContext.IdAccountGroup, filterMonthLimit);

			var items =  Mapper.Map<IEnumerable<MessageQueueItem>>(result);

			foreach(MessageQueueItem item in items)
			{
				item.DateCreated = _timeZoneBL.ConvertDateTimeToString(_timeZoneBL.ConvertToLocalDateTime(item.DateCreated, user.UTCOffsetMinutes)) ?? String.Empty;
			}

			return items;
			
		}		
	}
}
