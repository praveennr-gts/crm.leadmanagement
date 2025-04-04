using Gabriels.CRM.BusinessLayer.Account.AdminTool;
using Gabriels.CRM.BusinessLayer.BrokerWebsite;
using Moq;
using NUnit.Framework;
using System.Threading.Tasks;

namespace Gabriels.CRM.BusinessLayer.Tests.BrokerWebsite
{
	[TestFixture]
	public class BrokerProxyBLTest
	{
		public BrokerProxyBL BrokerProxyBL;
		public Mock<IAdminToolBL> AdminToolBL;

		[SetUp]
		public void Setup()
		{
			AdminToolBL = new Mock<IAdminToolBL>();

			//Arrange
			AdminToolBL.Setup(dal => dal.GetMlsApprovalStatusAsync(It.IsAny<string>(), It.IsAny<int>(), It.IsAny<int>()))
				.Returns(Task.FromResult<string>("Approved"));

			BrokerProxyBL = new BrokerProxyBL(AdminToolBL.Object);
		}

		[Test]
		public async Task Test_GetMlsApprovalStatusAsync()
		{
			//Act
			var result = await BrokerProxyBL.GetMlsApprovalStatusAsync(It.IsAny<string>(), It.IsAny<int>(), It.IsAny<int>());

			//Assert
			Assert.IsNotEmpty(result);
		}
	}
}
