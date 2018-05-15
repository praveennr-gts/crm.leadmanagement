using System;
using System.Threading.Tasks;
using Gabriels.CRM.BusinessLayer.Http;
using NUnit.Framework;

namespace Gabriels.CRM.BusinessLayer.Tests.Http
{
	[TestFixture]
	public class HttpRequestorTest
	{
		[Test]
		public async Task Test_GetPostResponseContentsAsync()
		{
			//Arrange
			var httpBL = new HttpRequestor();

			//Act
			var result = await httpBL.GetPostResponseContentsAsync("http://google.com", String.Empty);

			//Assert
			Assert.IsNotNull(result);
		}
	}
}
