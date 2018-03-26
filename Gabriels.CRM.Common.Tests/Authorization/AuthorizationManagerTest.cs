using System.Collections.Generic;
using Gabriels.CRM.BusinessLayer.Entities.Account;
using Gabriels.CRM.BusinessLayer.Entities.Authorization;
using Gabriels.CRM.Common.Authorization;
using Gabriels.CRM.Common.Logging;
using Moq;
using NUnit.Framework;

namespace Gabriels.CRM.BusinessLayer.Tests.Authorization
{
	[TestFixture]
	public class AuthorizationManagerTest
	{
		private IEnumerable<Context> contexts;

		[SetUp]
		public void Setup()
		{
			contexts = new List<Context>
			{
				new Context
				{
					IdAppUser = It.IsAny<int>(),
					IdAppUserContext = It.IsAny<int>(),
					IdAccountGroup = It.IsAny<int>(),
					IdAccount = It.IsAny<int>(),
					IdAgent = null,
					Permissions = new HashSet<string>{ PermissionKey.ViewCalendar, PermissionKey.AddEditEvent }
				}
			};
		}

		[Test]
		public void Test_AuthorizeUser_DoesNotThrowException_When_UserIsAuthorized_OnCurrentContext_WithSinglePermission()
		{
			//Arrange
			var appUser = new Mock<ApplicationUser>();
			var appUserProvider = new Mock<IApplicationUserProvider>();

			appUser.Setup(user => user.Contexts).Returns(contexts);
			appUserProvider.Setup(provider => provider.GetApplicationUser()).Returns(appUser.Object);

			var authManager = new AuthorizationManager(appUserProvider.Object);

			//Act
			authManager.AuthorizeUser(PermissionKey.ViewCalendar);

			//Assert
		}

		[Test]
		public void Test_AuthorizeUser_ThrowsException_When_UserIsNotAuthorized_OnCurrentContext_WithSinglePermission()
		{
			//Arrange
			var appUser = new Mock<ApplicationUser>();
			var appUserProvider = new Mock<IApplicationUserProvider>();

			appUser.Setup(user => user.Contexts).Returns(contexts);
			appUserProvider.Setup(provider => provider.GetApplicationUser()).Returns(appUser.Object);

			var authManager = new AuthorizationManager(appUserProvider.Object);

			//Act

			//Assert
			Assert.Throws<AuthorizationException>(() => authManager.AuthorizeUser(PermissionKey.AddEditDeal));
		}

		[Test]
		public void Test_AuthorizeUser_DoesNotThrowException_When_UserIsAuthorized_OnCurrentContext_WithMultiplePermissions()
		{
			//Arrange
			var appUser = new Mock<ApplicationUser>();
			var appUserProvider = new Mock<IApplicationUserProvider>();

			appUser.Setup(user => user.Contexts).Returns(contexts);
			appUserProvider.Setup(provider => provider.GetApplicationUser()).Returns(appUser.Object);

			var authManager = new AuthorizationManager(appUserProvider.Object);

			//Act
			authManager.AuthorizeUser(new []{ PermissionKey.ViewCalendar, PermissionKey.AddEditEvent });

			//Assert
		}

		[Test]
		public void Test_AuthorizeUser_ThrowsException_When_UserIsNotAuthorized_OnCurrentContext_WithMultiplePermission()
		{
			//Arrange
			var appUser = new Mock<ApplicationUser>();
			var appUserProvider = new Mock<IApplicationUserProvider>();

			appUser.Setup(user => user.Contexts).Returns(contexts);
			appUserProvider.Setup(provider => provider.GetApplicationUser()).Returns(appUser.Object);

			var authManager = new AuthorizationManager(appUserProvider.Object);

			//Act

			//Assert
			Assert.Throws<AuthorizationException>(() => authManager.AuthorizeUser(new[] { PermissionKey.ViewCalendar, PermissionKey.AddEditDeal }));
		}

		[Test]
		public void Test_AuthorizeUser_DoesNotThrowException_When_UserIsAuthorized_WithSinglePermission()
		{
			//Arrange
			var appUser = new Mock<ApplicationUser>();
			var appUserProvider = new Mock<IApplicationUserProvider>();

			appUser.Setup(user => user.Contexts).Returns(contexts);
			appUserProvider.Setup(provider => provider.GetApplicationUser()).Returns(appUser.Object);

			var authManager = new AuthorizationManager(appUserProvider.Object);

			//Act
			authManager.AuthorizeUser(It.IsAny<int>(), PermissionKey.ViewCalendar);

			//Assert
		}

		[Test]
		public void Test_AuthorizeUser_ThrowsException_When_UserIsNotAuthorized_WithSinglePermission()
		{
			//Arrange
			var appUser = new Mock<ApplicationUser>();
			var appUserProvider = new Mock<IApplicationUserProvider>();

			appUser.Setup(user => user.Contexts).Returns(contexts);
			appUserProvider.Setup(provider => provider.GetApplicationUser()).Returns(appUser.Object);

			var authManager = new AuthorizationManager(appUserProvider.Object);

			//Act

			//Assert
			Assert.Throws<AuthorizationException>(() => authManager.AuthorizeUser(It.IsAny<int>(), PermissionKey.AddEditDeal));
		}

