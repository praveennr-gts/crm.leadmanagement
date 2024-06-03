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
    public class BrokerBLTest
    {

        public BrokerBL brokerBL;
        public Mock<IBrokerDAL> brokerDAL;
        public Mock<IApplicationUserProvider> applicationUserProvider;
        public Mock<ApplicationUser> appUser;
        public Mock<Context> context;

        [SetUp]
        public void Setup()
        {
            brokerDAL = new Mock<IBrokerDAL>();
            applicationUserProvider = new Mock<IApplicationUserProvider>();
            appUser = new Mock<ApplicationUser>();
            context = new Mock<Context>();

            applicationUserProvider.Setup(provider => provider.GetApplicationUser()).Returns(appUser.Object);
            appUser.SetupGet(user => user.CurrentContext).Returns(() => context.Object);
            brokerBL = new BrokerBL(brokerDAL.Object, applicationUserProvider.Object);
        }

        [Test]
        public async Task Test_GetDomainNameAsync()
        {
            //Arrange
            brokerDAL.Setup(dal => dal.GetDomainNameAsync(It.IsAny<int>()))
                .Returns(Task.FromResult<BrokerDomainInfo>(new BrokerDomainInfo()));

            var brokerBL = new BrokerBL(brokerDAL.Object, applicationUserProvider.Object);

            //Act
            var result = await brokerBL.GetDomainNameAsync();

            //Assert
            Assert.IsNotNull(result);
        }

        [Test]
        public async Task Test_SetDomainNameAsync()
        {
            //Arrange
            brokerDAL.Setup(dal => dal.SetDomainNameAsync(It.IsAny<int>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>()))
                .Returns(Task.FromResult<int>(1));

            var brokerBL = new BrokerBL(brokerDAL.Object, applicationUserProvider.Object);

            //Act
            var result = await brokerBL.SetDomainNameAsync(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>());

            //Assert
            Assert.IsTrue(result);
        }

        [Test]
        public async Task Test_GetBrokerWebsiteDomainStatusCheckAsync()
        {
            //Arrange
            brokerDAL.Setup(dal => dal.GetBrokerWebsiteDomainStatusCheckAsync(It.IsAny<int>()))
                .Returns(Task.FromResult<bool>(true));

            var brokerBL = new BrokerBL(brokerDAL.Object, applicationUserProvider.Object);

            //Act
            var result = await brokerBL.GetBrokerWebsiteDomainStatusCheckAsync();

            //Assert
            Assert.IsTrue(result);
        }
    }
}
