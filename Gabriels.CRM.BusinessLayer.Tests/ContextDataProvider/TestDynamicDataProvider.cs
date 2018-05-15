using Gabriels.CRM.BusinessLayer.ContextDataProvider;
using Moq;
using NUnit.Framework;

namespace Gabriels.CRM.BusinessLayer.Tests.ContextDataProvider
{
	[TestFixture]
	public class TestDynamicDataProvider
	{
		[Test]
		public void Test_DynamicDataProviderGetterSetter()
		{
			//Arrange
			var value = "value";
			var contextGetter = new Mock<IContextGetter>();
			contextGetter.Setup(obj => obj.GetData(It.IsAny<string>())).Returns(value);

			var contextSetter = new Mock<IContextSetter>();

			dynamic dynamicProvider = new DynamicDataProvider(contextGetter.Object, contextSetter.Object);
			
			//Act
			dynamicProvider.test = value;

			//Assert
			Assert.AreEqual(dynamicProvider.test, value);
		}
	}
}
