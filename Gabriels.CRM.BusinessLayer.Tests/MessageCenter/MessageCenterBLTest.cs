using Gabriels.CRM.BusinessLayer.Entities.Account;
using Gabriels.CRM.BusinessLayer.MessageCenter;
using Gabriels.CRM.BusinessLayer.TimeZone;
using Gabriels.CRM.Common.Authorization;
using Gabriels.CRM.DataAccessLayer.Entities.MessageCenter;
using Gabriels.CRM.DataAccessLayerContracts.MessageCenter;
using Moq;
using NUnit.Framework;
using System.Collections.Generic;
using System.Threading.Tasks;
using Gabriels.CRM.Common.Entities.Enums;


namespace Gabriels.CRM.BusinessLayer.Tests.MassEmail
{
	[TestFixture]
	public class MessageCenterBLTest
	{
		[Test]
		public async Task Test_PushLeadSMSMessageQueue()
		{
			//Arrange
			var messageCenterDAL = new Mock<IMessageCenterDAL>();
			var applicationUserProvider = new Mock<IApplicationUserProvider>();
			
			messageCenterDAL.Setup(dal => dal.PushLeadSMSMessageQueue(It.IsAny<int>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<int>(), It.IsAny<int>(), It.IsAny<int>()))
				.Returns(Task.FromResult<int>(1));

			applicationUserProvider.Setup(provider => provider.GetApplicationUser()).Returns(new ApplicationUser { CurrentContext = new Entities.Authorization.Context() });

			var messageCenterBL = new MessageCenterBL(messageCenterDAL.Object, applicationUserProvider.Object);

			//Act
			var result = await messageCenterBL.PushLeadSMSMessageQueue(It.IsAny<int>(), It.IsAny<string>(), It.IsAny<string>());

			//Assert
			Assert.IsNotNull(result);
		}

		[Test]
		public async Task Test_PushMessageQueue()
		{
			//Arrange
			var messageCenterDAL = new Mock<IMessageCenterDAL>();
			var applicationUserProvider = new Mock<IApplicationUserProvider>();
			

			messageCenterDAL.Setup(dal => dal.PushMessageQueue(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<MessageType>()))
				.Returns(Task.FromResult<int>(1));

			applicationUserProvider.Setup(provider => provider.GetApplicationUser()).Returns(new ApplicationUser());

			var messageCenterBL = new MessageCenterBL(messageCenterDAL.Object, applicationUserProvider.Object);

			//Act
			var result = await messageCenterBL.PushMessageQueue(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<MessageType>());

			//Assert
			Assert.IsNotNull(result);
		}

		[Test]
		public async Task Test_GetAllMessageQueueItem()
		{
			//Arrange
			var messageCenterDAL = new Mock<IMessageCenterDAL>();
			var applicationUserProvider = new Mock<IApplicationUserProvider>();
			var timeZoneBL = new Mock<ITimeZoneBL>();

			messageCenterDAL.Setup(dal => dal.GetAllMessageQueueItem(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<int>()))
				.Returns(Task.FromResult<IEnumerable<MessageQueueItemInfo>>(new List<MessageQueueItemInfo>()));

			applicationUserProvider.Setup(provider => provider.GetApplicationUser()).Returns(new ApplicationUser { CurrentContext = new Entities.Authorization.Context()});

			var messageCenterBL = new MessageCenterBL(messageCenterDAL.Object, applicationUserProvider.Object, timeZoneBL.Object);

			//Act
			var result = await messageCenterBL.GetAllMessageQueueItem(It.IsAny<int>());

			//Assert
			Assert.IsNotNull(result);
		}
		
	}
}


