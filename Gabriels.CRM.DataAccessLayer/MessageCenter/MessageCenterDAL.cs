using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Gabriels.CRM.DataAccessLayer.Base;
using Gabriels.CRM.DataAccessLayer.Entities.MessageCenter;
using Gabriels.CRM.DataAccessLayerContracts.Base.Configuration.Sql;
using Gabriels.CRM.DataAccessLayerContracts.Instrumentation;
using Gabriels.CRM.DataAccessLayerContracts.MessageCenter;

namespace Gabriels.CRM.DataAccessLayer.MessageCenter
{
	using Gabriels.CRM.Common.Entities.Enums;

	class MessageCenterDAL : BaseDataAccessLayer, IMessageCenterDAL
	{
		public MessageCenterDAL(ISqlConfigurationProvider sqlConfigurationProvider, IQueryStatsMessageProvider queryStatsMessageProvider)
			: base(sqlConfigurationProvider, queryStatsMessageProvider)
		{
		}

		public async Task<int> PushLeadSMSMessageQueue(int idContact, string body, string toPhoneNumber, int idAppUser, int idAccount, int idAccountGroup)
		{
			return await ExecuteAsync("usp_Utility_PushSMSQueue", new {
				IdContact = idContact,
				Body = body,
				ToPhoneNumber = toPhoneNumber,
				IdAppUser = idAppUser,
				IdAccount = idAccount,
				IdAccountGroup = idAccountGroup
			});
			
		}

		public async Task<int> PushMessageQueue(string authenticationToken, string idAgents, string body, MessageType messageVia = MessageType.Email)
		{
			return await ExecuteAsync("usp_Utility_PushMessageQueue", new {
					AthenticationToken = authenticationToken,
					Body = body,
					IdAgents = idAgents,
					MessageVia = (int) messageVia					
			});
		}

		public async Task<IEnumerable<MessageQueueItemInfo>> GetAllMessageQueueItem(int idAccount, int idAccountGroup, int filterMonthLimit)
		{
			return await QueryAsync<MessageQueueItemInfo>("usp_CRM_GetMessageCenterLog", new { 
				IdAccount = idAccount,
				IdAccountGroup = idAccountGroup,
				FilterMonthLimit = filterMonthLimit
			});
		}
		
	}
}
