using System;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.SessionState;
using Gabriels.CRM.Common.ContextDataProvider.SessionContext;
using Moq;
using NUnit.Framework;

namespace Gabriels.CRM.BusinessLayer.Tests.ContextDataProvider
{
	[TestFixture]
	public class TestSessionContextProvider
	{
		[SetUp]
		public void Setup()
		{
			HttpContext.Current = new HttpContext(new HttpRequest(string.Empty, "http://tempuri.org", string.Empty), new HttpResponse(new StringWriter()));
			var sessionContainer = new HttpSessionStateContainer(
				"id",
				new SessionStateItemCollection(),
				new HttpStaticObjectsCollection(),
				10,
				true,
				HttpCookieMode.AutoDetect,
				SessionStateMode.InProc,
				false);
			SessionStateUtility.AddHttpSessionStateToContext(HttpContext.Current, sessionContainer);
		}

		[Test]
		public void Test_SessionContextSetter()
		{
			//Arrange
			var setter = new SessionContextSetter();

			//Act
			var result = setter.SetData(string.Empty, string.Empty);

			//Assert
			Assert.AreEqual(result, true);
		}

		[Test]
		public void Test_SessionContextGetter()
		{
			//Arrange
			var setter = new SessionContextSetter();
			var getter = new SessionContextGetter();
			setter.SetData(string.Empty, string.Empty);

			//Act
			var result = getter.GetData(String.Empty);

			//Assert
			Assert.AreEqual(result, string.Empty);
		}

		[Test]
		public void Test_SessionContextRemover()
		{
			//Arrange
			var setter = new SessionContextSetter();
			var remover = new SessionContextRemover();
			setter.SetData(string.Empty, string.Empty);

			//Act
			var result = remover.RemoveData(String.Empty);

			//Assert
			Assert.AreEqual(result, true);
		}

		[Test]
		public void Test_SessionContextGetter_ForMissingKey()
		{
			//Arrange
			var getter = new SessionContextGetter();
			var remover = new SessionContextRemover();
			remover.RemoveData(string.Empty);

			//Act
			var result = getter.GetData(String.Empty);

			//Assert
			Assert.AreEqual(result, null);
		}

		[Test]
		public void Test_SessionContextRemover_GetAllKeys()
		{
			//Arrange
			var setter = new SessionContextSetter();
			var remover = new SessionContextRemover();
			setter.SetData("testkey", "testvalue");

			//Act
			var result = remover.GetAllKeys();

			//Assert
			Assert.AreEqual(result.ToList().FirstOrDefault(), "testkey");
		}
	}
}
