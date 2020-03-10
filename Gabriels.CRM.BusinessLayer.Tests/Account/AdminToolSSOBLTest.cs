using System.Threading.Tasks;
using Gabriels.CRM.BusinessLayer.Account;
using Gabriels.CRM.BusinessLayer.Entities.Account;
using Gabriels.CRM.Common.Authorization;
using Gabriels.CRM.DataAccessLayer.Account;
using Gabriels.CRM.DataAccessLayer.Entities.Account;
using Moq;
using NUnit.Framework;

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
		public async Task Test_GetSSORedirectUrlForRealestateListingsAsync()
		{
			//Arrange
			var adminToolSSODAL = new Mock<IAdminToolSSODAL>();
			var appUserProvider = new Mock<IApplicationUserProvider>();

			adminToolSSODAL.Setup(dal => dal.GetTokenInfo(It.IsAny<string>())).Returns(Task.FromResult(new AdminToolTokenInfo()));

			appUserProvider.Setup(provider => provider.GetApplicationUser()).Returns(() => new ApplicationUser { Website = new Website() });

			var adminToolSSOBL = new AdminToolSSOBL(adminToolSSODAL.Object, appUserProvider.Object);

			//Act
			var result = await adminToolSSOBL.GetSSORedirectUrlForRealestateListingsAsync(It.IsAny<string>());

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

			appUserProvider.Setup(provider => provider.GetApplicationUser()).Returns(() => new ApplicationUser { Website = new Website() });

			var adminToolSSOBL = new AdminToolSSOBL(adminToolSSODAL.Object, appUserProvider.Object);

			//Act
			var result = await adminToolSSOBL.GetSSORedirectUrlForHomepageCarouselAsync(It.IsAny<string>());

			//Assert
			Assert.IsNotNull(result);
		}
	}
}
