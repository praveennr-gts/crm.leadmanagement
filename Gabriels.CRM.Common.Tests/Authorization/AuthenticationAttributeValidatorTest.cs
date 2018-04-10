using System.Linq;
using Gabriels.CRM.Common.Authorization;
using Gabriels.CRM.Common.Authorization.Validators;
using Gabriels.CRM.Common.Logging;
using Moq;
using NUnit.Framework;

namespace Gabriels.CRM.Common.Tests.Authorization
{
	[TestFixture]
	public class AuthenticationAttributeValidatorTest
	{
		[Test]
		public void Test_Validate_WhenNullAttributes_DoNothing()
		{
			//Arrange
			var appUserProvider = new Mock<IApplicationUserProvider>();
			var authAttributeValidator = new AuthenticationAttributeValidator(appUserProvider.Object);

			//Act

			//Assert
			Assert.DoesNotThrow(() => authAttributeValidator.Validate(null));
		}

		[Test]
		public void Test_Validate_WhenEmptyAttributes_DoNothing()
		{
			//Arrange
			var appUserProvider = new Mock<IApplicationUserProvider>();
			var authAttributeValidator = new AuthenticationAttributeValidator(appUserProvider.Object);

			//Act

			//Assert
			Assert.DoesNotThrow(() => authAttributeValidator.Validate(Enumerable.Empty<AuthorizeAttribute>()));
		}

		[Test]
		public void Test_Validate_WhenMissingUser_ThrowAuthorizationException()
		{
			//Arrange
			var appUserProvider = new Mock<IApplicationUserProvider>();
			var authAttributeValidator = new AuthenticationAttributeValidator(appUserProvider.Object);

			//Act

			//Assert
			Assert.Throws<AuthorizationException>(() => authAttributeValidator.Validate(Enumerable.Repeat(new AuthorizeAttribute(new[] { PermissionKey.ViewCalendar }), 1)));
		}
	}
}
