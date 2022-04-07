using System.Threading.Tasks;
using Gabriels.CRM.BusinessLayer.Account;
using Gabriels.CRM.BusinessLayer.Entities.Account;
using Gabriels.CRM.BusinessLayer.Entities.Authorization;
using Gabriels.CRM.Common.Authorization;
using Gabriels.CRM.Common.Web;
using Gabriels.CRM.DataAccessLayerContracts.Account.AdminTool;
using Gabriels.CRM.DataAccessLayer.Entities.Account.AdminTool;
using Moq;
using NUnit.Framework;

namespace Gabriels.CRM.BusinessLayer.Tests.Account
{
	[TestFixture]
	public class WelcomeCardsBLTest
	{
		[SetUp]
		public void Setup()
		{
		}

		[Test]
		public void Test_SendWelcomeCardAsync()
		{
			//Arrange
			var adminToolSSODAL = new Mock<IAdminToolSSODAL>();
			var appUserProvider = new Mock<IApplicationUserProvider>();
			var webRequestor = new Mock<IWebRequester>();

			adminToolSSODAL.Setup(dal => dal.GetTokenInfo(It.IsAny<string>())).Returns(Task.FromResult(new AdminToolTokenInfo()));

			appUserProvider.Setup(provider => provider.GetApplicationUser())
				.Returns(new ApplicationUser { Website = new Website(), CurrentContext = new Context() });

			webRequestor.Setup(requestor => requestor.GetWithNoResultAsync(It.IsAny<string>(), It.IsAny<string>())).Returns(Task.FromResult<object>(null));

			var welcomeCardsBL = new WelcomeCardsBL(adminToolSSODAL.Object, appUserProvider.Object, webRequestor.Object);

			//Act
			AsyncTestDelegate testDelegate = async () => await welcomeCardsBL.SendWelcomeCardAsync("http://admintool.gabriels.net", It.IsAny<string>());

			//Assert
			Assert.DoesNotThrowAsync(testDelegate);
		}
	}
}
