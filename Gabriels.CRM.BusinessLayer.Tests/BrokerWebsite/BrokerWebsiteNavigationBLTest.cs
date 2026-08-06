using Gabriels.CRM.BusinessLayer.BrokerWebsite;
using Gabriels.CRM.BusinessLayer.Entities.Account;
using Gabriels.CRM.BusinessLayer.Entities.Authorization;
using Gabriels.CRM.BusinessLayer.Entities.BrokerWebsite;
using Gabriels.CRM.Common.Authorization;
using Gabriels.CRM.DataAccessLayer.Entities.BrokerWebsite;
using Gabriels.CRM.DataAccessLayerContracts.BrokerWebsite;
using Moq;
using NUnit.Framework;
using System.Collections.Generic;
using System.Threading.Tasks;
using Website = Gabriels.CRM.BusinessLayer.Entities.Account.Website;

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

        [Test]
        public async Task Test_GetCustomPageAsync()
        {
            //Arrange
            BrokerWebsiteNavigationDAL.Setup(dal => dal.GetCustomPageAsync(It.IsAny<int>(), It.IsAny<int>()))
                .Returns(Task.FromResult((IEnumerable<CustomPageInfo>)new List<CustomPageInfo>()));

            //Act
            var result = await BrokerWebsiteNavigationBL.GetCustomPageAsync(It.IsAny<int>());

            //Assert
            Assert.IsNotNull(result);
        }

        [Test]
        public async Task Test_SaveCustomPageAsync()
        {
            //Arrange
            BrokerWebsiteNavigationDAL.Setup(dal => dal.SaveCustomPageAsync(It.IsAny<int>(), It.IsAny<CustomPageInfo>()))
                .Returns(Task.FromResult<int>(1));

            //Act
            var result = await BrokerWebsiteNavigationBL.SaveCustomPageAsync(It.IsAny<CustomPage>());

            //Assert
            Assert.IsNotNull(result);
        }

        [Test]
        public async Task Test_RemoveCustomPageAsync()
        {
            //Arrange
            BrokerWebsiteNavigationDAL.Setup(dal => dal.RemoveCustomPageAsync(It.IsAny<int>(), It.IsAny<int>()))
                .Returns(Task.FromResult<int>(1));

            //Act
            var result = await BrokerWebsiteNavigationBL.RemoveCustomPageAsync(It.IsAny<int>());

            //Assert
            Assert.IsNotNull(result);
        }

        [Test]
        public async Task Test_GetCustomPageMetaAsync()
        {
            //Arrange
            BrokerWebsiteNavigationDAL.Setup(dal => dal.GetCustomPageMetaAsync(It.IsAny<int>(), It.IsAny<int>()))
                .Returns(Task.FromResult(string.Empty));

            //Act
            var result = await BrokerWebsiteNavigationBL.GetCustomPageMetaAsync(It.IsAny<int>());

            //Assert
            Assert.IsNotNull(result);
        }

        [Test]
        public async Task Test_SetCustomPageMetaAsync()
        {
            //Arrange
            BrokerWebsiteNavigationDAL.Setup(dal => dal.SetCustomPageMetaAsync(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<string>()))
                .Returns(Task.FromResult<int>(1));

            //Act
            var result = await BrokerWebsiteNavigationBL.SetCustomPageMetaAsync(It.IsAny<int>(), It.IsAny<string>());

            //Assert
            Assert.IsNotNull(result);
        }

        [Test]
        public async Task Test_SaveCustomPageWithResponseAsync()
        {
            //Arrange
            BrokerWebsiteNavigationDAL.Setup(dal => dal.SaveCustomPageWithResponseAsync(It.IsAny<int>(), It.IsAny<CustomPageInfo>()))
                .Returns(Task.FromResult(new CustomPageInfo()));

            //Act
            var result = await BrokerWebsiteNavigationBL.SaveCustomPageWithResponseAsync(It.IsAny<CustomPage>());

            //Assert
            Assert.IsNotNull(result);
        }

        [Test]
        public async Task Test_GetVendorPagesAsync()
        {
            //Arrange
            BrokerWebsiteNavigationDAL.Setup(dal => dal.GetVendorPagesAsync(It.IsAny<int>(), It.IsAny<int>()))
                .Returns(Task.FromResult((IEnumerable<VendorPageInfo>)new List<VendorPageInfo>()));

            //Act
            var result = await BrokerWebsiteNavigationBL.GetVendorPagesAsync(It.IsAny<int>());

            //Assert
            Assert.IsNotNull(result);
        }
    }
}
