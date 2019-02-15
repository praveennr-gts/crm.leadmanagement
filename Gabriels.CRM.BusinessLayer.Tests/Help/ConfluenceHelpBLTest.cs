using System.Threading.Tasks;
using Gabriels.CRM.BusinessLayer.Help;
using Gabriels.CRM.DataAccessLayerContracts.Help;
using Moq;
using NUnit.Framework;

namespace Gabriels.CRM.BusinessLayer.Tests.Help
{
	[TestFixture]
	public class ConfluenceHelpBLTest
	{
		[Test]
		public async Task Test_GetDealTypesAsync()
		{
			//Arrange
			var confluenceHelpDAL = new Mock<IConfluenceHelpDAL>();

			confluenceHelpDAL.Setup(dal => dal.GetHelpPageAsync(It.IsAny<string>())).Returns(Task.FromResult(string.Empty));

			var confluenceHelpBL = new ConfluenceHelpBL(confluenceHelpDAL.Object);

			//Act
			var result = await confluenceHelpBL.GetTooltipAsync(It.IsAny<string>(), It.IsAny<string>());

			//Assert
			Assert.IsNotNull(result);
		}
	}
}