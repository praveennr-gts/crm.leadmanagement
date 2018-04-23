using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Threading.Tasks;
using Gabriels.CRM.BusinessLayer.Authorization;
using Gabriels.CRM.BusinessLayer.Entities.Authorization;
using Gabriels.CRM.BusinessLayer.Views.Validators;
using Gabriels.CRM.Common.Authorization;
using Moq;
using NUnit.Framework;

namespace Gabriels.CRM.BusinessLayer.Tests.Views.Validators
{
	[TestFixture]
	public class ViewPermissionValidatorTest
	{
		[Test]
		public async Task Test_IsValidAsync_Returns_True_When_Checking_Dashboard_View()
		{
			//Arrange
			var viewPermissionsDictionaryProvider = new Mock<IViewPermissionsDictionaryProvider>();
			var authorizationManager = new Mock<IAuthorizationManager>();

			var validator = new ViewPermissionValidator(viewPermissionsDictionaryProvider.Object, authorizationManager.Object);

			viewPermissionsDictionaryProvider.Setup(provider => provider.GetViewPermissionsDictionaryAsync()).Returns(() => Task.FromResult((IReadOnlyDictionary<string, View>)new ReadOnlyDictionary<string, View>(new Dictionary<string, View>())));

			//Act
			var result = await validator.IsValidAsync("dashboard");

			//Assert
			Assert.IsTrue(result);
		}

		[Test]
		public async Task Test_IsValidAsync_Returns_False_When_View_Is_Missing()
		{
			//Arrange
			var viewPermissionsDictionaryProvider = new Mock<IViewPermissionsDictionaryProvider>();
			var authorizationManager = new Mock<IAuthorizationManager>();

			var validator = new ViewPermissionValidator(viewPermissionsDictionaryProvider.Object, authorizationManager.Object);

			viewPermissionsDictionaryProvider.Setup(provider => provider.GetViewPermissionsDictionaryAsync())
				.Returns(() => Task.FromResult((IReadOnlyDictionary<string, View>)new ReadOnlyDictionary<string, View>(new Dictionary<string, View>())));

			//Act
			var result = await validator.IsValidAsync(string.Empty);

			//Assert
			Assert.IsFalse(result);
		}

		[Test]
		public async Task Test_IsValidAsync_Returns_False_When_Permission_Is_Missing()
		{
			//Arrange
			var viewPermissionsDictionaryProvider = new Mock<IViewPermissionsDictionaryProvider>();
			var authorizationManager = new Mock<IAuthorizationManager>();

			var validator = new ViewPermissionValidator(viewPermissionsDictionaryProvider.Object, authorizationManager.Object);

			viewPermissionsDictionaryProvider.Setup(provider => provider.GetViewPermissionsDictionaryAsync())
				.Returns(() => Task.FromResult((IReadOnlyDictionary<string, View>)new ReadOnlyDictionary<string, View>(new Dictionary<string, View> { { String.Empty, new View() } })));

			authorizationManager.Setup(auth => auth.IsUserAuthorized(It.IsAny<IEnumerable<string>>(), null)).Returns(false);

			//Act
			var result = await validator.IsValidAsync(string.Empty);

			//Assert
			Assert.IsFalse(result);
		}

		[Test]
		public async Task Test_IsValidAsync_Returns_True_When_Permission_Is_Present()
		{
			//Arrange
			var viewPermissionsDictionaryProvider = new Mock<IViewPermissionsDictionaryProvider>();
			var authorizationManager = new Mock<IAuthorizationManager>();

			var validator = new ViewPermissionValidator(viewPermissionsDictionaryProvider.Object, authorizationManager.Object);

			viewPermissionsDictionaryProvider.Setup(provider => provider.GetViewPermissionsDictionaryAsync())
				.Returns(() => Task.FromResult((IReadOnlyDictionary<string, View>)new ReadOnlyDictionary<string, View>(new Dictionary<string, View> { { String.Empty, new View() } })));

			authorizationManager.Setup(auth => auth.IsUserAuthorized(It.IsAny<IEnumerable<string>>(), null)).Returns(true);

			//Act
			var result = await validator.IsValidAsync(string.Empty);

			//Assert
			Assert.IsTrue(result);
		}

		[Test]
		public async Task Test_IsValidAsync_Returns_False_When_Checking_Home_View()
		{
			//Arrange
			var viewPermissionsDictionaryProvider = new Mock<IViewPermissionsDictionaryProvider>();
			var authorizationManager = new Mock<IAuthorizationManager>();

			var validator = new ViewPermissionValidator(viewPermissionsDictionaryProvider.Object, authorizationManager.Object);

			viewPermissionsDictionaryProvider.Setup(provider => provider.GetViewPermissionsDictionaryAsync()).Returns(() => Task.FromResult((IReadOnlyDictionary<string, View>)new ReadOnlyDictionary<string, View>(new Dictionary<string, View>())));

			//Act
			var result = await validator.IsValidAsync("home");

			//Assert
			Assert.IsFalse(result);
		}

		[Test]
		public async Task Test_IsValidAsync_Returns_False_When_Checking_Signup_View()
		{
			//Arrange
			var viewPermissionsDictionaryProvider = new Mock<IViewPermissionsDictionaryProvider>();
			var authorizationManager = new Mock<IAuthorizationManager>();

			var validator = new ViewPermissionValidator(viewPermissionsDictionaryProvider.Object, authorizationManager.Object);

			viewPermissionsDictionaryProvider.Setup(provider => provider.GetViewPermissionsDictionaryAsync()).Returns(() => Task.FromResult((IReadOnlyDictionary<string, View>)new ReadOnlyDictionary<string, View>(new Dictionary<string, View>())));

			//Act
			var result = await validator.IsValidAsync("signup");

			//Assert
			Assert.IsFalse(result);
		}
	}
}
