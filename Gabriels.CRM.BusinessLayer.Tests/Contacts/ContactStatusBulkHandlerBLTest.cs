using Gabriels.CRM.BusinessLayer.Configuration;
using Gabriels.CRM.BusinessLayer.Contacts;
using Gabriels.CRM.BusinessLayer.Contacts.Mappers.Metadata.Abstract;
using Gabriels.CRM.BusinessLayer.Entities.Account;
using Gabriels.CRM.BusinessLayer.Entities.Common;
using Gabriels.CRM.Common.Authorization;
using Gabriels.CRM.DataAccessLayer.Entities.Common;
using Gabriels.CRM.DataAccessLayerContracts.Contacts;
using Moq;
using NUnit.Framework;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Gabriels.CRM.BusinessLayer.Tests.Contacts
{
	[TestFixture]
	public class ContactStatusBulkHandlerBLTest
	{
		[Test]
		public async Task Test_BulkUpdateContactStatusAsync()
		{
			//Arrange
			var contactsDAL = new Mock<IContactsDAL>();
			var applicationUserProvider = new Mock<IApplicationUserProvider>();
			// var metadataMapperFactory = new Mock<IMetadataMapperFactory>();
			
			var configurationBL = new Mock<IConfigurationBL>();

			applicationUserProvider.Setup(provider => provider.GetApplicationUser())
				.Returns(new ApplicationUser { Website = new Website() });

			contactsDAL.Setup(dal => dal.BulkUpdateContactStatusAsync(It.IsAny<IEnumerable<IntValueInfo>>(), It.IsAny<int>(), It.IsAny<int>())).Returns(Task.FromResult(false));

			contactsDAL.Setup(dal => dal.BulkUpdateContactESStatusAsync(It.IsAny<IEnumerable<int>>(), It.IsAny<string>())).Returns(Task.FromResult(false));

			var contactStatusBulkHandlerBL = new ContactStatusBulkHandlerBL(applicationUserProvider.Object, contactsDAL.Object, configurationBL.Object);
			// var contactStatusBulkHandlerBL = new ContactStatusBulkHandlerBL(applicationUserProvider.Object, contactsDAL.Object, metadataMapperFactory.Object);

			//Act
			AsyncTestDelegate testDelegate = async () => await contactStatusBulkHandlerBL.BulkUpdateContactStatusAsync(It.IsAny<IEnumerable<IntValue>>(), It.IsAny<int>());

			//Assert
			Assert.DoesNotThrowAsync(testDelegate);

		}
	}
}
