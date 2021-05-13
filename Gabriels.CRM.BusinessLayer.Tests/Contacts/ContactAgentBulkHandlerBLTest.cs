using Gabriels.CRM.BusinessLayer.Contacts;
using Gabriels.CRM.BusinessLayer.Entities.Account;
using Gabriels.CRM.BusinessLayer.Entities.Common;
using Gabriels.CRM.Common.Authorization;
using Gabriels.CRM.DataAccessLayer.Entities.Account;
using Gabriels.CRM.DataAccessLayer.Entities.Common;
using Gabriels.CRM.DataAccessLayerContracts.Account;
using Gabriels.CRM.DataAccessLayerContracts.Contacts;
using Moq;
using NUnit.Framework;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Gabriels.CRM.BusinessLayer.Tests.Contacts
{
	[TestFixture]
	public class ContactAgentBulkHandlerBLTest
	{
		[Test]
		public void Test_BulkUpdateContactAgentAsync()
		{
			//Arrange
			var contactsDAL = new Mock<IContactsDAL>();
			var applicationUserProvider = new Mock<IApplicationUserProvider>();
			var accountDAL = new Mock<IAccountDAL>();

			accountDAL.Setup(dal => dal.GetApplicationUsersByIdAgentsAsync(It.IsAny<IList<string>>()))
				.Returns(Task.FromResult((IEnumerable<AgentInfo>)new List<AgentInfo> { new AgentInfo { AgentName = string.Empty} }));

			applicationUserProvider.Setup(provider => provider.GetApplicationUser())
				.Returns(new ApplicationUser {Website = new Website()});

			contactsDAL.Setup(dal =>
				dal.BulkUpdateContactAgentAsync(It.IsAny<IEnumerable<IntValueInfo>>(), It.IsAny<int>(),
					It.IsAny<string>())).Returns(Task.FromResult(false));

			contactsDAL.Setup(dal => dal.BulkUpdateContactESAgentAsync(It.IsAny<IEnumerable<int>>(), It.IsAny<int>(),
					It.IsAny<int>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>()))
				.Returns(Task.FromResult(false));

			var contactAgentBulkHandlerBL = new ContactAgentBulkHandlerBL(applicationUserProvider.Object,
				contactsDAL.Object, accountDAL.Object);

			//Act
			AsyncTestDelegate testDelegate = async () =>
				await contactAgentBulkHandlerBL.BulkUpdateContactAgentAsync(new List<IntValue> { new IntValue() },
					It.IsAny<string>());

			//Assert
			Assert.DoesNotThrowAsync(testDelegate);
		}
	}
}
