using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Threading.Tasks;
using Gabriels.CRM.BusinessLayer.Account;
using Gabriels.CRM.BusinessLayer.Configuration;
using Gabriels.CRM.BusinessLayer.Entities.Account;
using Gabriels.CRM.BusinessLayer.Entities.Views;
using Gabriels.CRM.BusinessLayer.Views;
using Gabriels.CRM.BusinessLayer.Views.Validators;
using Gabriels.CRM.Common.Authorization;
using Moq;
using NUnit.Framework;

namespace Gabriels.CRM.BusinessLayer.Tests.Views.Validators
{
	[TestFixture]
	public class ViewFeatureValidatorTest
	{
		[Test]
		public async Task Test_IsValidAsync_Returns_True_When_View_Not_Present()
		{
			//Arrange
			var viewFeatureFlagsDictionaryProvider = new Mock<IViewFeatureFlagsDictionaryProvider>();
			var configurationBL = new Mock<IConfigurationBL>();
			var applicationUserProvider = new Mock<IApplicationUserProvider>();

			var validator = new ViewFeatureValidator(viewFeatureFlagsDictionaryProvider.Object, configurationBL.Object, applicationUserProvider.Object);

			viewFeatureFlagsDictionaryProvider.Setup(provider => provider.GetViewFeatureFlagsDictionaryAsync())
				.Returns(() => Task.FromResult((IReadOnlyDictionary<string, ViewFeatureFlags>)new ReadOnlyDictionary<string, ViewFeatureFlags>(new Dictionary<string, ViewFeatureFlags>())));

			//Act
			var result = await validator.IsValidAsync(string.Empty);

			//Assert
			Assert.IsTrue(result);
		}

		[Test]
		public async Task Test_IsValidAsync_Returns_True_When_View_Is_Present_And_No_Features_Are_Defined()
		{
			//Arrange
			var viewFeatureFlagsDictionaryProvider = new Mock<IViewFeatureFlagsDictionaryProvider>();
			var configurationBL = new Mock<IConfigurationBL>();
			var applicationUserProvider = new Mock<IApplicationUserProvider>();

			var validator = new ViewFeatureValidator(viewFeatureFlagsDictionaryProvider.Object, configurationBL.Object, applicationUserProvider.Object);

			viewFeatureFlagsDictionaryProvider.Setup(provider => provider.GetViewFeatureFlagsDictionaryAsync())
				.Returns(() => Task.FromResult((IReadOnlyDictionary<string, ViewFeatureFlags>)new ReadOnlyDictionary<string, ViewFeatureFlags>(new Dictionary<string, ViewFeatureFlags> { { String.Empty, new ViewFeatureFlags { FeatureFlags = Enumerable.Empty<FeatureFlag>() } } })));

			//Act
			var result = await validator.IsValidAsync(string.Empty);

			//Assert
			Assert.IsTrue(result);
		}

		[Test]
		public async Task Test_IsValidAsync_Returns_True_When_View_Is_Present_And_Has_Required_Features()
		{
			//Arrange
			var viewFeatureFlagsDictionaryProvider = new Mock<IViewFeatureFlagsDictionaryProvider>();
			var configurationBL = new Mock<IConfigurationBL>();
			var applicationUserProvider = new Mock<IApplicationUserProvider>();

			var validator = new ViewFeatureValidator(viewFeatureFlagsDictionaryProvider.Object, configurationBL.Object, applicationUserProvider.Object);

			viewFeatureFlagsDictionaryProvider.Setup(provider => provider.GetViewFeatureFlagsDictionaryAsync())
				.Returns(() => Task.FromResult((IReadOnlyDictionary<string, ViewFeatureFlags>)new ReadOnlyDictionary<string, ViewFeatureFlags>(new Dictionary<string, ViewFeatureFlags> { { String.Empty, new ViewFeatureFlags { FeatureFlags = Enumerable.Repeat(new FeatureFlag { Name = string.Empty }, 1) } } })));

			configurationBL.Setup(bl => bl.IsConfigurationFeatureEnabled(It.IsAny<string>(), It.IsAny<Entities.Configuration.Configuration>())).Returns(true);

			applicationUserProvider.Setup(provider => provider.GetApplicationUser()).Returns(new ApplicationUser());

			//Act
			var result = await validator.IsValidAsync(string.Empty);

			//Assert
			Assert.IsTrue(result);
		}

		[Test]
		public async Task Test_IsValidAsync_Returns_False_When_View_Is_Present_And_Does_Not_Have_Features()
		{
			//Arrange
			var viewFeatureFlagsDictionaryProvider = new Mock<IViewFeatureFlagsDictionaryProvider>();
			var configurationBL = new Mock<IConfigurationBL>();
			var applicationUserProvider = new Mock<IApplicationUserProvider>();

			var validator = new ViewFeatureValidator(viewFeatureFlagsDictionaryProvider.Object, configurationBL.Object, applicationUserProvider.Object);

			viewFeatureFlagsDictionaryProvider.Setup(provider => provider.GetViewFeatureFlagsDictionaryAsync())
				.Returns(() => Task.FromResult((IReadOnlyDictionary<string, ViewFeatureFlags>)new ReadOnlyDictionary<string, ViewFeatureFlags>(new Dictionary<string, ViewFeatureFlags> { { String.Empty, new ViewFeatureFlags { FeatureFlags = Enumerable.Repeat(new FeatureFlag { Name = string.Empty }, 1) } } })));

			configurationBL.Setup(bl => bl.IsConfigurationFeatureEnabled(It.IsAny<string>(), It.IsAny<Entities.Configuration.Configuration>())).Returns(false);

			applicationUserProvider.Setup(provider => provider.GetApplicationUser()).Returns(new ApplicationUser());

			//Act
			var result = await validator.IsValidAsync(string.Empty);

			//Assert
			Assert.False(result);
		}
	}
}
