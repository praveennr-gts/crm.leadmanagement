using Gabriels.CRM.BusinessLayer.BrokerWebsite;
using Gabriels.CRM.BusinessLayer.Entities.Account;
using Gabriels.CRM.BusinessLayer.Entities.Authorization;
using Gabriels.CRM.BusinessLayer.Entities.Common;
using Gabriels.CRM.Common.Authorization;
using Gabriels.CRM.DataAccessLayer.Entities.Common;
using Gabriels.CRM.DataAccessLayerContracts.BrokerWebsite;
using Gabriels.CRM.DataAccessLayerContracts.Base.Configuration.ElasticSearch;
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
        public Mock<Context> context;
        public Mock<IBrokerProxyBL> brokerProxyBL;
        public Mock<IElasticSearchConfigurationProvider> elasticSearchConfigurationProvider;

        [SetUp]
        public void Setup()
        {
            mlsDal = new Mock<IMlsDAL>();
            applicationUserProvider = new Mock<IApplicationUserProvider>();
            context = new Mock<Context>();
            brokerProxyBL = new Mock<IBrokerProxyBL>();
            elasticSearchConfigurationProvider = new Mock<IElasticSearchConfigurationProvider>();

            applicationUserProvider.Setup(provider => provider.GetApplicationUser()).Returns(() => new ApplicationUser { CurrentContext = context.Object, Website = new Website { IdWebsite = 1 } });
            mlsBL = new MlsBL(mlsDal.Object, applicationUserProvider.Object, brokerProxyBL.Object, elasticSearchConfigurationProvider.Object);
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
            mlsDal.Setup(dal => dal.SaveOfficeAsync(It.IsAny<int>(), null, It.IsAny<List<StringValueInfo>>(), null, It.IsAny<bool>()))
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
            mlsDal.Setup(dal => dal.SaveOfficeAsync(It.IsAny<int>(), null, It.IsAny<List<StringValueInfo>>(), It.IsAny<bool>(), It.IsAny<bool>()))
                .Returns(Task.FromResult<int>(1));

            //Act
            var result = await mlsBL.UpdateOfficeStatusAsync(It.IsAny<string>(), It.IsAny<bool>());

            //Assert
            Assert.IsTrue(result);
        }

        [Test]
        public async Task Test_SaveMlsAsync()
        {
            //Arrange
            mlsDal.Setup(dal => dal.SaveMlsAsync(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<string>(), It.IsAny<bool>()))
                .Returns(Task.FromResult<int>(1));

            //Act
            var result = await mlsBL.SaveMlsAsync(It.IsAny<int>(), It.IsAny<string>(), It.IsAny<bool>());

            //Assert
            Assert.IsTrue(result);
        }

        [Test]
        public async Task Test_DeleteMlsAsync()
        {
            //Arrange
            mlsDal.Setup(dal => dal.DeleteMlsAsync(It.IsAny<int>(), It.IsAny<int>()))
                .Returns(Task.FromResult<int>(1));

            //Act
            var result = await mlsBL.DeleteMlsAsync(It.IsAny<int>());

            //Assert
            Assert.IsTrue(result);
        }

        [Test]
        public async Task Test_SetMlsActiveStatusAsync()
        {
            //Arrange
            mlsDal.Setup(dal => dal.SetMlsActiveStatusAsync(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<bool>()))
                .Returns(Task.FromResult<int>(1));

            //Act
            var result = await mlsBL.SetMlsActiveStatusAsync(It.IsAny<int>(), It.IsAny<bool>());

            //Assert
            Assert.IsTrue(result);
        }

        [Test]
        public async Task Test_SetMlsAsApprovedAsync()
        {
            //Arrange
            mlsDal.Setup(dal => dal.SetMlsAsApprovedAsync(It.IsAny<int>(), It.IsAny<int>()))
                .Returns(Task.FromResult<int>(1));

            //Act
            var result = await mlsBL.SetMlsAsApprovedAsync(It.IsAny<string>(), It.IsAny<int>(), It.IsAny<int>());

            //Assert
            Assert.IsTrue(result);
        }

        [Test]
        public async Task Test_IsMlsApproved()
        {
            //Arrange
            brokerProxyBL.Setup(bp => bp.GetMlsApprovalStatusAsync(It.IsAny<string>(), It.IsAny<int>(), It.IsAny<int>()))
                .Returns(Task.FromResult<string>("Approved"));

            //Act
            var result = await mlsBL.IsMlsApproved(It.IsAny<string>(), It.IsAny<int>(), It.IsAny<int>());

            //Assert
            Assert.IsNotNull(result);
        }
    }
}
