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
    }
}
