using System.Collections.Generic;
using System.Linq;
using Gabriels.CRM.BusinessLayer.Entities.Account;
using Gabriels.CRM.Common.Authorization;
using Gabriels.CRM.Common.Authorization.Validators;
using Gabriels.CRM.Common.Logging;
using Moq;
using NUnit.Framework;

namespace Gabriels.CRM.Common.Tests.Authorization
{
	[TestFixture]
	public class AuthorizationAttributeValidatorTest
	{
		[Test]
		public void Test_Validate_WhenNullAttributes_DoNothing()
		{
			//Arrange
			var authManager = new Mock<IAuthorizationManager>();
			var appUserProvider = new Mock<IApplicationUserProvider>();
			var authAttributeValidator = new AuthorizationAttributeValidator(authManager.Object, appUserProvider.Object);

			//Act

			//Assert
			Assert.DoesNotThrow(() => authAttributeValidator.Validate(null));
		}

		[Test]
		public void Test_Validate_WhenEmptyAttributes_DoNothing()
		{
			//Arrange
			var authManager = new Mock<IAuthorizationManager>();
			var appUserProvider = new Mock<IApplicationUserProvider>();
			var authAttributeValidator = new AuthorizationAttributeValidator(authManager.Object, appUserProvider.Object);

			//Act

			//Assert
			Assert.DoesNotThrow(() => authAttributeValidator.Validate(Enumerable.Empty<AuthorizeAttribute>()));
		}

		[Test]
		public void Test_Validate_WhenMissingUser_ThrowAuthorizationException()
		{
			//Arrange
			var authManager = new Mock<IAuthorizationManager>();
			var appUserProvider = new Mock<IApplicationUserProvider>();
			var authAttributeValidator = new AuthorizationAttributeValidator(authManager.Object, appUserProvider.Object);

			//Act

			//Assert
			Assert.Throws<AuthorizationException>(() => authAttributeValidator.Validate(Enumerable.Repeat(new AuthorizeAttribute(new[] { PermissionKey.ViewCalendar }), 1)));
		}

		[Test]
		public void Test_Validate_WhenAuthorized_DoNothing()
		{
			//Arrange
			var authManager = new Mock<IAuthorizationManager>();
			var appUserProvider = new Mock<IApplicationUserProvider>();
			var authAttributeValidator = new AuthorizationAttributeValidator(authManager.Object, appUserProvider.Object);

			authManager.Setup(auth => auth.IsUserAuthorized(It.IsAny<IEnumerable<string>>(), null)).Returns(true);
			appUserProvider.Setup(provider => provider.GetApplicationUser()).Returns(new ApplicationUser());

			//Act

			//Assert
			Assert.DoesNotThrow(() => authAttributeValidator.Validate(Enumerable.Repeat(new AuthorizeAttribute(new[] { PermissionKey.ViewCalendar }), 1)));
		}

		[Test]
		public void Test_Validate_WhenNotAuthorized_ThrowAuthorizationException()
		{
			//Arrange
			var authManager = new Mock<IAuthorizationManager>();
			var appUserProvider = new Mock<IApplicationUserProvider>();
			var authAttributeValidator = new AuthorizationAttributeValidator(authManager.Object, appUserProvider.Object);

			authManager.Setup(auth => auth.IsUserAuthorized(It.IsAny<IEnumerable<string>>(), It.IsAny<int>())).Returns(false);
			appUserProvider.Setup(provider => provider.GetApplicationUser()).Returns(new ApplicationUser());

			//Act

			//Assert
			Assert.Throws<AuthorizationException>(() => authAttributeValidator.Validate((Enumerable.Repeat(new AuthorizeAttribute(new[] { PermissionKey.ViewCalendar }), 1))));
		}
	}
}