		[Test]
		public void Test_AuthorizeUser_DoesNotThrowException_When_UserIsAuthorized_WithMultiplePermissions()
		{
			//Arrange
			var appUser = new Mock<ApplicationUser>();
			var appUserProvider = new Mock<IApplicationUserProvider>();

			appUser.Setup(user => user.Contexts).Returns(contexts);
			appUserProvider.Setup(provider => provider.GetApplicationUser()).Returns(appUser.Object);

			var authManager = new AuthorizationManager(appUserProvider.Object);

			//Act
			authManager.AuthorizeUser(It.IsAny<int>(), new List<string> { PermissionKey.ViewCalendar, PermissionKey.AddEditEvent });

			//Assert
		}

		[Test]
		public void Test_AuthorizeUser_ThrowsException_When_UserIsNotAuthorized_WithMultiplePermissions()
		{
			//Arrange
			var appUser = new Mock<ApplicationUser>();
			var appUserProvider = new Mock<IApplicationUserProvider>();

			appUser.Setup(user => user.Contexts).Returns(contexts);
			appUserProvider.Setup(provider => provider.GetApplicationUser()).Returns(appUser.Object);

			var authManager = new AuthorizationManager(appUserProvider.Object);

			//Act

			//Assert
			Assert.Throws<AuthorizationException>(() => authManager.AuthorizeUser(It.IsAny<int>(), new List<string> { PermissionKey.ViewCalendar, PermissionKey.AddEditDeal }));
		}

		[Test]
		public void Test_IsUserAuthorized_ReturnsFalse_When_NoContextsArePresent_OnCurrentContext_WithSinglePermission()
		{
			//Arrange
			var appUser = new Mock<ApplicationUser>();
			var appUserProvider = new Mock<IApplicationUserProvider>();

			appUserProvider.Setup(provider => provider.GetApplicationUser()).Returns(appUser.Object);

			var authManager = new AuthorizationManager(appUserProvider.Object);

			//Act
			var result = authManager.IsUserAuthorized(PermissionKey.ViewCalendar);

			//Assert
			Assert.False(result);
		}

		[Test]
		public void Test_IsUserAuthorized_ReturnsTrue_When_UserIsAuthorized_OnCurrentContext_WithSinglePermission()
		{
			//Arrange
			var appUser = new Mock<ApplicationUser>();
			var appUserProvider = new Mock<IApplicationUserProvider>();

			appUser.Setup(user => user.Contexts).Returns(contexts);
			appUserProvider.Setup(provider => provider.GetApplicationUser()).Returns(appUser.Object);

			var authManager = new AuthorizationManager(appUserProvider.Object);

			//Act
			var result = authManager.IsUserAuthorized(PermissionKey.ViewCalendar);

			//Assert
			Assert.True(result);
		}

		[Test]
		public void Test_IsUserAuthorized_ReturnsFalse_When_UserIsNotAuthorized_OnCurrentContext_WithSinglePermission()
		{
			//Arrange
			var appUser = new Mock<ApplicationUser>();
			var appUserProvider = new Mock<IApplicationUserProvider>();

			appUser.Setup(user => user.Contexts).Returns(contexts);
			appUserProvider.Setup(provider => provider.GetApplicationUser()).Returns(appUser.Object);

			var authManager = new AuthorizationManager(appUserProvider.Object);

			//Act
			var result = authManager.IsUserAuthorized(PermissionKey.AddEditDeal);

			//Assert
			Assert.False(result);
		}

		[Test]
		public void Test_IsUserAuthorized_ReturnsFalse_When_NoContextsArePresent_OnCurrentContext_WithMultiplePermissions()
		{
			//Arrange
			var appUser = new Mock<ApplicationUser>();
			var appUserProvider = new Mock<IApplicationUserProvider>();

			appUserProvider.Setup(provider => provider.GetApplicationUser()).Returns(appUser.Object);

			var authManager = new AuthorizationManager(appUserProvider.Object);

			//Act
			var result = authManager.IsUserAuthorized(new List<string> { PermissionKey.ViewCalendar, PermissionKey.AddEditEvent });

			//Assert
			Assert.False(result);
		}

		[Test]
		public void Test_IsUserAuthorized_ReturnsTrue_When_UserIsAuthorized_OnCurrentContext_WithMultiplePermissions()
		{
			//Arrange
			var appUser = new Mock<ApplicationUser>();
			var appUserProvider = new Mock<IApplicationUserProvider>();

			appUser.Setup(user => user.Contexts).Returns(contexts);
			appUserProvider.Setup(provider => provider.GetApplicationUser()).Returns(appUser.Object);

			var authManager = new AuthorizationManager(appUserProvider.Object);

			//Act
			var result = authManager.IsUserAuthorized(new List<string> { PermissionKey.ViewCalendar, PermissionKey.AddEditEvent });

			//Assert
			Assert.True(result);
		}

