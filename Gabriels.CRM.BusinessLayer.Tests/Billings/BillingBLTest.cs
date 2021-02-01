using System.Collections.Generic;
using Gabriels.CRM.BusinessLayer.Billings;
using Gabriels.CRM.DataAccessLayer.Entities.Billings;
using Gabriels.CRM.DataAccessLayerContracts.Billing;
using Moq;
using NUnit.Framework;
using System.Linq;
using System.Threading.Tasks;
using Gabriels.CRM.BusinessLayer.Entities.Billings;

namespace Gabriels.CRM.BusinessLayer.Tests.Billings
{
	[TestFixture]
	public class BillingBLTest
	{
		[Test]
		public async Task Test_GetCustomerBillingAsync()
		{
			var billingDAL = new Mock<IBillingDAL>();

			billingDAL.Setup(dal => dal.GetContractTermsAsync(It.IsAny<int>()))
				.Returns(Task.FromResult(Enumerable.Empty<BillingInfo>()));

			var billingBL = new BillingBL(billingDAL.Object);

			var result = await billingBL.GetCustomerBillingAsync(It.IsAny<int>());

			Assert.IsNotNull(result);
		}

		[Test]
		public async Task Test_SetCustomerBillingAsync()
		{
			var billingDAL = new Mock<IBillingDAL>();

			billingDAL.Setup(dal => dal.SetCustomerBillingsDataAsync(It.IsAny<int>(), new BillingInfo()))
				.Returns(Task.FromResult(It.IsAny<int>()));

			var billingBL = new BillingBL(billingDAL.Object);

			var result = await billingBL.SetCustomerBillingAsync(It.IsAny<int>(), new List<Billing>());

			Assert.IsTrue(result);
		}
	}
}
