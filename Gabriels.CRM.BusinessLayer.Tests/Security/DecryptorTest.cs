using System.Threading.Tasks;
using Gabriels.CRM.BusinessLayer.Security;
using NUnit.Framework;

namespace Gabriels.CRM.BusinessLayer.Tests.Security
{
	[TestFixture]
	public class DecryptorTest
	{
		[SetUp]
		public void Setup()
		{
		}

		[Test]
		public async Task Test_DecryptString()
		{
			//Arrange
			var decryptor = new Decryptor();

			//Act
			var result = decryptor.DecryptString("0nlNvhSIPGwAZIP/0nmbeA==");

			//Assert
			Assert.AreEqual(result, "test");
		}
	}
}
