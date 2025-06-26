using Gabriels.CRM.BusinessLayer.Account;
using Gabriels.CRM.BusinessLayer.BrokerWebsite;
using Gabriels.CRM.BusinessLayer.Entities.Account;
using Gabriels.CRM.BusinessLayer.Entities.Authorization;
using Gabriels.CRM.BusinessLayer.Security;
using Gabriels.CRM.Common.Authorization;
using Gabriels.CRM.DataAccessLayer.Entities.BrokerWebsite;
using Gabriels.CRM.DataAccessLayerContracts.BrokerWebsite;
using Gabriels.CRM.DataAccessLayerContracts.Base.Configuration.ElasticSearch;
using Moq;
using NUnit.Framework;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Gabriels.CRM.BusinessLayer.Tests.BrokerWebsite
{
	[TestFixture]
	public class BrokerBLTest
	{
		public BrokerBL brokerBL;
		public Mock<IBrokerDAL> brokerDAL;
		public Mock<IApplicationUserProvider> applicationUserProvider;
		public Mock<ApplicationUser> appUser;
		public Mock<Context> context;
		public Mock<IMD5Hasher> md5Hasher;
		public Mock<IAccountBL> accountBL;
		public Mock<IBrokerProxyBL> brokerProxyBL;
		public Mock<IElasticSearchConfigurationProvider> elasticSearchConfigurationProvider;

		[SetUp]
		public void Setup()
		{
			brokerDAL = new Mock<IBrokerDAL>();
			applicationUserProvider = new Mock<IApplicationUserProvider>();
			appUser = new Mock<ApplicationUser>();
			context = new Mock<Context>();
			md5Hasher = new Mock<IMD5Hasher>();
			accountBL = new Mock<IAccountBL>();
			brokerProxyBL = new Mock<IBrokerProxyBL>();
			elasticSearchConfigurationProvider = new Mock<IElasticSearchConfigurationProvider>();

			applicationUserProvider.Setup(provider => provider.GetApplicationUser()).Returns(appUser.Object);
			appUser.SetupGet(user => user.CurrentContext).Returns(() => context.Object);

			brokerBL = new BrokerBL(brokerDAL.Object, applicationUserProvider.Object, md5Hasher.Object,
				accountBL.Object, brokerProxyBL.Object, elasticSearchConfigurationProvider.Object);
		}


		[Test]
		public async Task Test_GetBrokerWebsiteDomainStatusCheckAsync()
		{
			//Arrange
			brokerDAL.Setup(dal => dal.GetBrokerWebsiteDomainStatusCheckAsync(It.IsAny<int>()))
				.Returns(Task.FromResult<bool>(true));

			var brokerBL = new BrokerBL(brokerDAL.Object, applicationUserProvider.Object, md5Hasher.Object,
				accountBL.Object, brokerProxyBL.Object, elasticSearchConfigurationProvider.Object);

			//Act
			var result = await brokerBL.GetBrokerWebsiteDomainStatusCheckAsync();

			//Assert
			Assert.IsTrue(result);
		}

		[Test]
		public async Task Test_GetDomainNameAsync()
		{
			//Arrange
			brokerDAL.Setup(dal => dal.GetDomainNameAsync(It.IsAny<int>()))
				.Returns(Task.FromResult<BrokerDomainInfo>(new BrokerDomainInfo()));

			var brokerBL = new BrokerBL(brokerDAL.Object, applicationUserProvider.Object, md5Hasher.Object,
				accountBL.Object, brokerProxyBL.Object, elasticSearchConfigurationProvider.Object);

			//Act
			var result = await brokerBL.GetDomainNameAsync();

			//Assert
			Assert.IsNotNull(result);
		}


		[Test]
		public async Task Test_SetDomainNameAsync()
		{
			//Arrange
			brokerDAL.Setup(dal => dal.SetDomainNameAsync(It.IsAny<int>(), It.IsAny<string>(), It.IsAny<bool>(),
					It.IsAny<bool>()))
				.Returns(Task.FromResult<int>(1));

			var brokerBL = new BrokerBL(brokerDAL.Object, applicationUserProvider.Object, md5Hasher.Object,
				accountBL.Object, brokerProxyBL.Object, elasticSearchConfigurationProvider.Object);

			//Act
			var result = await brokerBL.SetDomainNameAsync(It.IsAny<string>(), It.IsAny<bool>());

			//Assert
			Assert.IsTrue(result);
		}


		[Test]
		public async Task Test_GetSslTicketStatusAsync()
		{
			//Arrange
			brokerDAL.Setup(dal => dal.GetSslTicketStatusAsync(It.IsAny<int>())).Returns(Task.FromResult<int>(1));

			var brokerBL = new BrokerBL(brokerDAL.Object, applicationUserProvider.Object, md5Hasher.Object,
				accountBL.Object, brokerProxyBL.Object, elasticSearchConfigurationProvider.Object);

			//Act
			var result = await brokerBL.GetSslTicketStatusAsync();

			//Assert
			Assert.IsNotNull(result);
		}

		[Test]
		public async Task Test_GetSslIsAddedStatusAsync()
		{
			//Arrange
			brokerDAL.Setup(dal => dal.GetSslIsAddedStatusAsync(It.IsAny<int>())).Returns(Task.FromResult<bool>(true));

			var brokerBL = new BrokerBL(brokerDAL.Object, applicationUserProvider.Object, md5Hasher.Object,
				accountBL.Object, brokerProxyBL.Object, elasticSearchConfigurationProvider.Object);

			//Act
			var result = await brokerBL.GetSslIsAddedStatusAsync();

			//Assert
			Assert.IsNotNull(result);
		}

		[Test]
		public async Task Test_SetSslCertificateAsync()
		{
			//Arrange
			brokerDAL.Setup(dal => dal.SetSslCertificateAsync(It.IsAny<int>(), It.IsAny<bool>()))
				.Returns(Task.FromResult<int>(1));

			var brokerBL = new BrokerBL(brokerDAL.Object, applicationUserProvider.Object, md5Hasher.Object,
				accountBL.Object, brokerProxyBL.Object, elasticSearchConfigurationProvider.Object);

			//Act
			var result = await brokerBL.SetSslCertificateAsync(It.IsAny<bool>());

			//Assert
			Assert.IsNotNull(result);
		}


		[Test]
		public async Task Test_GetAdminUsersAsync()
		{
			//Arrange
			brokerDAL.Setup(dal => dal.GetAdminUsersAsync(It.IsAny<int>(), It.IsAny<int>()))
				.Returns(Task.FromResult<IEnumerable<AdminUserInfo>>(new List<AdminUserInfo>()));

			var brokerBL = new BrokerBL(brokerDAL.Object, applicationUserProvider.Object, md5Hasher.Object,
				accountBL.Object, brokerProxyBL.Object, elasticSearchConfigurationProvider.Object);

			//Act
			var result = await brokerBL.GetAdminUsersAsync();

			//Assert
			Assert.IsNotNull(result);
		}

		[Test]
		public async Task Test_AddAdminUserAsync()
		{
			//Arrange
			brokerDAL.Setup(dal => dal.AddAdminUserAsync(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<string>(),
					It.IsAny<string>(), It.IsAny<string>(), It.IsAny<bool>(), It.IsAny<string>()))
				.Returns(Task.FromResult(new AdminUserInfo { IdAppUserContext = 1 }));
			accountBL.Setup(a => a.AddEmailNotificationAsync(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<string>(),
					It.IsAny<string>()))
				.Returns(Task.FromResult<bool>(true));

			var brokerBL = new BrokerBL(brokerDAL.Object, applicationUserProvider.Object, md5Hasher.Object,
				accountBL.Object, brokerProxyBL.Object, elasticSearchConfigurationProvider.Object);

			//Act
			var result = await brokerBL.AddAdminUserAsync(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>(),
				It.IsAny<bool>());

			//Assert
			Assert.IsTrue(result);
		}

		[Test]
		public async Task Test_UpdateAdminUserAsync()
		{
			//Arrange
			brokerDAL.Setup(dal => dal.UpdateAdminUserAsync(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<int>(),
					It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<bool>()))
				.Returns(Task.FromResult<int>(1));

			var brokerBL = new BrokerBL(brokerDAL.Object, applicationUserProvider.Object, md5Hasher.Object,
				accountBL.Object, brokerProxyBL.Object, elasticSearchConfigurationProvider.Object);

			//Act
			var result = await brokerBL.UpdateAdminUserAsync(It.IsAny<int>(), It.IsAny<string>(), It.IsAny<string>(),
				It.IsAny<string>(), It.IsAny<bool>());

			//Assert
			Assert.IsTrue(result);
		}

		[Test]
		public async Task Test_DeleteAdminUserAsync()
		{
			//Arrange
			brokerDAL.Setup(dal => dal.DeleteAdminUserAsync(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<int>()))
				.Returns(Task.FromResult<int>(1));

			var brokerBL = new BrokerBL(brokerDAL.Object, applicationUserProvider.Object, md5Hasher.Object,
				accountBL.Object, brokerProxyBL.Object, elasticSearchConfigurationProvider.Object);

			//Act
			var result = await brokerBL.DeleteAdminUserAsync(It.IsAny<int>());

			//Assert
			Assert.IsTrue(result);
		}

		
		[Test]
		public async Task Test_IsWebsiteLaunchedAsync()
		{
			//Arrange
			brokerDAL.Setup(dal => dal.IsWebsiteLaunchedAsync(It.IsAny<int>()))
				.Returns(Task.FromResult<bool>(true));

			var brokerBL = new BrokerBL(brokerDAL.Object, applicationUserProvider.Object, md5Hasher.Object,
				accountBL.Object, brokerProxyBL.Object, elasticSearchConfigurationProvider.Object);

			//Act
			var result = await brokerBL.IsWebsiteLaunchedAsync();

			//Assert
			Assert.IsNotNull(result);
		}

		[Test]
		public async Task Test_MarkWebsiteLaunchedAsync()
		{
			//Arrange
			brokerDAL.Setup(dal => dal.MarkWebsiteLaunchedAsync(It.IsAny<int>()))
				.Returns(Task.FromResult<int>(1));

			var brokerBL = new BrokerBL(brokerDAL.Object, applicationUserProvider.Object, md5Hasher.Object,
				accountBL.Object, brokerProxyBL.Object, elasticSearchConfigurationProvider.Object);

			//Act
			var result = await brokerBL.MarkWebsiteLaunchedAsync();

			//Assert
			Assert.IsNotNull(result);
		}

		[Test]
		public async Task Test_GetLaunchInfoAsync()
		{
			//Arrange
			brokerDAL.Setup(dal => dal.GetLaunchInfoAsync(It.IsAny<int>()))
				.Returns(Task.FromResult<object>(true));

			var brokerBL = new BrokerBL(brokerDAL.Object, applicationUserProvider.Object, md5Hasher.Object,
				accountBL.Object, brokerProxyBL.Object, elasticSearchConfigurationProvider.Object);

			//Act
			var result = await brokerBL.GetLaunchInfoAsync();

			//Assert
			Assert.IsNotNull(result);
		}

		
		[Test]
		public async Task Test_UpdateProfileAsync()
		{
			//Arrange
			brokerDAL.Setup(dal => dal.UpdateProfileAsync(It.IsAny<int>(), It.IsAny<string>(), It.IsAny<string>(),
					It.IsAny<string>(), It.IsAny<string>()))
				.Returns(Task.FromResult<int>(1));

			var brokerBL = new BrokerBL(brokerDAL.Object, applicationUserProvider.Object, md5Hasher.Object,
				accountBL.Object, brokerProxyBL.Object, elasticSearchConfigurationProvider.Object);

			//Act
			var result = await brokerBL.UpdateProfileAsync(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>(),
				It.IsAny<string>());

			//Assert
			Assert.IsTrue(result);
		}


		[Test]
		public async Task Test_MlsApprovalNotificationAsync()
		{
			//Arrange
			brokerDAL.Setup(dal => dal.MlsApprovalNotificationAsync(It.IsAny<int>(), It.IsAny<string>(), It.IsAny<bool>()))
				.Returns(Task.FromResult<int>(1));

			var brokerBL = new BrokerBL(brokerDAL.Object, applicationUserProvider.Object, md5Hasher.Object,
				accountBL.Object, brokerProxyBL.Object, elasticSearchConfigurationProvider.Object);

			//Act
			var result = await brokerBL.MlsApprovalNotificationAsync(It.IsAny<string>(), It.IsAny<bool>());

			//Assert
			Assert.IsTrue(result);
		}

		[Test]
		public async Task Test_GetActiveBrokerWebsitesAsync()
		{
			//Arrange
			brokerDAL.Setup(dal => dal.GetActiveBrokerWebsitesAsync(It.IsAny<string>()))
				.Returns(Task.FromResult<IEnumerable<WebsiteInfo>>(new List<WebsiteInfo>()));

			var brokerBL = new BrokerBL(brokerDAL.Object, applicationUserProvider.Object, md5Hasher.Object,
				accountBL.Object, brokerProxyBL.Object, elasticSearchConfigurationProvider.Object);

			//Act
			var result = await brokerBL.GetActiveBrokerWebsitesAsync(It.IsAny<string>());

			//Assert
			Assert.IsNotNull(result);
		}

		[Test]
		public async Task Test_MarkBrokerageSettingsCompletedAsync()
		{
			//Arrange
			brokerDAL.Setup(dal => dal.MarkBrokerageSettingsCompletedAsync(It.IsAny<int>(), It.IsAny<bool>()))
				.Returns(Task.FromResult<int>(1));

			var brokerBL = new BrokerBL(brokerDAL.Object, applicationUserProvider.Object, md5Hasher.Object,
				accountBL.Object, brokerProxyBL.Object, elasticSearchConfigurationProvider.Object);

			//Act
			var result = await brokerBL.MarkBrokerageSettingsCompletedAsync(It.IsAny<bool>());

			//Assert
			Assert.IsTrue(result);
		}

		[Test]
		public async Task Test_GetBrokerageSettingsPageStatusAsync()
		{
			//Arrange
			brokerDAL.Setup(dal => dal.GetBrokerageSettingsPageStatusAsync(It.IsAny<int>()))
				.Returns(Task.FromResult<bool>(true));

			var brokerBL = new BrokerBL(brokerDAL.Object, applicationUserProvider.Object, md5Hasher.Object,
				accountBL.Object, brokerProxyBL.Object, elasticSearchConfigurationProvider.Object);

			//Act
			var result = await brokerBL.GetBrokerageSettingsPageStatusAsync();

			//Assert
			Assert.IsTrue(result);
		}

		[Test]
		public async Task Test_SaveAddressAsync()
		{
			//Arrange
			applicationUserProvider.Setup(provider => provider.GetApplicationUser())
				.Returns(() => new ApplicationUser { Website = new Website { IdWebsite = 1 } });

			brokerDAL.Setup(dal => dal.SaveAddressAsync(It.IsAny<int>(), It.IsAny<string>(), It.IsAny<string>(),
					It.IsAny<string>(), It.IsAny<string>()))
				.Returns(Task.FromResult<int>(1));

			var brokerBL = new BrokerBL(brokerDAL.Object, applicationUserProvider.Object, md5Hasher.Object,
				accountBL.Object, brokerProxyBL.Object, elasticSearchConfigurationProvider.Object);

			//Act
			var result = await brokerBL.SaveAddressAsync(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>(),
				It.IsAny<string>());

			//Assert
			Assert.IsTrue(result);
		}


		[Test]
		public async Task Test_AddMlsToWebsiteAsync()
		{
			//Arrange
			brokerDAL.Setup(dal => dal.SaveMlsToWebsiteAsync(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<bool>()))
				.Returns(Task.FromResult<int>(1));

			var brokerBL = new BrokerBL(brokerDAL.Object, applicationUserProvider.Object, md5Hasher.Object,
				accountBL.Object, brokerProxyBL.Object, elasticSearchConfigurationProvider.Object);

			//Act
			var result = await brokerBL.AddMlsToWebsiteAsync(It.IsAny<string>(), It.IsAny<int>(), It.IsAny<int>());

			//Assert
			Assert.IsNotNull(result);
		}

		[Test]
		public async Task Test_SetMlsActiveStatusAsync()
		{
			//Arrange
			brokerDAL.Setup(dal => dal.SaveMlsToWebsiteAsync(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<bool>()))
				.Returns(Task.FromResult<int>(1));

			var brokerBL = new BrokerBL(brokerDAL.Object, applicationUserProvider.Object, md5Hasher.Object,
				accountBL.Object, brokerProxyBL.Object, elasticSearchConfigurationProvider.Object);

			//Act
			var result = await brokerBL.AddMlsToWebsiteAsync(It.IsAny<string>(), It.IsAny<int>(), It.IsAny<int>());

			//Assert
			Assert.IsNotNull(result);
		}

		[Test]
		public async Task Test_IsMlsApproved()
		{
			//Arrange
			brokerProxyBL.Setup(bp => bp.GetMlsApprovalStatusAsync(It.IsAny<string>(), It.IsAny<int>(), It.IsAny<int>()))
				.Returns(Task.FromResult<string>("Approved"));

			var brokerBL = new BrokerBL(brokerDAL.Object, applicationUserProvider.Object, md5Hasher.Object,
				accountBL.Object, brokerProxyBL.Object, elasticSearchConfigurationProvider.Object);

			//Act
			var result = await brokerBL.IsMlsApproved(It.IsAny<string>(), It.IsAny<int>(), It.IsAny<int>());

			//Assert
			Assert.IsNotNull(result);
		}
	}
}
