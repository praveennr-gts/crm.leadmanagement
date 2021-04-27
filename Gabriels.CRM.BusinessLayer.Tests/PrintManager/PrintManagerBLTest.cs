using System.Linq;
using System.Threading.Tasks;
using Gabriels.CRM.BusinessLayer.Entities.Account;
using Gabriels.CRM.BusinessLayer.Entities.Authorization;
using Gabriels.CRM.BusinessLayer.PrintManager;
using Gabriels.CRM.BusinessLayer.TimeZone;
using Gabriels.CRM.Common.Authorization;
using Gabriels.CRM.DataAccessLayer.Entities.PrintManager;
using Gabriels.CRM.DataAccessLayerContracts.PrintManager;
using Moq;
using NUnit.Framework;

namespace Gabriels.CRM.BusinessLayer.Tests.PrintManager
{
	[TestFixture]
	public class PrintManagerBLTest
	{
		[Test]
		public async Task Test_UpdatePrintOrderStatusAsync()
		{
			var printManagerDAL = new Mock<IPrintManagerDAL>();

			printManagerDAL.Setup(dal => dal.UpdatePrintOrderStatusAsync(It.IsAny<int>(), It.IsAny<int>()))
				.Returns(Task.FromResult(1));

			var printManagerBL = new PrintManagerBL(printManagerDAL.Object);
			var result = await printManagerBL.UpdatePrintOrderStatusAsync(It.IsAny<int>());

			Assert.IsTrue(result);
		}

		[Test]
		public async Task Test_GetPrintOrdersAsync()
		{
			var printManagerDAL = new Mock<IPrintManagerDAL>();
			var timeZone = new Mock<ITimeZoneBL>();
			var applicationUser = new Mock<IApplicationUserProvider>();

			applicationUser.Setup(provider => provider.GetApplicationUser()).Returns(new ApplicationUser { CurrentContext = new Context() });
			printManagerDAL.Setup(dal => dal.GetPrintOrdersAsync(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<string>()))
				.Returns(Task.FromResult(Enumerable.Empty<PrintOrderInfo>()));

			var printManagerBL = new PrintManagerBL(printManagerDAL.Object, timeZone.Object, applicationUser.Object);
			var result = await printManagerBL.GetPrintOrdersAsync();

			Assert.IsNotNull(result);

		}
	}
}
