using Gabriels.CRM.BusinessLayer.BrokerWebsite;
using Gabriels.CRM.BusinessLayer.Entities.Account;
using Gabriels.CRM.BusinessLayer.Entities.Authorization;
using Gabriels.CRM.Common.Authorization;
using Gabriels.CRM.DataAccessLayerContracts.BrokerWebsite;
using Moq;
using NUnit.Framework;
using System.Threading.Tasks;

namespace Gabriels.CRM.BusinessLayer.Tests.BrokerWebsite
{
    [TestFixture]
    public class BrokerWebsiteNavigationBLTest
    {
        public BrokerWebsiteNavigationBL BrokerWebsiteNavigationBL;
        public Mock<IBrokerWebsiteNavigationDAL> BrokerWebsiteNavigationDAL;
        public Mock<IApplicationUserProvider> applicationUserProvider;
        public Mock<ApplicationUser> appUser;
        public Mock<Context> context;
        public Mock<Website> website;

        [SetUp]
        public void Setup()
        {
            BrokerWebsiteNavigationDAL = new Mock<IBrokerWebsiteNavigationDAL>();
            applicationUserProvider = new Mock<IApplicationUserProvider>();
            appUser = new Mock<ApplicationUser>();
            context = new Mock<Context>();
            website = new Mock<Website>();

            appUser.Object.Website = website.Object;
            applicationUserProvider.Setup(provider => provider.GetApplicationUser()).Returns(appUser.Object);
            appUser.SetupGet(user => user.CurrentContext).Returns(() => context.Object);

            BrokerWebsiteNavigationBL = new BrokerWebsiteNavigationBL(BrokerWebsiteNavigationDAL.Object, applicationUserProvider.Object);
        }

        [Test]
        public async Task Test_GetNavigationAsync()
        {
            //Arrange
            BrokerWebsiteNavigationDAL.Setup(dal => dal.GetNavigationAsync(It.IsAny<int>()))
                .Returns(Task.FromResult(string.Empty));

            //Act
            var result = await BrokerWebsiteNavigationBL.GetNavigationAsync();

            //Assert
            Assert.IsNotNull(result);
        }

        [Test]
        public async Task Test_SaveNavigationAsync()
        {
            //Arrange
            BrokerWebsiteNavigationDAL.Setup(dal => dal.SaveNavigationAsync(It.IsAny<int>(), It.IsAny<string>()))
                .Returns(Task.FromResult<int>(1));

            //Act
            var result = await BrokerWebsiteNavigationBL.SaveNavigationAsync(It.IsAny<string>());

            //Assert
            Assert.IsNotNull(result);
        }
    }
}
