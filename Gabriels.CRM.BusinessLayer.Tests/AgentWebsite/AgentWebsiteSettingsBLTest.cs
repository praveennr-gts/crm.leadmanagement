using Gabriels.CRM.BusinessLayer.AgentWebsite;
using Gabriels.CRM.BusinessLayer.Entities.Account;
using Gabriels.CRM.BusinessLayer.Entities.AgentWebsite;
using Gabriels.CRM.BusinessLayer.Entities.Authorization;
using Gabriels.CRM.Common.Authorization;
using Gabriels.CRM.DataAccessLayer.Entities.AgentWebsite;
using Gabriels.CRM.DataAccessLayerContracts.AgentWebsite;
using Moq;
using NUnit.Framework;
using System.Threading.Tasks;

namespace Gabriels.CRM.BusinessLayer.Tests.AgentWebsite
{
    [TestFixture]
    public class AgentWebsiteSettingsBLTest
    {

        public AgentWebsiteSettingsBL agentWebsiteSettingsBL;
        public Mock<IAgentWebsiteSettingsDAL> agentWebsiteSettingsDAL;
        public Mock<IApplicationUserProvider> applicationUserProvider;
        public Mock<ApplicationUser> appUser;
        public Mock<Context> context;
        public Mock<Website> website;

        [SetUp]
        public void Setup()
        {
            agentWebsiteSettingsDAL = new Mock<IAgentWebsiteSettingsDAL>();
            applicationUserProvider = new Mock<IApplicationUserProvider>();
            appUser = new Mock<ApplicationUser>();
            context = new Mock<Context>();
            website = new Mock<Website>();

            appUser.Object.Website = website.Object;
            applicationUserProvider.Setup(provider => provider.GetApplicationUser()).Returns(appUser.Object);
            appUser.SetupGet(user => user.CurrentContext).Returns(() => context.Object);

            agentWebsiteSettingsBL = new AgentWebsiteSettingsBL(agentWebsiteSettingsDAL.Object, applicationUserProvider.Object);
        }

        [Test]
        public async Task Test_GetSeoAsync()
        {
            //Arrange
            agentWebsiteSettingsDAL.Setup(dal => dal.GetSeoAsync(It.IsAny<int>()))
                .Returns(Task.FromResult<AgentWebsiteSeoInfo>(new AgentWebsiteSeoInfo()));

            //Act
            var result = await agentWebsiteSettingsBL.GetSeoAsync();

            //Assert
            Assert.IsNotNull(result);
        }        

        [Test]
        public async Task Test_SetSeoAsync()
        {
            //Arrange
            agentWebsiteSettingsDAL.Setup(dal => dal.SetSeoAsync(It.IsAny<int>(), It.IsAny<AgentWebsiteSeoInfo>()))
                .Returns(Task.FromResult<int>(1));

            //Act
            var result = await agentWebsiteSettingsBL.SetSeoAsync(It.IsAny<AgentWebsiteSeo>());

            //Assert
            Assert.IsNotNull(result);
        }

        [Test]
        public async Task Test_GetGoogleAnalyticsAsync()
        {
            //Arrange
            agentWebsiteSettingsDAL.Setup(dal => dal.GetGoogleAnalyticsAsync(It.IsAny<int>()))
                .Returns(Task.FromResult(string.Empty));

            //Act
            var result = await agentWebsiteSettingsBL.GetGoogleAnalyticsAsync();

            //Assert
            Assert.IsNotNull(result);
        }

        [Test]
        public async Task Test_SetGoogleAnalyticsAsync()
        {
            //Arrange
            agentWebsiteSettingsDAL.Setup(dal => dal.SetGoogleAnalyticsAsync(It.IsAny<int>(), It.IsAny<string>()))
                .Returns(Task.FromResult<int>(1));

            //Act
            var result = await agentWebsiteSettingsBL.SetGoogleAnalyticsAsync(It.IsAny<string>());

            //Assert
            Assert.IsNotNull(result);
        }

        [Test]
        public async Task Test_GetGoogleTagManagerAsync()
        {
            //Arrange
            agentWebsiteSettingsDAL.Setup(dal => dal.GetGoogleTagManagerAsync(It.IsAny<int>()))
                .Returns(Task.FromResult(string.Empty));

            //Act
            var result = await agentWebsiteSettingsBL.GetGoogleTagManagerAsync();

            //Assert
            Assert.IsNotNull(result);
        }

        [Test]
        public async Task Test_SetGoogleTagManagerAsync()
        {
            //Arrange
            agentWebsiteSettingsDAL.Setup(dal => dal.SetGoogleTagManagerAsync(It.IsAny<int>(), It.IsAny<string>()))
                .Returns(Task.FromResult<int>(1));

            //Act
            var result = await agentWebsiteSettingsBL.SetGoogleTagManagerAsync(It.IsAny<string>());

            //Assert
            Assert.IsNotNull(result);
        }

        [Test]
        public async Task Test_GetGoogleMapsAsync()
        {
            //Arrange
            agentWebsiteSettingsDAL.Setup(dal => dal.GetGoogleMapsAsync(It.IsAny<int>()))
                .Returns(Task.FromResult(string.Empty));

            //Act
            var result = await agentWebsiteSettingsBL.GetGoogleMapsAsync();

            //Assert
            Assert.IsNotNull(result);
        }

        [Test]
        public async Task Test_SetGoogleMapsAsync()
        {
            //Arrange
            agentWebsiteSettingsDAL.Setup(dal => dal.SetGoogleMapsAsync(It.IsAny<int>(), It.IsAny<string>()))
                .Returns(Task.FromResult<int>(1));

            //Act
            var result = await agentWebsiteSettingsBL.SetGoogleMapsAsync(It.IsAny<string>());

            //Assert
            Assert.IsNotNull(result);
        }
    }
}
