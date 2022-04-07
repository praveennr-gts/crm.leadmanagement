using Gabriels.CRM.BusinessLayer.Account.AdminTool;
using Gabriels.CRM.BusinessLayer.Entities.Account;
using Gabriels.CRM.Common.Authorization;
using Gabriels.CRM.DataAccessLayerContracts.Account.AdminTool;
using Gabriels.CRM.DataAccessLayer.Entities.Account.AdminTool;
using Moq;
using NUnit.Framework;
using System.Threading.Tasks;
using Gabriels.CRM.BusinessLayer.Entities.Authorization;

namespace Gabriels.CRM.BusinessLayer.Tests.Account
{
	[TestFixture]
	public class AdminToolSSOBLTest
	{
		[SetUp]
		public void Setup()
		{
		}

		[Test]
		public async Task Test_GetSSORedirectUrlForRealEstateListingsAsync()
		{
			//Arrange
			var adminToolSsoDal = new Mock<IAdminToolSSODAL>();
			var appUserProvider = new Mock<IApplicationUserProvider>();

			adminToolSsoDal.Setup(dal => dal.GetTokenInfo(It.IsAny<string>())).Returns(Task.FromResult(new AdminToolTokenInfo()));

			appUserProvider.Setup(provider => provider.GetApplicationUser())
				.Returns(new ApplicationUser { Website = new Website(), CurrentContext = new Context() });

			var adminToolSsoBl = new AdminToolSSOBL(adminToolSsoDal.Object, appUserProvider.Object);

			//Act
			var result = await adminToolSsoBl.GetSSORedirectUrlForRealEstateListingsAsync(It.IsAny<string>());

			//Assert
			Assert.IsNotNull(result);
		}

		[Test]
		public async Task Test_GetSSORedirectUrlForHomepageCarouselAsync()
		{
			//Arrange
			var adminToolSSODAL = new Mock<IAdminToolSSODAL>();
			var appUserProvider = new Mock<IApplicationUserProvider>();

			adminToolSSODAL.Setup(dal => dal.GetTokenInfo(It.IsAny<string>())).Returns(Task.FromResult(new AdminToolTokenInfo()));

			appUserProvider.Setup(provider => provider.GetApplicationUser())
				.Returns(new ApplicationUser { Website = new Website(), CurrentContext = new Context() });

			var adminToolSSOBL = new AdminToolSSOBL(adminToolSSODAL.Object, appUserProvider.Object);

			//Act
			var result = await adminToolSSOBL.GetSSORedirectUrlForHomepageCarouselAsync(It.IsAny<string>());

			//Assert
			Assert.IsNotNull(result);
		}
	}
}
