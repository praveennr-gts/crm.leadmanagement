using System;
using System.IO;
using System.Linq;
using System.Web;
using Gabriels.CRM.Common.ContextDataProvider.CookieContext;
using NUnit.Framework;

namespace Gabriels.CRM.BusinessLayer.Tests.ContextDataProvider
{
	[TestFixture]
	public class TestCookieContextProvider
	{
		[SetUp]
		public void Setup()
		{
			HttpContext.Current = new HttpContext(new HttpRequest(string.Empty, "http://tempuri.org", string.Empty), new HttpResponse(new StringWriter()));
		}

		[Test]
		public void Test_CookieContextSetter()
		{
			//Arrange
			var setter = new CookieContextSetter();

			//Act
			var result = setter.SetData(string.Empty, string.Empty);

			//Assert
			Assert.AreEqual(result, true);
		}

		[Test]
		public void Test_CookieContextGetter()
		{
			//Arrange
			HttpContext.Current.Request.Cookies.Set(new HttpCookie("testkey", "testvalue"));
			var getter = new CookieContextGetter();

			//Act
			var result = getter.GetData("testkey");

			//Assert
			Assert.AreEqual(result, "testvalue");
		}

		[Test]
		public void Test_CookieContextRemover()
		{
			//Arrange
			var setter = new CookieContextSetter();
			var remover = new CookieContextRemover();
			setter.SetData(string.Empty, string.Empty);

			//Act
			var result = remover.RemoveData(string.Empty);

			//Assert
			Assert.AreEqual(result, true);
		}

		[Test]
		public void Test_CookieContextGetter_ForMissingKey()
		{
			//Arrange
			var getter = new CookieContextGetter();
			var remover = new CookieContextRemover();
			remover.RemoveData(string.Empty);

			//Act
			var result = getter.GetData(String.Empty);

			//Assert
			Assert.AreEqual(result, null);
		}

		[Test]
		public void Test_CookieContextRemover_GetAllKeys()
		{
			//Arrange
			var setter = new CookieContextSetter();
			var remover = new CookieContextRemover();
			setter.SetData("testkey", "testvalue");

			//Act
			var result = remover.GetAllKeys();

			//Assert
			Assert.AreEqual(result.ToList().FirstOrDefault(), "testkey");
		}
	}
}
