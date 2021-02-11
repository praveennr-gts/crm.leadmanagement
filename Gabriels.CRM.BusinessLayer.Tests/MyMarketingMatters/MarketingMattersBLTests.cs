using System.Threading.Tasks;
using Gabriels.CRM.BusinessLayer.MyMarketingMatters;
using Gabriels.CRM.Common.Serialization;
using Gabriels.CRM.DataAccessLayerContracts.MyMarketingMatters;
using Moq;
using NUnit.Framework;

namespace Gabriels.CRM.BusinessLayer.Tests.MyMarketingMatters
{
	[TestFixture]
	public class MarketingMattersBLTests
	{
		[Test]
		public async Task Test_GetMyMarketingMattersAsync()
		{
			var myMarketingMattersDAL = new Mock<IMarketingMattersDAL>();
			var jsSerializer = new Mock<IJSSerializer>();

			myMarketingMattersDAL.Setup(dal => dal.GetMyMarketingMattersAsync(It.IsAny<int>(), It.IsAny<int>()))
				.Returns(Task.FromResult(string.Empty));

			var myMarketingMattersBL = new MarketingMattersBL(myMarketingMattersDAL.Object, jsSerializer.Object);

			var results = await myMarketingMattersBL.GetMyMarketingMattersAsync(It.IsAny<int>(), It.IsAny<int>());

			Assert.IsNull(results);
		}
	}
}
