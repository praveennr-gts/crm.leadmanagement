using Gabriels.CRM.BusinessLayer.AgentWebsite;
using Gabriels.CRM.BusinessLayer.Entities.Account;
using Gabriels.CRM.BusinessLayer.Entities.AgentWebsite;
using Gabriels.CRM.BusinessLayer.Entities.Authorization;
using Gabriels.CRM.Common.Authorization;
using Gabriels.CRM.DataAccessLayer.Entities.AgentWebsite;
using Gabriels.CRM.DataAccessLayerContracts.AgentWebsite;
using Moq;
using NUnit.Framework;
using System.Collections.Generic;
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

        [Test]
        public async Task Test_GetCustomPageAsync()
        {
            //Arrange
            agentWebsiteNavigationDAL.Setup(dal => dal.GetCustomPageAsync(It.IsAny<int>(), It.IsAny<int>()))
                .Returns(Task.FromResult((IEnumerable<CustomPageInfo>)new List<CustomPageInfo>()));

            //Act
            var result = await agentWebsiteNavigationBL.GetCustomPageAsync(It.IsAny<int>());

            //Assert
            Assert.IsNotNull(result);
        }

        [Test]
        public async Task Test_SaveCustomPageAsync()
        {
            //Arrange
            agentWebsiteNavigationDAL.Setup(dal => dal.SaveCustomPageAsync(It.IsAny<int>(), It.IsAny<CustomPageInfo>()))
                .Returns(Task.FromResult<int>(1));

            //Act
            var result = await agentWebsiteNavigationBL.SaveCustomPageAsync(It.IsAny<CustomPage>());

            //Assert
            Assert.IsNotNull(result);
        }

        [Test]
        public async Task Test_RemoveCustomPageAsync()
        {
            //Arrange
            agentWebsiteNavigationDAL.Setup(dal => dal.RemoveCustomPageAsync(It.IsAny<int>(), It.IsAny<int>()))
                .Returns(Task.FromResult<int>(1));

            //Act
            var result = await agentWebsiteNavigationBL.RemoveCustomPageAsync(It.IsAny<int>());

            //Assert
            Assert.IsNotNull(result);
        }

        [Test]
        public async Task Test_GetCustomPageMetaAsync()
        {
            //Arrange
            agentWebsiteNavigationDAL.Setup(dal => dal.GetCustomPageMetaAsync(It.IsAny<int>(), It.IsAny<int>()))
                .Returns(Task.FromResult(string.Empty));

            //Act
            var result = await agentWebsiteNavigationBL.GetCustomPageMetaAsync(It.IsAny<int>());

            //Assert
            Assert.IsNotNull(result);
        }

        [Test]
        public async Task Test_SetCustomPageMetaAsync()
        {
            //Arrange
            agentWebsiteNavigationDAL.Setup(dal => dal.SetCustomPageMetaAsync(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<string>()))
                .Returns(Task.FromResult<int>(1));

            //Act
            var result = await agentWebsiteNavigationBL.SetCustomPageMetaAsync(It.IsAny<int>(), It.IsAny<string>());

            //Assert
            Assert.IsNotNull(result);
        }

        [Test]
        public async Task Test_SaveCustomPageWithResponseAsync()
        {
            //Arrange
            agentWebsiteNavigationDAL.Setup(dal => dal.SaveCustomPageWithResponseAsync(It.IsAny<int>(), It.IsAny<CustomPageInfo>()))
                .Returns(Task.FromResult(new CustomPageInfo()));

            //Act
            var result = await agentWebsiteNavigationBL.SaveCustomPageWithResponseAsync(It.IsAny<CustomPage>());

            //Assert
            Assert.IsNotNull(result);
        }

        [Test]
        public async Task Test_GetVendorPagesAsync()
        {
            //Arrange
            agentWebsiteNavigationDAL.Setup(dal => dal.GetVendorPagesAsync(It.IsAny<int>(), It.IsAny<int>()))
                .Returns(Task.FromResult((IEnumerable<VendorPageInfo>)new List<VendorPageInfo>()));

            //Act
            var result = await agentWebsiteNavigationBL.GetVendorPagesAsync(It.IsAny<int>());

            //Assert
            Assert.IsNotNull(result);
        }
    }
}
