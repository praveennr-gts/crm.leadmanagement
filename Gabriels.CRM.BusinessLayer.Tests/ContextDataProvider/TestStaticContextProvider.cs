using System;
using System.Linq;
using Gabriels.CRM.Common.ContextDataProvider.StaticContext;
using NUnit.Framework;

namespace Gabriels.CRM.BusinessLayer.Tests.ContextDataProvider
{
	[TestFixture]
	public class TestStaticContext
	{
		[Test]
		public void Test_StaticContextSetter()
		{
			//Arrange
			var setter = new StaticContextSetter();
			
			//Act
			var result = setter.SetData(string.Empty, string.Empty);

			//Assert
			Assert.AreEqual(result, true);
		}

		[Test]
		public void Test_StaticContextGetter()
		{
			//Arrange
			var setter = new StaticContextSetter();
			var getter = new StaticContextGetter();
			setter.SetData(string.Empty, string.Empty);

			//Act
			var result = getter.GetData(String.Empty);

			//Assert
			Assert.AreEqual(result, string.Empty);
		}

		[Test]
		public void Test_StaticContextRemover()
		{
			//Arrange
			var setter = new StaticContextSetter();
			var remover = new StaticContextRemover();
			setter.SetData(string.Empty, string.Empty);

			//Act
			var result = remover.RemoveData(String.Empty);

			//Assert
			Assert.AreEqual(result, true);
		}

		[Test]
		public void Test_StaticContextGetter_ForMissingKey()
		{
			//Arrange
			var getter = new StaticContextGetter();
			var remover = new StaticContextRemover();
			remover.RemoveData(string.Empty);

			//Act
			var result = getter.GetData(String.Empty);

			//Assert
			Assert.AreEqual(result, null);
		}

		[Test]
		public void Test_StaticContextRemover_GetAllKeys()
		{
			//Arrange
			var setter = new StaticContextSetter();
			var remover = new StaticContextRemover();
			setter.SetData("testkey", "testvalue");

			//Act
			var result = remover.GetAllKeys();

			//Assert
			Assert.AreEqual(result.ToList().FirstOrDefault(), "testkey");
		}
	}
}
