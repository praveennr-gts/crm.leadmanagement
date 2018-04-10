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
		public void Test_IsUserAuthorized_ReturnsFalse_When_UserIsMissing_WithSinglePermission()
		{
			//Arrange
			var appUserProvider = new Mock<IApplicationUserProvider>();

			appUserProvider.Setup(provider => provider.GetApplicationUser()).Returns(It.IsAny<ApplicationUser>());

			var authManager = new AuthorizationManager(appUserProvider.Object);

			//Act
			var result = authManager.IsUserAuthorized(PermissionKey.ViewCalendar);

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
			var result = authManager.IsUserAuthorized(PermissionKey.ViewCalendar);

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
			var result = authManager.IsUserAuthorized(PermissionKey.ViewCalendar);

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
			var result = authManager.IsUserAuthorized(PermissionKey.AddEditDeal);

			//Assert
			Assert.False(result);
		}

		[Test]
		public void Test_IsUserAuthorized_ReturnsFalse_When_ContextNotFound_WithSinglePermission()
		{
			//Arrange
			var appUser = new Mock<ApplicationUser>();
			var appUserProvider = new Mock<IApplicationUserProvider>();

			appUser.Setup(user => user.Contexts).Returns(contexts);
			appUser.Setup(user => user.CurrentContext).Returns(1);

			appUserProvider.Setup(provider => provider.GetApplicationUser()).Returns(appUser.Object);

			var authManager = new AuthorizationManager(appUserProvider.Object);

			//Act
			var result = authManager.IsUserAuthorized(PermissionKey.AddEditDeal);

			//Assert
			Assert.False(result);
		}

		[Test]
		public void Test_IsUserAuthorized_ReturnsFalse_When_UserIsMissing_WithMultiplePermissions()
		{
			//Arrange
			var appUserProvider = new Mock<IApplicationUserProvider>();

			appUserProvider.Setup(provider => provider.GetApplicationUser()).Returns(It.IsAny<ApplicationUser>());

			var authManager = new AuthorizationManager(appUserProvider.Object);

			//Act
			var result = authManager.IsUserAuthorized(new[] { PermissionKey.ViewCalendar, PermissionKey.AddEditEvent });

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
			var result = authManager.IsUserAuthorized(new[] { PermissionKey.ViewCalendar, PermissionKey.AddEditEvent });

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
			var result = authManager.IsUserAuthorized(new[] { PermissionKey.ViewCalendar, PermissionKey.AddEditEvent });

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
			var result = authManager.IsUserAuthorized(new[] { PermissionKey.ViewCalendar, PermissionKey.AddEditDeal });
			
			//Assert
			Assert.False(result);
		}

		[Test]
		public void Test_IsUserAuthorized_ReturnsFalse_When_ContextNotFound_WithMultiplePermissions()
		{
			//Arrange
			var appUser = new Mock<ApplicationUser>();
			var appUserProvider = new Mock<IApplicationUserProvider>();

			appUser.Setup(user => user.Contexts).Returns(contexts);
			appUser.Setup(user => user.CurrentContext).Returns(1);
			appUserProvider.Setup(provider => provider.GetApplicationUser()).Returns(appUser.Object);

			var authManager = new AuthorizationManager(appUserProvider.Object);

			//Act
			var result = authManager.IsUserAuthorized(new[] { PermissionKey.ViewCalendar, PermissionKey.AddEditDeal });

			//Assert
			Assert.False(result);
		}

		[Test]
		public void Test_IsUserAuthorized_ReturnsFalse_When_UserIsMissing_WithSinglePermission_OnGivenContext()
		{
			//Arrange
			var appUserProvider = new Mock<IApplicationUserProvider>();

			appUserProvider.Setup(provider => provider.GetApplicationUser()).Returns(It.IsAny<ApplicationUser>());

			var authManager = new AuthorizationManager(appUserProvider.Object);

			//Act
			var result = authManager.IsUserAuthorized(PermissionKey.ViewCalendar, It.IsAny<int>());

			//Assert
			Assert.False(result);
		}

		[Test]
		public void Test_IsUserAuthorized_ReturnsFalse_When_NoContextsArePresent_WithSinglePermission_OnGivenContext()
		{
			//Arrange
			var appUser = new Mock<ApplicationUser>();
			var appUserProvider = new Mock<IApplicationUserProvider>();

			appUserProvider.Setup(provider => provider.GetApplicationUser()).Returns(appUser.Object);

			var authManager = new AuthorizationManager(appUserProvider.Object);

			//Act
			var result = authManager.IsUserAuthorized(PermissionKey.ViewCalendar, It.IsAny<int>());

			//Assert
			Assert.False(result);
		}

		[Test]
		public void Test_IsUserAuthorized_ReturnsTrue_When_UserIsAuthorized_WithSinglePermission_OnGivenContext()
		{
			//Arrange
			var appUser = new Mock<ApplicationUser>();
			var appUserProvider = new Mock<IApplicationUserProvider>();

			appUser.Setup(user => user.Contexts).Returns(contexts);
			appUserProvider.Setup(provider => provider.GetApplicationUser()).Returns(appUser.Object);

			var authManager = new AuthorizationManager(appUserProvider.Object);

			//Act
			var result = authManager.IsUserAuthorized(PermissionKey.ViewCalendar, It.IsAny<int>());

			//Assert
			Assert.True(result);
		}

		[Test]
		public void Test_IsUserAuthorized_ReturnsFalse_When_UserIsNotAuthorized_WithSinglePermission_OnGivenContext()
		{
			//Arrange
			var appUser = new Mock<ApplicationUser>();
			var appUserProvider = new Mock<IApplicationUserProvider>();

			appUser.Setup(user => user.Contexts).Returns(contexts);
			appUserProvider.Setup(provider => provider.GetApplicationUser()).Returns(appUser.Object);

			var authManager = new AuthorizationManager(appUserProvider.Object);

			//Act
			var result = authManager.IsUserAuthorized(PermissionKey.AddEditDeal, It.IsAny<int>());

			//Assert
			Assert.False(result);
		}

		[Test]
		public void Test_IsUserAuthorized_ReturnsFalse_When_ContextNotFound_WithSinglePermission_OnGivenContext()
		{
			//Arrange
			var appUser = new Mock<ApplicationUser>();
			var appUserProvider = new Mock<IApplicationUserProvider>();

			appUser.Setup(user => user.Contexts).Returns(contexts);
			appUserProvider.Setup(provider => provider.GetApplicationUser()).Returns(appUser.Object);

			var authManager = new AuthorizationManager(appUserProvider.Object);

			//Act
			var result = authManager.IsUserAuthorized(PermissionKey.AddEditDeal, 1);

			//Assert
			Assert.False(result);
		}

		[Test]
		public void Test_IsUserAuthorized_ReturnsFalse_When_UserIsMissing_WithMultiplePermissions_OnGivenContext()
		{
			//Arrange
			var appUserProvider = new Mock<IApplicationUserProvider>();

			appUserProvider.Setup(provider => provider.GetApplicationUser()).Returns(It.IsAny<ApplicationUser>());

			var authManager = new AuthorizationManager(appUserProvider.Object);

			//Act
			var result = authManager.IsUserAuthorized(new[] { PermissionKey.ViewCalendar, PermissionKey.AddEditEvent }, It.IsAny<int>());

			//Assert
			Assert.False(result);
		}

		[Test]
		public void Test_IsUserAuthorized_ReturnsFalse_When_NoContextsArePresent_WithMultiplePermissions_OnGivenContext()
		{
			//Arrange
			var appUser = new Mock<ApplicationUser>();
			var appUserProvider = new Mock<IApplicationUserProvider>();

			appUserProvider.Setup(provider => provider.GetApplicationUser()).Returns(appUser.Object);

			var authManager = new AuthorizationManager(appUserProvider.Object);

			//Act
			var result = authManager.IsUserAuthorized(new[] { PermissionKey.ViewCalendar, PermissionKey.AddEditEvent }, It.IsAny<int>());

			//Assert
			Assert.False(result);
		}

		[Test]
		public void Test_IsUserAuthorized_ReturnsTrue_When_UserIsAuthorized_WithMultiplePermissions_OnGivenContext()
		{
			//Arrange
			var appUser = new Mock<ApplicationUser>();
			var appUserProvider = new Mock<IApplicationUserProvider>();

			appUser.Setup(user => user.Contexts).Returns(contexts);
			appUserProvider.Setup(provider => provider.GetApplicationUser()).Returns(appUser.Object);

			var authManager = new AuthorizationManager(appUserProvider.Object);

			//Act
			var result = authManager.IsUserAuthorized(new[] { PermissionKey.ViewCalendar, PermissionKey.AddEditEvent }, It.IsAny<int>());

			//Assert
			Assert.True(result);
		}

		[Test]
		public void Test_IsUserAuthorized_ReturnsFalse_When_UserIsNotAuthorized_WithMultiplePermissions_OnGivenContext()
		{
			//Arrange
			var appUser = new Mock<ApplicationUser>();
			var appUserProvider = new Mock<IApplicationUserProvider>();

			appUser.Setup(user => user.Contexts).Returns(contexts);
			appUserProvider.Setup(provider => provider.GetApplicationUser()).Returns(appUser.Object);

			var authManager = new AuthorizationManager(appUserProvider.Object);

			//Act
			var result = authManager.IsUserAuthorized(new[] { PermissionKey.ViewCalendar, PermissionKey.AddEditDeal }, It.IsAny<int>());

			//Assert
			Assert.False(result);
		}
		
		[Test]
		public void Test_IsUserAuthorized_ReturnsFalse_When_ContextNotFound_WithMultiplePermissions_OnGivenContext()
		{
			//Arrange
			var appUser = new Mock<ApplicationUser>();
			var appUserProvider = new Mock<IApplicationUserProvider>();

			appUser.Setup(user => user.Contexts).Returns(contexts);
			appUserProvider.Setup(provider => provider.GetApplicationUser()).Returns(appUser.Object);

			var authManager = new AuthorizationManager(appUserProvider.Object);

			//Act
			var result = authManager.IsUserAuthorized(new[] { PermissionKey.ViewCalendar, PermissionKey.AddEditDeal }, 1);

			//Assert
			Assert.False(result);
		}
	}
}
