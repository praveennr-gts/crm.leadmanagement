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
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Gabriels.CRM.BusinessLayer.Tests.Contacts
{
	[TestFixture]
	public class ContactStatusBulkHandlerBLTest
	{
		[Test]
		public void Test_BulkUpdateContactStatusAsync()
		{
			//Arrange
			var contactsDAL = new Mock<IContactsDAL>();
			var applicationUserProvider = new Mock<IApplicationUserProvider>();
			var metadataMapperFactory = new Mock<IMetadataMapperFactory>();
			var contactStatusMetadataMapper = new Mock<IContactStatusMetadataMapper>();

			metadataMapperFactory.Setup(factory => factory.ContactStatusMetadataMapper).Returns(contactStatusMetadataMapper.Object);

			applicationUserProvider.Setup(provider => provider.GetApplicationUser())
				.Returns(new ApplicationUser { Website = new Website() });

			contactsDAL.Setup(dal => dal.BulkUpdateContactStatusAsync(It.IsAny<IEnumerable<IntValueInfo>>(), It.IsAny<int>(), It.IsAny<int>())).Returns(Task.FromResult(DateTime.Now));

			contactsDAL.Setup(dal => dal.BulkUpdateContactESStatusAsync(It.IsAny<IEnumerable<int>>(), It.IsAny<string>(), It.IsAny<DateTime>())).Returns(Task.FromResult(false));

			var contactStatusBulkHandlerBL = new ContactStatusBulkHandlerBL(applicationUserProvider.Object, contactsDAL.Object, metadataMapperFactory.Object);

			//Act
			AsyncTestDelegate testDelegate = async () => await contactStatusBulkHandlerBL.BulkUpdateContactStatusAsync(It.IsAny<IEnumerable<IntValue>>(), It.IsAny<int>());

			//Assert
			Assert.DoesNotThrowAsync(testDelegate);

		}
	}
}
