using System;
using System.IO;
using System.Linq;
using System.Web;
using Gabriels.CRM.Common.ContextDataProvider.HttpContext;
using NUnit.Framework;

namespace Gabriels.CRM.BusinessLayer.Tests.ContextDataProvider
{
	[TestFixture]
	public class TestHttpContextProvider
	{
		[Test]
		public void Test_HttpContextSetter()
		{
			//Arrange
			HttpContext.Current = new HttpContext(new HttpRequest(string.Empty, "http://tempuri.org", string.Empty), new HttpResponse(new StringWriter()));
			var setter = new HttpContextSetter();

			//Act
			var result = setter.SetData(string.Empty, string.Empty);

			//Assert
			Assert.AreEqual(result, true);
		}

		[Test]
		public void Test_HttpContextGetter()
		{
			//Arrange
			HttpContext.Current = new HttpContext(new HttpRequest(string.Empty, "http://tempuri.org", string.Empty), new HttpResponse(new StringWriter()));
			var setter = new HttpContextSetter();
			var getter = new HttpContextGetter();
			setter.SetData(string.Empty, string.Empty);

			//Act
			var result = getter.GetData(String.Empty);

			//Assert
			Assert.AreEqual(result, string.Empty);
		}

		[Test]
		public void Test_HttpContextRemover()
		{
			//Arrange
			HttpContext.Current = new HttpContext(new HttpRequest(string.Empty, "http://tempuri.org", string.Empty), new HttpResponse(new StringWriter()));
			var setter = new HttpContextSetter();
			var remover = new HttpContextRemover();
			setter.SetData(string.Empty, string.Empty);

			//Act
			var result = remover.RemoveData(String.Empty);

			//Assert
			Assert.AreEqual(result, true);
		}

		[Test]
		public void Test_HttpContextGetter_ForMissingKey()
		{
			//Arrange
			HttpContext.Current = new HttpContext(new HttpRequest(string.Empty, "http://tempuri.org", string.Empty), new HttpResponse(new StringWriter()));
			var getter = new HttpContextGetter();
			var remover = new HttpContextRemover();
			remover.RemoveData(string.Empty);

			//Act
			var result = getter.GetData(String.Empty);

			//Assert
			Assert.AreEqual(result, null);
		}

		[Test]
		public void Test_HttpContextRemover_GetAllKeys()
		{
			//Arrange
			HttpContext.Current = new HttpContext(new HttpRequest(string.Empty, "http://tempuri.org", string.Empty), new HttpResponse(new StringWriter()));
			var setter = new HttpContextSetter();
			var remover = new HttpContextRemover();
			setter.SetData("testkey", "testvalue");

			//Act
			var result = remover.GetAllKeys();

			//Assert
			Assert.AreEqual(result.ToList().FirstOrDefault(), "testkey");
		}
	}
}
