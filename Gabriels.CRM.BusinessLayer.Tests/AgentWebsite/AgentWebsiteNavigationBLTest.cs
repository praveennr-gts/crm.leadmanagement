using Gabriels.CRM.BusinessLayer.AgentWebsite;
using Gabriels.CRM.BusinessLayer.Entities.Account;
using Gabriels.CRM.BusinessLayer.Entities.Authorization;
using Gabriels.CRM.Common.Authorization;
using Gabriels.CRM.DataAccessLayerContracts.AgentWebsite;
using Moq;
using NUnit.Framework;
using System.Threading.Tasks;

namespace Gabriels.CRM.BusinessLayer.Tests.AgentWebsite
{
    [TestFixture]
    public class AgentWebsiteNavigationBLTest
    {
        public AgentWebsiteNavigationBL agentWebsiteNavigationBL;
        public Mock<IAgentWebsiteNavigationDAL> agentWebsiteNavigationDAL;
        public Mock<IApplicationUserProvider> applicationUserProvider;
        public Mock<ApplicationUser> appUser;
        public Mock<Context> context;
        public Mock<Website> website;

        [SetUp]
        public void Setup()
        {
            agentWebsiteNavigationDAL = new Mock<IAgentWebsiteNavigationDAL>();
            applicationUserProvider = new Mock<IApplicationUserProvider>();
            appUser = new Mock<ApplicationUser>();
            context = new Mock<Context>();
            website = new Mock<Website>();

            appUser.Object.Website = website.Object;
            applicationUserProvider.Setup(provider => provider.GetApplicationUser()).Returns(appUser.Object);
            appUser.SetupGet(user => user.CurrentContext).Returns(() => context.Object);

            agentWebsiteNavigationBL = new AgentWebsiteNavigationBL(agentWebsiteNavigationDAL.Object, applicationUserProvider.Object);
        }

        [Test]
        public async Task Test_GetNavigationAsync()
        {
            //Arrange
            agentWebsiteNavigationDAL.Setup(dal => dal.GetNavigationAsync(It.IsAny<int>()))
                .Returns(Task.FromResult(string.Empty));

            //Act
            var result = await agentWebsiteNavigationBL.GetNavigationAsync();

            //Assert
            Assert.IsNotNull(result);
        }

        [Test]
        public async Task Test_SaveNavigationAsync()
        {
            //Arrange
            agentWebsiteNavigationDAL.Setup(dal => dal.SaveNavigationAsync(It.IsAny<int>(), It.IsAny<string>()))
                .Returns(Task.FromResult<int>(1));

            //Act
            var result = await agentWebsiteNavigationBL.SaveNavigationAsync(It.IsAny<string>());

            //Assert
            Assert.IsNotNull(result);
        }
    }
}
