using System;
using AutoMapper;
using Gabriels.CRM.BusinessLayer.Entities.MessageCenter;
using Gabriels.CRM.DataAccessLayer.Entities.MessageCenter;

namespace Gabriels.CRM.BusinessLayer.MessageCenter
{
	public class MessageCenterMapperProfile : Profile
	{
		public MessageCenterMapperProfile()
		{
			CreateMap<MessageQueueItemInfo, MessageQueueItem>();
		}
	}
}
