using Gabriels.CRM.BusinessLayer.Entities.Account;
using Gabriels.CRM.BusinessLayer.Entities.Authorization;
using Gabriels.CRM.Common.Authorization;
using Moq;
using NUnit.Framework;
using System.Collections.Generic;
using System.Linq;

namespace Gabriels.CRM.Common.Tests.Authorization
{
	[TestFixture]
	public class AuthorizationManagerTest
	{
		private IEnumerable<Context> _contexts;

		[SetUp]
		public void Setup()
		{
			_contexts = new List<Context>
			{
				new Context
				{
					IdAppUser = It.IsAny<int>(),
					IdAppUserContext = It.IsAny<int>(),
					ContextAccounts = new List<ContextAccount> { new ContextAccount
					{
						IdAppUserContext = It.IsAny<int>(),
						IdAccountGroup = It.IsAny<int>(),
						IdAccount = It.IsAny<int>(),
						AccountHierarchy = It.IsAny<string>()
					} },
					IdAgent = null,
					Permissions = new HashSet<string>{ PermissionKey.ViewCalendar, PermissionKey.AddEditEvent, PermissionKey.HasConsultantBehavior, PermissionKey.HasCityRealtyConsultantBehavior, PermissionKey.HasClearingCenterConsultantBehavior }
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
			var context = new Mock<Context>();
			var appUser = new Mock<ApplicationUser>();
			var appUserProvider = new Mock<IApplicationUserProvider>();

			appUser.SetupGet(user => user.CurrentContext).Returns(() => context.Object);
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
			var context = new Mock<Context>();
			var appUser = new Mock<ApplicationUser>();
			var appUserProvider = new Mock<IApplicationUserProvider>();

			appUser.SetupGet(user => user.CurrentContext).Returns(() => context.Object);
			appUser.Setup(user => user.Contexts).Returns(_contexts);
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
			var context = new Mock<Context>();
			var appUser = new Mock<ApplicationUser>();
			var appUserProvider = new Mock<IApplicationUserProvider>();

			appUser.SetupGet(user => user.CurrentContext).Returns(() => context.Object);
			appUser.Setup(user => user.Contexts).Returns(_contexts);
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

			appUser.Setup(user => user.Contexts).Returns(_contexts);
			appUser.Setup(user => user.CurrentContext).Returns(new Context { IdAppUserContext = 1 });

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
			var context = new Mock<Context>();
			var appUser = new Mock<ApplicationUser>();
			var appUserProvider = new Mock<IApplicationUserProvider>();

			appUser.SetupGet(user => user.CurrentContext).Returns(() => context.Object);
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
			var context = new Mock<Context>();
			var appUser = new Mock<ApplicationUser>();
			var appUserProvider = new Mock<IApplicationUserProvider>();

			appUser.SetupGet(user => user.CurrentContext).Returns(() => context.Object);
			appUser.Setup(user => user.Contexts).Returns(_contexts);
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
			var context = new Mock<Context>();
			var appUser = new Mock<ApplicationUser>();
			var appUserProvider = new Mock<IApplicationUserProvider>();

			appUser.SetupGet(user => user.CurrentContext).Returns(() => context.Object);
			appUser.Setup(user => user.Contexts).Returns(_contexts);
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

			appUser.Setup(user => user.Contexts).Returns(_contexts);
			appUser.Setup(user => user.CurrentContext).Returns(new Context { IdAppUserContext = 1 });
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

			appUser.Setup(user => user.Contexts).Returns(_contexts);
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

			appUser.Setup(user => user.Contexts).Returns(_contexts);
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

			appUser.Setup(user => user.Contexts).Returns(_contexts);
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

			appUser.Setup(user => user.Contexts).Returns(_contexts);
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

			appUser.Setup(user => user.Contexts).Returns(_contexts);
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

			appUser.Setup(user => user.Contexts).Returns(_contexts);
			appUserProvider.Setup(provider => provider.GetApplicationUser()).Returns(appUser.Object);

			var authManager = new AuthorizationManager(appUserProvider.Object);

			//Act
			var result = authManager.IsUserAuthorized(new[] { PermissionKey.ViewCalendar, PermissionKey.AddEditDeal }, 1);

			//Assert
			Assert.False(result);
		}

		[Test]
		public void Test_UserHasPermissions_ReturnsFalse_When_NullPermissions()
		{
			//Arrange
			var appUser = new Mock<ApplicationUser>();
			var appUserProvider = new Mock<IApplicationUserProvider>();

			appUser.Setup(user => user.Permissions).Returns(() => new HashSet<string> { PermissionKey.ViewCalendar });
			appUserProvider.Setup(provider => provider.GetApplicationUser()).Returns(appUser.Object);

			var authManager = new AuthorizationManager(appUserProvider.Object);

			//Act
			var result = authManager.UserHasPermissions(null);

			//Assert
			Assert.False(result);
		}

		[Test]
		public void Test_UserHasPermissions_ReturnsFalse_When_EmptyPermissions()
		{
			//Arrange
			var appUser = new Mock<ApplicationUser>();
			var appUserProvider = new Mock<IApplicationUserProvider>();

			appUser.Setup(user => user.Permissions).Returns(() => new HashSet<string> { PermissionKey.ViewCalendar });
			appUserProvider.Setup(provider => provider.GetApplicationUser()).Returns(appUser.Object);

			var authManager = new AuthorizationManager(appUserProvider.Object);

			//Act
			var result = authManager.UserHasPermissions(Enumerable.Empty<string>());

			//Assert
			Assert.False(result);
		}

		[Test]
		public void Test_UserHasPermissions_ReturnsFalse_When_MissingUser()
		{
			//Arrange
			var appUser = new Mock<ApplicationUser>();
			var appUserProvider = new Mock<IApplicationUserProvider>();

			appUser.Setup(user => user.Permissions).Returns(() => new HashSet<string> { PermissionKey.ViewCalendar });
			appUserProvider.Setup(provider => provider.GetApplicationUser()).Returns(() => null);

			var authManager = new AuthorizationManager(appUserProvider.Object);

			//Act
			var result = authManager.UserHasPermissions(new[] { PermissionKey.ViewCalendar });

			//Assert
			Assert.False(result);
		}

		[Test]
		public void Test_UserHasPermissions_ReturnsFalse_When_MissingPermissions()
		{
			//Arrange
			var appUser = new Mock<ApplicationUser>();
			var appUserProvider = new Mock<IApplicationUserProvider>();

			appUser.Setup(user => user.Permissions).Returns(() => new HashSet<string> { PermissionKey.ViewCalendar });
			appUserProvider.Setup(provider => provider.GetApplicationUser()).Returns(appUser.Object);

			var authManager = new AuthorizationManager(appUserProvider.Object);

			//Act
			var result = authManager.UserHasPermissions(new[] { PermissionKey.AddEditEvent });

			//Assert
			Assert.False(result);
		}

		[Test]
		public void Test_UserHasPermissions_ReturnsTrue_When_PermissionsArePresent()
		{
			//Arrange
			var appUser = new Mock<ApplicationUser>();
			var appUserProvider = new Mock<IApplicationUserProvider>();

			appUser.Setup(user => user.Permissions).Returns(() => new HashSet<string> { PermissionKey.ViewCalendar });
			appUserProvider.Setup(provider => provider.GetApplicationUser()).Returns(appUser.Object);

			var authManager = new AuthorizationManager(appUserProvider.Object);

			//Act
			var result = authManager.UserHasPermissions(new[] { PermissionKey.ViewCalendar });

			//Assert
			Assert.True(result);
		}

		[Test]
		public void Test_HasConsultantBehaviour_ReturnsTrue_When_Consultant()
		{
			//Arrange
			var context = new Mock<Context>();
			var appUser = new Mock<ApplicationUser>();
			var appUserProvider = new Mock<IApplicationUserProvider>();

			appUser.SetupGet(user => user.CurrentContext).Returns(() => context.Object);
			appUser.Setup(user => user.Contexts).Returns(_contexts);
			appUserProvider.Setup(provider => provider.GetApplicationUser()).Returns(appUser.Object);

			var authManager = new AuthorizationManager(appUserProvider.Object);

			//Act
			var result = authManager.IsUserAuthorized(new[] { PermissionKey.HasConsultantBehavior, PermissionKey.HasCityRealtyConsultantBehavior, PermissionKey.HasClearingCenterConsultantBehavior });

			//Assert
			Assert.True(result);
		}

		[Test]
		public void Test_HasConsultantBehaviour_ReturnsFalse_When_NotConsultant()
		{
			//Arrange
			var context = new Mock<Context>();
			var appUser = new Mock<ApplicationUser>();
			var appUserProvider = new Mock<IApplicationUserProvider>();

			appUser.SetupGet(user => user.CurrentContext).Returns(() => context.Object);
			appUser.Setup(user => user.Contexts).Returns(new List<Context> { new Context { Permissions = new HashSet<string>() } });
			appUserProvider.Setup(provider => provider.GetApplicationUser()).Returns(appUser.Object);

			var authManager = new AuthorizationManager(appUserProvider.Object);

			//Act
			var result = authManager.IsUserAuthorized(new[] { PermissionKey.HasConsultantBehavior, PermissionKey.HasCityRealtyConsultantBehavior, PermissionKey.HasClearingCenterConsultantBehavior });

			//Assert
			Assert.False(result);
		}
	}
}
