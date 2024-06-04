using Gabriels.CRM.BusinessLayer.AgentWebsite;
using Gabriels.CRM.BusinessLayer.Entities.Account;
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
	public class AgentBLTest
	{

		public AgentBL agentBL;
		public Mock<IAgentDAL> agentDAL;
		public Mock<IApplicationUserProvider> applicationUserProvider;
		public Mock<ApplicationUser> appUser;
		public Mock<Context> context;

		[SetUp]
		public void Setup()
		{
			agentDAL = new Mock<IAgentDAL>();
			applicationUserProvider = new Mock<IApplicationUserProvider>();
			appUser = new Mock<ApplicationUser>();
			context = new Mock<Context>();

			applicationUserProvider.Setup(provider => provider.GetApplicationUser()).Returns(appUser.Object);
			appUser.SetupGet(user => user.CurrentContext).Returns(() => context.Object);
			agentBL = new AgentBL(agentDAL.Object, applicationUserProvider.Object);
		}

		[Test]
		public async Task Test_GetDomainNameAsync()
		{
			//Arrange
			agentDAL.Setup(dal => dal.GetDomainNameAsync(It.IsAny<int>()))
				.Returns(Task.FromResult<AgentDomainInfo>(new AgentDomainInfo()));

			var agentBL = new AgentBL(agentDAL.Object, applicationUserProvider.Object);

			//Act
			var result = await agentBL.GetDomainNameAsync();

			//Assert
			Assert.IsNotNull(result);
		}

		[Test]
		public async Task Test_SetDomainNameAsync()
		{
			//Arrange
			agentDAL.Setup(dal => dal.SetDomainNameAsync(It.IsAny<int>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<bool>(), It.IsAny<bool>()))
				.Returns(Task.FromResult<int>(1));

			var agentBL = new AgentBL(agentDAL.Object, applicationUserProvider.Object);

			//Act
			var result = await agentBL.SetDomainNameAsync(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<bool>(), It.IsAny<bool>());

			//Assert
			Assert.IsTrue(result);
		}

        [Test]
        public async Task Test_GetAgentWebsiteDomainStatusCheckAsync()
        {
            //Arrange
            agentDAL.Setup(dal => dal.GetAgentWebsiteDomainStatusCheckAsync(It.IsAny<int>()))
                .Returns(Task.FromResult<bool>(true));

            var agentBL = new AgentBL(agentDAL.Object, applicationUserProvider.Object);

            //Act
            var result = await agentBL.GetAgentWebsiteDomainStatusCheckAsync();

            //Assert
            Assert.IsTrue(result);
        }
    }
}
