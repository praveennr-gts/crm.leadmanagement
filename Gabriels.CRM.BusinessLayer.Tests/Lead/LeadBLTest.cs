using System.Linq;
using System.Threading.Tasks;
using Gabriels.CRM.BusinessLayer.Lead;
using Gabriels.CRM.BusinessLayer.TimeZone;
using Gabriels.CRM.Common.Authorization;
using Gabriels.CRM.DataAccessLayer.Entities.Lead;
using Gabriels.CRM.DataAccessLayerContracts.Lead;
using Moq;
using NUnit.Framework;

namespace Gabriels.CRM.BusinessLayer.Tests.Lead
{
	[TestFixture]
	public class LeadBLTest
	{
		[Test]
		public async Task Test_GetCustomerInfoAsync()
		{
			var leadDAL = new Mock<ILeadDAL>();
			var timeZone = new Mock<ITimeZoneBL>();
			var applicationUser = new Mock<IApplicationUserProvider>();

			leadDAL.Setup(dal => dal.GetCustomerInfoAsync(It.IsAny<int>()))
				.Returns(Task.FromResult(Enumerable.Empty<CustomerInfo>()));

			var leadBL = new LeadBL(leadDAL.Object, timeZone.Object, applicationUser.Object);
			var result = await leadBL.GetCustomerInfoAsync(It.IsAny<int>());

			Assert.IsNotNull(result);
		}

		[Test]
		public async Task Test_UpdateCustomerInfoAsync()
		{
			var leadDAL = new Mock<ILeadDAL>();

			leadDAL.Setup(dal => dal.UpdateCustomerInfoAsync(It.IsAny<int>(), It.IsAny<string>(), It.IsAny<string>(),
				It.IsAny<int>(),
				It.IsAny<int>(), It.IsAny<int>(), It.IsAny<int>(), It.IsAny<int>(), It.IsAny<int>(), It.IsAny<int>(),
				It.IsAny<int>(), It.IsAny<int>(), It.IsAny<int>(), It.IsAny<string>(), It.IsAny<string>(),
				It.IsAny<string>())).Returns(Task.FromResult(1));

			var leadBL = new LeadBL(leadDAL.Object);
			var result = await leadBL.UpdateCustomerInfoAsync(It.IsAny<int>(), It.IsAny<string>(), It.IsAny<string>(),
				It.IsAny<int>(),
				It.IsAny<int>(), It.IsAny<int>(), It.IsAny<int>(), It.IsAny<int>(), It.IsAny<int>(), It.IsAny<int>(),
				It.IsAny<int>(), It.IsAny<int>(), It.IsAny<int>(), It.IsAny<string>(), It.IsAny<string>(),
				It.IsAny<string>());

			Assert.IsTrue(result);
		}
	}
}
