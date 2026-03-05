using Gabriels.CRM.BusinessLayer.BrokerWebsite;
using Gabriels.CRM.BusinessLayer.Entities.Account;
using Gabriels.CRM.BusinessLayer.Entities.Authorization;
using Gabriels.CRM.Common.Authorization;
using Gabriels.CRM.DataAccessLayer.Entities.BrokerWebsite;
using Gabriels.CRM.DataAccessLayerContracts.BrokerWebsite;
using Moq;
using NUnit.Framework;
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
            agentWebsiteSettingsDAL.Setup(dal => dal.ActivateAsync(It.IsAny<int>(), It.IsAny<string>(), It.IsAny<bool>()))
                .Returns(Task.FromResult<int>(1));

            //Act
            var result = await agentWebsiteSettingsBL.ActivateAsync(It.IsAny<string>(), It.IsAny<bool>());

            //Assert
            Assert.IsTrue(result);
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
    }
}
