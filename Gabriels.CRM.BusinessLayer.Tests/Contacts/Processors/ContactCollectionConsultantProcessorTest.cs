using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Gabriels.CRM.BusinessLayer.Configuration;
using Gabriels.CRM.BusinessLayer.Contacts.Processsors;
using Gabriels.CRM.BusinessLayer.Entities.Contacts;
using Gabriels.CRM.DataAccessLayer.Entities.Account;
using Gabriels.CRM.DataAccessLayer.Entities.Common;
using Gabriels.CRM.DataAccessLayerContracts.Account;
using Moq;
using NUnit.Framework;

namespace Gabriels.CRM.BusinessLayer.Tests.Contacts.Processors
{
	[TestFixture]
	public class ContactCollectionConsultantProcessorTest
	{
		[Test]
		public async Task Test_ProcessAsync()
		{
			//Arrange
			var accountDAL = new Mock<IAccountDAL>();
			var configurationBL = new Mock<IConfigurationBL>();

			accountDAL.Setup(dal => dal.GetApplicationUsersByIdsAsync(It.IsAny<IEnumerable<IntValueInfo>>()))
				.Returns(Task.FromResult(Enumerable.Empty<ApplicationUserInfo>()));

			var processor = new ContactCollectionConsultantProcessor(accountDAL.Object, configurationBL.Object);

			//Act
			AsyncTestDelegate testDelegate = async () => await processor.ProcessAsync(It.IsAny<IEnumerable<Contact>>());

			//Assert
			Assert.DoesNotThrowAsync(testDelegate);
		}
	}
}
