using System;
using Gabriels.CRM.BusinessLayer.ContextDataProvider.CacheContext;
using NUnit.Framework;

namespace Gabriels.CRM.BusinessLayer.Tests.ContextDataProvider
{
	[TestFixture]
	public class TestCacheContextProvider
	{
		[Test]
		public void Test_CacheContextSetter()
		{
			//Arrange
			var setter = new CacheContextSetter();

			//Act
			var result = setter.SetData(string.Empty, string.Empty);

			//Assert
			Assert.AreEqual(result, true);
		}

		[Test]
		public void Test_CacheContextGetter()
		{
			//Arrange
			var setter = new CacheContextSetter();
			var getter = new CacheContextGetter();
			setter.SetData(string.Empty, string.Empty);

			//Act
			var result = getter.GetData(String.Empty);

			//Assert
			Assert.AreEqual(result, string.Empty);
		}

		[Test]
		public void Test_CacheContextRemover()
		{
			//Arrange
			var setter = new CacheContextSetter();
			var remover = new CacheContextRemover();
			setter.SetData(string.Empty, string.Empty);

			//Act
			var result = remover.RemoveData(String.Empty);

			//Assert
			Assert.AreEqual(result, true);
		}

		[Test]
		public void Test_CacheContextGetter_ForMissingKey()
		{
			//Arrange
			var getter = new CacheContextGetter();
			var remover = new CacheContextRemover();
			remover.RemoveData(string.Empty);

			//Act
			var result = getter.GetData(String.Empty);

			//Assert
			Assert.AreEqual(result, null);
		}
	}
}
