using System.Threading.Tasks;
using Gabriels.CRM.BusinessLayer.PrintProviders.XpressDocs;
using Gabriels.CRM.DataAccessLayer.Entities.PrintProviders.XpressDocs;
using Gabriels.CRM.DataAccessLayerContracts.PrintProviders.XpressDocs;
using Moq;
using NUnit.Framework;

namespace Gabriels.CRM.BusinessLayer.Tests.PrintProviders.XpressDocs
{
	[TestFixture]
	public class XpressDocsPrintProviderBLTest
	{
		[Test]
		public async Task Test_GetXpressDocsPrintProviderAsync()
		{
			//Arrange
			var xpressDocsPrintProviderDAL = new Mock<IXpressDocsPrintProviderDAL>();

			xpressDocsPrintProviderDAL.Setup(dal => dal.GetXpressDocsPrintProviderInfoByIdWebsiteAsync(It.IsAny<int>()))
				.Returns(Task.FromResult(new XpressDocsPrintProviderInfo()));

			var xpressDocsPrintProviderBL = new XpressDocsPrintProviderBL(xpressDocsPrintProviderDAL.Object);

			//Act
			var result = await xpressDocsPrintProviderBL.GetXpressDocsPrintProviderAsync(It.IsAny<int>());

			//Assert
			Assert.IsNotNull(result);
		}
	}
}
