using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Gabriels.CRM.BusinessLayer.Contacts.Getters;
using Gabriels.CRM.BusinessLayer.Contacts.Processsors;
using Gabriels.CRM.BusinessLayer.Deals.Processsors;
using Gabriels.CRM.BusinessLayer.Entities.Account;
using Gabriels.CRM.BusinessLayer.Entities.Contacts;
using Gabriels.CRM.BusinessLayer.Entities.Deals;
using Gabriels.CRM.BusinessLayer.TimeZone;
using Gabriels.CRM.Common.Authorization;
using Gabriels.CRM.DataAccessLayer.Entities.Account;
using Gabriels.CRM.DataAccessLayer.Entities.Common;
using Gabriels.CRM.DataAccessLayerContracts.Contacts.Getters;
using Moq;
using NUnit.Framework;

namespace Gabriels.CRM.BusinessLayer.Tests.Contacts.Processors
{
	[TestFixture]
	public class DealCollectionProcessorTest
	{
		[Test]
		public async Task Test_ProcessAsync()
		{
			//Arrange
			var applicationUserProvider = new Mock<IApplicationUserProvider>();
			var timeZoneBL = new Mock<ITimeZoneBL>();
			var contactsByContactIdsAllFieldsResultGetter = new Mock<IContactsByContactIdsAllFieldsResultGetter>();
			var contactInfoByContactESInfoGetter = new Mock<IContactInfoByContactESInfoGetter>();

			applicationUserProvider.Setup(provider => provider.GetApplicationUser())
				.Returns(new ApplicationUser { Website = new Website() });

			var processor = new DealCollectionProcessor(applicationUserProvider.Object, timeZoneBL.Object, contactsByContactIdsAllFieldsResultGetter.Object, contactInfoByContactESInfoGetter.Object);

			//Act
			AsyncTestDelegate testDelegate = async () => await processor.ProcessAsync(new List<Deal> { new Deal { IdContact = 1 } });

			//Assert
			Assert.DoesNotThrowAsync(testDelegate);
		}
	}
}

