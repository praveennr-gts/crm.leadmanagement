using System.Threading.Tasks;
using Gabriels.CRM.BusinessLayer.Entities.Account;
using Gabriels.CRM.BusinessLayer.Entities.Authorization;
using Gabriels.CRM.BusinessLayer.SSOUrlProvider;
using Gabriels.CRM.Common.Authorization;
using Gabriels.CRM.DataAccessLayerContracts.SSOUrlProvider;
using Moq;
using NUnit.Framework;

namespace Gabriels.CRM.BusinessLayer.Tests.SSOUrlProvider
{
	[TestFixture]
	public class SSOUrlProviderBLTests
	{
		

		[Test]
		public async Task Test_GetAgentCmsWebsiteUrlAsync()
		{
			var appUserProvider = new Mock<IApplicationUserProvider>();
			var userDAL = new Mock<ISSOUrlProviderDAL>();

			appUserProvider.Setup(provider => provider.GetApplicationUser()).Returns(new ApplicationUser { Website = new Website(), CurrentContext = new Context() });
			userDAL.Setup(dal => dal.GetAgentCmsWebsiteUrlAsync(It.IsAny<string>()))
				.Returns(Task.FromResult(string.Empty));

			var userBL = new SSOUrlProviderBL(userDAL.Object, appUserProvider.Object);
			var result = await userBL.GetAgentCmsWebsiteUrlAsync();

			Assert.IsNotNull(result);
		}
	}
}