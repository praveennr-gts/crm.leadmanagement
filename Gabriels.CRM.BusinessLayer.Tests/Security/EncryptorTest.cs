using System.Threading.Tasks;
using Gabriels.CRM.BusinessLayer.Security;
using NUnit.Framework;

namespace Gabriels.CRM.BusinessLayer.Tests.Security
{
	[TestFixture]
	public class EncryptorTest
	{
		[SetUp]
		public void Setup()
		{
		}

		[Test]
		public async Task Test_EncryptString()
		{
			//Arrange
			var encryptor = new Encryptor();

			//Act
			var result = encryptor.EncryptString("test");

			//Assert
			Assert.AreEqual(result, "0nlNvhSIPGwAZIP/0nmbeA==");
		}
	}
}
