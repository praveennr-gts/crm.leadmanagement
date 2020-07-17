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
using Gabriels.CRM.DataAccessLayer.Entities.Common;
using Gabriels.CRM.DataAccessLayerContracts.Account;

namespace Gabriels.CRM.BusinessLayer.Tests.Contacts
{
	[TestFixture]
	public class ContactSharedAgentBulkHandlerBLTest
	{
		[Test]
		public async Task Test_BulkUpdateContactSharedAgentAsync()
		{
			//Arrange
			var contactsDAL = new Mock<IContactsDAL>();
			var applicationUserProvider = new Mock<IApplicationUserProvider>();
			var elasticSearchConfigurationProvider = new Mock<IElasticSearchConfigurationProvider>();

		applicationUserProvider.Setup(provider => provider.GetApplicationUser())
				.Returns(new ApplicationUser {Website = new Website()});

			contactsDAL.Setup(dal => dal.BulkUpdateContactSharedAgentAsync(It.IsAny<int>(),
				It.IsAny<IEnumerable<IntValueInfo>>(), It.IsAny<IEnumerable<IntValueInfo>>()));

			var contactSyncBulkHandlerBL = new ContactSharedAgentBulkHandlerBL(applicationUserProvider.Object,
				contactsDAL.Object, elasticSearchConfigurationProvider.Object);

			//Act
			AsyncTestDelegate testDelegate = async () =>
				await contactSyncBulkHandlerBL.BulkUpdateContactSharedAgentAsync(It.IsAny<IEnumerable<IntValue>>(),
					It.IsAny<IEnumerable<IntValue>>());

			//Assert
			Assert.DoesNotThrowAsync(testDelegate);
		}
	}
}