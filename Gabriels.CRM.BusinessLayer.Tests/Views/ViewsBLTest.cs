using System.Linq;
using System.Threading.Tasks;
using Gabriels.CRM.BusinessLayer.Views;
using Gabriels.CRM.DataAccessLayer.Entities.Views;
using Gabriels.CRM.DataAccessLayerContracts.Views;
using Moq;
using NUnit.Framework;

namespace Gabriels.CRM.BusinessLayer.Tests.Views
{
	[TestFixture]
	public class ViewsBLTest
	{
		[Test]
		public async Task Test_GetViewsFeatureFlagsAsync()
		{
			//Arrange
			var viewsDAL = new Mock<IViewsDAL>();
			var viewsBL = new ViewsBL(viewsDAL.Object);

			viewsDAL.Setup(dal => dal.GetViewsFeatureFlagsAsync()).Returns(() => Task.FromResult(Enumerable.Empty<ViewFeatureFlagsInfo>()));

			//Act
			var result = await viewsBL.GetViewsFeatureFlagsAsync();

			//Assert
			Assert.IsNotNull(result);
		}

		[Test]
		public async Task Test_GetViewsFeatureFlagsDictionaryAsync()
		{
			//Arrange
			var viewsDAL = new Mock<IViewsDAL>();
			var viewsBL = new ViewsBL(viewsDAL.Object);

			viewsDAL.Setup(dal => dal.GetViewsFeatureFlagsAsync()).Returns(() => Task.FromResult(Enumerable.Empty<ViewFeatureFlagsInfo>()));

			//Act
			var result = await viewsBL.GetViewsFeatureFlagsDictionaryAsync();

			//Assert
			Assert.IsNotNull(result);
		}
	}
}
