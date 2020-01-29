using Gabriels.CRM.BusinessLayer.Saml;
using Gabriels.CRM.DataAccessLayerContracts.Saml;
using Moq;
using NUnit.Framework;
using System;
using System.Threading.Tasks;

namespace Gabriels.CRM.BusinessLayer.Tests.Saml
{
	[TestFixture]
	public class IdentityProviderLoggerBLTests
	{
		[Test]
		public void Test_LogLoginRequestInDatabase()
		{
			//Arrange
			var identityProviderLoggerDAL  = new Mock<IIdentityProviderLoggerDAL>();
			identityProviderLoggerDAL.Setup(dal => dal.LogLoginRequest(It.IsAny<int>(), It.IsAny<int>())).Returns(Task.FromResult(true));
			

			var identityProviderLoggerBL = new IdentityProviderLoggerBL(identityProviderLoggerDAL.Object);

			//Act
			AsyncTestDelegate testDelegate = async () => await identityProviderLoggerBL.LogLoginRequest(It.IsAny<int>(), It.IsAny<int>());

			//Assert
			Assert.DoesNotThrowAsync(testDelegate);
		}

		[Test]
		public void Test_ExceptionThrownWhileLoginRequest()
		{
			//Arrange
			var identityProviderLoggerDAL = new Mock<IIdentityProviderLoggerDAL>();
			identityProviderLoggerDAL.Setup(dal => dal.LogLoginRequest(It.IsAny<int>(), It.IsAny<int>())).Throws<Exception>();


			var identityProviderLoggerBL = new IdentityProviderLoggerBL(identityProviderLoggerDAL.Object);

			//Act
			AsyncTestDelegate testDelegate = async () => await identityProviderLoggerBL.LogLoginRequest(It.IsAny<int>(), It.IsAny<int>());

			//Assert
			Assert.ThrowsAsync<Exception>(testDelegate);
		}
	}
}