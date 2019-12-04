using Gabriels.CRM.BusinessLayer.Contacts;
using Gabriels.CRM.BusinessLayer.Contacts.Mappers.Metadata.Abstract;
using Gabriels.CRM.BusinessLayer.Entities.Account;
using Gabriels.CRM.BusinessLayer.Entities.Common;
using Gabriels.CRM.BusinessLayer.Entities.Contacts;
using Gabriels.CRM.Common.Authorization;
using Gabriels.CRM.DataAccessLayer.Entities.Common;
using Gabriels.CRM.DataAccessLayer.Entities.Contacts;
using Gabriels.CRM.DataAccessLayerContracts.Contacts;
using Moq;
using NUnit.Framework;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Gabriels.CRM.BusinessLayer.Tests.Contacts
{
	[TestFixture]
	public class ContactTypesBulkHandlerBLTest
	{
		[Test]
		public async Task Test_BulkUpdateContactTypesAsync()
		{
			//Arrange
			var contactsDAL = new Mock<IContactsDAL>();
			var applicationUserProvider = new Mock<IApplicationUserProvider>();
			var metadataMapperFactory = new Mock<IMetadataMapperFactory>();

			applicationUserProvider.Setup(provider => provider.GetApplicationUser())
				.Returns(new ApplicationUser { Website = new Website() });

			contactsDAL.Setup(dal => dal.BulkUpdateContactTypesAsync(It.IsAny<IEnumerable<IntValueInfo>>(), It.IsAny<IEnumerable<ContactTypeInfo>>(), It.IsAny<int>())).Returns(Task.FromResult(false));

			contactsDAL.Setup(dal => dal.BulkUpdateContactESTypesAsync(It.IsAny<IEnumerable<int>>(), It.IsAny<IEnumerable<string>>())).Returns(Task.FromResult(false));

			var contactTypesBulkHandlerBL = new ContactTypesBulkHandlerBL(applicationUserProvider.Object, contactsDAL.Object, metadataMapperFactory.Object);

			//Act
			AsyncTestDelegate testDelegate = async () => await contactTypesBulkHandlerBL.BulkUpdateContactTypesAsync(It.IsAny<IEnumerable<IntValue>>(), It.IsAny<IEnumerable<ContactType>>());

			//Assert
			Assert.DoesNotThrowAsync(testDelegate);

		}
	}
}

