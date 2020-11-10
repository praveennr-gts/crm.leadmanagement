using Gabriels.CRM.BusinessLayer.Entities.Account;
using Gabriels.CRM.BusinessLayer.Entities.Authorization;
using Gabriels.CRM.BusinessLayer.EWS;
using Gabriels.CRM.Common.Authorization;
using Gabriels.CRM.DataAccessLayer.Entities.ContactsES;
using Gabriels.CRM.DataAccessLayer.Entities.EWS;
using Gabriels.CRM.DataAccessLayerContracts.EWS;
using Gabriels.CRM.DataAccessLayerContracts.EWS.Getters;
using Moq;
using NUnit.Framework;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace Gabriels.CRM.BusinessLayer.Tests.EWS
{
	[TestFixture]
	public class EWSContactsBLTests
	{
		[Test]
		public async Task Test_ShouldSyncXcelerateToExchange()
		{
			//Arrange
			var contactsToSyncGetter = new Mock<IContactsToSyncGetter>();
			var applicationUserProvider = new Mock<IApplicationUserProvider>();

			contactsToSyncGetter.Setup(getter => getter.ShouldSyncXcelerateToExchange(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<DateTime?>(), It.IsAny<DateTime>()))
				.Returns(Task.FromResult(It.IsAny<bool>()));
			applicationUserProvider.Setup(provider => provider.GetApplicationUser())
				.Returns(new ApplicationUser
				{
					Website = new Website { IdWebsite = 0 },
					Token = Convert.ToBase64String(Guid.NewGuid().ToByteArray()),
					CurrentContext = new Context()
				});

			var ewsContactsBL = new EWSContactsBL(applicationUserProvider.Object, contactsToSyncGetter.Object);

			//Act
			var result = await ewsContactsBL.ShouldSyncXcelerateToExchange(It.IsAny<DateTime?>(), It.IsAny<DateTime>());

			//Assert
			Assert.IsNotNull(result);
		}

		[Test]
		public async Task Test_GetCrmContactsAsync()
		{
			//Arrange
			var applicationUserProvider = new Mock<IApplicationUserProvider>();
			var ewsContactsDAL = new Mock<IEWSContactsDAL>();			
			var contactsToSyncGetter = new Mock<IContactsToSyncGetter>();

			applicationUserProvider.Setup(provider => provider.GetApplicationUser())
				.Returns(new ApplicationUser
				{
					Website = new Website { IdWebsite = 0 },
					Token = Convert.ToBase64String(Guid.NewGuid().ToByteArray()),
					CurrentContext = new Context()
				});

			contactsToSyncGetter.Setup(getter => getter.GetAsync(It.IsAny<string>(), It.IsAny<string>()))
				.Returns(Task.FromResult(Enumerable.Empty<ContactESInfo>()));

			ewsContactsDAL.Setup(dal => dal.GetDeletedCrmContactsAsync(It.IsAny<int>(), It.IsAny<int>()))
			.Returns(Task.FromResult(Enumerable.Empty<CrmContactInfo>()));


			var ewsContactsBL = new EWSContactsBL(applicationUserProvider.Object, ewsContactsDAL.Object, contactsToSyncGetter.Object);

			//Act
			var result = await ewsContactsBL.GetCrmContactsAsync(It.IsAny<int>());

			//Assert
			Assert.IsNotNull(result);
		}

		[Test]
		public async Task Test_UpdateContactAsync()
		{
			//Arrange
			var applicationUserProvider = new Mock<IApplicationUserProvider>();
			var ewsContactsDAL = new Mock<IEWSContactsDAL>();
			var contactsToSyncGetter = new Mock<IContactsToSyncGetter>();

			applicationUserProvider.Setup(provider => provider.GetApplicationUser())
				.Returns(new ApplicationUser
				{
					Website = new Website { IdWebsite = 0 },
					Token = Convert.ToBase64String(Guid.NewGuid().ToByteArray()),
					CurrentContext = new Context()
				});

			ewsContactsDAL.Setup(dal => dal.UpdateContactAsync(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<DateTime?>(), It.IsAny<int>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>()))
			.Returns(Task.FromResult(It.IsAny<bool>()));


			var ewsContactsBL = new EWSContactsBL(applicationUserProvider.Object, ewsContactsDAL.Object, contactsToSyncGetter.Object);

			//Act
			var result = await ewsContactsBL.UpdateContactAsync(It.IsAny<int>(), It.IsAny<DateTime?>(), It.IsAny<int>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>());

			//Assert
			Assert.IsNotNull(result);
		}

		[Test]
		public async Task Test_UpdateContactExternalSyncIdAsync()
		{
			//Arrange
			var applicationUserProvider = new Mock<IApplicationUserProvider>();
			var ewsContactsDAL = new Mock<IEWSContactsDAL>();
			var contactsToSyncGetter = new Mock<IContactsToSyncGetter>();

			applicationUserProvider.Setup(provider => provider.GetApplicationUser())
				.Returns(new ApplicationUser
				{
					Website = new Website { IdWebsite = 0 },
					Token = Convert.ToBase64String(Guid.NewGuid().ToByteArray()),
					CurrentContext = new Context()
				});

			ewsContactsDAL.Setup(dal => dal.UpdateContactExternalSyncIdAsync(It.IsAny<string>(), It.IsAny<int>(), It.IsAny<string>(), It.IsAny<int>()))
			.Returns(Task.FromResult(It.IsAny<bool>()));


			var ewsContactsBL = new EWSContactsBL(applicationUserProvider.Object, ewsContactsDAL.Object, contactsToSyncGetter.Object);

			//Act
			var result = await ewsContactsBL.UpdateContactExternalSyncIdAsync(It.IsAny<int>(), It.IsAny<string>(), It.IsAny<int>());

			//Assert
			Assert.IsNotNull(result);
		}

		[Test]
		public async Task Test_DeleteContactAsync()
		{
			//Arrange
			var applicationUserProvider = new Mock<IApplicationUserProvider>();
			var ewsContactsDAL = new Mock<IEWSContactsDAL>();
			var contactsToSyncGetter = new Mock<IContactsToSyncGetter>();

			applicationUserProvider.Setup(provider => provider.GetApplicationUser())
				.Returns(new ApplicationUser
				{
					Website = new Website { IdWebsite = 0 },
					Token = Convert.ToBase64String(Guid.NewGuid().ToByteArray()),
					CurrentContext = new Context()
				});

			ewsContactsDAL.Setup(dal => dal.DeleteContactAsync(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<DateTime?>(), It.IsAny<int>()))
			.Returns(Task.FromResult(It.IsAny<bool>()));


			var ewsContactsBL = new EWSContactsBL(applicationUserProvider.Object, ewsContactsDAL.Object, contactsToSyncGetter.Object);

			//Act
			var result = await ewsContactsBL.DeleteContactAsync(It.IsAny<int>(), It.IsAny<DateTime?>(), It.IsAny<int>());

			//Assert
			Assert.IsNotNull(result);
		}

		[Test]
		public async Task Test_AddContactAsync()
		{
			//Arrange
			var applicationUserProvider = new Mock<IApplicationUserProvider>();
			var ewsContactsDAL = new Mock<IEWSContactsDAL>();
			var contactsToSyncGetter = new Mock<IContactsToSyncGetter>();

			applicationUserProvider.Setup(provider => provider.GetApplicationUser())
				.Returns(new ApplicationUser
				{
					Website = new Website { IdWebsite = 0 },
					Token = Convert.ToBase64String(Guid.NewGuid().ToByteArray()),
					CurrentContext = new Context()
				});

			ewsContactsDAL.Setup(dal => dal.AddContactAsync(It.IsAny<string>(), It.IsAny<int>(), It.IsAny<int>(), It.IsAny<int>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<DateTime>(), It.IsAny<int>()))
			.Returns(Task.FromResult(It.IsAny<int>()));


			var ewsContactsBL = new EWSContactsBL(applicationUserProvider.Object, ewsContactsDAL.Object, contactsToSyncGetter.Object);

			//Act
			var result = await ewsContactsBL.AddContactAsync(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<DateTime>(), It.IsAny<int>());

			//Assert
			Assert.IsNotNull(result);
		}
	}
}
