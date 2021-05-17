using Moq;
using Gabriels.CRM.DataAccessLayerContracts.WebsiteSettings;
using System.Threading.Tasks;
using Gabriels.CRM.Common.Authorization;
using Gabriels.CRM.DataAccessLayer.Entities.WebsiteSettings;
using Gabriels.CRM.BusinessLayer.Entities.Account;
using Gabriels.CRM.BusinessLayer.WebsiteSettings;
using Gabriels.CRM.Common.HttpContextInfo;
using NUnit.Framework;

namespace Gabriels.CRM.BusinessLayer.Tests.WebsiteSettings
{
	[TestFixture]
	public class WebsiteSettingsBLTest
	{
		[Test]
		public async Task Test_GetWebsiteSettingsAsync()
		{
			//Arrange
			var websiteSettingsDAL = new Mock<IWebsiteSettingsDAL>();
			var applicationUserProvider = new Mock<IApplicationUserProvider>();
			var httpContextInfoProvider = new Mock<IHttpContextInfoProvider>();

			websiteSettingsDAL.Setup(dal => dal.GetWebsiteSettingsByIdWebsiteAsync(It.IsAny<int>()))
				.Returns(Task.FromResult<SiteSettingsInfo>(new SiteSettingsInfo()));

			applicationUserProvider.Setup(provider => provider.GetApplicationUser()).Returns(new ApplicationUser { Website = new Website() });

			httpContextInfoProvider.Setup(provider => provider.DomainName).Returns(string.Empty);

			var websiteSettingsBL = new WebsiteSettingsBL(websiteSettingsDAL.Object, applicationUserProvider.Object, httpContextInfoProvider.Object);

			//Act
			var result = await websiteSettingsBL.GetWebsiteSettingsAsync();

			//Assert
			Assert.IsNotNull(result);
		}
	}
}
