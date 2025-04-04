using Gabriels.CRM.BusinessLayer.BrokerWebsite;
using Gabriels.CRM.BusinessLayer.Entities.Account;
using Gabriels.CRM.BusinessLayer.Entities.Authorization;
using Gabriels.CRM.BusinessLayer.Entities.Common;
using Gabriels.CRM.Common.Authorization;
using Gabriels.CRM.DataAccessLayer.Entities.Common;
using Gabriels.CRM.DataAccessLayerContracts.BrokerWebsite;
using Moq;
using NUnit.Framework;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Gabriels.CRM.BusinessLayer.Tests.BrokerWebsite
{
    [TestFixture]
    public class MlsBLTest
    {
        public MlsBL mlsBL;
        public Mock<IMlsDAL> mlsDal;
        public Mock<IApplicationUserProvider> applicationUserProvider;
        public Mock<ApplicationUser> appUser;
        public Mock<Context> context;

        [SetUp]
        public void Setup()
        {
            mlsDal = new Mock<IMlsDAL>();
            applicationUserProvider = new Mock<IApplicationUserProvider>();
            appUser = new Mock<ApplicationUser>();
            context = new Mock<Context>();

            applicationUserProvider.Setup(provider => provider.GetApplicationUser()).Returns(appUser.Object);
            appUser.SetupGet(user => user.CurrentContext).Returns(() => context.Object);
            mlsBL = new MlsBL(mlsDal.Object, applicationUserProvider.Object);
        }

        [Test]
        public async Task Test_AddOfficeAsync()
        {
            //Arrange
            mlsDal.Setup(dal => dal.SaveOfficeAsync(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<List<StringValueInfo>>(), It.IsAny<bool>(), It.IsAny<bool>()))
                .Returns(Task.FromResult<int>(1));

            //Act
            var result = await mlsBL.AddOfficeAsync(It.IsAny<int>(), It.IsAny<List<StringValue>>());

            //Assert
            Assert.IsTrue(result);
        }

        [Test]
		public async Task Test_DeleteOfficeAsync()
        {
            //Arrange
            mlsDal.Setup(dal => dal.SaveOfficeAsync(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<List<StringValueInfo>>(), It.IsAny<bool>(), It.IsAny<bool>()))
                .Returns(Task.FromResult<int>(1));

            //Act
            var result = await mlsBL.DeleteOfficeAsync(It.IsAny<string>());

            //Assert
            Assert.IsTrue(result);
        }

		[Test]
		public async Task Test_UpdateOfficeAsync()
        {
            //Arrange
            mlsDal.Setup(dal => dal.SaveOfficeAsync(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<List<StringValueInfo>>(), It.IsAny<bool>(), It.IsAny<bool>()))
                .Returns(Task.FromResult<int>(1));

            //Act
            var result = await mlsBL.UpdateOfficeAsync(It.IsAny<int>(), It.IsAny<string>(), It.IsAny<bool>());

            //Assert
            Assert.IsTrue(result);
        }

		[Test]
		public async Task Test_UpdateOfficeStatusAsync()
        {
            //Arrange
            mlsDal.Setup(dal => dal.SaveOfficeAsync(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<List<StringValueInfo>>(), It.IsAny<bool>(), It.IsAny<bool>()))
                .Returns(Task.FromResult<int>(1));

            //Act
            var result = await mlsBL.UpdateOfficeStatusAsync(It.IsAny<string>(), It.IsAny<bool>());

            //Assert
            Assert.IsTrue(result);
        }
    }
}
