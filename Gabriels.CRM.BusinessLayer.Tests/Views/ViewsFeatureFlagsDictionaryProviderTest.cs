using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Threading.Tasks;
using Gabriels.CRM.BusinessLayer.Entities.Views;
using Gabriels.CRM.BusinessLayer.Views;
using Moq;
using NUnit.Framework;

namespace Gabriels.CRM.BusinessLayer.Tests.Views
{
	[TestFixture]
	public class ViewsFeatureFlagsDictionaryProviderTest
	{
		[Test]
		public async Task Test_GetViewFeatureFlagsDictionaryAsync()
		{
			//Arrange
			var viewsBL = new Mock<IViewsBL>();
			var provider = new ViewFeatureFlagsDictionaryProvider(viewsBL.Object);

			viewsBL.Setup(bl => bl.GetViewsFeatureFlagsDictionaryAsync()).Returns(() => Task.FromResult((IReadOnlyDictionary<string, ViewFeatureFlags>)new ReadOnlyDictionary<string, ViewFeatureFlags>(new Dictionary<string, ViewFeatureFlags>())));

			//Act
			var result = await provider.GetViewFeatureFlagsDictionaryAsync();

			//Assert
			Assert.IsNotNull(result);
		}
	}
}
