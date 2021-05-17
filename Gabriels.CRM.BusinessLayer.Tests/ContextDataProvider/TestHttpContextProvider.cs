using System;
using System.IO;
using Gabriels.CRM.Common.ContextDataProvider.HttpContext;
using Gabriels.CRM.Common.HttpContextInfo;
using Microsoft.AspNetCore.Http;
using Moq;
using NUnit.Framework;
using HttpContext = System.Web.HttpContext;
using HttpRequest = System.Web.HttpRequest;
using HttpResponse = System.Web.HttpResponse;

namespace Gabriels.CRM.BusinessLayer.Tests.ContextDataProvider
{
	[TestFixture]
	public class TestHttpContextProvider
	{
		[Test]
		public void Test_HttpContextSetter()
		{
			//Arrange
			var httpContextInfoProvider = new Mock<IHttpContextInfoProvider>();
			httpContextInfoProvider.Setup(provider => provider.Current).Returns(new DefaultHttpContext());
			var setter = new HttpContextSetter(httpContextInfoProvider.Object);

			//Act
			var result = setter.SetData(string.Empty, string.Empty);

			//Assert
			Assert.AreEqual(result, true);
		}

		[Test]
		public void Test_HttpContextGetter()
		{
			//Arrange
			var httpContextInfoProvider = new Mock<IHttpContextInfoProvider>();
			httpContextInfoProvider.Setup(provider => provider.Current).Returns(new DefaultHttpContext());
			var setter = new HttpContextSetter(httpContextInfoProvider.Object);
			var getter = new HttpContextGetter(httpContextInfoProvider.Object);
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
			var httpContextInfoProvider = new Mock<IHttpContextInfoProvider>();
			httpContextInfoProvider.Setup(provider => provider.Current).Returns(new DefaultHttpContext());
			var setter = new HttpContextSetter(httpContextInfoProvider.Object);
			var remover = new HttpContextRemover(httpContextInfoProvider.Object);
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
			var httpContextInfoProvider = new Mock<IHttpContextInfoProvider>();
			var getter = new HttpContextGetter(httpContextInfoProvider.Object);
			var remover = new HttpContextRemover(httpContextInfoProvider.Object);
			remover.RemoveData(string.Empty);

			//Act
			var result = getter.GetData(String.Empty);

			//Assert
			Assert.AreEqual(result, null);
		}
	}
}
