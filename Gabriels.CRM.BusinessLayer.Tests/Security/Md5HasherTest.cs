using System.Threading.Tasks;
using Gabriels.CRM.BusinessLayer.Security;
using NUnit.Framework;

namespace Gabriels.CRM.BusinessLayer.Tests.Security
{
	[TestFixture]
	public class MD5HasherTest
	{
		[SetUp]
		public void Setup()
		{
		}

		[Test]
		public async Task Test_GetHash()
		{
			//Arrange
			var md5Hasher = new MD5Hasher();

			//Act
			var result = md5Hasher.GetHash("test");

			//Assert
			Assert.AreEqual(result, "098f6bcd4621d373cade4e832627b4f6");
		}
	}
}
