using Gabriels.CRM.BusinessLayer.BrokerWebsite;
using Gabriels.CRM.BusinessLayer.Entities.Account;
using Gabriels.CRM.BusinessLayer.Entities.Authorization;
using Gabriels.CRM.BusinessLayer.Entities.BrokerWebsite.HomePage;
using Gabriels.CRM.Common.Authorization;
using Gabriels.CRM.DataAccessLayer.Entities.BrokerWebsite;
using Gabriels.CRM.DataAccessLayer.Entities.BrokerWebsite.HomePage;
using Gabriels.CRM.DataAccessLayerContracts.BrokerWebsite;
using Moq;
using NUnit.Framework;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Gabriels.CRM.BusinessLayer.Tests.BrokerWebsite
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
        public async Task Test_GetDefaultPayloadAsync()
        {
            //Arrange
            agentWebsiteSettingsDAL.Setup(dal => dal.GetDefaultPayloadAsync())
                .Returns(Task.FromResult<string>("testing"));

            //Act
            var result = await agentWebsiteSettingsBL.GetDefaultPayloadAsync();

            //Assert
            Assert.IsNotNull(result);
        }

        [Test]
        public async Task Test_ActivateAsync()
        {
            //Arrange
            agentWebsiteSettingsDAL.Setup(dal => dal.ActivateAsync(It.IsAny<int>(), It.IsAny<string>(), It.IsAny<bool>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>()))
                .Returns(Task.FromResult<int>(1));

            //Act
            var result = await agentWebsiteSettingsBL.ActivateAsync(It.IsAny<string>(), It.IsAny<bool>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>());

            //Assert
            Assert.IsTrue(result);
        }

        [Test]
        public async Task Test_ActivateAsync_ReturnsFalse_WhenDALReturnsZero()
        {
            //Arrange
            agentWebsiteSettingsDAL.Setup(dal => dal.ActivateAsync(It.IsAny<int>(), It.IsAny<string>(), It.IsAny<bool>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>()))
                .Returns(Task.FromResult<int>(0));

            //Act
            var result = await agentWebsiteSettingsBL.ActivateAsync(It.IsAny<string>(), It.IsAny<bool>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>());

            //Assert
            Assert.IsFalse(result);
        }

        [Test]
        public async Task Test_DeActivateAsync()
        {
            //Arrange
            agentWebsiteSettingsDAL.Setup(dal => dal.DeActivateAsync(It.IsAny<int>(), It.IsAny<string>()))
                .Returns(Task.FromResult<int>(1));

            //Act
            var result = await agentWebsiteSettingsBL.DeActivateAsync(It.IsAny<string>());

            //Assert
            Assert.IsTrue(result);
        }

        [Test]
        public async Task Test_DeActivateAsync_ReturnsFalse_WhenDALReturnsZero()
        {
            //Arrange
            agentWebsiteSettingsDAL.Setup(dal => dal.DeActivateAsync(It.IsAny<int>(), It.IsAny<string>()))
                .Returns(Task.FromResult<int>(0));

            //Act
            var result = await agentWebsiteSettingsBL.DeActivateAsync(It.IsAny<string>());

            //Assert
            Assert.IsFalse(result);
        }

        [Test]
        public async Task Test_GetAgentWebsitePlanByIdAgentAsync()
        {
            //Arrange
            agentWebsiteSettingsDAL.Setup(dal => dal.GetAgentWebsitePlanByIdAgentAsync(It.IsAny<string>()))
                .Returns(Task.FromResult(new AgentWebsitePlanDataInfo()));

            //Act
            var result = await agentWebsiteSettingsBL.GetAgentWebsitePlanByIdAgentAsync(It.IsAny<string>());

            //Assert
            Assert.IsNotNull(result);
        }

        [Test]
        public async Task Test_GetHomePageTemplatesAsync()
        {
            //Arrange
            agentWebsiteSettingsDAL.Setup(dal => dal.GetHomePageTemplatesAsync(It.IsAny<int>(), It.IsAny<int>()))
                .Returns(Task.FromResult<IEnumerable<TemplateInfo>>(new List<TemplateInfo>()));

            //Act
            var result = await agentWebsiteSettingsBL.GetHomePageTemplatesAsync(It.IsAny<int>());

            //Assert
            Assert.IsNotNull(result);
        }

        [Test]
        public async Task Test_GetHomePageTemplateByIdAsync()
        {
            //Arrange
            agentWebsiteSettingsDAL.Setup(dal => dal.GetHomePageTemplateByIdAsync(It.IsAny<int>()))
                .Returns(Task.FromResult<TemplateInfo>(new TemplateInfo()));

            //Act
            var result = await agentWebsiteSettingsBL.GetHomePageTemplateByIdAsync(It.IsAny<int>());

            //Assert
            Assert.IsNotNull(result);
        }

        [Test]
        public async Task Test_SaveHomePageTemplateAsync()
        {
            //Arrange
            agentWebsiteSettingsDAL.Setup(dal => dal.SaveHomePageTemplateAsync(It.IsAny<int>(), It.IsAny<TemplateInfo>()))
                .Returns(Task.FromResult<int>(1));

            //Act
            var result = await agentWebsiteSettingsBL.SaveHomePageTemplateAsync(It.IsAny<Template>());

            //Assert
            Assert.IsNotNull(result);
        }

        [Test]
        public async Task Test_SetActiveHomePageTemplateAsync()
        {
            //Arrange
            agentWebsiteSettingsDAL.Setup(dal => dal.SetActiveHomePageTemplateAsync(It.IsAny<int>(), It.IsAny<int>()))
                .Returns(Task.FromResult<int>(1));

            //Act
            var result = await agentWebsiteSettingsBL.SetActiveHomePageTemplateAsync(It.IsAny<int>());

            //Assert
            Assert.IsTrue(result);
        }

        [Test]
        public async Task Test_SetActiveHomePageTemplateAsync_ReturnsFalse_WhenDALReturnsZero()
        {
            //Arrange
            agentWebsiteSettingsDAL.Setup(dal => dal.SetActiveHomePageTemplateAsync(It.IsAny<int>(), It.IsAny<int>()))
                .Returns(Task.FromResult<int>(0));

            //Act
            var result = await agentWebsiteSettingsBL.SetActiveHomePageTemplateAsync(It.IsAny<int>());

            //Assert
            Assert.IsFalse(result);
        }

        [Test]
        public async Task Test_RemoveHomePageTemplateAsync()
        {
            //Arrange
            agentWebsiteSettingsDAL.Setup(dal => dal.RemoveHomePageTemplateAsync(It.IsAny<int>(), It.IsAny<int>()))
                .Returns(Task.FromResult<int>(1));

            //Act
            var result = await agentWebsiteSettingsBL.RemoveHomePageTemplateAsync(It.IsAny<int>());

            //Assert
            Assert.IsTrue(result);
        }

        [Test]
        public async Task Test_RemoveHomePageTemplateAsync_ReturnsFalse_WhenDALReturnsZero()
        {
            //Arrange
            agentWebsiteSettingsDAL.Setup(dal => dal.RemoveHomePageTemplateAsync(It.IsAny<int>(), It.IsAny<int>()))
                .Returns(Task.FromResult<int>(0));

            //Act
            var result = await agentWebsiteSettingsBL.RemoveHomePageTemplateAsync(It.IsAny<int>());

            //Assert
            Assert.IsFalse(result);
        }

        [Test]
        public async Task Test_GetHomePageActiveTemplateAsync()
        {
            //Arrange
            agentWebsiteSettingsDAL.Setup(dal => dal.GetHomePageActiveTemplateAsync(It.IsAny<int>()))
                .Returns(Task.FromResult<TemplateInfo>(new TemplateInfo()));

            //Act
            var result = await agentWebsiteSettingsBL.GetHomePageActiveTemplateAsync();

            //Assert
            Assert.IsNotNull(result);
        }

        [Test]
        public async Task Test_IsSaveButtonEnabledAsync_ReturnsTrue()
        {
            //Arrange
            agentWebsiteSettingsDAL.Setup(dal => dal.IsSaveButtonEnabledAsync(It.IsAny<int>()))
                .Returns(Task.FromResult(true));

            //Act
            var result = await agentWebsiteSettingsBL.IsSaveButtonEnabledAsync();

            //Assert
            Assert.IsTrue(result);
        }

        [Test]
        public async Task Test_IsSaveButtonEnabledAsync_ReturnsFalse()
        {
            //Arrange
            agentWebsiteSettingsDAL.Setup(dal => dal.IsSaveButtonEnabledAsync(It.IsAny<int>()))
                .Returns(Task.FromResult(false));

            //Act
            var result = await agentWebsiteSettingsBL.IsSaveButtonEnabledAsync();

            //Assert
            Assert.IsFalse(result);
        }
    }
}
