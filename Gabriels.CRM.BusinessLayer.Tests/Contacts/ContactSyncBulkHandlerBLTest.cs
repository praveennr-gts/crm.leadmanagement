using Gabriels.CRM.BusinessLayer.Contacts;
using Gabriels.CRM.BusinessLayer.Contacts.Getters;
using Gabriels.CRM.BusinessLayer.Contacts.SyncApi;
using Gabriels.CRM.BusinessLayer.Entities.Account;
using Gabriels.CRM.BusinessLayer.Entities.Common;
using Gabriels.CRM.Common.Authorization;
using Gabriels.CRM.DataAccessLayer.Entities.Contacts;
using Gabriels.CRM.DataAccessLayerContracts.Base.Configuration.ElasticSearch;
using Gabriels.CRM.DataAccessLayerContracts.Contacts;
using Moq;
using NUnit.Framework;
using System.Collections.Generic;
using System.Threading.Tasks;
using Gabriels.CRM.BusinessLayer.Account;

namespace Gabriels.CRM.BusinessLayer.Tests.Contacts
{
	[TestFixture]
	public class ContactSyncBulkHandlerBLTest
	{
		[Test]
		public async Task Test_BulkSyncWithResource()
		{
			//Arrange
			var contactsDAL = new Mock<IContactsDAL>();
			var applicationUserProvider = new Mock<IApplicationUserProvider>();
			var contactSyncApi = new Mock<IContactSyncApi>();
			var elasticSearchConfigurationProvider = new Mock<IElasticSearchConfigurationProvider>();
			var contactESInfoByContactInfoGetter = new Mock<IContactESInfoByContactInfoGetter>();
			var accountBL = new Mock<IAccountBL>(); 

			applicationUserProvider.Setup(provider => provider.GetApplicationUser())
				.Returns(new ApplicationUser {Website = new Website()});

			contactsDAL.Setup(dal => dal.GetContactByIdContactAsync(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<bool>(),
					It.IsAny<bool>()))
				.Returns(Task.FromResult(new ContactInfo()));

			var contactSyncBulkHandlerBL = new ContactSyncBulkHandlerBL(applicationUserProvider.Object,
				contactsDAL.Object, contactSyncApi.Object, elasticSearchConfigurationProvider.Object,
				contactESInfoByContactInfoGetter.Object, accountBL.Object);

			//Act
			AsyncTestDelegate testDelegate = async () =>
				await contactSyncBulkHandlerBL.BulkSyncWithResource(It.IsAny<IEnumerable<IntValue>>());

			//Assert
			Assert.DoesNotThrowAsync(testDelegate);
		}
	}
}