		[Test]
		public void Test_IsUserAuthorized_ReturnsFalse_When_UserIsNotAuthorized_OnCurrentContext_WithMultiplePermissions()
		{
			//Arrange
			var appUser = new Mock<ApplicationUser>();
			var appUserProvider = new Mock<IApplicationUserProvider>();

			appUser.Setup(user => user.Contexts).Returns(contexts);
			appUserProvider.Setup(provider => provider.GetApplicationUser()).Returns(appUser.Object);

			var authManager = new AuthorizationManager(appUserProvider.Object);

			//Act
			var result = authManager.IsUserAuthorized(new List<string> { PermissionKey.ViewCalendar, PermissionKey.AddEditDeal });

			//Assert
			Assert.False(result);
		}

		[Test]
		public void Test_IsUserAuthorized_ReturnsFalse_When_NoContextsArePresent_WithSinglePermission()
		{
			//Arrange
			var appUser = new Mock<ApplicationUser>();
			var appUserProvider = new Mock<IApplicationUserProvider>();

			appUserProvider.Setup(provider => provider.GetApplicationUser()).Returns(appUser.Object);

			var authManager = new AuthorizationManager(appUserProvider.Object);

			//Act
			var result = authManager.IsUserAuthorized(It.IsAny<int>(), PermissionKey.ViewCalendar);

			//Assert
			Assert.False(result);
		}

		[Test]
		public void Test_IsUserAuthorized_ReturnsTrue_When_UserIsAuthorized_WithSinglePermission()
		{
			//Arrange
			var appUser = new Mock<ApplicationUser>();
			var appUserProvider = new Mock<IApplicationUserProvider>();

			appUser.Setup(user => user.Contexts).Returns(contexts);
			appUserProvider.Setup(provider => provider.GetApplicationUser()).Returns(appUser.Object);

			var authManager = new AuthorizationManager(appUserProvider.Object);

			//Act
			var result = authManager.IsUserAuthorized(It.IsAny<int>(), PermissionKey.ViewCalendar);

			//Assert
			Assert.True(result);
		}

		[Test]
		public void Test_IsUserAuthorized_ReturnsFalse_When_UserIsNotAuthorized_WithSinglePermission()
		{
			//Arrange
			var appUser = new Mock<ApplicationUser>();
			var appUserProvider = new Mock<IApplicationUserProvider>();

			appUser.Setup(user => user.Contexts).Returns(contexts);
			appUserProvider.Setup(provider => provider.GetApplicationUser()).Returns(appUser.Object);

			var authManager = new AuthorizationManager(appUserProvider.Object);

			//Act
			var result = authManager.IsUserAuthorized(It.IsAny<int>(), PermissionKey.AddEditDeal);

			//Assert
			Assert.False(result);
		}

		[Test]
		public void Test_IsUserAuthorized_ReturnsFalse_When_NoContextsArePresent_WithMultiplePermissions()
		{
			//Arrange
			var appUser = new Mock<ApplicationUser>();
			var appUserProvider = new Mock<IApplicationUserProvider>();

			appUserProvider.Setup(provider => provider.GetApplicationUser()).Returns(appUser.Object);

			var authManager = new AuthorizationManager(appUserProvider.Object);

			//Act
			var result = authManager.IsUserAuthorized(It.IsAny<int>(), new List<string> { PermissionKey.ViewCalendar, PermissionKey.AddEditEvent });

			//Assert
			Assert.False(result);
		}

		[Test]
		public void Test_IsUserAuthorized_ReturnsTrue_When_UserIsAuthorized_WithMultiplePermissions()
		{
			//Arrange
			var appUser = new Mock<ApplicationUser>();
			var appUserProvider = new Mock<IApplicationUserProvider>();

			appUser.Setup(user => user.Contexts).Returns(contexts);
			appUserProvider.Setup(provider => provider.GetApplicationUser()).Returns(appUser.Object);

			var authManager = new AuthorizationManager(appUserProvider.Object);

			//Act
			var result = authManager.IsUserAuthorized(It.IsAny<int>(), new List<string> { PermissionKey.ViewCalendar, PermissionKey.AddEditEvent });

			//Assert
			Assert.True(result);
		}

		[Test]
		public void Test_IsUserAuthorized_ReturnsFalse_When_UserIsNotAuthorized_WithMultiplePermissions()
		{
			//Arrange
			var appUser = new Mock<ApplicationUser>();
			var appUserProvider = new Mock<IApplicationUserProvider>();

			appUser.Setup(user => user.Contexts).Returns(contexts);
			appUserProvider.Setup(provider => provider.GetApplicationUser()).Returns(appUser.Object);

			var authManager = new AuthorizationManager(appUserProvider.Object);

			//Act
			var result = authManager.IsUserAuthorized(It.IsAny<int>(), new List<string> { PermissionKey.ViewCalendar, PermissionKey.AddEditDeal });

			//Assert
			Assert.False(result);
		}
	}
}
